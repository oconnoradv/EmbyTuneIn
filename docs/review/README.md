# TuneIn upstream review roadmap

This living overview and its illustrative images are maintained on a separate
fork branch, outside upstream PR diffs. **Update this overview whenever a PR
is submitted or its status changes:** add its link, scope, review guidance,
validation and limitations, and update the status of the remaining layers.

## Submitted upstream PRs and layer mapping

The lettered layers below are this overview's internal plan labels; they are
not GitHub pull request numbers. Layer A maps to upstream PR #8 and Layer B to
upstream PR #9. Layers C–E remain proposed and do not yet have upstream PR
numbers.

### Layer A — dependency: [upstream PR #8](https://github.com/MediaBrowser/TuneIn/pull/8) — merged

Updated `System.Memory` from `4.5.4` to `4.6.3`; no runtime behavior change
was intended. The PR changed only the project file. Its description reports a
successful .NET 8 solution build and 14 passing browsing tests; no live Emby
compatibility test was performed.

### Layer B — browsing and playback: [upstream PR #9](https://github.com/MediaBrowser/TuneIn/pull/9) — open

Current head: `b0f08468cfafcbab0ecc51ee1c644566563c1223`, based on upstream
`master` at `dd6e206eeec4acc3fdc934c5f781e1c213d07796`.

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
The PR description reports no live Emby installation or real provider
integration test, and no before/after screenshots are included. German localization is not part of
PR #9; its [reference material](https://github.com/oconnoradv/EmbyTuneIn/blob/tunein-german-localization-reference/docs/localization/README.md)
is retained separately for future work.

## Proposed remaining layers

Layers C–E are proposals, not submitted PRs or final heads, and have no
GitHub PR numbers yet. Open each only after its predecessor is reviewed and
merged, and review it against its immediate merged base. This reviewer-only
overview and its images are not an additional layer or PR and are not planned
for submission.

| Planned layer | Scope and reviewer focus |
| --- | --- |
| Layer C — parser cleanup | Remove the unused vendored HtmlAgilityPack after browsing no longer uses it. |
| Layer D — library artwork | Bundle the library image for plugin and channel images; check the channel data-version bump that invalidates cached data. |
| Layer E — refresh, artwork, diagnostics and dashboard | Review scoped discovery/import and verification; refresh state, scheduling and recovery; admin settings, backup and destructive cleanup; artwork installation; and diagnostics and dashboard behavior. These are review passes within one large change, not independent PRs. |

