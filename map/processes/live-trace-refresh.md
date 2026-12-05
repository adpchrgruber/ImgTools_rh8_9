---
type: process
status: verified
description: camera or scene change, quick pass, full pass, bitmap on screen
verified: 2026-12-05
commit: a8f1d10
consumes:
  - ../objects/traced/bvh.md
  - ../objects/traced/trace-scene.md
  - ../objects/plugin/saved-settings.md
produces:
  - ../objects/output/image-writers.md
---

# Live traced view refresh

Each frame of a Shadows, AO or Normals view checks whether its image is still current and, if not, traces a new one in the background.

## Input → Movement → Output

Input: the viewport camera, the scene version, lights and options. Movement: a key of all of them is compared with the shown image; on change the running trace is cancelled and a quick ⅓-resolution pass, then a full pass, run on worker threads. Output: an RGBA bitmap handed to the UI thread and drawn over the viewport.

## Why this shape

Tracing on the UI thread would freeze orbiting; tracing without cancellation would pile up stale work. The BVH is rebuilt only when the document changes (events in `PreviewScene.Hook`).

## Steps

1. Draw and decide: `src/Shadows/TracePreviewConduit.cs:124` (`PostDrawObjects`), key `:167` (`Key`).
2. Scene: `src/Shadows/TracePreviewConduit.cs:54` (`Get`) — meshes on the UI thread, BVH in the background.
3. Trace: `src/Shadows/TracePreviewConduit.cs:199` (`Start`); quick pass `:242`.
4. Show: `src/Shadows/TracePreviewConduit.cs:300` (`Publish`), RGBA PNG `:269` (`Png`).

## If you change this

- **Hits:** the three live traced views
- **Does not hit:** captures; Clown ID / Material ID / Z Depth views (they draw meshes, not bitmaps)

## Surfaces

| Surface | Role |
|---|---|
| people | orbit and edit; the view follows |

## See

- Objects: [live-trace-view](../objects/traced/live-trace-view.md), [bvh](../objects/traced/bvh.md)
- Source: [`src/Shadows/TracePreviewConduit.cs`](../../src/Shadows/TracePreviewConduit.cs)
