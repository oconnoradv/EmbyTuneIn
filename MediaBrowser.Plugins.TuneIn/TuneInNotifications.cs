using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;
using Emby.Notifications;
using MediaBrowser.Controller.Notifications;
using MediaBrowser.Controller.Plugins;
using MediaBrowser.Model.Logging;

namespace MediaBrowser.Plugins.TuneIn
{
    internal static class TuneInNotificationEvents
    {
        internal const string Completed = "tunein.refresh.completed";
        internal const string Attention = "tunein.refresh.attention";
        internal const string Failed = "tunein.refresh.failed";
        internal const string Cancelled = "tunein.refresh.cancelled";
        internal const string Interrupted = "tunein.refresh.interrupted";
        internal static readonly string[] All = { Completed, Attention, Failed, Cancelled, Interrupted };
    }

    public sealed class TuneInNotificationRun
    {
        public string Id { get; set; }
        public string Category { get; set; }
        public bool Enabled { get; set; }
    }

    public sealed class TuneInNotificationState
    {
        public TuneInNotificationRun Active { get; set; }
        public List<TuneInNotificationRecord> Sent { get; set; } = new List<TuneInNotificationRecord>();
    }

    public sealed class TuneInNotificationRecord
    {
        public string RunId { get; set; }
        public string EventId { get; set; }
    }

    internal sealed class TuneInNotificationStore
    {
        private readonly string path;
        private static readonly XmlSerializer Serializer = new XmlSerializer(typeof(TuneInNotificationState));
        internal TuneInNotificationStore(string path) { this.path = path; }

        internal TuneInNotificationState Read()
        {
            if (string.IsNullOrEmpty(path)) throw new InvalidOperationException("Notification state path is unavailable.");
            try
            {
                using (var stream = File.OpenRead(path))
                using (var reader = XmlReader.Create(stream, new XmlReaderSettings
                    { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null, MaxCharactersInDocument = 65536 }))
                {
                    if (stream.Length > 65536) throw new InvalidDataException("Notification state is too large.");
                    var state = (TuneInNotificationState)Serializer.Deserialize(reader);
                    if (state?.Sent == null || state.Sent.Count > 200 ||
                        state.Sent.Any(record => record == null || !Guid.TryParseExact(record.RunId, "N", out _)
                            || !TuneInNotificationEvents.All.Contains(record.EventId)) ||
                        state.Active != null && (!Guid.TryParseExact(state.Active.Id, "N", out _)
                            || state.Active.Category != null && !ConfigurationSnapshot.CategoryKeys.Contains(state.Active.Category)))
                        throw new InvalidDataException("Invalid notification state.");
                    return state;
                }
            }
            catch (FileNotFoundException) { return new TuneInNotificationState(); }
            catch (DirectoryNotFoundException) { return new TuneInNotificationState(); }
        }

