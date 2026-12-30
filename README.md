<p align="center">
  <img src="docs/images/control-panel-header.gif" alt="Rally Quest Engine animated rally route with glowing checkpoints and a rotating compass" width="90%">
  <br>
 </p>

# TuneIn

## Fork prerelease and upstream review

This branch tracks the upstream baseline. For the fork's current prerelease,
see the [RC6.0 release](https://github.com/oconnoradv/EmbyTuneIn/releases/tag/v1.2.10-music-refresh-resilience-rc.6.0)
and its [documentation](https://github.com/oconnoradv/EmbyTuneIn/blob/v1.2.10-music-refresh-resilience-rc.6.0/README.md).
The tagged documentation is a release-time snapshot; see the issue list
below for the current tracking status.
The [upstream review roadmap](https://github.com/oconnoradv/EmbyTuneIn/blob/tunein-implementation-overview/docs/review/README.md)
describes the proposed PR layers. The prerelease is not an upstream release.

## Open issues and future enhancements

Status as of RC6.0, not a committed delivery schedule. A demonstrated
data-integrity problem or core playback/refresh blocker takes precedence.
Untested paths in implemented work are noted in the
[RC6.0 release notes](https://github.com/oconnoradv/EmbyTuneIn/releases/tag/v1.2.10-music-refresh-resilience-rc.6.0)
and the closed issues.

| Follow-up | Status |
| --- | --- |
| [Control Panel localization (#10)](https://github.com/oconnoradv/EmbyTuneIn/issues/10) | In progress: RC6.0 adds 12 draft languages; fluent-speaker review remains open. |
| [Enriched live now-playing metadata (Future)](https://github.com/oconnoradv/EmbyMusicVisualizer/issues/1) | Tracked separately in oconnoradv/EmbyMusicVisualizer#1. |

The music catalog improvements in the fork prereleases have not yet been
submitted upstream as Layer E. See the historical
[music catalog follow-up scope](https://github.com/oconnoradv/EmbyTuneIn/blob/tunein-implementation-overview/docs/review/README.md#music-catalog-follow-ups-not-implemented)
for earlier evidence and limitations.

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
