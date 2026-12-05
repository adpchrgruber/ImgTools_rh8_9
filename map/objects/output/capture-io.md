---
type: object
cluster: output
universe: live
status: verified
entity: src/Common/CaptureIO.cs
description: output paths, the JSON switch and sidecar writing
verified: 2026-12-05
commit: a8f1d10
---

# Capture output and JSON

`CaptureIO` asks where to save (dialog or command line), writes the JSON sidecar when the switch is on, and formats JSON values.

## Why this shape

One naming rule for every capture — `<document>_<view>_<suffix>.<ext>` next to the document — keeps passes of one view together. JSON sidecars are optional (`WriteJson`, since 1.5.1); every capture and Capture All's `_passes.json` honour the switch.

## Shape

- Output path: `src/Common/CaptureIO.cs:21` (`GetOutputPath`)
- JSON switch and writer: `src/Common/CaptureIO.cs:71` (`WriteJson`), `:76` (`SaveJson`)
- JSON value helpers: `src/Common/CaptureIO.cs:85-91`
- Traced passes' save + JSON head/camera: `src/Shadows/ShadowCaptureCommand.cs:281` (`TraceCapture`)

## Connected to

- **joins:** every capture command, [capture-all](../../processes/capture-all.md)
- **looks-like-but-is-not:** [image-writers](image-writers.md) (pixels, not paths)

## If you change this

- **Hits:** every capture's file name and JSON; the suffixes (`_clownid`, `_materialid`, `_zdepth`, `_shadows`, `_ao`, `_normal`, `_view`, `_passes`) are relied on by Capture All
- **Does not hit:** the live views

## Surfaces

| Surface | Role |
|---|---|
| people / compositing | read the files |

## See

- Source: [`src/Common/CaptureIO.cs`](../../../src/Common/CaptureIO.cs)
