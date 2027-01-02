using System;
using System.Collections.Concurrent;
using System.IO;
using System.Linq;
using System.Threading;
using System.Xml.Serialization;
using Emby.Notifications;
using MediaBrowser.Plugins.TuneIn.Configuration;
using Xunit;

namespace MediaBrowser.Plugins.TuneIn.Tests
{
    public sealed class NotificationTests : IDisposable
    {
        private readonly string directory = Path.Combine(Path.GetTempPath(), "tunein-notifications-" + Guid.NewGuid().ToString("N"));
        private readonly ConcurrentQueue<NotificationRequest> sent = new ConcurrentQueue<NotificationRequest>();
        private readonly ConcurrentQueue<string> warnings = new ConcurrentQueue<string>();
        private string Pathname => Path.Combine(directory, "state.xml");
        private TuneInNotifications Create(Action<NotificationRequest> send = null) =>
            new TuneInNotifications(new TuneInNotificationStore(Pathname), send ?? sent.Enqueue, warnings.Enqueue, () => "en");

        [Theory]
        [InlineData("Completed", false, TuneInNotificationEvents.Completed)]
        [InlineData("Completed", true, TuneInNotificationEvents.Attention)]
        [InlineData("Partial", false, TuneInNotificationEvents.Attention)]
        [InlineData("Limited", false, TuneInNotificationEvents.Attention)]
        [InlineData("BaselineRequired", false, TuneInNotificationEvents.Attention)]
        [InlineData("Error", false, TuneInNotificationEvents.Failed)]
        [InlineData("TimedOut", false, TuneInNotificationEvents.Failed)]
        [InlineData("Cancelled", false, TuneInNotificationEvents.Cancelled)]
        public void OutcomeMapping(string state, bool attention, string expected) =>
            Assert.Equal(expected, TuneInNotifications.EventFor(state, attention));

        [Fact]
        public void ResumableInterruptionNeedsAttentionButTimeoutIsFailure()
        {
            Assert.Equal(TuneInNotificationEvents.Attention, TuneInNotifications.EventFor("Error", false, true));
            Assert.Equal(TuneInNotificationEvents.Failed, TuneInNotifications.EventFor("TimedOut", true, true));
        }

        [Fact]
        public void ExhaustedInterruptionWithSavedDiscoveryReportsAttention()
        {
            var notifications = Create();
            var run = notifications.Start("talk", true);
            notifications.Finish(run, new TuneInRefreshStatus
            {
                State = "Error", AutomaticRetryReason = "interruption", DiscoveryCheckpointUtc = DateTime.UtcNow
            }, false);
            Assert.True(SpinWait.SpinUntil(() => sent.Count == 1, TimeSpan.FromSeconds(5)));
            Assert.Equal(TuneInNotificationEvents.Attention, sent.Single().EventId);
        }

        [Fact]
        public void SendsOnlySafeOutcomeDataAndUsesServerLanguage()
        {
            var status = new TuneInRefreshStatus
            {
                State = "Partial", CategoriesCompleted = 2, CategoriesTotal = 3,
                Phase = "private station http://private.example", ErrorCode = "secret"
            };
            var notice = TuneInNotifications.Describe("talk", TuneInNotificationEvents.Attention, status, "de-DE");
            Assert.Contains("Aufmerksamkeit erforderlich", notice.Title);
            Assert.Contains("2 / 3", notice.Description);
            Assert.Contains(TuneInLocalizationService.BundledString("de", "stateLabels.Partial"), notice.Description);
            Assert.DoesNotContain("private", notice.Description);
            Assert.DoesNotContain("secret", notice.Description);
            Assert.Equal(5, new TuneInNotificationTypes().GetNotificationTypes("ja-JP").Count);
            Assert.Contains("中断", new TuneInNotificationTypes().GetNotificationTypes("ja-JP").Last().Name);
            Assert.Contains("Interrupted", new TuneInNotificationTypes().GetNotificationTypes(null).Last().Name);
        }

