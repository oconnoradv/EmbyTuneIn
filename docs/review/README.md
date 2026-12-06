# TuneIn upstream review roadmap

## PR #8: scope and review

PR #8 updates `System.Memory` from `4.5.4` to `4.6.3`. This overview
and its illustrative images are maintained separately from the PR. No runtime behavior change is intended.
It does **not** include the proposed browsing, playback, parser, artwork or
refresh changes described below.

Review the package change for compatibility and restore/build impact, then
use this guide to assess whether the proposed sequence is suitable for
upstream review. The images and workflow below describe possible later work,
not functionality delivered by this PR.

## Overview of Upcoming PRs

PR #8 is the first PR in a proposed five-PR series and has been merged.
**PRs 2-5 are future proposals; none has been opened or submitted.** Each
future PR is proposed to open only after its predecessor is reviewed and
merged, and should be reviewed against its immediate merged base.

The four future functional layers are preparation checkpoints, not submitted
PRs or final heads. This reviewer-only overview and its images are maintained
separately and are not a sixth PR or planned for submission.

| Proposed PR | Scope and reviewer focus |
| --- | --- |
| 1. Dependency | **PR #8:** package compatibility and build. |
| 2. Browsing and playback | Review saved selections, scoped navigation and pagination; catalog bounds, pacing and cancellation; then redirects, public-address checks, connection pinning, relay and FFmpeg behavior. Check existing-settings migration and category isolation. |
| 3. Parser cleanup | Remove the unused vendored HtmlAgilityPack after browsing no longer uses it. |
| 4. Library artwork | Bundle the library image for plugin and channel images; check the channel data-version bump that invalidates cached data. |
| 5. Refresh, artwork, diagnostics and dashboard | Review scoped discovery/import and verification; refresh state, scheduling and recovery; admin settings, backup and destructive cleanup; artwork installation; and diagnostics and dashboard behavior. These are review passes within one large change, not independent PRs. |


The order follows dependencies: parser removal depends on the browsing
changes, and later artwork and refresh work builds on earlier channel changes.
The remaining refresh, artwork, settings, maintenance and diagnostic code is
coupled. Attempts to separate refresh and artwork resulted in missing shared
types and coordination dependencies; the current remainder is still large.
This does not prove a smaller split is impossible. If small independent PRs
are required, further decomposition is needed before submission.

For the coupled layer, pay particular attention to scope and token
verification, cancellation and restart recovery, persisted state before
cleanup, and backup coordination. Progressive discovery imports are
experimental and opt-in. Diagnostics are local unless an administrator
configures a reporting destination; review redaction, consent and behavior
when the destination is missing or changed.

## Validation and limits

- **PR #8:** the .NET 8 solution build succeeded and browsing tests passed
  (14/14), as reported in the PR description. No live Emby compatibility test
  has been performed.
- **Prepared later layers, not this PR:** the library-artwork checkpoint
  passed 174 .NET tests with FFmpeg enabled and 11 Node dashboard tests. The
  coupled checkpoint built and passed 748 .NET tests (three skipped) and
  208 Node dashboard tests, with real FFmpeg tests enabled. These results
  apply to preparation checkpoints, not future rebased PR heads. Some
  earlier full runs had failures that passed on subsequent runs; their
  causes were not established.
- Before submitting affected functional layers, validate upgrade and settings
  migration, baseline import, scope isolation, interruption/recovery,
  schedules, optional discovery imports, backup and cleanup on disposable
  Emby instances with synthetic selections. Verify Emby import token and
  scope behavior, library observation, supported SDK/runtime versions and
  accessibility. Automated tests and static images do not establish these.

## Workflow and illustrative views

The diagram describes the proposed later functionality, not the contents of
PR #8.

```mermaid
flowchart LR
  Settings["Admin settings and selections"] --> Browse["Scoped browsing"]
  Browse --> Discover["Staged discovery"]
  Discover --> Verify["Scoped import and verification"]
  Verify --> Library["Emby library"]
  Verify --> Recovery["Recovery and retained data"]
  Recovery --> Verify
  Schedule["Schedule and settings lock"] --> Discover
  Cleanup["Cleanup and backup coordination"] --> Recovery
  Browse --> Playback["Validated playback relay"]
  Artwork["Artwork packs"] --> Library
  Verify --> Diagnostics["Optional local diagnostics"]
  Diagnostics --> Review["User review before issue draft"]
```

The following images are **illustrative placeholders, not real Emby
captures**. They render source HTML in a synthetic host; controls are
nonfunctional, data and server status are not loaded, and styling is
approximate. They do not demonstrate real layout, interaction, accessibility
or migration. Replace them with genuine disposable-Emby captures before
product visual review.

[Base settings](images/review-before.png) |
[Later settings](images/review-after-settings.png) |
[Refresh](images/review-after-refresh.png) |
[Cleanup](images/review-after-cleanup.png) |
[Diagnostics](images/review-after-diagnostics.png)

## Maintainer decisions and risks

- Is the proposed sequence acceptable, given the large coupled remainder?
- Confirm supported Emby and FFmpeg versions, compatibility expectations,
  third-party notices and localization ownership before affected layers are
  submitted.
- Decide whether and where diagnostic issue reports may be published. No
  upstream issue acceptance or release/push access is assumed.
- Review ownership, licenses, trademark rights and attribution for artwork
  packs, including whether plugin documentation may recommend or redistribute
  them. The external EmbyTuneInArt repository is separate from the plugin.
- Recheck upstream master and the pending Emby Server.Core dependency update
  before each submission; resolve any base or version conflict.
