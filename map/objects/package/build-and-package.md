---
type: object
cluster: package
universe: live
status: verified
entity: ImgTools.csproj
description: net7.0 + net48 build and the Yak package
verified: 2026-12-05
commit: 3032233
---

# Build and package

`ImgTools.csproj` builds the plug-in for .NET 7 (Rhino 8/9 on Mac and Windows) and .NET Framework 4.8 (Rhino 8 Windows), and in Release writes `dist/imgtools-<version>-rh8_0-any.yak`.

## Why this shape

One `rh8_0` package installs on Rhino 8 and 9. The manifest is generated from the project properties (Version, Title, Description, RepositoryUrl, keywords) so there is one home per fact; old `.yak` files in `dist/` are deleted on each Release build.

## Shape

- Targets: `ImgTools.csproj:10`; version: `:19`; title: `:20`
- Toolbar copied next to the `.rhp`: `ImgTools.csproj:47`; icon embedded: `:45`
- Yak target: `ImgTools.csproj:58`, yak path (Mac uses Rhino 8's `yak`): `:60-61`, delete old packages `:83`, `yak build` `:84`

## Connected to

- **owns:** `dist/` (`.yak`, `manifest.yml`, `net48/`, `net7.0/`)
- **joins:** [plugin-identity](plugin-identity.md), [toolbar](../plugin/toolbar.md)

## If you change this

- **Hits:** the published package; version in `CITATION.cff`, `README.md` and `CHANGELOG.md` must be bumped with it ([release](../../processes/release.md))
- **Does not hit:** runtime behaviour

## Surfaces

| Surface | Role |
|---|---|
| `dotnet build -c Release` | builds and packages |
| Rhino package server | receives `yak push` |

## See

- Source: [`ImgTools.csproj`](../../../ImgTools.csproj)
