using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace MediaBrowser.Plugins.TuneIn
{
    internal enum TuneInIcyStatus { Pending, Unsupported, NoTitle, Available, Invalid, Ended }

    // One instance belongs to one relay open; updates reflect upstream reads, not audible playback time.
    internal sealed class TuneInIcyMetadata
    {
        private readonly object gate = new object();
        private TuneInIcyStatus status = TuneInIcyStatus.Pending;
        private string title;
        private int claimed;

        internal void Claim()
        {
            if (Interlocked.Exchange(ref claimed, 1) != 0)
                throw new InvalidOperationException("ICY metadata state cannot be shared between playback opens.");
        }

        internal (TuneInIcyStatus Status, string Title) Snapshot()
        {
            lock (gate) return (status, title);
        }

        internal void Set(TuneInIcyStatus value, string text = null)
        {
            lock (gate)
            {
                if (status == TuneInIcyStatus.Ended) return;
                status = value;
                title = text;
            }
        }
    }

    internal sealed class TuneInIcyStream : RadioReadStream
    {
        private const int MaxInterval = 16 * 1024 * 1024;
        private const int MaxTitleLength = 512;
        private readonly TuneInAudioSource source;
        private readonly TuneInIcyMetadata metadata;
        private readonly int interval;
        private int remaining;
        private bool disposed;

        internal static TuneInAudioSource Wrap(TuneInAudioSource source, string header, TuneInIcyMetadata metadata)
        {
            if (header == null)
            {
                metadata.Set(TuneInIcyStatus.Unsupported);
                return source;
            }
            if (!int.TryParse(header, NumberStyles.None, CultureInfo.InvariantCulture, out var interval)
                || interval <= 0 || interval > MaxInterval)
            {
                metadata.Set(TuneInIcyStatus.Invalid);
                source.Dispose();
                throw new InvalidDataException("TuneIn station returned an invalid ICY metadata interval.");
            }
            metadata.Set(TuneInIcyStatus.Pending);
            return new TuneInAudioSource(new TuneInIcyStream(source, interval, metadata), source.ContentType);
        }

        private TuneInIcyStream(TuneInAudioSource source, int interval, TuneInIcyMetadata metadata)
        {
            this.source = source;
            this.interval = interval;
            this.metadata = metadata;
            remaining = interval;
        }

        public override async Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken token)
        {
            if (disposed) throw new ObjectDisposedException(nameof(TuneInIcyStream));
            if (buffer == null) throw new ArgumentNullException(nameof(buffer));
            if (offset < 0 || count < 0 || offset > buffer.Length - count) throw new ArgumentOutOfRangeException();
            if (count == 0) return 0;
            try
            {
                if (remaining == 0)
                {
                    var length = new byte[1];
                    await ReadExactlyAsync(length, token).ConfigureAwait(false);
                    var bytes = new byte[length[0] * 16];
                    await ReadExactlyAsync(bytes, token).ConfigureAwait(false);
                    // A zero-length ICY block means no update, not an empty title.
                    if (bytes.Length != 0) UpdateTitle(bytes);
                    else if (metadata.Snapshot().Status == TuneInIcyStatus.Pending)
                        metadata.Set(TuneInIcyStatus.NoTitle);
                    remaining = interval;
                }
                var read = await source.Body.ReadAsync(buffer, offset, Math.Min(count, remaining), token).ConfigureAwait(false);
                remaining -= read;
                if (read == 0) metadata.Set(TuneInIcyStatus.Ended);
                return read;
            }
            catch
            {
                metadata.Set(TuneInIcyStatus.Invalid);
                throw;
            }
        }

        private async Task ReadExactlyAsync(byte[] bytes, CancellationToken token)
        {
            var offset = 0;
            while (offset < bytes.Length)
            {
                var count = await source.Body.ReadAsync(bytes, offset, bytes.Length - offset, token).ConfigureAwait(false);
                if (count == 0) throw new InvalidDataException("TuneIn station truncated an ICY metadata block.");
                offset += count;
            }
        }

        private void UpdateTitle(byte[] bytes)
        {
            var size = Array.IndexOf(bytes, (byte)0);
            if (size < 0) size = bytes.Length;
            string text;
            try { text = new UTF8Encoding(false, true).GetString(bytes, 0, size); }
            catch (DecoderFallbackException) { text = Encoding.GetEncoding("ISO-8859-1").GetString(bytes, 0, size); }
            var match = Regex.Match(text, @"(?:^|;)\s*StreamTitle='(.*?)';",
                RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Singleline);
            if (!match.Success) { metadata.Set(TuneInIcyStatus.NoTitle); return; }
            var raw = match.Groups[1].Value;
            var result = new StringBuilder(Math.Min(raw.Length, MaxTitleLength));
            foreach (var character in raw)
            {
                if (result.Length == MaxTitleLength) break;
                if (!char.IsControl(character)) result.Append(character);
            }
            var title = result.ToString().Trim();
            metadata.Set(title.Length == 0 ? TuneInIcyStatus.NoTitle : TuneInIcyStatus.Available,
                title.Length == 0 ? null : title);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && !disposed)
            {
                disposed = true;
                metadata.Set(TuneInIcyStatus.Ended);
                source.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
