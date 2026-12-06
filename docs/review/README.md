# TuneIn upstream review roadmap

This living overview and its illustrative images are maintained on a separate
fork branch, outside upstream PR diffs. **Update this overview whenever a PR
is submitted or its status changes:** add its link, scope, review guidance,
validation and limitations, and update the status of the remaining layers.

## Submitted PRs

### 1. Dependency: [PR #8](https://github.com/MediaBrowser/TuneIn/pull/8) — merged

Updated `System.Memory` from `4.5.4` to `4.6.3`; no runtime behavior change
was intended. The PR changed only the project file. Its description reports a
successful .NET 8 solution build and 14 passing browsing tests; no live Emby
compatibility test was performed.

### 2. Browsing and playback: [PR #9](https://github.com/MediaBrowser/TuneIn/pull/9) — open

Adds configured category browsing, saved selectors and signed, scope-checked
navigation. Playback uses a loopback-only relay, address-pinned connections,
validated redirects and bounded playlist expansion; recognized TuneIn
introductions play before the live stream using Emby's FFmpeg. Requires Emby
Server 4.9.1.90+ stable or 4.9.2.7+ beta.

Review selection migration and category isolation, pagination, catalog bounds,
pacing and cancellation, and playback redirect, relay and FFmpeg behavior.
The channel integration, settings page and catalog-session bridge are
transitional; scoped refresh, recovery, artwork and the final control panel
are deferred. After setup or scope changes, run Emby's **Refresh Internet
Channels** task because existing channel IDs become stale. Direct HLS is
opt-in and bypasses the relay's network checks.

The PR description reports a successful solution build, 173 passing .NET
tests including real FFmpeg decoder tests, and 11 passing Node settings tests.
No live Emby installation or real provider integration was tested, and no
before/after screenshots are included. German localization is not part of
PR #9; its [reference material](https://github.com/oconnoradv/EmbyTuneIn/blob/tunein-german-localization-reference/docs/localization/README.md)
is retained separately for future work.

## Proposed remaining PRs

The current plan has five total PRs, including the two above. PRs 3-5 below
are proposals, not submitted PRs or final heads. Open each only after its
predecessor is reviewed and merged, and review it against its immediate
merged base. This reviewer-only overview and its images are not a sixth PR
and are not planned for submission.

| Proposed PR | Scope and reviewer focus |
| --- | --- |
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

- **Prepared later layers, not submitted PRs:** the library-artwork checkpoint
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

The diagram describes the broader planned functionality, not the contents of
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
- Recheck upstream master and the Emby Server.Core dependency version
  before each submission; resolve any base or version conflict.
