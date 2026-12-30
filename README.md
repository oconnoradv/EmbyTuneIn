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

Scoped artwork, playback and dashboard diagnostic recordings are included in the prerelease ([#20](https://github.com/oconnoradv/EmbyTuneIn/issues/20)); live Emby verification remains outstanding.

## Open issues and future enhancements

Status as of RC6.0, not a committed delivery schedule or an implementation
dependency order. A demonstrated data-integrity problem or core
playback/refresh blocker takes precedence regardless of rank.

| Rank | Follow-up | Priority and reason |
| --- | --- | --- |
| 1 | [Multiple refresh recovery debts (#22)](https://github.com/oconnoradv/EmbyTuneIn/issues/22) | Included in RC6.0; two scoped debts and unknown-scope or legacy debts are covered by automated tests only. |
| 2 | [Additive import inventory verification (#21)](https://github.com/oconnoradv/EmbyTuneIn/issues/21) | Optional membership observation supplements strict traversal; import attribution and host validation remain open. |
| 3 | [Overlap next-category discovery and import (#15)](https://github.com/oconnoradv/EmbyTuneIn/issues/15) | Opt-in in RC6.0: one successful live run; cancellation and failure paths not tested live. |
| 4 | [Control Panel localization (#10)](https://github.com/oconnoradv/EmbyTuneIn/issues/10) | In progress: RC6.0 adds 12 draft languages; fluent-speaker review remains open. |

Enriched live now-playing metadata is tracked separately in
[oconnoradv/EmbyMusicVisualizer#1](https://github.com/oconnoradv/EmbyMusicVisualizer/issues/1).
The browser-local **Animate the TuneIn logo** checkbox is in Advanced Settings
and was verified in RC5.15; issue #28 is closed.
Music pagination ([#13](https://github.com/oconnoradv/EmbyTuneIn/issues/13)),
subgenre folders ([#31](https://github.com/oconnoradv/EmbyTuneIn/issues/31))
and library naming ([#30](https://github.com/oconnoradv/EmbyTuneIn/issues/30))
were implemented in fork prereleases and those issues are closed. These changes
have not yet been submitted upstream as Layer E. See the historical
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
