---
type: process
status: verified
description: a capture command: options, path, render, save image and JSON
verified: 2026-12-05
commit: a8f1d10
consumes:
  - ../objects/output/capture-io.md
  - ../objects/depth/capture-probe.md
produces:
  - ../objects/output/image-writers.md
---

# Capture one pass

Every `…Capture` command follows the same arc: options on the command line, a save path, the render at the requested size, then the image and its JSON.

## Input → Movement → Output

Input: the active view, the pass's saved options, a size (default: the viewport). Movement: the pass is rendered off-screen at that size — through ViewCapture for the flat passes, through the probe's camera and the CPU for the others. Output: `<doc>_<view>_<suffix>.png|.exr` and, when the switch is on, a JSON sidecar.

## Why this shape

Each command splits into `RunCommand` (prompts, path) and a static `Capture` that never prompts, so [capture-all](capture-all.md) can call every pass without UI. Options set on the command line are saved settings, so the next capture and the live view use them too.

## Steps

1. Options loop and size: e.g. `src/Shadows/ShadowCaptureCommand.cs:34` (`RunCommand`); size cap 100 MP `src/Shadows/ShadowCaptureCommand.cs:285` (`CheckSize`).
2. Save path: `src/Common/CaptureIO.cs:21` (`GetOutputPath`).
3. Render:
   - flat passes: `src/ClownID/ClownIdCaptureCommand.cs:101` (`CaptureFlat`);
   - Z Depth: `src/Common/DepthCapture.cs:17` (`Render`) → probe + rasterizer;
   - traced passes: `src/Shadows/TraceScene.cs:54` (`Build`), then the pass's `Render`.
4. Save: `src/Shadows/ShadowCaptureCommand.cs:294` (`Save`) or the pass's writer; JSON via `src/Common/CaptureIO.cs:76` (`SaveJson`).

## If you change this

- **Hits:** every capture command's prompts and output names
- **Does not hit:** the live views

## Surfaces

| Surface | Role |
|---|---|
| people | run the command or click the capture button |

## See

- Objects: [capture-io](../objects/output/capture-io.md), [capture-probe](../objects/depth/capture-probe.md), [flat-capture](../objects/flat-id/flat-capture.md), [trace-scene](../objects/traced/trace-scene.md)
