# TuneIn for Emby

![TuneIn Control Panel artwork, Powered by TuneIn](MediaBrowser.Plugins.TuneIn/Images/tunein-panel.png)

TuneIn for Emby is an independent integration, not endorsed by TuneIn or Emby.
It adds an audio channel to Emby with administrator-configured browsing,
scheduled category refreshes, station counts and live playback. Opening the
settings page or the channel root never crawls the TuneIn catalog by itself.

> [!IMPORTANT]
> Requires Emby Server **4.9.1.90+** stable or **4.9.2.7+** beta. Builds
> against MediaBrowser.Server.Core 4.9.1.90 and System.Memory 4.6.3. Do not
> copy dependency DLLs into Emby's plugin folder.

> [!WARNING]
> [RC6.0 (build `1.2.10.37`)](https://github.com/oconnoradv/EmbyTuneIn/releases/tag/v1.2.10-music-refresh-resilience-rc.6.0)
> is an experimental fork prerelease. A complete test matrix has not been
> established. Back up Emby, including library metadata and TuneIn configuration,
> before installing.
> Reload the dashboard without its browser cache after updating.
> This candidate keeps several interrupted-import recovery records at once, adds
> opt-in overlapped category discovery and draft control-panel translations for
> twelve more languages, and fixes refresh failures caused by ambiguous station
> names, stuck recovery and cancelled discovery. Selected scenarios were tested
> with small categories on Emby 4.11.0.28; see
> [Live-server and accessibility checks](#live-server-and-accessibility-checks).
> Downgrading with outstanding recovery state is unsupported.
>
> Discovery-time imports remain experimental and off by default. Their optional
> changed-token bridge still cannot reliably identify import requests, despite
> the new traversal guard. See
> [Discovery-time imports](#discovery-time-imports-experimental) for the risks
> and prerequisites.

## Contents

- [Features](#features)
- [Open issues and future enhancements](#open-issues-and-future-enhancements)
- [Install](#install)
- [Configure browsing](#configure-browsing)
- [Refresh the catalog](#refresh-the-catalog)
- [Status and diagnostics](#status-and-diagnostics)
- [Control Panel colors](#control-panel-colors)
- [Clean up the library](#clean-up-the-library)
- [Artwork](#artwork)
- [Playback](#playback)
- [Security](#security)
- [Limits and recovery](#limits-and-recovery)
- [Build and test](#build-and-test)
- [License](#license)

## Features

- **Configured browsing:** choose categories, genres, languages, locations,
  topics and favorites; browsing and playback respect saved selections.
- **Control Panel:** lockable settings, setup guidance, grouped advanced
  options, an included settings guide and a browser-local logo animation toggle.
- **Catalog refreshes:** refresh a category or all enabled categories, manually
  or on individual schedules; each category shows its last refresh date.
  Favorites are processed first after interrupted work.
- **Refresh resilience:** request pacing, rate-limit handling, checkpoints,
  bounded retries, retained stations, partial results and import recovery.
- **Experimental early imports:** optionally publish during discovery with
  explicit risk acknowledgement; off by default. See
  [risks and prerequisites](#discovery-time-imports-experimental).
- **Status and diagnostics:** live progress, per-category results and station
  counts, a private refresh log, and reviewable diagnostic packs with
  browser-assisted GitHub reporting.
- **Library maintenance:** preview and clean one station, a category or the
  whole TuneIn library, with an Emby backup action.
- **Playback:** server-loopback relay, stream and playlist alternatives,
  introductions and stalled-stream handling; direct HLS is optional.
- **Artwork:** built-in default category artwork, plus optional category, music
  genre, language and location packs with upload validation and installation controls.
- **Security:** signed navigation IDs and public-address checks for relayed
  streams; see [Security](#security) for limitations.

### Open issues and future enhancements

Open items, not a committed delivery schedule. A demonstrated data-integrity
problem or core playback/refresh blocker takes precedence. Untested paths in
implemented work are listed under
[Live-server and accessibility checks](#live-server-and-accessibility-checks).

| Follow-up | Status |
| --- | --- |
| [Control Panel localization (#10)](https://github.com/oconnoradv/EmbyTuneIn/issues/10) | In progress: English, German and Japanese catalogs plus drafts for twelve more languages; human review remains open. |
| [Enriched live now-playing metadata (Future)](https://github.com/oconnoradv/EmbyMusicVisualizer/issues/1) | Tracked separately in oconnoradv/EmbyMusicVisualizer#1. |

For the music catalog changes, subgenre Off does not hide explicitly selected
genres or disable normal pagination. Disposable-host migration and
compatibility across supported Emby versions remain to be confirmed.
See the historical [music catalog follow-up scope](https://github.com/oconnoradv/EmbyTuneIn/blob/tunein-implementation-overview/docs/review/README.md#music-catalog-follow-ups-not-implemented)
for the original evidence and Layer E plan.

## Install

Build the source revision you intend to install using [Build and test](#build-and-test).
A locally built Release DLL is written to
`MediaBrowser.Plugins.TuneIn\bin\Release\netstandard2.0\MediaBrowser.Plugins.TuneIn.dll`.

1. Stop Emby. Back up the plugin DLL, the TuneIn configuration,
   `TuneIn.refresh.xml` (with its `.discovery.*`, `.recovery` and `.schedule` sidecars,
   including any legacy `.discovery` file) and
   `tunein-fork-settings-lock.xml` if present. A full server backup also
   preserves library metadata for rollback.
2. Copy `MediaBrowser.Plugins.TuneIn.dll` into the plugins folder, replacing
   the existing DLL on upgrades. Keep one copy only.
3. Start Emby and reload the dashboard. If settings look stale, clear the
   client's cached page data.

### Verify the installed version

Beside **Settings**, the Control Panel shows the running DLL's
assembly version. A short source commit is also shown when the build's
informational version contains one. Compare this with the DLL you installed;
an unexpected version can indicate that Emby is still loading an older copy.

### Upgrades and rollback

Keep the navigation signing key in the configuration private and keep it
across upgrades; replacing it invalidates existing item IDs. To roll back,
restore the previous DLL, configuration and refresh state together.

After upgrading from a build with different item-ID rules, run a full TuneIn
refresh to replace stale channel items. If a category refresh runs while Emby's
**Refresh Internet Channels** task is active, retry it after that task finishes.

## Configure browsing

For a first installation:

1. Open **Advanced → TuneIn** (or **Plugins → TuneIn → Settings**) as an
   administrator. Wait for refresh status to load and unlock settings if
   they are locked. The Advanced menu uses a colorful radio icon when supported
   by the Emby interface.
2. Leave **Enable TuneIn Station Filtering** checked and enable at least one
   category. Configure its required source or selections as described below.
3. Select **Save**. Saving locks the settings again but does not start a
   catalog crawl.
4. Follow the Control Panel's catalog setup checklist. Its read-only status cards
   update automatically, and the checklist remains visible until every step,
   including a complete initial baseline, is done. It reappears for setup or
   host requirements, such as a configuration requiring an upgrade or a missing
   channel registration, not merely because settings were unlocked or edited.
   Once setup is complete, actual edits show a yellow reminder to save and,
   for catalog changes, run Catalog Refresh afterward.
   On wide screens it stays beside the control panel; on smaller screens it
   appears above it. Open
   **Catalog Refresh** and select **Refresh all enabled categories** to build
   the initial baseline. With multiple categories enabled, individual refresh
   buttons remain disabled until a complete baseline is established; a partial
   first discovery does not complete it.

The refresh controls remain unavailable until the filtering settings are
saved and at least one eligible category is enabled. A refresh also requires
Emby to have registered the TuneIn channel; if the checklist says it is not
registered yet, restart Emby and check that the plugin is installed. This is
separate from configuration errors. The plugin starts the channel import
itself; running Emby's **Refresh Internet Channels** scheduled task first is
not required.

### Choose categories and stations

| Category | Configuration |
| --- | --- |
| Music, By Language, By Location | **All**, or **Selected only** with saved choices |
| Local Radio | At least one enabled saved city/region, or coordinates (`lat,lon`) |
| Talk, Sports, Podcasts | **All**, or **Selected only** topics |
| My Favorites | A TuneIn username |

- Every enabled **Selected only** category needs at least one valid saved
  choice. Local Radio's **Saved Cities & Regions** source always requires an
  enabled saved choice; an empty selection never falls back to worldwide
  continents, including configurations previously saved as **All**.
  My Favorites needs a username. Inline messages identify
  missing requirements before settings can be saved.
- Local Radio source values `regions`, legacy `cities`, and `coordinates`
  accept surrounding whitespace and any letter case. Unrelated settings saves
  preserve their existing spelling. A whitespace-only or unknown explicit source
  needs correction; it does not silently select regions or coordinates.
- **Station Selections** groups every selector. In **Selected only**, browse
  in the left column and **Add** choices (up to 100 per selector); saved
  choices appear in the right column. To remove choices, select
  **Select Items for Delete**, check them, and select **Delete Selected Items**.

### Settings lock and navigation

- **Settings lock:** the switch in the sticky control-panel header shows
  **Locked** (green) or **Unlocked** (red). Once settings have been saved,
  opening or reloading the control panel locks them; initial setup remains
  editable before the first save. Saving locks settings again; unlocking opens
  Station Filtering. The adjacent information icon explains the lock.
  Optional-check preferences also require
  manual unlocking and cannot change the lock themselves. Catalog refreshes
  (including scheduled refreshes), cleanup, **Backup Emby**, and artwork
  installation lock settings on the server before starting; settings remain
  locked afterward. Edits and unlocking are blocked while those operations
  run, including an active Emby Server Backup detected through Scheduled Tasks.
  A failed save can leave settings locked; check status and unlock before retrying.
- Station Filtering can be expanded while settings are locked for read-only
  review. Expanding it opens **Audio Categories** and **Station Selections**;
  either group can then be collapsed independently.
  Saving changed filtering settings opens **Catalog Refresh**.
  **Category Refresh** stays expanded inside it; only the outer
  Catalog Refresh section can be collapsed. Its **Guidance** link explains its
  scheduling and inventory counts.
- The control-panel header and notices remain visible while scrolling when they
  fit within 45% of the viewport height. Longer notices and short or zoomed
  viewports use normal page scrolling instead, without a separate header scrollbar.
  The plugin version appears beside Settings.

### Browsing scope and upgrades

- By Language follows TuneIn's Music, Talk and Sports groups for each
  language, narrowed to your selected Music genres when set.
- Browsing and playback enforce the saved scopes. Changing a scope
  invalidates affected item IDs; return to the channel root after saving.
- Configurations older than schema version 1 keep their username and
  coordinates but must be saved again to enable browsing.

### Settings and station filtering

- **TuneIn library name** changes the existing Emby library title independently
  of Save Settings. Unlock first; use **Restore TuneIn name** to reset it.
  Existing custom titles are read without being overwritten. If the channel
  identity is unavailable, no library is changed; refresh channels and retry.
**Max Station Count** (blank or 5–100,000; default 1,000) is in Settings.
Its help control describes how the limit affects discovery and retained stations.
Unlimited removes the station-count cap, but traversal and resource limits still apply.

### Advanced settings

**Advanced Settings** is collapsed by default.

Settings are grouped by discovery, request pacing, import behavior, and
playback and diagnostics. Select **Guidance** beside the section heading
for an included plain-language explanation. Hover over an information icon or select it for
details; press Escape to close it and return focus. Critical warnings remain visible.
Defaults apply to new configurations; existing saved values are not replaced.
Configurations without a saved station limit use the new default; explicitly
saved limits, including unlimited, are preserved.

- **Hide the individual genre folders** under Discovery limits hides genre shortcuts
  in Local Radio, By Location, Talk, Sports and Podcasts. Music and By Language are unaffected.
- **Traversal depth limit** under Discovery limits controls folder discovery
  depth (3–50; default 10).
- **Import valid results when catalog entries are skipped** under Import behavior
  allows [partial results](#partial-results). On by default.

| Setting | Range | Default |
| --- | --- | --- |
| API request interval | 1–30 seconds | 3 |
| Maximum simultaneous catalog requests | 1–4 | 2 |
| Maximum rate-limit wait per refresh | 5–60 minutes | 15 |
| Consecutive HTTP 429 retries | 0–10 | 6 |
| Discovery deadline | 2–48 hours | 12 |
| Include music subgenre folders | on/off | on |
| Import deadline | 1–100 hours | 24 |
| Import during category discovery | on/off | off |
| First pass after entries | 1–10,000 | 50 |
| Minimum new entries between passes | 1–10,000 | 500 |
| Minimum growth between passes | 1–100% | 25% |
| Minimum time between passes | 1–3,600 seconds | 45 |
| Maximum discovery-time passes per category | 1–100 | 100 |
| Observe stored library after import | on/off | off |
| Stored-library observation wait | 5–600 seconds | 90 |
| Enable catalog identity diagnostics | on/off | off |
| Allow direct HLS playback | on/off | off |

The simultaneous catalog request limit applies across catalog browsing and refresh,
not playback audio. A value of 1 processes catalog responses serially. The API
request interval already staggers request starts, including when parallel requests
are enabled; rate limiting may further reduce concurrency or slow requests. Existing
configurations without this setting also default to 2.

#### Discovery limits

**Include music subgenre folders** adds one level of TuneIn related genres
under Music in All and Selected only modes, not under By Language. It defaults
On for existing configurations unless explicitly saved Off. The additional
folders can increase discovery time and consume the Music station limit.
Existing Music catalogs are marked for refresh on upgrade or a setting change;
start a Music refresh to discover with the current setting. Saved catalogs and
other categories remain intact. Discovery is additive: switching Off does not
delete previously imported folders. Cleanup can remove the entire Music category,
not individual subgenre folders; review the backup warning before using it, then
refresh Music with the setting Off to rebuild the category.

Existing discovery deadlines or station limits outside these ranges must be
corrected before refreshing or saving. They are not silently changed.
Reaching the station count or depth limit produces a **Limited** result that
can still be imported.

#### Overlapping category discovery (experimental)

**Overlap next-category discovery and import** is off by default. With a
compatible complete baseline and no outstanding recovery, a full refresh can
discover the next category while the current category imports. Imports remain
serialized; the shared request pacing and retry limits still apply. The
prefetched snapshot has a 64 MiB estimated-size limit; discovery also falls
back to serial processing if it encounters a skipped link. Actual memory use can
be higher. Overlap is skipped when discovery-time imports are enabled.

Cancellation drains both operations, and failed imports retain their recovery
debt. A successful overlapped run has been verified on Emby Server 4.11.0.28;
cancelled and failed overlapped imports are covered only by automated tests.
Back up Emby and its metadata before testing.

#### Discovery-time imports (experimental)

By default, staged imports require the exact import cancellation token. If Emby
changes it for a nested request, verification can fail and recovery is required.

**Requirements and acknowledgement**

**Import during category discovery** is off by default. To enable it:

1. Accept the current risk notice. Saving this option also enables the
   experimental changed-token bridge for staged imports. Existing installations
   with the option enabled must accept the updated notice before the bridge can
   be used.
2. Enable **Import Valid Results when catalog entries are skipped**. If it is
   off, the notice offers to enable both options. This also permits partial
   results during ordinary refreshes.
3. Save settings. The plugin records and logs the acceptance.

Turning off partial imports later stops early imports, but the bridge remains
enabled until discovery imports are turned off. Disabling and re-enabling
discovery imports requires acknowledgement again.

**Risks and testing**

**Back up Emby, including library metadata and TuneIn configuration, before testing.**

The bridge still uses inherited execution context, not reliable import identity.
The traversal guard counts a staged folder only when it is the staged root or
was listed by a folder already served. Out-of-order or out-of-tree reads are
declined and continue through the normal browsing path, reducing the chance
that unrelated reads make an incomplete import appear complete. This is not
proof that a request belongs to the import: unrelated work that follows the
same parent-first traversal can still be counted. A legitimate out-of-order
Emby read can be declined and cause verification to fail safely. TuneIn entries
and references such as playlists, favorites, history and other library links
may still be affected. Emby writes library changes to its database; corruption
has not been demonstrated, but database and broader server compatibility are
unverified. Additional import passes can increase shared server load. The
bridge may still fail if context is not carried. One run with early imports
completed on Emby 4.11.0.28, using a small category and a lowered first-pass
threshold. Changed-token and traversal-order edge cases have not been verified
on a real host.

#### Catalog identity diagnostics

**Catalog identity diagnostics** add aggregate catalog comparisons and
unserved-folder details to logs and reports. Enable them only while
troubleshooting.

#### Stored library observation

The optional stored-library observation checks folder-by-folder membership after
strict staged traversal verification and import. It waits up to the configured
time per
import for Emby inventory to become visible. A match means those memberships
were observed, not that this import created them. The wait limit depends
on Emby honoring cancellation for its inventory queries. Missing, delayed, unsupported
or ambiguous inventory remains **unconfirmed**; it does not trigger a repair
or fail an otherwise successful import. The result is shown for the current
refresh and is not retained across restart.

When preserving existing library entries, a user name or lock applies only to
the folder placement where you made it; other folders listing the same station
keep their own. Conflicting user names or locks for the same stored item are
rejected rather than choosing one. TuneIn can list one
station under different names in different places; each placement keeps the
name its identity was issued with, and these provider variants are refreshed
rather than treated as user edits. A discovered item also cannot replace a
retained folder with media, or vice versa, for the same membership identity.
If several saved folders, or several discovered folders without a saved match,
share a membership identity, each is kept separately so no name or lock is
silently discarded.

After a refresh stops, unassociated recovery information is retained for review;
do not assume that a refresh will reconcile it. The failure report distinguishes the HTTP
status that stopped a run from an earlier one, such as a 429, that was retried.

#### Direct HLS playback

See [Security](#security) before enabling **Allow direct HLS playback**.

## Refresh the catalog

In **Catalog Refresh**, select **Refresh** beside a category or
**Refresh all enabled categories**. Opening the panel only reads status.

### How imports run

With a compatible saved baseline, refresh-all imports each changed completed
category before discovering the next one. Without that baseline, the shared
import waits for the selected categories to be discovered. Import and discovery
do not run in parallel. A compatible single-category refresh imports only that
category.

Optional discovery-time imports can publish earlier when partial imports are
enabled, pausing discovery during each import. After the first pass, another
requires both the configured elapsed time and the greater of the configured
entry count or percentage growth. The per-category pass limit and pacing are
retained across interruption retries. These imports retain saved entries and
remain subject to import verification and recovery.

### Ordering and retained stations

- **Refresh all** processes interrupted work first, followed by enabled
  categories in this order: My Favorites, Local Radio, Music, By Language,
  By Location, Talk, Sports and Podcasts.
  The library refresh list follows that order and highlights the current
  category while it is being refreshed. Channel folders and staged imports use
  the same category order. A shared multi-category import has no single
  highlighted row.
- Refresh merges new stations into the verified saved entries. A station
  missing from a discovery is not deleted; removing a saved filter does
  remove entries outside the new scope.
- Unchanged catalogs skip import unless reconciliation is needed.
- With a compatible complete baseline, a category scope change preserves
  unrelated categories' identities and marks the changed category for import.
  Some changes still require a shared import.
- Saving only a reordered set of otherwise identical city, genre, language or
  location selections retains the previous traversal order and scope identities.
  Different entries with the same ID remain order-sensitive. This does not
  restore historical identities or deleted entries after removing and re-adding
  a selection.
- If verified roots for a category have conflicting names or locks, or matching
  edits that cannot be preserved on the current root, refresh stops before
  importing that category rather than losing an edit. Review the
  existing folders and any recovery records; no automatic cleanup resolves the
  conflict. Compatible multiple-root inventories can still merge. This check
  does not lock Emby's library against changes after the inventory is read.

#### Resolving a category-root conflict

The conflict concerns category folders, not necessarily a particular station.
The plugin does not delete folders to resolve it. When this warning appears,
an administrator can open **Catalog Refresh**, choose **Inspect or recheck
folders**, and review the verified category roots, their Emby item IDs, names,
locks and current-root designation. Unknown roots are not identified as safe
targets and prevent retry through this diagnostic.

1. Make a restorable backup of the complete Emby state and the TuneIn refresh
   state, including `TuneIn.refresh.xml`, its `.recovery`, `.schedule` and
   `.discovery.*` sidecars, and any legacy `.discovery` file. Follow Emby's
   backup instructions; stop the server when copying live database files.
2. Compare the displayed names and item IDs with the actual folders in Emby,
   including their descendants and edits. If you cannot establish which folder
   is which, stop and seek help. Availability of a suitable folder deletion
   action in Emby has **not** been verified; do not assume one exists.
3. If an appropriate Emby action is available and you accept its consequences,
   manually remove unwanted verified category roots until at most one remains,
   preferably retaining the root marked current. Never act on an unverified
   folder. Deleting a root can remove descendants, custom names and locks, and
   break favorites, playlists and other references. Rebuilding does not promise
   to restore them. The plugin does not perform this deletion.
4. Return to the warning and select **Inspect or recheck folders** again, then
   **Retry category refresh** if enabled. The report expires after five minutes;
   the plugin rechecks configuration and root inventory before starting. Other
   Emby activity can still change the library after that check. Resolve any
   recovery choice through the normal prompt; inspecting or retrying never
   discards recovery records just to unblock the interface.

If the current root is absent, its edits may not transfer. With no verified
root, saved entries may reappear on retry rather than producing a clean slate.
Other metadata conflicts, incomplete discovery, configuration changes or
outstanding recovery can still prevent a successful import or reconciliation.
The diagnostic and retry have not been verified against a live Emby server.
Translations of the new guidance are AI drafts and have not been human-reviewed.

### Queue and recovery

- One refresh runs at a time, with up to two waiting. **Cancel refresh**
  stops the run after active work finishes and clears the queue. With unchanged
  selections, unfinished discovery can resume later. If nothing was imported and
  you save different selections, the unfinished discovery record is retired: it
  is kept beside the refresh state rather than deleted, and the server log notes
  it.
- Emby imports are not transactional. After an interrupted import, the next
  refresh can supply the affected catalog for reconciliation. Open the recovery
  records in Category Refresh to review each outstanding scope, including disabled
  categories, then use **Reconcile** or refresh all enabled categories. Reconciliation uses
  the normal Emby import, not TuneIn cleanup; Emby may update existing items.
  A successful traversal does not prove Emby's final database state.
- A successful limited category import can retire associated preview records and
  reconcile an interrupted scoped import when its configuration still matches,
  no links were rejected, and the existing in-scope inventory can be retained
  exactly. Inventory is checked again immediately before import; if its entries
  have changed, reconciliation stops and keeps the recovery records. This check
  does not lock the Emby library against subsequent changes. Limited and skipped-link
  warnings remain visible. Incomplete results,
  unknown-scope legacy and unassociated recovery records remain conservative.
  New recovery records identify their import operation and track revisions;
  matching checkpoint and sidecar records can resume the newer non-regressing
  state. An exact recorded predecessor also identifies an interruption between
  checkpoint and sidecar writes. Conflicting records remain for review.
- When saved discoveries are verified to have reached no import, the dashboard
  identifies their scopes in the scheduled-waiting notice and points to their
  matching refresh buttons. Start one of the listed scopes before another
  category; saved pages resume only when available. If current status is
  unavailable, wait for it to update before choosing an action. If
  recovery information is unassociated or conflicting, preserve the state
  files and consult the maintainer instead of guessing a refresh to run. The new
  guidance is AI-translated and has not been human-reviewed.
- If an interrupted scoped preview import is blocked by two verified
  discovery-only recovery records, the dashboard may direct you to start
  **Refresh all enabled categories** (or **Resume all categories**) instead
  of the affected category's Reconcile button. This processes the affected
  category and all other enabled categories; it may be a lengthy run.
  Import recovery debts remain until their reconciliation conditions
  are met. Incomplete or conflicting records are not treated as safe.
- After replacing a plugin build without changing its version, Emby may serve
  a cached older dashboard even though the plugin reports the new build.
  Reload the dashboard bypassing the browser cache; if it still shows old
  guidance, clear the Emby site's cached files and reopen the dashboard.
  This does not require cancelling a running refresh.
- Downgrading to an older plugin version with recovery state is unsupported.
  A full refresh might help after a downgrade, but recovery is not guaranteed.
- If saved configuration and recovery state no longer match, refresh is blocked
  and the recovery record remains visible. Restore the matching settings or a
  matching backup, or consult the maintainer; do not delete recovery files to
  bypass the warning. Changing category scope while recovery is outstanding can
  produce this warning.
- If an unassociated recovery record blocks a settings save, a change to only
  the notification switches (after the initial setup) still saves with the
  usual **Save** button. It does not resolve or delete recovery records, and a
  save that also changes other settings is still blocked. Review Catalog Refresh
  and the server log for those records. A running refresh or maintenance
  operation still blocks saving.
- Settings saves mark the existing checkpoint before changing catalog identity.
  If the save is interrupted before the updated checkpoint is committed,
  browsing, refresh and cleanup are blocked until the previous settings are
  restored and saved. Do not remove the checkpoint to bypass this safeguard.
- If refresh state cannot be read, the dashboard remains available but catalog
  identity-dependent operations are blocked. Preserve the state files, restore
  a matching backup, and restart Emby; consult the maintainer if no matching
  backup exists. Do not delete the files to bypass the warning.

### Schedules

Choose **Off**, **Every 6 hours**, **Every 12 hours**, **Daily**, **Weekly** or
**Every 30 days** beside a category. When a schedule has changed, the nearby
**Save settings** button saves all pending settings and locks them; it does not
start a refresh. Unsaved schedule changes are indicated beside the category
controls. Schedules are off by default, share the manual queue, and do not
replay missed runs. The plugin does not
run schedules until the first baseline is complete, and does not create or
change Emby Scheduled Tasks. If Emby's **Refresh Internet Channels**
task also has triggers, a dialog warns that both will run. To adjust that task,
use **Advanced > Scheduled Tasks**; it can also refresh other Internet Channels.
If the plugin cannot check the task, it reports that overlap is unknown.
Due dates survive a restart; an overdue schedule runs once when eligible.
Removing a schedule removes its saved due date. With a compatible baseline and
only scoped recovery debts, unrelated due categories may run sequentially;
eligible recovery categories take priority. Unscoped or unassociated recovery
can defer other schedules without losing their due dates.
Each category row also shows its last refresh date. Older checkpoints without a
recorded category timestamp display "Not recorded" until that category refreshes.

### Notifications

In **Settings > Notifications**, choose whether TuneIn reports scheduled
refreshes (on by default) and manual refreshes (off by default), then save
settings. In Emby's **Settings > Notifications**, add the desired TuneIn
events and choose recipients and delivery services. No notification is
delivered until an event is configured there.

TuneIn reports completed, needs-attention, failed, cancelled and interrupted
outcomes. Partial and limited results and unresolved recovery need attention;
timeouts are failures. One outcome is recorded per requested category run
(including an all-categories run), after automatic interruption retries finish.
Only the category, outcome and counts are included; station names and URLs are
not. TuneIn's own category schedules are scheduled runs; Emby's separate
**Refresh Internet Channels** task does not use this notification workflow.

Delivery is best-effort and at most once: the outcome is recorded before
delivery, and a failed send is logged, not retried. A server shutdown leaves
an active run for an interrupted notification at the next plugin startup
rather than sending a cancellation. A separate `TuneIn.notifications.xml`
file stores the in-flight marker and the most recent 200 outcome keys; it does
not replace refresh or recovery state. If that file cannot be read or written,
notifications may be lost and the failure is logged without stopping refresh.
Notification text uses Emby's server display language where available, with
English fallback. Translations are AI drafts and need human review.

### Partial results

Malformed links from TuneIn can be skipped without abandoning valid siblings.
With partial imports enabled, valid results are imported and compatible saved
branches are kept; the result is marked **Partial**. This applies to both
individual-category refreshes and **Refresh all**, including per-category
imports with a compatible baseline and discovery-time imports switched off.
With partial imports disabled, an incomplete category is left unchanged;
compatible refresh-all runs can still apply completed sibling categories.
Cleaned categories still require complete discovery before they can be rebuilt.
Unsafe destinations,
scope violations, unrecovered failures, timeouts and budgets are never
overridden.

TuneIn **More Stations** and **More Shows** pages are followed and their
stations are listed directly in the linking folder. Unexpected jumps to other
categories are skipped and reported as partial. Pages under a language retain
the selected language filter. Five observed podcast continuations with an
unchanged `p:topic` filter are supported; unverified transitions remain
incomplete. Genre continuations also support unchanged language-only filters,
but known aliases cannot be used by a different genre.

Known NUL-encoded By Location hash alphabet markers, including regional
`:country` indexes, are recovered. Duplicate filters, arbitrary suffixes and
literal backslash escape sequences remain rejected.

## Status and diagnostics

Section and row colors show the outcome (see
[Control Panel colors](#control-panel-colors)). Live metrics show elapsed
time, progress, pages fetched and, during import, folders served.

### Station counts

| Count | Meaning |
| --- | --- |
| Latest discovery (filtered) | Distinct stations found by the latest discovery |
| In Emby | Distinct stations present in the category's Emby folder |
| Not in latest discovery | Distinct Emby stations absent from the latest complete comparable discovery |

Hover a count for its check time. Inventory counts authenticated station IDs
under TuneIn's category folders, including entries from older settings snapshots.
Missing or unverified folders and failed inventory checks show **Unavailable**
or a **last known** count rather than zero.
The comparison is unavailable when discovery is partial or limited, the inventory
cannot be checked, or no comparable discovery is available. It does not imply
that a station should be deleted.

### Refresh details and private log

For an intermittent provider error, **Capture failed catalog responses** in
advanced settings enables a separate administrator-only preview of the latest
non-200 refresh response. Select **Review failed response** under refresh
details. The preview is kept in memory for five minutes, cleared by a new
refresh or disabling capture, and excluded from logs and diagnostic packs.
The preview includes the content type, recognized charset and content encoding,
selected Cloudflare headers when present, and up to 4 KB of safely identified
UTF-8 text, including for missing or ambiguous content types. Common private
fields are redacted, but provider
responses and request identifiers can still contain sensitive information;
review before sharing.

The preview reports the declared content length, bytes actually read, and
whether redaction removed all visible text. After reviewing it, an administrator
can select **Compare with direct request** once to send the same catalog URL
to TuneIn using a separate HTTP client. It may use different headers, proxy
settings or redirect behavior, so its result is not proof of the original
response. The URL and request parameters are kept only in memory until the
preview expires or is cleared; neither is included in the comparison result.
The comparison reports safe request metadata only: Emby's actual headers,
HTTP version and proxy are hidden by its SDK and therefore shown as unknown.
The direct client sets no User-Agent or Accept explicitly, enables the default
proxy, and reports its configured request version when available and response
HTTP version. Runtime-added headers and the effective proxy remain unknown.
Redirects and cookies are disabled for the direct comparison; successful
response bodies are not shown.

**Retry HTTP 403 responses during refresh** is on by default for new configurations
or configurations without this setting; an explicitly saved disabled setting is
retained. When enabled,
the configured 1–20 retries (default 10) are shared across the entire refresh,
including interruption recovery, not per page. A catalog HTTP 403 pauses all
new catalog requests for at least 60 seconds; another 403 extends the pause.
Already in-flight requests cannot be recalled. Playback and the direct
comparison are not subject to this 403 pause. Waits are cancellation-aware.
These are additional attempts, not total attempts; pacing or other queued work
may delay dispatch further. HTTP 429 retry behavior and its wait budget are
unchanged. On a 403, 408, 429, 504, or exhausted rate-limit wait budget,
successfully fetched discovery pages are checkpointed when possible; the
incomplete discovery is not imported as a successful catalog. The preview's retry count is a
refresh-wide snapshot at capture, not a per-request attempt number.

For a smaller Music refresh, select **Music: Selected only** and choose fewer
genres before refreshing Music. This changes the configured scope; review your
choices before saving. By Language also follows the selected Music genres.

**Refresh details and private log**, below the category list, contains provider
requests, cache replays, rate-limit retries, checkpoint resumes and skipped
links by reason, along with import details.

In that section, **Retrieve refresh log** gives an administrator-only report (up to 64 KB) for
failed, timed-out or partial refreshes: outcome, skip counts and up to 100
skipped-link examples. Usernames, coordinates, tokens, provider responses and
signed IDs are omitted. Review reports before sharing; exception traces can
contain server details. Reports are kept in memory until the next refresh or
restart.

### Shareable diagnostic packs (Option 1)

1. In **Catalog Refresh > TuneIn for Emby plugin support (GitHub)**, select a scope.
   For discovery, refresh and imports, optionally include public navigation
   details and select **Capture redacted pack**. Only the latest refresh is
   available; an active run produces a point-in-time snapshot without stopping it.
   For artwork, playback or dashboard issues, start recording, reproduce the
   problem, stop recording and capture the resulting pack. A server crash may
   interrupt recording and lose recent events; available complete events can be
   captured after restart.
2. Select a saved pack and inspect its exact JSON preview. **Download JSON pack**
   saves that revision locally. The private refresh log is not part of the pack.
3. Select a GitHub issue repository in the optional reporting step and select
   **Save repository**. This saves only the destination: it does not require
   unlocking settings, change the settings lock or save other unsaved fields.
   Inspect the saved repository and issue title/body, then check the review
   confirmation and select **Open GitHub issue draft**. Sign into GitHub, attach
   the downloaded pack and submit the issue yourself. The plugin does not create
   an issue, upload the pack, store GitHub credentials or send reports in the
   background. GitHub displays sign-in, repository/Issues availability and
   submission errors; the plugin cannot confirm submission across origins.
   The plugin validates the reviewed revision/destination before opening a tab.
   If your browser blocks it, use the reviewed GitHub draft link shown below
   the button; this normal link opens in a new tab without an opener or referrer.

#### Pack contents and privacy

Packs use a versioned, allowlisted structure: plugin/host assembly versions,
UTC run times, outcome/phase/error codes, numeric/boolean discovery and import
settings, request/retry/timeout counts, import refresh depth/restriction and
consumption counts, and bounded, deduplicated rejection examples. Delivery of a
listing is not confirmation of Emby database writes. Capturing never changes
catalog membership, import verification or dirty/recovery state.

Artwork recordings include bounded upload, validation, scanning, installation
and library-update stages, plus the number of validated images. Playback
recordings include resolution and stream-opening stages, elapsed times and a
general MP3, AAC or other format category. Dashboard recordings cover settings
saves and refresh actions. These recordings exclude images, audio, browser logs,
entered text, URLs, credentials, private labels and raw errors. Recording must
be started by an administrator and is not uploaded automatically.

When a refresh attempt observes an Emby HTTP exception, the pack records the
number of observations and the latest exception's timeout flag and valid
HTTP status, if present. It does not include the exception message or URL.
These fields do not distinguish a connection cooldown from a request timeout,
and recording them does not change retry behavior.

Public navigation is **off by default**. When enabled, only trusted public
catalog IDs and recognized navigation values are retained. Unsupported filters
contribute a character-class/length shape rather than their raw contents;
omitted/duplicate/truncated details are counted. Arbitrary URLs, usernames,
coordinates, favorites, stream URLs, private labels/paths, raw exceptions,
provider responses and complete configuration are not copied. Public catalog
IDs can still reveal regions/interests: review before sharing, and do not treat
redaction as guaranteed anonymity.

#### Storage and deletion

Recordings use private storage in `PluginConfigurationsPath\TuneInRecordings`,
separate from saved packs. At most one recording per scope is retained, each
limited to 100 events, 30 minutes and 32 KiB. They expire after 24 hours and
are removed on the next diagnostics operation; starting a new recording
replaces the previous one for that scope. Stop a recording before deleting it
with **Delete recording**. Deleting a recording does not delete captured packs.
If unreadable recordings block the controls, **Delete all recordings** clears
them after confirmation, without deleting saved packs. This also stops any
active recordings. If a recording is dated in the future, correct the server
clock before capturing it or delete the recording.
The same private-storage filesystem and permissions checks apply to recordings.

Saved packs live in `PluginConfigurationsPath\TuneInDiagnostics`: at most
**5 packs**, **256 KiB each**, **1 MiB total**. They expire after **7 days**;
expired/oldest readable packs and interrupted temporary captures are removed on
the next diagnostics operation. A pack expires seven days after its capture
time; a valid future-dated pack remains reviewable, but is subject to normal
quota eviction before then. Future timestamps sort newer, so older packs may be
evicted first. If a pack is future-dated, the dashboard warns you to check the
Emby server clock.

New storage directories and pack files are created with restrictive permissions.
Existing directories and parent permissions are never changed, including paths
created by earlier plugin versions; their privacy is checked before use. Windows
requires a local filesystem with verifiable ACL support. Linux verifies ownership,
mode bits and the filesystem type of every path component and opened entry. The
storage directory and packs must use ext2/3/4, XFS, Btrfs or tmpfs. OverlayFS
is allowed only for ancestors, such as a container root above a bind-mounted
local configuration directory. NFS, CIFS/SMB, FUSE and unknown filesystems are
not accepted for storage or ancestors; mode bits alone do not establish
confidentiality on network filesystems. Verification assumes trusted overlay
backing layers and does not protect against privileged host administrators,
cross-namespace access, or access to underlying storage and backups.
Unsupported or unverifiable storage fails closed
rather than weakening privacy. Symbolic links/reparse entries
are not followed. Per-entry failures are skipped and reported as warnings;
unreadable entries count toward quotas when their size can be verified and may
prevent new captures until removed. Packs that cannot be read, for example ones
written by an older plugin version, are omitted from the list and reported.
**Delete selected pack** requires its current
revision; **Delete all packs** can also clear unreadable/corrupt saved packs.
Deletion never removes downloaded copies or content already shared on GitHub.
Storage and reporting errors remain explicit; they do not trigger uploads.

#### Reporting destination

The selector offers **Not configured** (the default), **MediaBrowser/TuneIn**,
**oconnoradv/EmbyTuneIn**, or a custom GitHub.com `owner/repo` (not a URL).
Choose a repository that accepts these reports. **Save repository** updates only the existing
`DiagnosticsIssueRepository` property (rejecting the save if another session
changed it first). **Save all settings** never changes the destination, so an
older browser tab cannot overwrite it; open pages follow the saved value on their
next diagnostics reload and say so. Existing valid custom values remain
available. Invalid saved values are shown for correction and disable reporting,
but do not prevent refreshes, local capture or download. A changed destination
or pack revision requires fresh review. This property does not change catalog IDs.

## Control Panel colors

![Control Panel colors by scenario](docs/images/control-panel-colors.svg)

| Color | Scenario |
| --- | --- |
| Green border | Saved Settings, configured Station Filtering, successful or limited refreshes and imported, unchanged or limited category rows |
| Orange border | Partial refreshes and partial or incomplete category rows |
| Red border | Refresh errors and failed or timed-out category rows |
| Dashed border | Refresh in progress; amber when no outcome is known, otherwise the outcome color remains visible |
| Other indicators | **Advanced Settings** retains its orange caution styling; **Locked** and **Unlocked** labels, selected station matches, **Refreshing** and **Maintenance is active** badges and configuration, deletion and cleanup notices retain their existing styling |
| Yellow | First-run Catalog Refresh prompt, unsaved-settings reminders, validation and error notices |
| Neutral border | Settings not yet saved, idle or unknown refresh outcomes and queued rows |

Section borders show the same state when expanded or collapsed. Status text identifies
the state without relying on color; a saved or configured label records the last saved
configuration, not a health check. In forced-colors mode borders use the system text
color, with a dashed border and text identifying active refreshes.

## Clean up the library

**TuneIn Library Content Deletion** removes TuneIn entries from Emby.
Cleanup can't be undone. **Backup Emby** starts the **Emby Server Backup**
task, which needs Emby's **Backup & Restore** plugin; wait for it to succeed.
The deletion section's **Guidance** link covers cleanup risks, backup, station
selection, preview, confirmation, stopping, and snapshot retention and recovery.

1. Choose **All categories**, one category, or **One station entry** (search
   by name, or paste an Emby item ID or URL).
2. Select **Preview cleanup** to count verified entries.
3. Confirm the backup and the removal within five minutes.

Only signed TuneIn entries are removed; the channel root, settings and media
files are never touched. **Stop cleanup** stops after the current group.
Refreshes and settings changes wait until cleanup ends. Enabled categories
return on the next refresh; disable a category to keep it absent.

## Artwork

Category folders use bundled artwork unless a matching category card is
installed. The top-level TuneIn library item always uses bundled artwork with
the **Powered by TuneIn** mark. Refreshing a category updates its artwork.

Music genre, language and location folders use their category artwork unless
matching cards are installed. Optional packs from
[EmbyTuneInArt](https://github.com/oconnoradv/EmbyTuneInArt) replace or
supplement the built-in artwork. Obtain or create a pack that meets the
[canonical schema 2 format](#canonical-artwork-pack-format-schema-2) below.
Legacy v1 packs cannot be uploaded and are not supported.

EmbyTuneInArt is a separate GPL-3.0-licensed repository; its downloadable
packs are not bundled as plugin code. Maintainers should review its license,
individual artwork rights and any redistribution implications before
recommending or distributing packs.

### Automatic artwork checks

In **Settings**, expand the collapsed **Custom Artwork Packs** section to manage
packs; its **Guidance** link describes installation. The
**Upload Artwork Pack** and **Run Checks Now** buttons sit together, with
**Skip automatic artwork pack status checks** and its information icon directly
below. Activate the icon for details. The option controls only automatic scans
of artwork pack manifests and image hashes. Authentication, settings and
operation locks, channel registration, refresh readiness and artwork upload
validation remain live and are not bypassed.
After settings are saved and a category refresh succeeds without partial or
limited results, the option becomes available. Existing installations need one
new successful refresh because older checkpoints cannot prove completion.

The preference is saved on the server and shared across browsers. Unlock
Settings to change it; it saves immediately. Skipped scans leave results stale
or unavailable, and automatic scan results are cached for up to five minutes.
Changing this preference only shows feedback in the artwork section; it does
not require a catalog refresh or display a catalog-refresh reminder.
The panel shows the last checked time. Use **Run checks now** for an immediate
scan without unlocking, or leave automatic checks enabled to refresh status on
the normal schedule. Manual artwork changes appear on the next scan or when
checks are run on demand. **Run Checks Now** also performs a fresh artwork
storage write, rename and delete check. Storage is an advisory checklist item;
it does not block setup or catalog refresh.
The result reports the configured and resolved artwork root. Upload and install
storage errors identify that root and suggest checking the Emby service account
and filesystem or container mount. The plugin does not switch roots or change
filesystem permissions.

### Upload and install

Artwork packs are verified before installation.

#### Prepare and verify

In the administrator settings page, **Custom Artwork Packs** shows the name,
image count and server folder for each scope. Scroll the table horizontally to
see long paths on narrower screens. Unlock settings before uploading;
the server rejects uploads and installation while they are locked. Installation
locks settings again. Select **Upload Artwork Pack**
and choose a ZIP from the computer running the browser. Confirm **Verify pack**.
Before uploading, the plugin checks whether it can create, rename and remove a
temporary file in the artwork root. If the check fails, the section header
shows a warning and the dialog explains how to check the Emby service account's
permissions and any read-only filesystem or container mount. Choose **Cancel**
to stop or **Continue** to attempt the upload anyway. A successful check is
only a point-in-time probe, not a guarantee that later installation will succeed;
continuing does not bypass validation, scanning or installation safeguards.
Once the ZIP has been received, the upload request returns and
the server validates the entire archive and scans the staged files in the
background; the page polls for progress and the confirmation. This avoids
holding the upload response open during lengthy validation behind a reverse
proxy. Proxies must still allow the ZIP's size and upload duration, and their
individual status requests must reach the server.

#### Confirm installation

Review the pack's name, scope, image count, scan status and replacement warning,
then confirm installation or cancel. Installation replaces the entire
existing scope, not just matching images. Uploads and installation are
serialized; an active TuneIn refresh or cleanup prevents activation. A failed
validation or replacement preserves the previous installation. Confirmation
expires after 30 minutes. If you leave the settings page during verification,
return to it to resume monitoring and review the completed pack. Settings may
lock when the page reopens; unlock them to review and install the pack. An
unconfirmed pack expires automatically.

#### Apply artwork to the existing library

After installation, choose **Apply artwork now** or **Later**. The action
reapplies artwork to existing folders in the affected enabled categories:
genres affect Music and Language, language cards affect Language, location
cards affect Location, and category cards affect their corresponding categories.
It does not browse the TuneIn catalog, discover stations, or import/refresh
channel content. It is serialized with TuneIn refresh, cleanup, settings changes
and Emby backup; if one of those is active, the artwork update is refused and
the pack remains installed. **Later** makes no library changes.

### Canonical artwork pack format (schema 2)

#### Archive contents

The ZIP must contain a root `tunein-artwork.json` and the images explicitly
listed in it. Packs may also include `LICENSE.txt`, `Noto-OFL.txt`,
`README.txt`, `FLAGS-SOURCES.txt` and `flag-sources.json`; these must be nonempty
UTF-8 text, at most 1 MiB each, and are scanned, checked for changes and installed
with the pack. Flag provenance JSON is retained as informational text, not
interpreted or used to fetch files. All names are flat, ASCII, case-sensitive, with no
directories, other files, ZIP comments or extra fields. ZIP32 stored or deflated entries are
accepted; encrypted, multi-volume and ZIP64 archives are not. Duplicate or
case-colliding entries, links, traversal, absolute paths and network references
are rejected. Files must be JPEG (`.jpg`) or PNG (`.png`) with a lowercase
extension. Scripts, executables, shortcuts, HTML, SVG, nested archives and
other content are not accepted.

#### Manifest

Every scope and theme uses the same strict UTF-8 manifest, without a BOM.
Its exact required root fields are `schemaVersion` (integer, exactly 2),
`scope`, `packId`, `packName`, `theme`, `version` (strings), `imageCount`
(integer) and `images` (array). Every image has exactly the string fields
`id`, `file` and `sha256`. There are no optional manifest fields, null values,
scope-specific shapes or legacy fallbacks. Unknown and duplicate fields fail.
Descriptions, source details and flag attribution belong in the retained
notices, not extended manifest properties. Pack authors must preserve the
applicable license, font and source attribution in those allowed supplements.
The plugin allows these five exact supplementary names;
it never follows URLs or treats provenance as executable instructions.

`packId` is a case-preserving ASCII slug matching
`[A-Za-z0-9][A-Za-z0-9._-]{0,127}`. `version` is a case-preserving content
version matching `[0-9A-Za-z][0-9A-Za-z.+_-]{0,63}`; it is not the schema or
plugin version, and installation does not impose version ordering. Custom
pack IDs and versions are retained for every scope, including categories.
`imageCount` must equal the number of records and the exact ZIP image inventory.
Each SHA256 is the 64 hexadecimal digits of the actual image bytes. For
example, copy this repository's
`MediaBrowser.Plugins.TuneIn\Images\tunein-talk.png` to `talk.png` in the ZIP
with this manifest:

```json
{
  "schemaVersion": 2,
  "scope": "categories",
  "packId": "my-category-cards",
  "packName": "My category cards",
  "theme": "Custom",
  "version": "1",
  "imageCount": 1,
  "images": [
    { "id": "talk", "file": "talk.png", "sha256": "c40ef8877643bc6ae6cc4e9c514cb51ca900a2a02efe145df34fd287e7e7e03f" }
  ]
}
```

#### Scopes and image IDs

The scope is exactly one of `categories`, `genres`, `languages`, or `locations`.
Category IDs are `local`, `music`, `language`, `location`, `talk`, `sports`,
`podcast`, and `presets`. Genre IDs are `c` or `g` followed by a nonzero digit
and up to nine more digits; language IDs use `l`, and location IDs use `r`,
with the same numeric rule. Each filename is its exact ID plus `.jpg` or
`.png`; IDs and filenames cannot repeat, including case collisions. Pack names
and themes are 1–128 characters, trimmed, without controls, path separators, colons, `@`
or `www.`.

#### Size limits and validation

Limits are 768 MiB uploaded, 2 GiB expanded, 4 MiB manifest, 20,000 records,
16 MiB per image, 4,096 pixels per dimension and 16,777,216 pixels total.
The server's configured FFmpeg must decode each image; each decode is limited
to 30 seconds, scanning to 30 minutes, and the overall upload/processing to
45 minutes. Validation checks structure, hashes and decodability, but does not
guarantee images are malware-free.

#### Antivirus scanning

The server checks Microsoft Defender on Windows or `clamscan` in supported
standard installation locations; it does not install software, elevate
privileges, run arbitrary commands or send packs to an external scanning
service. Defender is used only when its service-account-readable settings show
antivirus running normally, cloud reporting disabled and automatic sample
submission disabled. Otherwise installation is blocked; the plugin does not
change server security policies. Defender output in an unexpected language or
format also fails closed. Each file's exclusion status must be verifiable by
the Emby service account and not excluded from scanning; Defender may deny this
check without sufficient existing permissions. Scanner errors, threats, timeouts and incomplete scans
block installation. If neither supported scanner is installed, the pack is
marked **Not scanned** and requires explicit approval before installation.
The browser's antivirus is not used.

#### Troubleshooting validation

If validation fails, check the manifest, exact filenames and hashes, ZIP
format, limits and server FFmpeg configuration. For scanner errors check its
availability, permissions, health and privacy settings on the Emby server.
Check the server logs for details. Packs with other metadata or files need
regeneration that meets this canonical schema 2 upload format;
simply renaming the ZIP is not sufficient. Do not remove required license or
provenance files to bypass validation.

### Manual installation

#### Legacy pack migration

Schema 1 and extended legacy packs are deprecated and cannot be uploaded.
Schema-1 uploads display a newer-pack notice, including older extended or
scope-less manifests, without offering installation.
Regenerate or download a canonical schema 2 pack; renaming an old ZIP or changing
only its schema number is insufficient. Existing legacy manifests or installed
cards without a manifest are shown as
**Legacy or unsupported pack**, not identified as validated schema 2 packs.
Reading status or rejecting an upload never deletes or rewrites existing
installed artwork. Existing file artwork can remain displayed during migration,
but is unsupported until replaced with a canonical pack.

Back up any custom cards before migration. Installing a new pack requires
explicit confirmation and replaces the entire selected scope using the existing
recovery safeguards. No automatic migration or release-pack regeneration occurs.

#### Installation directories

On server startup after installation or upgrade, the plugin creates missing
artwork directories using the Emby service account. Existing files and
permissions are left unchanged. If a parent directory or mount is not writable,
creation can fail; check the Emby log and correct access for the service account.

For manual installation, extract a canonical pack into the corresponding server directory:
`<Emby data>\plugins\configurations\TuneInArtwork\categories`, `genres`,
`languages`, or `locations`. Custom Artwork Packs reports the actual paths,
installed counts and canonical manifest identity; when hashes are available it also
distinguishes unchanged, replaced and added cards. The optional Cartoon example
loads from GitHub. Refresh the affected categories after manual installation.

Refreshing a category reapplies its installed pack artwork when the artwork
revision changes, even if an existing primary image is present. Reload the
client after the refresh if its tiles still show stale artwork or dimensions.

## Playback

Podcast show links play one verified episode from TuneIn's available recent
episodes, rather than exposing an episode browser. **Podcast episode order**
in Settings defaults to **Latest**; choose **Oldest** or
**Provider's ordering** instead. Oldest means the oldest in the returned list,
not necessarily the show's full archive. Provider's ordering falls back to
Latest when no explicit order is supplied. When publication dates are absent
or incomplete, Latest uses the first and Oldest the last item in the observed
provider listing order. TuneIn does not always supply full dates, so this
fallback cannot guarantee chronology; the server logs a warning.
For a show, the episode resolution request includes its validated show ID
(`sid`); direct episode and station requests are unchanged.

By default, stations play through the plugin's server-loopback relay at
`/TuneIn/Playback/{item}/{attempt}` rather than giving Emby the station URL.
The explicit **Allow direct HLS playback** option is an exception.

- **Introductions:** for TuneIn's recognized introduction
  (`tunein-ondemand.cdnstream1.com/multi_bump_sonic_pre_pre.mp3`), the relay
  plays it and then one working live stream as a single item. Emby's FFmpeg
  decodes both to 48 kHz stereo PCM, which needs FFmpeg and adds some CPU.
- **Other stations** are relayed as-is; any `audio/*` stream type is accepted.
- **Alternatives:** if a stream can't be opened, the next advertised stream is
  tried. M3U and PLS playlists, including nested ones, are supported.
- **HLS:** stations that offer only HLS (`.m3u8`) streams need
  **Allow direct HLS playback**. When HLS and other streams are both offered,
  the other streams are used.
- Requests send an `EmbyTuneIn/<version>` User-Agent. Legacy SHOUTcast
  (`ICY 200 OK`) servers are supported.
- Saving settings stops only streams whose station is no longer allowed.
- Stalled reads time out after 60 seconds.

## Security

- **Relay connections:** each upstream connection is resolved, checked and pinned
  to a public internet address. Loopback, private, link-local, multicast,
  reserved, documentation and embedded private (IPv4-mapped, 6to4) addresses
  are refused. This also covers redirects and DNS rebinding. No proxy is used.
  If connection pinning cannot be initialized on the server runtime, relayed
  playback fails instead of connecting without this protection. The server log
  and TuneIn Control Panel explain the failure; update Emby Server or contact
  the TuneIn for Emby plugin maintainer.
- **Redirects** are followed manually (up to four). HTTPS can't downgrade to
  HTTP, and TuneIn API requests can't leave their origin.
- **Direct HLS playback** lets Emby fetch HLS streams without these checks.
  Leave it off unless you need an HLS-only station on a trusted network.
- **Relay endpoint** accepts loopback requests only and uses one-use,
  unguessable handles that expire after 30 seconds.
- **Parsing:** XML responses prohibit DTDs and external entities; playlists
  and responses are size-limited.
- **Configuration and logs:** the navigation signing key stays server-side.
  Shareable diagnostic packs use an allowlisted export rather than copying the
  private refresh log. Private logs/reports can contain server details and must
  be reviewed separately before sharing.

### Data sent to TuneIn

The only account detail the plugin sends is your TuneIn username, and only for
your favorites (My Favorites). No password is requested or sent. Stations,
categories and streams are read from TuneIn's API. Requests to that API also
include:

- your Emby server ID (`serial`), on catalog browsing and refresh requests;
- the coordinates you enter, only when Local radio uses them;
- the selected language, the accepted formats (MP3 and AAC), a fixed partner ID
  and the IDs of the items being browsed or played.

As with any web request, TuneIn and stream hosts see the server's public IP
address. The plugin sends nothing to GitHub by itself; a diagnostic issue draft
is shared only when you open and submit it.

### Reporting a security problem

Please [report it privately](https://github.com/oconnoradv/EmbyTuneIn/security/advisories/new)
rather than in a public issue. See [SECURITY.md](SECURITY.md).

### Security review and dependency checks

On November 25, 2026, a code review identified a DNS-rebinding risk when
connection pinning was unavailable; this source fails closed in that case.
NuGet reported no known vulnerable packages in the plugin or test dependency
graphs at the time. This is not a guarantee of security, a comprehensive
NIST or CISA assessment, or a scan of Emby Server, FFmpeg or the host system.
Keep those components updated and review their advisories separately.

### Pre-release checks

The automated checks and checklist below are a reviewed consumer copy of the
shared release-checks baseline at `26964554e8953ce5f6d16a61820839c60d10c196`.
Because that source repository is private, this public repository contains
adapted copies; its workflow does not reference the private repository. Record
each result and evidence in the
[release evidence template](docs/release-checks/evidence-template.md). Do not
commit real release evidence, secrets, private logs, or customer data.

- [ ] Run the pinned [Release checks workflow](.github/workflows/release-checks.yml)
  for the intended revision. It checks SDK/runtime support against Microsoft's
  current release metadata, scans fetched Git history and working-tree files
  with Gitleaks, and audits the NuGet dependency graph before building and
  testing. Review the workflow's limits in
  [Release-check automation](docs/release-checks/README.md); a clean scan does
  not establish security or compliance.
- [ ] Run the Release build, full backend tests and dashboard tests listed in
  [Build and test](#build-and-test). Record skipped tests and unavailable
  runners rather than treating them as passing.
- [ ] Review dependency audit findings and scope, and separately assess Emby
  Server, FFmpeg, operating-system and other host dependencies; the NuGet scan
  does not cover them.
- [ ] Verify actual deployed Emby Server, runtime, operating-system and
  platform versions and their support status separately. The automated .NET
  release-index check evaluates build/test project target frameworks, not
  deployed host versions or Emby's own support policy.
- [ ] Inspect the final release diff and actual archive for secrets, private
  configuration, sensitive logs or unintended files. Gitleaks does not scan
  external release artifacts; revoke and rotate any exposed secret rather than
  only deleting it from the latest revision.
- [ ] For changed services or state-changing actions, verify Emby's
  authentication and authorization boundaries, including denied access.
- [ ] For changes to the Emby UI or service/API boundary, review the applicable
  requirements in [OWASP ASVS v5.0.0](https://github.com/OWASP/ASVS/tree/v5.0.0)
  and record versioned requirement IDs, evidence and N/A reasons. Use the
  [OWASP Secure Coding Practices Quick Reference Guide](https://owasp.github.io/www-project-secure-coding-practices-quick-reference-guide/stable-en/)
  for coding guidance; the OWASP Top 10 alone is not a verification claim.
- [ ] For UI changes, apply the relevant WCAG 2.2 Level A/AA review; test
  keyboard operation, visible focus, labels, contrast, screen-reader feedback
  and responsive/reflow behavior manually. Automated checks alone do not
  establish conformance.
- [ ] For changes to network or parsing paths, check that public-address and
  redirect restrictions, response limits, timeouts and safe XML parsing remain
  enforced, with relevant regression tests.
- [ ] For AI-assisted changes, require human review of the final diff and
  independently verify security-sensitive behavior and tests; AI output or
  agent review alone is not approval. For authentication, network/parsing,
  cryptography or release-workflow changes, obtain a second reviewer where
  available or document the exception. Follow the relevant controls in
  [OWASP AISVS 1.0 Appendix C: AI-Assisted Secure Coding](https://github.com/OWASP/AISVS/blob/main/1.0/en/0x92-Appendix-C_AI_for_Code_Generation.md).
  Do not include secrets, private logs or personal data in AI prompts. AISVS
  controls for AI models or agents embedded in the product are N/A unless the
  plugin adds such features.
- [ ] Review diagnostic exports for allowlisted content and private server
  details. Treat raw logs and reports as sensitive.
- [ ] Install the candidate on a backed-up Emby server and run the applicable
  scenarios in [Live-server and accessibility checks](#live-server-and-accessibility-checks).
  Record the Emby version, environments and results.

## Limits and recovery

Optional stored-library observation is additive to strict staged-folder
traversal verification. See [Stored library observation](#stored-library-observation).

| Limit | Value |
| --- | --- |
| Catalog cache per refresh | 60,000 pages, 640 MiB |
| Discovered category | 1,000,000 items, 1 GiB estimated |
| Catalog HTTP response | 90 seconds |
| Concurrent discovery requests | Up to 4, sharing request spacing |
| Consecutive HTTP 429 retries | 0–10, default 6; resets after a successful catalog page (cooldowns of 30, 60 and then 120 seconds) |
| Rate-limit wait per refresh | 5–60 minutes, default 15 |
| Automatic interruption retries | 3 per refresh |
| Discovery resume window | Less than 48 hours since the last save, with a hard limit of 7 days from the original start |
| Playlist | 256 KiB, 8 entries, 4 nested levels |
| Playback resolution | 30 seconds each for queueing, opening and playlist reads |

- **Rate limits:** TuneIn's `Retry-After` is honored. Rate limiting doubles
  the request interval (up to 30 seconds) until requests succeed again. If a
  required delay exceeds the remaining refresh wait budget, the refresh fails
  rather than retrying early.
- **Timeouts** drain active work and stop without retrying. A manual refresh
  can reuse saved discovery pages within the checkpoint resume window.
- **Saved discovery** is kept separately for each category and for all-category
  refreshes. When idle, the dashboard shows the saved page count and expiration;
  Resume reuses the saved pages. Start fresh asks for confirmation, then discards
  only that scope's discovery pages and retry state. Select Refresh afterwards
  to start again. It does not remove recovery debts, catalog items or library entries.
- **Interruptions** (I/O failures, HTTP 5xx other than 504) are retried up to
  three times with fresh deadlines. Invalid data, scope changes and manual
  cancellation are not retried.
- **Restarts** never start a refresh. Only a manual request or a due schedule
  starts work; queued requests are not restored.
- **Import recovery replays the full category.** Emby's
  `IChannelManager.RefreshChannelContent`
  gives no per-folder commit acknowledgement, so imports can't resume halfway.
- Large refreshes can need substantial memory and disk: discovery checkpoints
  total up to 900 MiB, with additional temporary space for atomic writes, and
  saved catalog state up to 1 GiB. Keep discovery sidecars with refresh state
  when backing up or restoring.

## Build and test

```powershell
dotnet build MediaBrowser.Plugins.TuneIn\MediaBrowser.Plugins.TuneIn.csproj -c Release
dotnet test MediaBrowser.Plugins.TuneIn.sln -c Release
node --test MediaBrowser.Plugins.TuneIn.Tests\configPage.test.cjs MediaBrowser.Plugins.TuneIn.Tests\localization.test.cjs
```

The plugin still targets `netstandard2.0` for Emby compatibility; the separate
test project targets supported .NET 10. The previous `net8.0` test runtime
reached end of support on November 10, 2026, so test execution no longer relies
on it. This test-framework target does not change the plugin's target framework
or declare that Emby Server requires .NET 10. Set `TUNEIN_TEST_FFMPEG` to an
FFmpeg executable to include the real decoder tests; they are skipped otherwise.
Assembly and file versions come from the project or explicit build properties;
a locally versioned DLL does not imply a corresponding published release.

Tests that replace process-wide artwork directories belong to the
`Artwork globals` nonparallel collection, so other artwork readers cannot
observe their temporary paths. Other test collections retain normal parallel
execution.

### Control panel translations

The plugin includes plugin-owned English, German and Japanese catalogs, and
draft catalogs for Dutch, French, Hindi, Italian, Korean, Portuguese
(Portugal), Russian, Simplified Chinese, Spanish, Swedish, Traditional Chinese
and Turkish. German was previously human-verified, according to the user;
its newer additions, Japanese and the new catalogs still require human review.
Each of the twelve new language drafts covers all 886 current English catalog
keys. Chinese catalogs are provided
under both region and explicit script names. Portuguese (Portugal) does not
act as a fallback for Portuguese (Brazil). The dashboard
uses the current Emby display locale where available, then falls back through
compatible less-specific locales to English. An explicit script is not dropped
to select an ambiguous base-language catalog. If no translation exists, a
notice appears at the top of the panel. A separate notice identifies partial
catalogs and says that missing text is shown in English. Coverage is based on
catalog keys, not a guarantee of linguistic quality or full UI coverage; server
diagnostic messages and some dashboard text can remain in English. Translations
do not modify Emby core.
The missing-translation notice has its own plugin-bundled draft translations
for the display languages offered by the tested Emby server. They require
human review; newly added or unsupported locales fall back to English. These
notice translations do not provide a complete control-panel translation.

The music, language, location and local-region selection lists request TuneIn's
labels in the current display language where available. Saved choices display
those labels after their selector ancestry is loaded, while canonical labels
remain in the configuration; an administrator's display language does not
change the shared catalog. If the lookup fails, the saved label remains visible
with a notice. TuneIn may not translate every label.

Translations can be edited offline in the repository's
`MediaBrowser.Plugins.TuneIn/Localization` JSON files and included in a rebuilt
plugin. For a server-local override, place a valid lowercase locale filename
such as `de.json` in `TuneInLocalization`. Keep the schema, locale, known keys
and named placeholders intact; partial catalogs fall back to bundled
translations and English. Invalid installed files are not applied. Translation
editing is file-based; downloads and an administrative translation editor are
not included in this build.

Artwork storage checks, discovery limits and diagnostic storage failures include
stable message codes and arguments alongside their existing English messages.
The dashboard translates known codes and preserves the English message for
unknown codes or older server responses. Technical failure details may still
appear in the server's language.
For contributors, add new user-facing messages to the English catalog and the
bundled draft catalogs, preserving named placeholders. Prefer stable codes and
separate arguments for server-generated messages; retain the English fallback
for older clients and existing overrides. Run the dashboard and localization
tests after changing catalog keys or placeholders.

#### Localization approach

Emby's [plugin UI overview](https://dev.emby.media/doc/plugins/ui/index.html)
describes GenericUI, and its [localization guide](https://dev.emby.media/doc/plugins/ui/localization.html)
documents `.resx` resources and `Resource.Embedder` for that UI. The guide
explains that satellite DLLs are incompatible with Emby's plugin loading.

TuneIn retains its existing custom HTML/JavaScript control panel rather than
converting it to GenericUI. Its JSON catalogs are embedded in the plugin DLL
and delivered to the dashboard through an authenticated administrator endpoint;
this avoids separate satellite DLLs while preserving the existing panel and
its dynamic behavior. This is a plugin-owned approach, not the documented
GenericUI localization API. Evaluate Emby's method with maintainers for future
work, including whether it supports this custom page or requires migration.
As Emby adds translations, review compatibility, ownership and fallback before
reusing any; do not assume those translations include TuneIn-specific text.

The user reports that English and Japanese shared-library browsing work on the test host;
the complete localization and assistive-technology matrix remains unverified.
Emby's plugin sidebar uses the plugin-provided
`TuneIn` display name; it does not currently receive a per-language label.

### Shared library localization

**Shared library language** is a separate server-wide setting. In addition to
the original English default, it offers the 16 locales advertised by TuneIn:
Dutch, French, German, Hindi, Italian, Japanese, Korean, Portuguese (Portugal),
Russian, Simplified Chinese, Spanish, Swedish, Traditional Chinese, Turkish,
UK English and US English. These content locales do not require a translated
control panel. Save the setting and explicitly refresh each
affected category to apply it; changing an administrator's display language
does not change the shared library. Categories refreshed at different times can
temporarily use different languages. This is not per-user library localization.
After a language change is saved, the control panel reminds you to refresh all
enabled categories or each category individually; saving does not start a refresh.

Category titles use bundled translations where available, otherwise English.
Other labels are requested from
TuneIn and matched to canonical entries by stable identity; missing or ambiguous
translations fall back to canonical labels. Some nested selections also fall
back to their saved canonical labels. TuneIn may return English or incomplete
translations; the advertised locale list does not guarantee translated content.
English and Japanese browsing were manually tested, but other content locales
have not been individually verified. A localized library can still contain English. Navigation and
station identities are retained across language changes. When discovery reaches
a configured station or depth limit, matched discovered entries can be
translated while retained, undiscovered entries keep their existing names; this
may leave a category in mixed languages. A language change is not applied to an
existing category if discovery is incomplete because catalog entries were
skipped; resolve the reported issue and refresh again.

The plugin records managed names and checks the existing library before import
to retain user-edited and locked names. It rechecks immediately before importing,
but cannot guarantee protection against concurrent edits during import because
the Emby API does not provide an atomic check-and-update. Avoid editing names
while a refresh is running. Localized snapshots are retained for subsequent
channel browsing; live names and locks are consulted when available.

On the dedicated Emby 4.11.0.28 test server, a scoped Favorites refresh using
the installed plugin (`v1.2.9.0`, commit `5eb1390`) overwrote both an unlocked
edited station name and a locked edited station name; the test data was restored.
Emby locks alone are therefore not a verified safeguard for channel imports.
With the new preservation mechanism, a renamed and locked station was kept
through a live refresh on Emby 4.11.0.28. Changing the shared library language
from English to German and back also updated root and folder titles on that
server.

TuneIn should continue using its own catalogs unless a supported Emby resource
provides the same meaning and requested language. Using such a resource will
require an explicit integration and verification, with TuneIn translations
retained as fallback; it will not happen automatically. Emby's
[plugin localization guidance](https://dev.emby.media/doc/plugins/ui/localization.html)
describes GenericUI resources, while the
[EmbyHome translation project](https://translate.emby.media/projects/embyapps/embyhome/#information)
is an app-specific example rather than a standard for this custom dashboard.
Translation downloads remain deferred to the local
`deferred-localization-downloads` branch.

### Live-server and accessibility checks

Manual testing, including Windows screen-reader and touch testing, was
completed on RC5.11. The diagnostics selector and stale-tab fix were also tested
in build `1.2.10.14`. Later UI changes have not been reported as live-host
tested beyond the RC6.0 checks below, and these results do not establish
complete scenario coverage.

**RC6.0 checks (Emby Server 4.11.0.28, Linux/QNAP, small Talk and Sports
categories, Music disabled)**

- Overlapped discovery, one successful run.
- Settings guide and translated text in the Control Panel.
- An interrupted import: its recovery record, the block on changed settings and
  recovery after restoring selections.
- Two interrupted imports: both records survived an Emby restart and one full
  refresh reconciled them.
- A discovery-time import run and a shared library language change.

Not verified live: diagnostic recordings, two simultaneous single-category
(scoped) recovery records, unknown-scope or legacy records, large catalogs, and
cancellation or failure during overlapped discovery.

#### Earlier manual testing (RC5.11)

**Tested — browsing and playback**

- Windows 10 and 11; Windows screen-reader and touch testing was completed.
- Firefox on Linux, using Emby Server 4.10.3.0 on Debian 13.
- Emby Theater, the Android app and Apple TV.
- iOS app: browsing.

**Tested — administration**

- Windows 10 and 11; Windows screen-reader and touch testing was completed.
- Firefox on Linux; the server ran the official Emby 4.10.3.0 Debian package.
- Android and iOS browsers.

**Not yet tested**

- Desktop Safari and Android TV.

Automated tests don't prove live Emby behavior. Before release, validate the
relevant build on a backed-up server: settings and selectors, full and
single-category refreshes, schedules, interrupted imports, cleanup and stop,
and playback (including introductions and changing settings during playback).

This manual testing is not a WCAG certification or a WCAG 2.2 AA conformance
claim. The periodic banner
honors reduced-motion preferences and a browser-local animation toggle in
Advanced Settings. Record any remaining keyboard, screen-reader, touch and theme
checks and the environments used.

## License

Based on [MediaBrowser/TuneIn](https://github.com/MediaBrowser/TuneIn) and
distributed under [LICENSE.md](LICENSE.md).
See [THIRD-PARTY-NOTICES.txt](THIRD-PARTY-NOTICES.txt). The DLL embeds both
documents; include the documents alongside it when redistributing.

The plugin reads TuneIn's OPML/XML responses directly and does not bundle
HtmlAgilityPack.