        internal void Write(TuneInNotificationState state)
        {
            var directory = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory);
            var temporary = path + ".tmp";
            try
            {
                using (var stream = new FileStream(temporary, FileMode.Create, FileAccess.Write, FileShare.None))
                {
                    Serializer.Serialize(stream, state);
                    stream.Flush(true);
                }
                if (File.Exists(path)) File.Replace(temporary, path, null);
                else File.Move(temporary, path);
            }
            finally { if (File.Exists(temporary)) File.Delete(temporary); }
        }
    }

    internal sealed class TuneInNotifications
    {
        private readonly TuneInNotificationStore store;
        private readonly Action<NotificationRequest> send;
        private readonly Action<string> warn;
        private readonly Func<string> language;
        private readonly object gate = new object();
        private readonly Plugin plugin;

        internal TuneInNotifications(TuneInNotificationStore store, Action<NotificationRequest> send,
            Action<string> warn, Func<string> language, Plugin plugin = null)
        {
            this.store = store;
            this.send = send;
            this.warn = warn;
            this.language = language;
            this.plugin = plugin;
        }

        internal void Startup()
        {
            lock (gate)
            {
                try
                {
                    var state = store.Read();
                    if (state.Active != null) Finish(state, TuneInNotificationEvents.Interrupted, null);
                }
                catch (Exception error) { Warn(error); }
            }
        }

        internal string Start(string category, bool enabled)
        {
            lock (gate)
            {
                try
                {
                    var state = store.Read();
                    if (state.Active != null) throw new InvalidOperationException("A notification run is already active.");
                    state.Active = new TuneInNotificationRun
                        { Id = Guid.NewGuid().ToString("N"), Category = category, Enabled = enabled };
                    store.Write(state);
                    return state.Active.Id;
                }
                catch (Exception error) { Warn(error); }
                return null;
            }
        }

        internal void Finish(string runId, TuneInRefreshStatus status, bool needsAttention)
        {
            if (runId == null) return;
            lock (gate)
            {
                try
                {
                    var state = store.Read();
                    if (state.Active == null || state.Active.Id != runId) return;
                    var resumableInterruption = status.State == "Error"
                        && status.AutomaticRetryReason == "interruption" && status.DiscoveryCheckpointUtc.HasValue;
                    Finish(state, EventFor(status.State, needsAttention, resumableInterruption), status);
                }
                catch (Exception error) { Warn(error); }
            }
        }

        private void Finish(TuneInNotificationState state, string eventId, TuneInRefreshStatus status)
        {
            var run = state.Active;
            var alreadyRecorded = state.Sent.Any(record => record.RunId == run.Id);
            state.Active = null;
            if (!alreadyRecorded) state.Sent.Add(new TuneInNotificationRecord { RunId = run.Id, EventId = eventId });
            if (state.Sent.Count > 200) state.Sent.RemoveRange(0, state.Sent.Count - 200);
            store.Write(state);
            if (alreadyRecorded || !run.Enabled) return;
            var locale = language();
            var request = Describe(run.Category, eventId, status, locale);
            request.Plugin = plugin;
            Task.Run(() =>
            {
                try { send(request); }
                catch (Exception error) { Warn(error); }
            });
        }

        internal static string EventFor(string state, bool needsAttention, bool resumableInterruption = false)
        {
            if (state == "Cancelled") return TuneInNotificationEvents.Cancelled;
            if (state == "TimedOut" || state == "Error" && !resumableInterruption)
                return TuneInNotificationEvents.Failed;
            if (state != "Completed" || needsAttention) return TuneInNotificationEvents.Attention;
            return TuneInNotificationEvents.Completed;
        }

        internal static NotificationRequest Describe(string category, string eventId, TuneInRefreshStatus status, string locale)
        {
            try { locale = TuneInLocalizationStore.NormalizeLocale(locale); }
            catch (ArgumentException) { locale = "en"; }
            var label = TuneInLocalizationService.BundledCategoryName(locale,
                category == null ? "All categories" : TuneInBrowsing.CategoryName(category));
            var stateKey = eventId == TuneInNotificationEvents.Completed ? "stateLabels.Completed"
                : eventId == TuneInNotificationEvents.Failed ? "stateLabels.Failed"
                : eventId == TuneInNotificationEvents.Cancelled ? "stateLabels.Cancelled"
                : eventId == TuneInNotificationEvents.Interrupted ? "notifications.interrupted"
                : "notifications.attention";
            var outcome = TuneInLocalizationService.BundledString(locale, stateKey);
            var title = "TuneIn for Emby: " + TuneInLocalizationService.BundledString(locale, "display.0e91610117029a62a478")
                + " — " + outcome;
            var actualState = status != null && new[] { "Completed", "Partial", "Limited", "BaselineRequired",
                "Error", "TimedOut", "Cancelled" }.Contains(status.State)
                ? TuneInLocalizationService.BundledString(locale, "stateLabels." + status.State) : outcome;
            var description = label + ": " + actualState;
            if (status != null)
                description += ". " + TuneInLocalizationService.BundledString(locale, "messages.categoriesChecked.other")
                    .Replace("{checked}", status.CategoriesCompleted.ToString(System.Globalization.CultureInfo.InvariantCulture))
                    .Replace("{total}", status.CategoriesTotal.ToString(System.Globalization.CultureInfo.InvariantCulture));
            return new NotificationRequest
            {
                EventId = eventId, Title = title, Description = description, Date = DateTimeOffset.UtcNow,
                Severity = eventId == TuneInNotificationEvents.Completed ? LogSeverity.Info
                    : eventId == TuneInNotificationEvents.Failed ? LogSeverity.Error : LogSeverity.Warn
            };
        }

        private void Warn(Exception error)
        {
            var message = "TuneIn notification failed (" + error.GetType().Name + ").";
            try { warn(message); }
            catch
            {
                try { System.Diagnostics.Trace.TraceError(message); }
                catch { }
            }
        }
    }

    public sealed class TuneInNotificationTypes : INotificationTypeFactory
    {
        public List<NotificationTypeInfo> GetNotificationTypes(string language) =>
            TuneInNotificationEvents.All.Select(id => new NotificationTypeInfo
            {
                Id = id,
                Name = TuneInNotifications.Describe(null, id, null, language).Title,
                CategoryId = "tunein",
                CategoryName = "TuneIn for Emby"
            }).ToList();
    }
}
