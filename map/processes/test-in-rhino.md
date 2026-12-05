---
type: process
status: verified
description: load the new build in isolation through the Rhino MCP
verified: 2026-12-05
commit: 3032233
consumes:
  - ../objects/plugin/plugin-load.md
produces: []
---

# Test in a running Rhino

A changed build is tested inside a running Rhino without restarting it: the new `ImgTools.rhp` is loaded into a separate, unloadable .NET context through the Rhino MCP and its classes are called directly.

## Input → Movement → Output

Input: `bin/Release/net7.0/ImgTools.rhp`, a running Rhino (8 or 9) with a test scene. Movement: a C# script run by the Rhino MCP loads the assembly into an `AssemblyLoadContext`, sets up what the pass needs and calls it. Output: images and timings in a scratch folder, compared with expectations.

## Why this shape

Rhino on Mac runs every document in one process, so a plug-in already loaded cannot be replaced without restarting Rhino. The isolated load avoids that, but commands and toolbar are not registered there: command-line prompts and dialogs still need a test with the installed package.

## Steps

1. Build: `dotnet build -c Release`.
2. Open a scene: `docs/test-scene.3dm` (small) or `docs/test-scene-300.3dm` (300 objects, 2.4 M triangles); set the sun and a fixed Perspective camera.
3. In `run_csharp`: `new AssemblyLoadContext(name, true)`, `LoadFromStream(File.ReadAllBytes(<rhp>))`.
4. For captures and traced passes: create an uninitialized `ImgToolsPlugin` (`RuntimeHelpers.GetUninitializedObject`), set `Instance`, create a `ZDepthConduit` for the probe, set `DepthConduit`, enable it; then call the static `Capture` / `Render` methods by reflection.
5. For live views: create the conduit (`ClownIdConduit`, `TracePreviewConduit`) with its display mode id, enable it, switch the viewport's mode, `RhinoApp.Wait()`, capture the view. Disable the conduit and restore the mode afterwards.
6. Settings writes go to the real ImgTools settings (same plug-in GUID): put back any value you change.
7. Benchmarks: alternate old and new builds in the same session; one-off timings are noisy.

## If you change this

- **Hits:** nothing in the repo; it is how changes are checked
- **Does not hit:** the plug-in's code or the installed package; the isolated copy is discarded when Rhino quits

## Surfaces

| Surface | Role |
|---|---|
| Rhino MCP (`run_csharp`, `open_doc`, `list_slots`) | runs the scripts |
| owner | restarts Rhino when an installed version must be tested |

## See

- Objects: [plugin-load](../objects/plugin/plugin-load.md), [capture-probe](../objects/depth/capture-probe.md)
- Scenes: [`docs/test-scene-300.3dm`](../../docs/test-scene-300.3dm)
