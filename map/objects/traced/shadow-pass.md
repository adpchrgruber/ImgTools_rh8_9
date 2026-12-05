---
type: object
cluster: traced
universe: live
status: verified
entity: src/Shadows/ShadowRender.cs
description: raw cast shadows, hard or soft: ShadowCapture
verified: 2026-12-05
commit: a8f1d10
---

# Shadow pass

The shadow pass: share of light blocked per pixel (white shadow on black by default), hard or soft, from the sun and/or document lights; `ShadowCapture` saves it, `ShadowView` shows it live.

## Why this shape

Soft shadows treat each light as a disc of angular size *Softness* and send stratified rays across it; four pilot rays decide first, and only points where they disagree (the penumbra) get the full set — ~2× faster for the same image. Facing uses the smooth normal so curved surfaces turn from the light smoothly; cast-only mode never counts surfaces turned away as shadow.

## Shape

- Render: `src/Shadows/ShadowRender.cs:56` (`ShadowRender.Render`), softness cone `:63`, pilot rays `:101`, ray set `:30` (`Blocked`)
- Command and save: `src/Shadows/ShadowCaptureCommand.cs:32` (`ShadowCapture`), `:107` (`Capture`), JSON `:137`
- Options: [saved-settings](../plugin/saved-settings.md); lights: [shadow-lights](shadow-lights.md)

## Connected to

- **joins:** [trace-scene](trace-scene.md), [shadow-lights](shadow-lights.md), [live-trace-view](live-trace-view.md)
- **looks-like-but-is-not:** Rhino's display shadows (GPU shadow maps; not used)

## If you change this

- **Hits:** ShadowCapture, the live Shadows view, Capture All's `_shadows.png`
- **Does not hit:** AO, Normals

## Surfaces

| Surface | Role |
|---|---|
| `_shadows.json` | lights, softness, encoding, camera |

## See

- Source: [`src/Shadows/ShadowRender.cs`](../../../src/Shadows/ShadowRender.cs)
