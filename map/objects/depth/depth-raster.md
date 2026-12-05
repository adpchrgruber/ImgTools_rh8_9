---
type: object
cluster: depth
universe: live
status: verified
entity: src/Common/DepthRaster.cs
description: CPU z-buffer rasterizer, camera and mesh collection
verified: 2026-12-05
commit: a8f1d10
---

# Depth raster

The CPU depth renderer used by `ZDepthCapture`, together with the camera model (`DepthCamera`) and mesh collection (`DepthScene`) that the traced passes reuse.

## Why this shape

Rasterizing on the CPU makes the result independent of the display pipeline, so it is exact at any size and identical on Mac and Windows. Triangles are clipped to the frustum and clipping planes, then rasterized into an integer-keyed z-buffer that threads update with compare-exchange.

## Shape

- Rasterizer: `src/Common/DepthRaster.cs:31` (`Render`), clip `:133`, triangles `:166`, order-preserving float keys `:208`
- Camera: `src/Common/DepthCamera.cs:12`, `:20` (`FromViewport`), `:57` (`FrustumPlanes`)
- Mesh collection (render meshes, SubD fallback, blocks): `src/Common/DepthScene.cs:21` (`Collect`)

## Connected to

- **owned-by:** [zdepth-view](zdepth-view.md)
- **joins:** [trace-scene](../traced/trace-scene.md) and [bvh](../traced/bvh.md) consume `DepthCamera` and `DepthScene`/`DepthItem`

## If you change this

- **Hits:** Z Depth captures; `DepthCamera` or `DepthScene` changes also hit every traced pass and the live traced views
- **Does not hit:** Clown ID / Material ID; the Z Depth *view* (GPU)

## Surfaces

| Surface | Role |
|---|---|
| none outside the plug-in | |

## See

- Source: [`src/Common/DepthRaster.cs`](../../../src/Common/DepthRaster.cs)