        [Fact]
        public void FinishedOutcomeIsRecordedBeforeSendingAndNotRepeatedAfterRestart()
        {
            var observedRecorded = false;
            var notifications = Create(request =>
            {
                observedRecorded = new TuneInNotificationStore(Pathname).Read().Sent
                    .Any(record => record.EventId == request.EventId);
                sent.Enqueue(request);
            });
            var run = notifications.Start("talk", true);
            notifications.Finish(run, new TuneInRefreshStatus { State = "Completed" }, false);
            Assert.True(SpinWait.SpinUntil(() => sent.Count == 1, TimeSpan.FromSeconds(5)));
            Assert.True(observedRecorded);
            Assert.Contains(new TuneInNotificationStore(Pathname).Read().Sent,
                record => record.RunId == run && record.EventId == TuneInNotificationEvents.Completed);
            Create().Startup();
            notifications.Finish(run, new TuneInRefreshStatus { State = "Completed" }, false);
            Assert.Single(sent);
        }

        [Fact]
        public void UnfinishedRunIsReportedOnceAndDisabledRunsAreNotSent()
        {
            var run = Create().Start("music", true);
            Create().Startup();
            Assert.True(SpinWait.SpinUntil(() => sent.Count == 1, TimeSpan.FromSeconds(5)));
            Assert.Equal(TuneInNotificationEvents.Interrupted, sent.Single().EventId);
            Assert.Contains(new TuneInNotificationStore(Pathname).Read().Sent,
                record => record.RunId == run && record.EventId == TuneInNotificationEvents.Interrupted);
            Create().Startup();
            var disabled = Create().Start("talk", false);
            Create().Finish(disabled, new TuneInRefreshStatus { State = "Completed" }, false);
            Assert.Single(sent);
        }

        [Fact]
        public void SendFailureIsLoggedAndNeverRetried()
        {
            var notifications = Create(_ => throw new InvalidOperationException("private"));
            var run = notifications.Start("talk", true);
            notifications.Finish(run, new TuneInRefreshStatus { State = "Error" }, false);
            Assert.True(SpinWait.SpinUntil(() => warnings.Count == 1, TimeSpan.FromSeconds(5)));
            Assert.DoesNotContain("private", warnings.Single());
            Create().Startup();
            Assert.Empty(sent);
        }

        [Fact]
        public void FailedOutcomeWriteDoesNotBlockLaterRunsOrReportStaleInterruption()
        {
            var notifications = Create();
            var previous = notifications.Start("music", true);
            notifications.Finish(previous, new TuneInRefreshStatus { State = "Completed" }, false);
            Assert.True(SpinWait.SpinUntil(() => sent.Count == 1, TimeSpan.FromSeconds(5)));

            var stale = notifications.Start("talk", true);
            var blockedTemporaryPath = Pathname + ".tmp";
            Directory.CreateDirectory(blockedTemporaryPath);
            notifications.Finish(stale, new TuneInRefreshStatus { State = "Completed" }, false);
            Assert.Single(warnings);
            Assert.Equal(stale, new TuneInNotificationStore(Pathname).Read().Active.Id);
            Directory.Delete(blockedTemporaryPath);

            var current = notifications.Start("sports", true);
            Assert.NotNull(current);
            Assert.NotEqual(stale, current);
            notifications.Finish(stale, new TuneInRefreshStatus { State = "Completed" }, false);
            Assert.Equal(current, new TuneInNotificationStore(Pathname).Read().Active.Id);
            notifications.Finish(current, new TuneInRefreshStatus { State = "Partial" }, false);
            Assert.True(SpinWait.SpinUntil(() => sent.Count == 2, TimeSpan.FromSeconds(5)));
            Create().Startup();
            Assert.Equal(new[] { TuneInNotificationEvents.Completed, TuneInNotificationEvents.Attention },
                sent.Select(notice => notice.EventId));
            var state = new TuneInNotificationStore(Pathname).Read();
            Assert.Null(state.Active);
            Assert.Equal(new[] { previous, current }, state.Sent.Select(record => record.RunId));
        }

        [Fact]
        public void StartupReportsOnlyTheReplacementRunIfItIsInterrupted()
        {
            var notifications = Create();
            var stale = notifications.Start("talk", true);
            var current = notifications.Start("sports", true);
            Assert.NotEqual(stale, current);
            Create().Startup();
            Assert.True(SpinWait.SpinUntil(() => sent.Count == 1, TimeSpan.FromSeconds(5)));
            Assert.Equal(TuneInNotificationEvents.Interrupted, sent.Single().EventId);
            Assert.StartsWith("Sports:", sent.Single().Description);
            Assert.Equal(current, Assert.Single(new TuneInNotificationStore(Pathname).Read().Sent).RunId);
        }

