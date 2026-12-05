---
type: object
cluster: traced
universe: live
status: verified
entity: src/Shadows/TracePreviewConduit.cs
description: Shadows, AO and Normals views traced in the background
verified: 2026-12-05
commit: 3032233
---

# Live traced views

`TracePreviewConduit` shows the Shadows, AO or Normals pass live: it traces the viewport camera in the background and draws the result as a bitmap.

## Why this shape

A key of everything the image depends on (camera rounded to 9 digits — Rhino's offscreen viewport copies differ in the last digits —, scene version, lights, options) decides when to retrace; a stale trace is cancelled. A quick ⅓-resolution pass appears first, then the full one. The scene's BVH is built once in the background and reused until the document changes. Rhino 8 for Mac takes DrawBitmap's y as the bottom edge, so the bitmap is offset there (the cause of blank live views in 1.2.0 testing). Bitmaps are RGBA; that was switched while chasing the same bug and is not known to be required.

## Shape

- Shared scene cache and its invalidation events: `src/Shadows/TracePreviewConduit.cs:27` (`PreviewScene`), `:41-50`
- Conduit: `src/Shadows/TracePreviewConduit.cs:72`, draw `:124`, key `:167` (G9 rounding `:172`), trace `:199` (`Start`), quick pass `:242`, publish `:300`
- Mac Rhino 8 bitmap origin: `src/Shadows/TracePreviewConduit.cs:164`
- Toggles: `src/Shadows/TraceViewCommands.cs:30`, `:42`, `:55`

## Connected to

- **owns:** the "Shadows", "Ambient Occlusion" and "Normals" display modes (`src/Shadows/TraceViewCommands.cs:11`)
- **joins:** [trace-scene](trace-scene.md), [bvh](bvh.md), [saved-settings](../plugin/saved-settings.md), [pass-display-modes](../plugin/pass-display-modes.md)
- **looks-like-but-is-not:** a capture; the view always traces at viewport size with one sample per pixel

## If you change this

- **Hits:** the three live traced views; adding an option without adding it to `Key` leaves the view stale
- **Does not hit:** captures (they never use this conduit)

## Surfaces

| Surface | Role |
|---|---|
| people | orbit; the view retraces |

## See

- Source: [`src/Shadows/TracePreviewConduit.cs`](../../../src/Shadows/TracePreviewConduit.cs)
- Process: [live-trace-refresh](../../processes/live-trace-refresh.md)
