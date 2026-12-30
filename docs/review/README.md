# TuneIn upstream review guide

This guide lives on a separate fork branch, outside upstream PR diffs.

## Where things stand (2026-12-30)

- [PR #8](https://github.com/MediaBrowser/TuneIn/pull/8), the `System.Memory` update, is merged.
- [PR #9](https://github.com/MediaBrowser/TuneIn/pull/9), configured browsing and playback, is open and can be reviewed on its own.
- Everything planned after PR #9 is prepared on one branch,
  [`tunein-full-preview`](https://github.com/oconnoradv/EmbyTuneIn/compare/b0f0846...tunein-full-preview),
  as six commits, shown in
  [draft PR #11](https://github.com/MediaBrowser/TuneIn/pull/11). The draft is
  there to show the full scope; it is not a request to merge yet.
- That code matches the fork's current release,
  [RC6.0, build 1.2.10.37](https://github.com/oconnoradv/EmbyTuneIn/releases/tag/v1.2.10-music-refresh-resilience-rc.6.0).
  It is a fork prerelease, not an upstream release. Fork-only release automation
  and documentation are left out, and `README.md` is unchanged from PR #9.

## Choose how to review

- **One PR:** review draft PR #11 commit by commit. It would replace PR #9,
  whose two commits it already contains.
- **Smaller PRs:** finish PR #9 first, then take the commits below as later PRs,
  each against the previously merged one.

## Commits after PR #9

| Commit | Contents | Review focus |
| --- | --- | --- |
| 1. [Remove unused HTML parser](https://github.com/oconnoradv/EmbyTuneIn/commit/ae1f05d) | Pure deletion of the bundled parser | Nothing still references it |
| 2. [Library artwork](https://github.com/oconnoradv/EmbyTuneIn/commit/10f31cf) | Bundled TuneIn library image | Plugin and channel images, channel data-version bump |
| 3. [Scoped refresh, recovery and dashboard](https://github.com/oconnoradv/EmbyTuneIn/commit/52c69e5) | Main feature: per-category refresh and verification, staged import, dashboard, artwork packs, diagnostics, backup, cleanup | Start with `TuneInRefresh*.cs`, `TuneInStagedImport.cs`, `TuneInChannel.cs`; check restart recovery and what cleanup can delete |
| 4. [Hardening and music browsing](https://github.com/oconnoradv/EmbyTuneIn/commit/45b01cd) | HTTP 403 retries, catalog checkpoints, diagnostic storage, music browsing | Retry limits, partial-catalog handling, privacy of stored diagnostics |
| 5. [Localization](https://github.com/oconnoradv/EmbyTuneIn/commit/920f95d) | Dashboard and library titles in English, German and Japanese | Code and language fallback; the JSON catalogs are draft translations |
| 6. [Recovery, discovery limits, languages](https://github.com/oconnoradv/EmbyTuneIn/commit/87fa936) | Multiple recovery debts, opt-in overlapped import, artwork reapply, more languages | Recovery state and the opt-in import path; most added lines are JSON catalogs |

Commit 3 is large because its parts share types and state. Commits 4 and 6 are
follow-ups that change code added in commit 3, so review them as part of the
same design.

## Validation

Each commit was built and tested on its own from a clean Windows checkout.
FFmpeg tests were skipped in this run.

| Commit | .NET passed / skipped | Node passed |
| --- | --- | --- |
| PR #9 head | 171 / 2 | 11 |
| 1 | 171 / 2 | 11 |
| 2 | 172 / 2 | 11 |
| 3 | 744 / 7 | 208 |
| 4 | 884 / 7 | 261 |
| 5 | 954 / 7 | 303 |
| 6 | 1110 / 7 | 322 |

The PR #9 head and commits 1–3 target .NET 8 tests and were run on the .NET 10
runtime.

RC6.0 was live-tested on a disposable Emby 4.11.0.28 server (Linux): overlapped
discovery, import during discovery, root title language change, recovery and
preservation, and translated guidance. Individual commits were not live-tested.

Earlier manual testing of RC5.11 covered Windows 10 and 11 (including screen
reader and touch), Firefox on Linux with Emby 4.10.3.0, Emby Theater, Android,
Apple TV and iOS browsing. It does not carry over to RC6.0.

**Still being tested in a live environment:** diagnostic recordings, two scoped
recovery debts, unknown-scope or legacy debts, large catalogs, cancellation or
failure during overlapped discovery, and downgrading with recovery state (with
and without cleanup first). Desktop Safari and Android TV are untested.
Accessibility review is not a WCAG conformance claim.

## Maintainer decisions and risks

- One PR or several?
- Is localization wanted now? Translations other than German were AI-generated
  and would be best reviewed by fluent speakers. Until then, the control panel
  says so in a note at the top. Commit 6 also contains non-translation changes,
  so commit 5 cannot simply be dropped.
- Discovery-time imports are experimental and off by default.
- Artwork packs are optional. Without them, the plugin uses its bundled artwork.
- Downgrading while recovery state exists is not fully supported. Run the
  **All categories** cleanup first; it also removes TuneIn entries from Emby.
- Diagnostic reports have no default destination. The dashboard offers
  `MediaBrowser/TuneIn`, `oconnoradv/EmbyTuneIn` or a custom GitHub repository.
  It also links the separate
  [EmbyTuneInArt](https://github.com/oconnoradv/EmbyTuneInArt) artwork project
  (GPL-3.0). Keep, change or remove these?
- Confirm supported Emby versions (the build references 4.9.1.90), third-party
  notices, and rights for artwork and trademarks.

## Future work

See the fork's [open issues](https://github.com/oconnoradv/EmbyTuneIn/issues).