        [Fact]
        public void UnreadableStateIsPreservedAndDoesNotSend()
        {
            Directory.CreateDirectory(directory);
            File.WriteAllText(Pathname, "<broken");
            var notifications = Create();
            notifications.Startup();
            Assert.Null(notifications.Start("talk", true));
            Assert.Equal("<broken", File.ReadAllText(Pathname));
            Assert.Equal(2, warnings.Count);
            Assert.Empty(sent);
        }

        [Fact]
        public void LoggingFailureDoesNotEscapeNotificationStateFailure()
        {
            Directory.CreateDirectory(directory);
            File.WriteAllText(Pathname, "<broken");
            var notifications = new TuneInNotifications(new TuneInNotificationStore(Pathname),
                sent.Enqueue, _ => throw new IOException("logger unavailable"), () => "en");
            notifications.Startup();
            Assert.Null(notifications.Start("talk", true));
            Assert.Empty(sent);
        }

        [Fact]
        public void NotificationSettingsDefaultSafelyAndDoNotChangeScopeIdentity()
        {
            var config = (PluginConfiguration)new XmlSerializer(typeof(PluginConfiguration))
                .Deserialize(new StringReader("<PluginConfiguration/>"));
            var before = new ConfigurationSnapshot(config);
            Assert.True(before.Value.NotifyScheduledRefreshes);
            Assert.False(before.Value.NotifyManualRefreshes);
            config.NotifyScheduledRefreshes = false;
            config.NotifyManualRefreshes = true;
            var after = new ConfigurationSnapshot(config);
            Assert.Equal(before.Key, after.Key);
            Assert.Equal(before.DiscoveryKey, after.DiscoveryKey);
            Assert.False(after.Value.NotifyScheduledRefreshes);
            Assert.True(after.Value.NotifyManualRefreshes);
        }

        [Theory]
        [InlineData("", true)]
        [InlineData("<NotifyScheduledRefreshes>false</NotifyScheduledRefreshes>", false)]
        [InlineData("<NotifyScheduledRefreshes>true</NotifyScheduledRefreshes>", true)]
        public void ScheduledNotificationSettingReadsExistingXml(string setting, bool expected)
        {
            var serializer = new XmlSerializer(typeof(PluginConfiguration));
            var config = (PluginConfiguration)serializer.Deserialize(
                new StringReader("<PluginConfiguration>" + setting + "</PluginConfiguration>"));
            Assert.Equal(expected, new ConfigurationSnapshot(config).Value.NotifyScheduledRefreshes);
        }

        [Theory]
        [InlineData(false, true)]
        [InlineData(true, false)]
        public void NotificationSettingsSurviveDefaultOmittingJsonAndXmlRoundTrip(bool scheduled, bool manual)
        {
            var original = new PluginConfiguration
            {
                NotifyScheduledRefreshes = scheduled,
                NotifyManualRefreshes = manual,
                LibraryLanguage = "de"
            };
            var options = new System.Text.Json.JsonSerializerOptions
            {
                DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault
            };
            var json = System.Text.Json.JsonSerializer.Serialize(original, options);
            if (!scheduled)
                Assert.Contains("\"NotifyScheduledRefreshes\":false", json);
            var received = System.Text.Json.JsonSerializer.Deserialize<PluginConfiguration>(json);
            var serializer = new XmlSerializer(typeof(PluginConfiguration));
            using var xml = new StringWriter();
            serializer.Serialize(xml, received);
            var restored = (PluginConfiguration)serializer.Deserialize(new StringReader(xml.ToString()));
            var response = System.Text.Json.JsonSerializer.Serialize(restored, options);
            var reloaded = System.Text.Json.JsonSerializer.Deserialize<PluginConfiguration>(response);
            Assert.Equal(scheduled, reloaded.NotifyScheduledRefreshes);
            Assert.Equal(manual, reloaded.NotifyManualRefreshes);
            Assert.Equal("de", reloaded.LibraryLanguage);
        }

        public void Dispose()
        {
            if (Directory.Exists(directory)) Directory.Delete(directory, true);
        }
    }
}
