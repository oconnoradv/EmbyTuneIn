<p align="center">
  <img src="docs/images/control-panel-header.gif" alt="Animated banner: a broadcasting radio tower, Powered By TuneIn, live radio, podcasts and sports" width="90%">
  <br>
 </p>

# TuneIn

An Emby channel plugin for browsing and playing TuneIn radio and podcasts. This
fork works on reliability, discovery performance and administration.

## Current state (2026-12-30)

**Fork prerelease:** [RC6.0, build 1.2.10.37](https://github.com/oconnoradv/EmbyTuneIn/releases/tag/v1.2.10-music-refresh-resilience-rc.6.0)
([documentation](https://github.com/oconnoradv/EmbyTuneIn/blob/v1.2.10-music-refresh-resilience-rc.6.0/README.md),
a release-time snapshot). It is experimental and not an upstream release. It
includes selectable categories, scoped and scheduled catalog refresh with
recovery, a control panel, library artwork, diagnostics, cleanup and localization.

**This branch** tracks the upstream baseline and does not contain the RC6.0
features.

**Upstream ([MediaBrowser/TuneIn](https://github.com/MediaBrowser/TuneIn)):**

| Pull request | Status |
| --- | --- |
| [#8: `System.Memory` update](https://github.com/MediaBrowser/TuneIn/pull/8) | Merged |
| [#9: configured browsing and playback](https://github.com/MediaBrowser/TuneIn/pull/9) | Open, awaiting review |
| [#11: everything planned after #9](https://github.com/MediaBrowser/TuneIn/pull/11) | Draft, to show the full scope |

The [review guide](https://github.com/oconnoradv/EmbyTuneIn/blob/tunein-implementation-overview/docs/review/README.md)
covers how to review these and what is still being tested.

## Open issues and future enhancements

Not a committed delivery schedule. A demonstrated data-integrity problem or core
playback/refresh blocker takes precedence.

| Follow-up | Status |
| --- | --- |
| [Control Panel localization (#10)](https://github.com/oconnoradv/EmbyTuneIn/issues/10) | Published in RC6.0; fluent-speaker review remains open for all added languages except German. |
| [Enriched live now-playing metadata (Future)](https://github.com/oconnoradv/EmbyMusicVisualizer/issues/1) | Tracked separately in oconnoradv/EmbyMusicVisualizer#1. |

## Development

Build the plugin with `dotnet build MediaBrowser.Plugins.TuneIn.sln`.
Run the browsing regression tests with the .NET 8 SDK:

```text
dotnet test MediaBrowser.Plugins.TuneIn.Tests\MediaBrowser.Plugins.TuneIn.Tests.csproj
```

The tests follow provider OPML links through the channel's browsing API with a
mock HTTP client; they do not contact TuneIn. They cover pagination links whose
final `filter=s:~#` or `filter=p:~#` must send the hash as `%23`, while leaving
already encoded filters and other links unchanged.
