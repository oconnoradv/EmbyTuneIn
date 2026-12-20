# TuneIn

![Animated TuneIn Control Panel artwork, Powered by TuneIn](docs/images/control-panel-header.gif)

[View the static artwork instead](https://github.com/oconnoradv/EmbyTuneIn/blob/v1.2.10-music-refresh-resilience-rc.5.13/MediaBrowser.Plugins.TuneIn/Images/tunein-panel.png). The GIF plays automatically and may not honor reduced-motion settings.
## Fork prerelease and upstream review

This branch tracks the upstream baseline. For the fork's current prerelease,
see the [RC5.13 release](https://github.com/oconnoradv/EmbyTuneIn/releases/tag/v1.2.10-music-refresh-resilience-rc.5.13)
and its [documentation](https://github.com/oconnoradv/EmbyTuneIn/blob/v1.2.10-music-refresh-resilience-rc.5.13/README.md).
The [upstream review roadmap](https://github.com/oconnoradv/EmbyTuneIn/blob/tunein-implementation-overview/docs/review/README.md)
describes the proposed PR layers. The prerelease is not an upstream release.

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