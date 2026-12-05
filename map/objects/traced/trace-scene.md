---
type: object
cluster: traced
universe: live
status: verified
entity: src/Shadows/TraceScene.cs
description: camera + BVH + clip planes; primary rays and per-sample shading
verified: 2026-12-05
commit: 3032233
---

# Trace scene

`TraceScene` bundles what every ray-traced pass needs — the probe's camera, a [bvh](bvh.md) of the scene and the clipping planes — and runs the per-pixel loop.

## Why this shape

One scene is built per capture size and shared (Capture All builds it once for Shadows, AO and Normals). Visible objects come from the probe; shadow casters are every shown object, so geometry outside the frame still casts into it. Primary hits step past clipped surfaces; secondary rays start lifted off curved surfaces in proportion to facet size, which removes terminator specks. Sampling uses a repeatable PCG generator, so the same scene gives the same image.

## Shape

- Build (probe + collect + BVH + clips): `src/Shadows/TraceScene.cs:54`; roles per object `:77` (`CollectItems`)
- Per-pixel loop, cancellable, optional depth/normal guides: `src/Shadows/TraceScene.cs:123` (`Shade`)
- Primary ray and surface hit: `src/Shadows/TraceScene.cs:180` (`Primary`), clip stepping `:204`, lift `:239`
- Sampling: `src/Shadows/TraceScene.cs:252` (`Rng`), `:288` (`Basis`)

## Connected to

- **owns:** `SurfaceHit`, `PixelGuide`, `Rng`
- **joins:** [bvh](bvh.md), [capture-probe](../depth/capture-probe.md), [shadow-pass](shadow-pass.md), [ao-pass](ao-pass.md), [normal-pass](normal-pass.md), [denoise](denoise.md)

## If you change this

- **Hits:** every traced pass and the live traced views (they build `TraceScene` directly with a viewport camera)
- **Does not hit:** Clown ID, Material ID, Z Depth

## Surfaces

| Surface | Role |
|---|---|
| none outside the plug-in | |

## See

- Source: [`src/Shadows/TraceScene.cs`](../../../src/Shadows/TraceScene.cs)
