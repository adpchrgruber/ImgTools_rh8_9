---
type: object
cluster: traced
universe: live
status: verified
entity: src/Shadows/ShadowRender.cs
description: AOCapture: hemisphere rays with radius falloff
verified: 2026-12-05
commit: 3032233
---

# Ambient occlusion pass

Ambient occlusion: how much of the sky each visible point sees within a radius (white open, black occluded by default); `AOCapture` saves it, `AOView` shows it live. Its code sits in `ShadowRender.cs` and `ShadowCaptureCommand.cs`.

## Why this shape

Cosine-weighted hemisphere rays from the smooth normal; a hit at distance *d* occludes by 1 − d / radius so the gradient fades out at the radius. Default 64 rays without smoothing: denoised 16-ray output was ~5× faster but visibly flatter, and was rolled back in 1.5.0. The radius belongs to the scene and is stored in the document.

## Shape

- Render: `src/Shadows/ShadowRender.cs:137` (`AoRender`), `:140` (`Render`), falloff `:166`, optional denoise `:149`, `:175`
- Command and save: `src/Shadows/ShadowCaptureCommand.cs:178` (`AOCaptureCommand`), `:250` (`Capture`)
- Settings and radius: `src/Shadows/AoSettings.cs:11`

## Connected to

- **joins:** [trace-scene](trace-scene.md), [denoise](denoise.md), [live-trace-view](live-trace-view.md)
- **looks-like-but-is-not:** Rhino's Arctic display mode (GPU sky occlusion without a radius, built up over frames)

## If you change this

- **Hits:** AOCapture, the live AO view, Capture All's `_ao.png`
- **Does not hit:** Shadows, Normals

## Surfaces

| Surface | Role |
|---|---|
| `_ao.json` | radius, rays, denoise, encoding |

## See

- Source: [`src/Shadows/ShadowRender.cs`](../../../src/Shadows/ShadowRender.cs)
