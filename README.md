<p align="center">
  <img src="docs/images/control-panel-header.gif" alt="Rally Quest Engine animated rally route with glowing checkpoints and a rotating compass" width="90%">
  <br>
 </p>

# TuneIn

## Fork prerelease and upstream review

This branch tracks the upstream baseline. For the fork's current prerelease,
see the [RC5.13 release](https://github.com/oconnoradv/EmbyTuneIn/releases/tag/v1.2.10-music-refresh-resilience-rc.5.13)
and its [documentation](https://github.com/oconnoradv/EmbyTuneIn/blob/v1.2.10-music-refresh-resilience-rc.5.13/README.md).
The [upstream review roadmap](https://github.com/oconnoradv/EmbyTuneIn/blob/tunein-implementation-overview/docs/review/README.md)
describes the proposed PR layers. The prerelease is not an upstream release.

## Open issues and future enhancements

Recommended triage order as of **2026-12-22**, not a committed delivery schedule
or an implementation dependency order. Reported defects still need diagnosis;
research items remain evidence-gated. A demonstrated data-integrity problem or
core playback/refresh blocker takes precedence regardless of rank.

| Rank | Follow-up | Priority and reason |
| --- | --- | --- |
| 1 | [Music topic pagination (#13)](https://github.com/oconnoradv/EmbyTuneIn/issues/13) | High: reproduced catalog omission with verified provider continuation pairs. |
| 2 | [Optional music subgenre folders (#31)](https://github.com/oconnoradv/EmbyTuneIn/issues/31) | Medium-high: reproduced nested-folder omission; proposed setting defaults On. |
| 3 | [Stable library identity and admin rename (#30)](https://github.com/oconnoradv/EmbyTuneIn/issues/30) | Medium-high: reported rename-related lookup failures; identity correctness comes before the naming convenience. |
| 4 | [Missing iOS administration menu (#27)](https://github.com/oconnoradv/EmbyTuneIn/issues/27) | Medium: restore native-app administration access; browser settings remain a workaround. |
| 5 | [Browser-local animation pause (#28)](https://github.com/oconnoradv/EmbyTuneIn/issues/28) | Medium: accessible control of recurring motion, not only visual polish. |
| 6 | [Emby transport failure recovery (#25)](https://github.com/oconnoradv/EmbyTuneIn/issues/25) | Medium, evidence-gated: verify transient exception handling; elevate if a normal refresh is blocked. |
| 7 | [Rejected By Location filters (#16)](https://github.com/oconnoradv/EmbyTuneIn/issues/16) | Medium, evidence-gated: obtain failing provider values before widening validation. |
| 8 | [Verifiable changed-token import identity (#11)](https://github.com/oconnoradv/EmbyTuneIn/issues/11) | Medium, research: preserve safety gates on experimental imports until identity is verifiable. |
| 9 | [Diagnostics for other modules (#20)](https://github.com/oconnoradv/EmbyTuneIn/issues/20) | Medium: improve investigation of playback, artwork and dashboard failures without weakening privacy. |
| 10 | [Additive import inventory verification (#21)](https://github.com/oconnoradv/EmbyTuneIn/issues/21) | Deferred design: supplement, never replace, strict traversal and folder-placement verification. |
| 11 | [Multiple refresh recovery debts (#22)](https://github.com/oconnoradv/EmbyTuneIn/issues/22) | Deferred design: substantial durable-state redesign; retain current reconciliation-first safeguards. |
| 12 | [Control Panel localization (#10)](https://github.com/oconnoradv/EmbyTuneIn/issues/10) | Enhancement: improve language access after the correctness and access fixes above. |
| 13 | [Per-streak rate-limit wait budget (#17)](https://github.com/oconnoradv/EmbyTuneIn/issues/17) | Optional tuning: evaluate without changing current defaults speculatively. |
| 14 | [Overlap next-category discovery and import (#15)](https://github.com/oconnoradv/EmbyTuneIn/issues/15) | Deferred optimization: preserve import isolation and recovery before pursuing throughput. |
| 15 | [Enriched live now-playing metadata (#23)](https://github.com/oconnoradv/EmbyTuneIn/issues/23) | Optional enrichment: lower priority than reliable playback and catalog correctness. |
| 16 | [Playback transfer stops the stream (#29)](https://github.com/oconnoradv/EmbyTuneIn/issues/29) | Not yet reproducible: preserve the report and reprioritize if repeatable evidence emerges. |

These are tracked follow-ups, not features shipped in RC5.13 build `1.2.10.19`.
Pagination is an unconditional correctness fix; the separate subgenre setting
is proposed to default On, preserve explicit Off values and trigger safe Music
catalog rediscovery when changed. Off must not hide explicitly selected genres
or disable normal pagination. Neither change is implemented yet.
See the [music catalog follow-up scope](https://github.com/oconnoradv/EmbyTuneIn/blob/tunein-implementation-overview/docs/review/README.md#music-catalog-follow-ups-not-implemented)
for evidence, limits and planned Layer E integration.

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
