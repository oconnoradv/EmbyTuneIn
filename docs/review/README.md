# TuneIn upstream review roadmap

**Status:** historical preparation and review notes, not the current PR plan.
Upstream [PR #8](https://github.com/MediaBrowser/TuneIn/pull/8) has merged and
[PR #9](https://github.com/MediaBrowser/TuneIn/pull/9) remains open. The
[current fork-only roadmap](https://github.com/oconnoradv/EmbyTuneIn/blob/tunein-implementation-overview/docs/review/README.md)
tracks the planned B → C → D → E sequence. The later layers are not yet
submitted.

**Important limitation:** the historical final functional commit is large and does **not**
deliver the originally proposed small-PR review scope. The topical review
groups below are reading guides, not independently buildable commits or PRs.

The series reached source-equivalent commit `a3ad7349c968dc822d9b1fc77af3a7254ba0c81c`,
whose tree `43b2cc624a71fa1d0ad02c59f50f65e389594cd0` matches pinned source
[`7f6b28b`](https://github.com/oconnoradv/EmbyTuneIn/commit/7f6b28b9447c4260b7abf9465f87a5724bf26098),
which is also preserved by the RC5.2 tag; its former branch has been deleted.
Subsequent preparation commits
deliberately differ: the artwork retry test is enabled; issue drafting requires
an explicit reporting destination; fork-only release and issue links are
neutralized; and this review guide and its images are added. The German
reference catalog itself remains unchanged.

## What was and was not split

An actual refresh-only integration was attempted with source refresh, staged
import, channel, plugin, settings locks, cleanup, backup and refresh
diagnostic helpers. Its build failed with missing types
`TuneInArtworkPackStatusCache`, `TuneInDiagnosticRun`, `TuneInDiagnosticPack`
and `TuneInDiagnosticCollector`. Final plugin/channel/service/lifetime code
also references artwork installation, status and image updates. The final
dashboard combines refresh, cleanup, artwork and diagnostics.

No separate builds were attempted with alternative disabled artwork
integrations, diagnostic-only extraction, a smaller dashboard, or further
splits of the coupled source. Their feasibility is **not established**; the
failed build alone does not prove a small split impossible. Instead of
inventing a broad untested adapter or weakening verification, the final
coupled source and its tests were integrated together. If small upstream PRs
remain mandatory, a future decomposition needs independently tested,
safe transitional boundaries and review before any submission.

One narrower split was tested separately: an isolated layer-3 checkout with
only the unused `HtmlAgilityPack` directory removed built successfully and
passed 173 .NET tests and 11 dashboard tests. This is a feasible candidate
for an earlier parser-removal layer. This description reflects the historical
preparation topology; the current roadmap identifies the later parser and
artwork candidates. The coupled remainder remains large.

## Stages and reading guidance

1. **Dependency:** base/main `752ac3c2b0b73e92eaec005bc77b780031f63f13`
   to layer 1 `0cec658790aef8ada4c8c2311cbb962e46a1b95c` updates
   System.Memory. Review package compatibility and restore/build. No intended
   UI change.
2. **Browsing and playback:** layer 1 to layer 3
   `17b20f868bf2b9526793b62374b317c220137744`. Review saved selections,
   signed scope/navigation and pagination first; then catalog bounds,
   pacing and cancellation; finally playback redirects, public-address
   checks, connection pinning, relay and FFmpeg behavior. Check migration
   from existing settings and selected-category isolation. German files are
   reference material, not runtime translation support. Layer 2 has no net
   diff and is not in this branch's ancestry.
3. **Coupled remainder:** layer 3 to
   `ac1908666a0f4d71433554bbd15598c10e671696`. Review in these conceptual
   passes, while recognizing that they are one large commit:
   - Follow discovery to staged import and `TuneInChannel`'s Emby bridge.
     Inspect complete traversal/token verification and out-of-scope
     rejection together with `ScopedRefreshTests` and
     `ImportTraversalChainTests`.
   - Inspect `TuneInRefreshState`, retry/recovery and schedules with dirty
     markers, retained data and sibling isolation; verify cancellation and
     restart never masquerade as success. Read `SchedulePersistenceTests`.
   - Review administrator routes, configuration locks, backup coordination
     and cleanup preview/deletion safeguards together. Cleanup is destructive;
     examine persisted pre-removal state and `LibraryCleanupTests` and
     `BackupTests`. Progressive discovery imports are experimental, opt-in,
     and require explicit current-risk acceptance.
   - Review artwork archive/upload/install validation and recovery with its
     storage and scanner tests. Check external pack ownership and licensing.
   - Review diagnostic collection, redaction, retention and issue-draft
     consent with `DiagnosticsTests`; capture is local and nothing is
     automatically      uploaded. Inspect the dashboard and Node tests for
     state, disabled actions, risk disclosures and error handling.
   - The previous transitional session and configured-core tests are
     replaced by final state/session and final test coverage; unused vendored
     HtmlAgilityPack is removed, with distribution notices included.
4. **Documentation:** `ac19086` to
   `a3ad7349c968dc822d9b1fc77af3a7254ba0c81c` restores the source README
   and control-panel color reference. Review install/upgrade instructions,
   cleanup and privacy warnings and third-party notices.
5. **Preparation changes:** `c1f5696` enables the intended artwork retry
   test. `7b714fe` removes the implicit fork reporting destination and
   fork-only issue/release links; `f743a8a` handles omitted destination fields
   in the dashboard. Diagnostics remain local-only unless an
   administrator configures an approved owner/repo, and updates UI and
   guidance. Review both missing/invalid and changed destinations, as well as
   the intentional change for installations that relied on the fork default.
   This guide and its images are review artifacts, not runtime resources.

## Validation and migration caveats

The final functional checkpoint built; 748 .NET tests passed and three were
skipped (published artwork pack and two Defender/environment-specific checks).
Real FFmpeg tests were enabled; 208 Node dashboard tests passed. One earlier
full run reported a failure in
`CommittedListingIsAvailableOnlyDuringRefreshAndFreshDiscoverySkipsUnchangedScope`
while another .NET suite was running; the isolated test and a subsequent full
run passed. The cause was not established. The artwork retry regression now
has `[Fact]` and was run. The obsolete SDK member and unassigned `IniParser`
field warnings were present at the pinned base and were not changed.

No live Emby compatibility test was performed for this historical checkpoint.
The user reports later manual testing of the original RC5.11 DLL
(`1.2.10.10`) across Windows 10/11, Linux, Emby Theater, Android, iOS and
Apple TV, with different coverage per surface; see the main README's
live-server checks for the matrix. The user also reports testing RC5.11 build
`1.2.10.11`; the RC5.13 build `1.2.10.18` has not been reported as live-host
tested. Before submission, test upgrade,
first manual baseline, scope isolation, interrupted import/recovery, schedule
replay, optional discovery imports, backup and cleanup on disposable isolated
Emby instances with synthetic selections. Validate Emby's import token and
scope behavior, stored-library observation and supported SDK/runtime versions.
Do not treat static visuals or automated tests as a substitute.

## Workflow overview

```mermaid
flowchart LR
  Settings["Admin settings and selections"] --> Browse["Validated scoped browsing and pacing"]
  Browse --> Discover["Staged discovery"]
  Discover --> Verify["Scoped import and traversal verification"]
  Verify --> Library["Emby library"]
  Verify --> Recovery["Dirty markers, retained data and recovery"]
  Recovery --> Verify
  Schedule["Schedule and settings lock"] --> Discover
  Cleanup["Admin cleanup and backup coordination"] --> Recovery
  Browse --> Playback["Validated playback relay"]
  Artwork["Artwork packs"] --> Library
  Verify --> Diagnostics["Optional local diagnostics"]
  Diagnostics --> Review["User review before issue draft"]
```

## Illustrative static views

These are **placeholders requiring replacement** with genuine disposable-Emby
captures before product visual review. Each renders actual source HTML
in a minimal synthetic host, isolates a section and opens it where needed.
The host supplies approximate basic styling and labels. It does not run Emby,
the controller, API calls or theme components; controls are nonfunctional,
values are not loaded, lists/status are not representative and the views do
not demonstrate interaction, accessibility, migration or real layout.
The before view uses base `752ac3c`; final views use preparation commit
`7b714fe`. Screenshots use 1440x1600 viewports. No live installation was touched.

**Base settings form** — source `752ac3c`; text inputs are empty.

![Illustrative static base settings form](images/review-before.png)

**Final settings section** — source `7b714fe`; isolated markup, not loaded
settings or a full dashboard.

![Illustrative static final settings controls](images/review-after-settings.png)

**Final refresh section** — no category data or server status is loaded.

![Illustrative static catalog refresh controls](images/review-after-refresh.png)

**Final cleanup section** — shows source warning text, not an active operation.

![Illustrative static cleanup warning and controls](images/review-after-cleanup.png)

**Final diagnostic section** — shows source disclosures; no diagnostic pack
or repository status has been read.

![Illustrative static diagnostic review controls](images/review-after-diagnostics.png)

## Decisions for upstream

- **Reporting and publication:** choose an authorized issue-report destination
  and publishing/release channel; neither upstream issue acceptance nor push
  access is assumed. The diagnostic default is local-only until configured.
- **Artwork:** EmbyTuneInArt is a separate public GPL-3.0 repository and
  external packs are not bundled as plugin code. Who owns each supplied image,
  and what licenses, trademark rights and attribution apply to individual
  packs? May the MIT plugin documentation recommend or redistribute them, and
  under what terms? Maintainer/legal review is needed; no conclusion is claimed.
- Confirm supported Emby versions, FFmpeg expectations, third-party notices,
  artwork/trademark rights and localization ownership. Capture real visuals
  and validate accessibility on a disposable test host before submission.
- Recheck upstream master and the pending Emby Server.Core dependency update
  immediately before submission; resolve any base/version conflict then.