The current fork-only preparation refs for Layers C and D are
`oconnoradv-tunein-post-pr9-parser` at
[`9190830`](https://github.com/oconnoradv/EmbyTuneIn/commit/9190830f527c31cf2d1f70467ee74f2a5ba1ba23)
and `oconnoradv-tunein-post-pr9-artwork` at
[`1725275`](https://github.com/oconnoradv/EmbyTuneIn/commit/1725275556a8e7d4e1232707f99fdb5ca9a2a874),
respectively. They are candidate commits, not submitted PRs.

### Layer E candidate: refresh resilience and diagnostics

Layer E remains proposed and unsubmitted; it is an internal layer label, not
a GitHub PR number. The separate
[upstream PR #5](https://github.com/MediaBrowser/TuneIn/pull/5) is closed.
The diagnostics work originated at
[`4380282`](https://github.com/oconnoradv/EmbyTuneIn/commit/4380282c6f014a9678acb9af8ec928630e18d992),
was integrated in scoped aggregate
[`0aa7adb`](https://github.com/oconnoradv/EmbyTuneIn/commit/0aa7adbb6bd0aa1b404cf37fbdbcb27d9dd35367),
and is prepared after upstream PR #9 in fork branch `oconnoradv-tunein-post-pr9-refresh`.
The original RC5.11 Layer E source was [`1630bf2`](https://github.com/oconnoradv/EmbyTuneIn/commit/1630bf2ebd3e7dcd95a8b1e3c240fda8452bf389);
[`c970067`](https://github.com/oconnoradv/EmbyTuneIn/commit/c9700678f6ac6a8f76d8909ddb1e057be679f772)
and [`ec1487e`](https://github.com/oconnoradv/EmbyTuneIn/commit/ec1487e28e115b3d17583e692edb1c576c93e52d)
are historical checkpoints. Upstream PR #9's current head is an ancestor of
the Layer E candidate. The fork-only
[RC5.3 prerelease](https://github.com/oconnoradv/EmbyTuneIn/releases/tag/v1.2.10-music-refresh-resilience-rc.5.3)
has been republished as revision 3 under the same release ID and tag. Its tag
now targets scoped aggregate
[`2ac27b3`](https://github.com/oconnoradv/EmbyTuneIn/commit/2ac27b3a632e708b7662c256c0ddaa4d6048d639),
not the post-PR9 candidate. The RC5.3 UI change originated at
[`c5cf64c`](https://github.com/oconnoradv/EmbyTuneIn/commit/c5cf64c0421de8f1a0c0e9d05bf8a8da8b909a38);
its source, aggregate and candidate commits have identical patch IDs. The
release is not an upstream submission.

The [RC5.11 fork prerelease](https://github.com/oconnoradv/EmbyTuneIn/releases/tag/v1.2.10-music-refresh-resilience-rc.5.11)
was republished with file version `1.2.10.11`, scoped-refresh source
`53c4b56b6d9adfdfde21b2ffc2b564e002b2c6ed` and matching Layer E source
`f046cca0ac9a1b46b969fb1431d63857f25cea88`. The original RC5.11 DLL was
`1.2.10.10`, built from `4a9c7eab26fc71e8c23ef8467a43ceee2c017107`;
it is the revision covered by the reported manual tests below. The replacement
adds podcast show-ID handling and has not been tested on a live Emby host.
RC5.3 and the other earlier fork prereleases are deprecated. RC5.11 is not an
upstream submission.

The candidate mitigates intermittent catalog failures, but the provider's
HTTP 403 cause remains unknown; this is not a confirmed fix.

- Preserve successfully fetched discovery pages when possible on HTTP 403,
  408, 504, exhausted 429/rate-limit waits, or exhausted wait budget.
  Incomplete discovery is not treated as a successful catalog. No extra
  automatic retries are added for other errors.
- Refresh-wide HTTP 403 retries are enabled by default for new configurations
  and when the setting is missing. An explicitly saved `false` remains
  disabled. The retry budget is configurable from 1–20 (default 10). A global
  60-second cooldown pauses new catalog requests; in-flight requests continue
  and playback is unaffected. The checkbox, maximum-retries input and
  accessible help share a responsive row; retry behavior is unchanged by
  this layout adjustment.
- Catalog concurrency is configurable from 1–4 (default 2); existing pacing
  staggers request starts. The Current work display no longer shows
  “(limit 60,000)”; enforcement is unchanged. The focused UI regression test
  passed.
- Failed-response diagnostics are opt-in and administrator-only, retained
  in memory for five minutes and bounded to 4096 response-body bytes. An
  administrator may request a separate one-use comparison; it is not
  automatic. Review diagnostic previews for private information before
  sharing.

RC5.3 is deprecated; use RC5.11 rather than downloading RC5.3. For historical
identification, the republished RC5.3 DLL has file version `1.2.10.2`, assembly version `1.2.10.0`
and SHA-256 `eac22d35a20d07c31494540fb62385e8f356b6e6caa8712d66d93a718a3595c7`.
The release metadata records the exact scoped-aggregate source and its project
assembly/file version `1.2.8.0`; the later post-PR9 candidate project has
version `1.2.9.0`. The release versions are build overrides, not source-project
or upstream version-policy changes. Future catalog updates may replace this
custom build.

The republication reports 817 .NET tests passed, three skipped, and 215
dashboard tests passed, with real FFmpeg enabled. The skipped checks require
real Defender, Defender cloud policy, or a published artwork pack. No live
deployment or Emby host integration test was performed for that RC5.3 build; automated tests do
not establish host compatibility or determine the provider's 403 policy.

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

## Issues and future work

The open follow-ups are [#10](https://github.com/oconnoradv/EmbyTuneIn/issues/10),
[#11](https://github.com/oconnoradv/EmbyTuneIn/issues/11),
[#15](https://github.com/oconnoradv/EmbyTuneIn/issues/15),
[#16](https://github.com/oconnoradv/EmbyTuneIn/issues/16),
[#17](https://github.com/oconnoradv/EmbyTuneIn/issues/17),
[#20](https://github.com/oconnoradv/EmbyTuneIn/issues/20),
[#21](https://github.com/oconnoradv/EmbyTuneIn/issues/21),
[#22](https://github.com/oconnoradv/EmbyTuneIn/issues/22),
[#23](https://github.com/oconnoradv/EmbyTuneIn/issues/23),
[#25](https://github.com/oconnoradv/EmbyTuneIn/issues/25) and
[#27](https://github.com/oconnoradv/EmbyTuneIn/issues/27). They are not all
planned for the current upstream layers; consult each issue's scope.

[#13](https://github.com/oconnoradv/EmbyTuneIn/issues/13) is closed for the
observed pagination cases; other transitions remain protected and can be
reinvestigated if reproduced. [#14](https://github.com/oconnoradv/EmbyTuneIn/issues/14)
is closed because no distinct empty-category policy need was established.
[#18](https://github.com/oconnoradv/EmbyTuneIn/issues/18) is closed as not
reproduced, not as a confirmed fix. Reopen these if a corresponding case recurs.

## Validation and limits

The user reports manual testing of the original RC5.11 DLL (`1.2.10.10`);
the replacement (`1.2.10.11`) still needs live-host testing.

- **Tested — browsing and playback:** Windows 10/11, including screen reader
  and touch; Firefox on Linux with Emby Server 4.10.3.0 on Debian 13; Emby
  Theater, the Android app and Apple TV. iOS app browsing was tested.
- **Tested — administration:** Windows 10/11, Firefox on Linux, and Android
  and iOS browsers. Windows screen-reader and touch testing was completed.
- **Not yet tested:** desktop Safari, Android TV, and administration in the
  Android and iOS native apps. The iOS administration menu was reported
  missing; see [#27](https://github.com/oconnoradv/EmbyTuneIn/issues/27).

These reports do not establish complete scenario coverage.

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
