---
type: object
cluster: depth
universe: live
status: verified
entity: src/ZDepth/ZDepthConduit.cs
description: live depth view, ZDepthCapture, ZDepthRange
verified: 2026-12-05
commit: 3032233
---

# Z Depth view and capture

Z Depth shows depth live (`ZDepth`), saves exact depth maps (`ZDepthCapture`: PNG, 16-bit PNG, EXR) and sets the range (`ZDepthRange`).

## Why this shape

Rhino's ShowZBuffer draws nothing on the Mac, so the view colours vertices by depth on the GPU, cutting triangles at near/far each frame so interpolated greys stay exact. Captures do not use the view at all: they rasterize on the CPU ([depth-raster](depth-raster.md)) so the file is exact at any size.

## Shape

- View conduit: `src/ZDepth/ZDepthConduit.cs:23`, draw `:93` (`PostDrawObjects`), caches `:371` (`Forget`), `:382` (`ForgetAll`)
- Toggle: `src/ZDepth/ZDepthCommand.cs:20`; range: `src/ZDepth/ZDepthRangeCommand.cs:14`
- Capture: `src/ZDepth/ZDepthCaptureCommand.cs:86` (`Capture`), formats `ZDepth.Format` `:34`, 100 MP limit `:29`
- Range and white end: [saved-settings](../plugin/saved-settings.md)

## Connected to

- **owns:** the "Z Depth" display mode; also hosts the [capture-probe](capture-probe.md) (`DepthProbe`, `src/ZDepth/ZDepthConduit.cs:394`)
- **joins:** [depth-raster](depth-raster.md), [image-writers](../output/image-writers.md)
- **looks-like-but-is-not:** the traced passes, which ray-trace instead of rasterizing

## If you change this

- **Hits:** the Z Depth view and capture; every capture if the probe hooks in `PreDrawObject` / `PostDrawObjects` change
- **Does not hit:** Clown ID / Material ID

## Surfaces

| Surface | Role |
|---|---|
| `.3dm` string table `ZDepth` | near/far |

## See

- Source: [`src/ZDepth/ZDepthConduit.cs`](../../../src/ZDepth/ZDepthConduit.cs)
