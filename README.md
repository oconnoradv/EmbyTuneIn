<p align="center">
  <img src="docs/images/control-panel-header.gif" alt="Rally Quest Engine animated rally route with glowing checkpoints and a rotating compass" width="90%">
  <br>
 </p>

# TuneIn

## Fork prerelease and upstream review

This branch tracks the upstream baseline. For the fork's current prerelease,
see the [RC5.15 release](https://github.com/oconnoradv/EmbyTuneIn/releases/tag/v1.2.10-music-refresh-resilience-rc.5.15)
and its [documentation](https://github.com/oconnoradv/EmbyTuneIn/blob/v1.2.10-music-refresh-resilience-rc.5.15/README.md).
The tagged documentation is a release-time snapshot; see the issue list
below for the current tracking status.
The [upstream review roadmap](https://github.com/oconnoradv/EmbyTuneIn/blob/tunein-implementation-overview/docs/review/README.md)
describes the proposed PR layers. The prerelease is not an upstream release.

## Open issues and future enhancements

Recommended triage order as of **2026-12-23**, not a committed delivery schedule
or an implementation dependency order. Reported defects still need diagnosis;
research items remain evidence-gated. A demonstrated data-integrity problem or
core playback/refresh blocker takes precedence regardless of rank.

| Rank | Follow-up | Priority and reason |
| --- | --- | --- |
| 1 | [Missing iOS administration menu (#27)](https://github.com/oconnoradv/EmbyTuneIn/issues/27) | Medium: restore native-app administration access; browser settings remain a workaround. |
| 2 | [Banner motion preferences (#28)](https://github.com/oconnoradv/EmbyTuneIn/issues/28) | Open: the browser-local toggle was delivered in RC5.15; the issue description still reflects the earlier plan. |
| 3 | [Emby transport failure recovery (#25)](https://github.com/oconnoradv/EmbyTuneIn/issues/25) | Medium, evidence-gated: verify transient exception handling; elevate if a normal refresh is blocked. |
| 4 | [Verifiable changed-token import identity (#11)](https://github.com/oconnoradv/EmbyTuneIn/issues/11) | Medium, research: preserve safety gates on experimental imports until identity is verifiable. |
| 5 | [Diagnostics for other modules (#20)](https://github.com/oconnoradv/EmbyTuneIn/issues/20) | Medium: improve investigation of playback, artwork and dashboard failures without weakening privacy. |
| 6 | [Additive import inventory verification (#21)](https://github.com/oconnoradv/EmbyTuneIn/issues/21) | Deferred design: supplement, never replace, strict traversal and folder-placement verification. |
| 7 | [Multiple refresh recovery debts (#22)](https://github.com/oconnoradv/EmbyTuneIn/issues/22) | Deferred design: substantial durable-state redesign; retain current reconciliation-first safeguards. |
| 8 | [Control Panel localization (#10)](https://github.com/oconnoradv/EmbyTuneIn/issues/10) | Enhancement: improve language access after the correctness and access fixes above. |
| 9 | [Overlap next-category discovery and import (#15)](https://github.com/oconnoradv/EmbyTuneIn/issues/15) | Deferred optimization: preserve import isolation and recovery before pursuing throughput. |

Enriched live now-playing metadata is tracked separately in
[oconnoradv/EmbyMusicVisualizer#1](https://github.com/oconnoradv/EmbyMusicVisualizer/issues/1).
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
