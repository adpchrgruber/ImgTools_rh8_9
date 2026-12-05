---
type: object
cluster: plugin
universe: live
status: verified
entity: src/Shadows/ShadowSettings.cs
description: per-pass options stored in Rhino plug-in settings or the document
verified: 2026-12-05
commit: a1a1f54
---

# Saved settings

Options live in two places: Rhino's plug-in settings (per user, survive restarts) and the document's string table (per file).

## Why this shape

Preferences that belong to the person (colours, rays, formats, which passes Capture All saves) are plug-in settings. Values that belong to the scene's scale (Z Depth near/far, AO radius) live in the document so they travel with the file.

## Shape

- Shadows: `src/Shadows/ShadowSettings.cs:14-45` (keys `Shadow.Source`, `Shadow.FormShadows`, `Shadow.ShadowIsWhite`, `Shadow.Softness`, `Shadow.Rays`, `Shadow.AntiAlias`)
- AO: `src/Shadows/AoSettings.cs:20-43` (`AO.Rays`, `AO.Denoise`, `AO.AntiAlias`, `AO.OccludedIsBlack`); radius in the document, section `ImgTools.AO` `:13`, `:48` (`Radius`), `:62` (`SuggestRadius`, 5 % of scene size)
- Normals: `src/Shadows/NormalRender.cs:21-47` (`Normal.*`)
- Z Depth: `NearIsWhite` `src/ZDepth/ZDepthSettings.cs:17`; near/far in the document, section `ZDepth` `:12`, `:25-41`; format `ZDepth.Format` `src/ZDepth/ZDepthCaptureCommand.cs:34`
- Capture All: `All.<pass>` `src/CaptureAllCommand.cs:20`, `All.Scale` `:33` (`Scale`), `All.LockAspectRatio` `:40` (`LockAspectRatio`); JSON switch `WriteJson` `src/Common/CaptureIO.cs:71`
- Clay: `Clay.Texture`, `Clay.Quality`, `Clay.CustomPath` `src/Clay/ClayView.cs:25` (`Texture`), `:40` (`Quality`), `:47` (`CustomPath`)

## Connected to

- **joins:** [options-window](options-window.md), every capture command, [live-trace-view](../traced/live-trace-view.md) (its cache key includes these values)
- **looks-like-but-is-not:** Rhino display-mode settings; passes do not use display attributes for their options

## If you change this

- **Hits:** users' existing preferences: renaming a key silently resets it to the default; changing a default only affects people who never changed that option; the live views' redraw key (new options must be added to `Key`)
- **Does not hit:** the toolbar; the display modes

## Surfaces

| Surface | Role |
|---|---|
| Rhino plug-in settings (per user) | stores preferences |
| `.3dm` string table | stores Z Depth range and AO radius |

## See

- Source: [`src/Shadows/ShadowSettings.cs`](../../../src/Shadows/ShadowSettings.cs)
