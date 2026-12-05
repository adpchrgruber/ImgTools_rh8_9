---
type: object
cluster: traced
universe: live
status: verified
entity: src/Shadows/NormalRender.cs
description: NormalCapture: camera- or world-space normals
verified: 2026-12-05
commit: a8f1d10
---

# Normal pass

The normal pass: each visible point's smooth surface normal as colour (rgb = n·0.5 + 0.5), camera space (OpenGL or DirectX green) or world space; `NormalCapture` saves PNG, 16-bit PNG or EXR (RGBA), `NormalView` shows it live.

## Why this shape

Camera space with green up is what relighting tools and ControlNet expect; the flat normal (128,128,255) is the default background so edges blend toward "facing the camera". EXR stores the raw normal (−1…1) plus coverage as A.

## Shape

- Settings: `src/Shadows/NormalRender.cs:11` (`NormalSettings`)
- Render: `src/Shadows/NormalRender.cs:67`; encode: `:131` (`Encode`), `:146` (`To8`), `:148` (`To16`)
- Command and save: `src/Shadows/NormalCaptureCommand.cs:21` (`NormalCapture`), `:84` (`Capture`), JSON `:133`

## Connected to

- **joins:** [trace-scene](trace-scene.md), [image-writers](../output/image-writers.md) (RGB PNG, multi-channel EXR), [live-trace-view](live-trace-view.md)

## If you change this

- **Hits:** NormalCapture, the live Normals view, Capture All's `_normal.png/.exr`
- **Does not hit:** Shadows, AO; bump or normal-map textures are never included (geometry only)

## Surfaces

| Surface | Role |
|---|---|
| `_normal.json` | space, convention, encoding |

## See

- Source: [`src/Shadows/NormalRender.cs`](../../../src/Shadows/NormalRender.cs)
