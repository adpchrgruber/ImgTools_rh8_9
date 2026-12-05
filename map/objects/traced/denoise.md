---
type: object
cluster: traced
universe: live
status: verified
entity: src/Shadows/Denoise.cs
description: optional edge-aware filter for AO
verified: 2026-12-05
commit: a8f1d10
---

# Denoise

An edge-aware à-trous filter that smooths ray-tracing grain across a surface, guided by per-pixel depth and normal; used by AO when *Denoise* is on and always for the live AO view's quick first image.

## Why this shape

Lets AO use far fewer rays (16 instead of 64), but the result looks flatter; it is therefore off by default for captures (two passes when on). Not applied to soft shadows: it would blur shadow edges, which are not geometry edges.

## Shape

- `src/Shadows/Denoise.cs:19` (`Filter`)
- Guides filled by `TraceScene.Shade`: `src/Shadows/TraceScene.cs:23` (`PixelGuide`)
- Called from `src/Shadows/ShadowRender.cs:175`

## Connected to

- **owned-by:** [ao-pass](ao-pass.md)

## If you change this

- **Hits:** AO with Denoise on; the live AO view's quick image
- **Does not hit:** AO default captures (off); Shadows; Normals

## Surfaces

| Surface | Role |
|---|---|
| options window | Denoise checkbox |

## See

- Source: [`src/Shadows/Denoise.cs`](../../../src/Shadows/Denoise.cs)
