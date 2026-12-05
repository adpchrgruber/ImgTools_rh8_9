---
type: process
status: verified
description: every pass at once from one camera, with one shared trace scene
verified: 2026-12-05
commit: 3032233
consumes:
  - ../objects/output/capture-io.md
  - ../objects/traced/trace-scene.md
produces:
  - ../objects/output/image-writers.md
---

# Capture All

`CaptureAll` saves the view as it looks plus every selected pass at the same size and camera, with matching names and a `_passes.json` list.

## Input → Movement → Output

Input: the active view, the selection of passes (`All.<pass>` settings), one size and one set name. Movement: each pass's static `Capture` runs in a fixed order; Shadows, AO and Normals share one `TraceScene`. Output: `<name>_view.png`, `_clownid`, `_materialid`, `_zdepth`, `_shadows`, `_ao`, `_normal` and `<name>_passes.json`.

## Why this shape

Building the trace scene once is most of the saving on heavy scenes (BVH build ~1 s for 2.4 M triangles). A failing pass is reported and skipped; the others still save.

## Steps

1. Options and size: `src/CaptureAllCommand.cs:43` (`RunCommand`).
2. Set name: `src/CaptureAllCommand.cs:105` (`PathFor`).
3. View as it looks: `src/CaptureAllCommand.cs:192` (`SaveView`).
4. Flat passes and Z Depth: `src/CaptureAllCommand.cs:127-140`.
5. One trace scene for the traced passes: `src/CaptureAllCommand.cs:148`; Shadows / AO / Normals `:156-168`.
6. List of files: `src/CaptureAllCommand.cs:214` (`Manifest`), written only when the JSON switch is on.

## If you change this

- **Hits:** adding a pass means a `CaptureAllSettings` property, an option, a checkbox in the [options window](../objects/plugin/options-window.md) and a block here
- **Does not hit:** the passes' own behaviour

## Surfaces

| Surface | Role |
|---|---|
| people | Capture All button; right-click for options |

## See

- Objects: [capture-io](../objects/output/capture-io.md), [trace-scene](../objects/traced/trace-scene.md), [saved-settings](../objects/plugin/saved-settings.md)
- Source: [`src/CaptureAllCommand.cs`](../../src/CaptureAllCommand.cs)
