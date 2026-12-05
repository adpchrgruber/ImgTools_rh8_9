---
type: object
cluster: depth
universe: live
status: verified
entity: src/Common/DepthCapture.cs
description: learns the exact camera and drawn objects of a capture size
verified: 2026-12-05
commit: 3032233
---

# Capture probe

Before a CPU pass is computed, a throwaway `CaptureToBitmap` of the view at the requested size records which objects Rhino draws and the exact frustum of each tile; `DepthCapture.Probe` returns that camera.

## Why this shape

This is what makes every CPU pass line up pixel for pixel with a render of the same size: Rhino adjusts the frustum to the capture's aspect ratio and tiles large captures, and the probe sees exactly what it did. The probe lives inside the Z Depth conduit because that conduit already intercepts drawing.

## Shape

- `src/Common/DepthCapture.cs:31` (`Probe`): sets `conduit.Probe` `:34`, captures `:37`, skips the overview pass when tiled `:46`
- Hooks: `src/ZDepth/ZDepthConduit.cs:56` (`Probe`), `:60` (`IsProbing`), records objects `:80`
- `DepthProbe` record: `src/ZDepth/ZDepthConduit.cs:394`
- World clipping planes: `src/Common/DepthCapture.cs:62`

## Connected to

- **owned-by:** [zdepth-view](zdepth-view.md) (lives in its conduit), reached through `ImgToolsPlugin.Instance.DepthConduit`
- **joins:** [trace-scene](../traced/trace-scene.md) (`Build`), `ZDepthCaptureCommand`; [live-trace-view](../traced/live-trace-view.md) draws nothing while a probe runs

## If you change this

- **Hits:** framing of Z Depth, Shadows, AO and Normals captures — a wrong probe misaligns every CPU pass
- **Does not hit:** Clown ID / Material ID captures (they use ViewCapture directly)

## Surfaces

| Surface | Role |
|---|---|
| Rhino | renders the throwaway capture |

## See

- Source: [`src/Common/DepthCapture.cs`](../../../src/Common/DepthCapture.cs)
