using MediaBrowser.Common.Net;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace MediaBrowser.Plugins.TuneIn.Tests
{
    public class IcyMetadataTests
    {
        [Fact]
        public async Task FragmentedFramesPreserveAudioAndKeepUnchangedTitleForEmptyBlock()
        {
            var input = Frame("abcd", "StreamTitle='Artist - Song';")
                .Concat(Frame("efgh", null)).Concat(Frame("ijkl", "StreamTitle='';")).Concat(Encoding.ASCII.GetBytes("z")).ToArray();
            var state = new TuneInIcyMetadata();
            using var source = TuneInIcyStream.Wrap(
                new TuneInAudioSource(new FragmentedStream(input), "audio/mpeg"), "4", state);
            var buffer = new byte[20];
            Assert.Equal(1, await source.Body.ReadAsync(buffer, 0, buffer.Length));
            Assert.Equal(TuneInIcyStatus.Pending, state.Snapshot().Status);
            var output = new MemoryStream();
            output.Write(buffer, 0, 1);
            while (output.Length < 4) output.WriteByte((byte)source.Body.ReadByte());
            while (output.Length < 8) output.WriteByte((byte)source.Body.ReadByte());
            Assert.Equal((TuneInIcyStatus.Available, "Artist - Song"), state.Snapshot());
            while (output.Length < 12) output.WriteByte((byte)source.Body.ReadByte());
            Assert.Equal((TuneInIcyStatus.Available, "Artist - Song"), state.Snapshot());
            output.WriteByte((byte)source.Body.ReadByte());
            Assert.Equal((TuneInIcyStatus.NoTitle, (string)null), state.Snapshot());
            Assert.Equal(0, await source.Body.ReadAsync(buffer, 0, buffer.Length));
            Assert.Equal("abcdefghijklz", Encoding.ASCII.GetString(output.ToArray()));
            Assert.Equal(TuneInIcyStatus.Ended, state.Snapshot().Status);
        }

        [Fact]
        public async Task TitlesAreBoundedSanitizedAndDecodedWithoutTrustingStationLinks()
        {
            var text = "StreamTitle='" + new string('x', 520) + "\u0001';StreamUrl='https://example.test/';";
            var state = new TuneInIcyMetadata();
            using var source = TuneInIcyStream.Wrap(new TuneInAudioSource(new FragmentedStream(
                Frame("a", text).Concat(new byte[] { (byte)'b' }).ToArray()), "audio/mpeg"), "1", state);
            var buffer = new byte[8];
            Assert.Equal(1, await source.Body.ReadAsync(buffer, 0, 8));
            Assert.Equal(1, await source.Body.ReadAsync(buffer, 0, 8));
            Assert.Equal(new string('x', 512), state.Snapshot().Title);
        }

        [Fact]
        public async Task Latin1TitleAndMalformedOrMissingTitleAreHandled()
        {
            var block = Encoding.GetEncoding("ISO-8859-1").GetBytes("StreamTitle='Caf\u00e9';");
            var state = new TuneInIcyMetadata();
            var input = FrameBytes("a", block).Concat(Frame("b", "NotStreamTitle='fake';"))
                .Concat(Frame("c", "StreamTitle='unclosed")).Concat(new byte[] { (byte)'d' }).ToArray();
            using var source = TuneInIcyStream.Wrap(new TuneInAudioSource(new FragmentedStream(input), "audio/mpeg"), "1", state);
            var buffer = new byte[4];
            await source.Body.ReadAsync(buffer, 0, 4);
            await source.Body.ReadAsync(buffer, 0, 4);
            Assert.Equal("Caf\u00e9", state.Snapshot().Title);
            await source.Body.ReadAsync(buffer, 0, 4);
            Assert.Equal(TuneInIcyStatus.NoTitle, state.Snapshot().Status);
            await source.Body.ReadAsync(buffer, 0, 4);
            Assert.Equal(TuneInIcyStatus.NoTitle, state.Snapshot().Status);
        }

        [Theory]
        [InlineData("")]
        [InlineData("0")]
        [InlineData("-1")]
        [InlineData("1,2")]
        [InlineData("16777217")]
        [InlineData(" 4 ")]
        public void InvalidIntervalsAreRejectedAndSourceDisposed(string interval)
        {
            var body = new TrackingStream(new byte[] { 1 });
            var state = new TuneInIcyMetadata();
            Assert.Throws<InvalidDataException>(() =>
                TuneInIcyStream.Wrap(new TuneInAudioSource(body, "audio/mpeg"), interval, state));
            Assert.True(body.Disposed);
            Assert.Equal(TuneInIcyStatus.Invalid, state.Snapshot().Status);
        }

        [Fact]
        public async Task MissingIntervalLeavesAudioUntouchedAndReportsUnsupported()
        {
            var state = new TuneInIcyMetadata();
            using var source = TuneInIcyStream.Wrap(
                new TuneInAudioSource(new MemoryStream(Encoding.ASCII.GetBytes("audio")), "audio/mpeg"), null, state);
            using var result = new MemoryStream();
            await source.Body.CopyToAsync(result);
            Assert.Equal("audio", Encoding.ASCII.GetString(result.ToArray()));
            Assert.Equal(TuneInIcyStatus.Unsupported, state.Snapshot().Status);
        }

        [Fact]
        public async Task TruncatedMetadataFailsRatherThanPassingFramingAsAudio()
        {
            var state = new TuneInIcyMetadata();
            using var source = TuneInIcyStream.Wrap(new TuneInAudioSource(
                new FragmentedStream(new byte[] { (byte)'a', 1, (byte)'x' }), "audio/mpeg"), "1", state);
            var buffer = new byte[10];
            Assert.Equal(1, await source.Body.ReadAsync(buffer, 0, buffer.Length));
            await Assert.ThrowsAsync<InvalidDataException>(() => source.Body.ReadAsync(buffer, 0, buffer.Length));
            Assert.Equal(TuneInIcyStatus.Invalid, state.Snapshot().Status);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task HttpAndLegacyConnectionsNegotiateMetadataAndRetainInterval(bool legacy)
        {
            var listener = new TcpListener(IPAddress.Loopback, 0);
            listener.Start();
            var requests = new List<string>();
            var server = Task.Run(async () =>
            {
                for (var i = 0; i < (legacy ? 2 : 1); i++)
                {
                    using var client = await listener.AcceptTcpClientAsync();
                    var stream = client.GetStream();
                    var request = new StringBuilder();
                    var buffer = new byte[1024];
                    while (!request.ToString().Contains("\r\n\r\n"))
                    {
                        var count = await stream.ReadAsync(buffer, 0, buffer.Length);
                        if (count == 0) break;
                        request.Append(Encoding.ASCII.GetString(buffer, 0, count));
                    }
                    requests.Add(request.ToString());
                    var response = Encoding.ASCII.GetBytes((legacy ? "ICY" : "HTTP/1.1")
                        + " 200 OK\r\nContent-Type: audio/mpeg\r\nicy-metaint: 4\r\nConnection: close\r\n\r\naudio");
                    await stream.WriteAsync(response, 0, response.Length);
                }
            });
            try
            {
                var port = ((IPEndPoint)listener.LocalEndpoint).Port;
                var response = await TuneInPlaybackHttp.SendAsync(
                    new HttpRequestOptions { Url = "http://127.0.0.1:" + port + "/", CancellationToken = CancellationToken.None },
                    IPAddress.IsLoopback, true, true);
                using (response.Content) Assert.Equal("4", response.Headers["icy-metaint"]);
                await server.WaitAsync(TimeSpan.FromSeconds(5));
                Assert.All(requests, request => Assert.Contains("Icy-MetaData: 1", request, StringComparison.OrdinalIgnoreCase));
                Assert.All(requests, request => Assert.Contains("User-Agent: " + TuneInPlaybackHttp.UserAgent, request));
            }
            finally { listener.Stop(); }
        }

        private static byte[] Frame(string audio, string metadata) =>
            FrameBytes(audio, metadata == null ? Array.Empty<byte>() : Encoding.UTF8.GetBytes(metadata));

        private static byte[] FrameBytes(string audio, byte[] metadata)
        {
            var length = (metadata.Length + 15) / 16;
            var result = new byte[audio.Length + 1 + length * 16];
            Encoding.ASCII.GetBytes(audio).CopyTo(result, 0);
            result[audio.Length] = (byte)length;
            metadata.CopyTo(result, audio.Length + 1);
            return result;
        }

        private sealed class FragmentedStream : MemoryStream
        {
            internal FragmentedStream(byte[] bytes) : base(bytes) { }
            public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken token) =>
                base.ReadAsync(buffer, offset, Math.Min(count, 1), token);
        }

        private sealed class TrackingStream : MemoryStream
        {
            internal bool Disposed;
            internal TrackingStream(byte[] bytes) : base(bytes) { }
            protected override void Dispose(bool disposing) { Disposed = true; base.Dispose(disposing); }
        }
    }
}
