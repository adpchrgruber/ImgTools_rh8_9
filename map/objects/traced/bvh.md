---
type: object
cluster: traced
universe: live
status: verified
entity: src/Shadows/ShadowBvh.cs
description: triangle bounding volume hierarchy for all ray-traced passes
verified: 2026-12-05
commit: a8f1d10
---

# BVH

`ShadowBvh` is the ray-tracing acceleration structure for every traced pass (the name is historical): triangles stored relative to the scene centre as floats, with a role per triangle.

## Why this shape

Binned SAH build, parallel above 20 000 triangles; nodes packed into 32-byte structs with triangles stored in tree order so traversal reads memory front to back; nearest-hit visits the nearer child first. Roles (`Visible`, `Casts`, `Receives`) let one tree serve primary rays and shadow rays with per-object *Casts/Receives shadows*.

## Shape

- Roles: `src/Shadows/ShadowBvh.cs:16`; packed node: `:40`
- Build: `src/Shadows/ShadowBvh.cs:51`, leaf/bins `:212-213`, parallel threshold `:355`, packing `:140` (`Pack`)
- Queries: `src/Shadows/ShadowBvh.cs:408` (`Nearest`), `:476` (`Any`); smooth normals `:181`

## Connected to

- **owned-by:** [trace-scene](trace-scene.md); cached for live views in `PreviewScene` (`src/Shadows/TracePreviewConduit.cs:27`)
- **looks-like-but-is-not:** a shadow-only structure

## If you change this

- **Hits:** speed and correctness of every traced pass; benchmark before/after (see [test-in-rhino](../../processes/test-in-rhino.md))
- **Does not hit:** Z Depth (rasterizer), flat passes

## Surfaces

| Surface | Role |
|---|---|
| none outside the plug-in | |

## See

- Source: [`src/Shadows/ShadowBvh.cs`](../../../src/Shadows/ShadowBvh.cs)
