---
type: object
cluster: traced
universe: live
status: verified
entity: src/Shadows/ShadowLights.cs
description: sun and document lights as shadow sources
verified: 2026-12-05
commit: 3032233
---

# Shadow lights

`ShadowLights.Collect` turns the document's sun and/or enabled lights into shadow sources (directional, or a point at the light's centre).

## Why this shape

Rectangular and linear lights are reduced to their centre (made soft by Softness); spot lights keep their cone. The sun's vector is oriented with its altitude, since its sign differs between APIs.

## Shape

- `src/Shadows/ShadowLights.cs:9` (`ShadowLight`), `:47` (`Collect`), `:78` (`SunLight`), `:94` (`FromLight`)

## Connected to

- **owned-by:** [shadow-pass](shadow-pass.md); also read every frame by [live-trace-view](live-trace-view.md) (its cache key includes light positions)

## If you change this

- **Hits:** ShadowCapture and the live Shadows view
- **Does not hit:** AO and Normals (no lights)

## Surfaces

| Surface | Role |
|---|---|
| Rhino Sun panel and lights | read only |

## See

- Source: [`src/Shadows/ShadowLights.cs`](../../../src/Shadows/ShadowLights.cs)
