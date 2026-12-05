---
type: object
cluster: plugin
universe: live
status: verified
entity: src/Common/PassDisplayMode.cs
description: the six pass display modes and the shared view toggle
verified: 2026-12-05
commit: 3032233
---

# Pass display modes

Each live pass is a Rhino display mode ("Clown ID", "Material ID", "Z Depth", "Shadows", "Ambient Occlusion", "Normals"); `PassDisplayMode` creates them and toggles a viewport between them.

## Why this shape

Display modes are copies of Shaded so Rhino keeps building render meshes, with everything but surfaces switched off; the conduit then replaces the drawing. The toggle keeps one per-viewport memory of the last *ordinary* mode, so stepping pass → pass → off returns to Shaded/Rendered rather than the previous pass (fixed in 1.6.1).

## Shape

- Create or repair a mode: `src/Common/PassDisplayMode.cs:13` (`Ensure(name, fill)`)
- Which modes count as passes: `src/Common/PassDisplayMode.cs:64` (`PassNames`), `:71` (`IsPass`)
- Shared toggle and the ordinary-mode memory: `src/Common/PassDisplayMode.cs:61` (`_ordinary`), `:79` (`Toggle`)
- Mode names: `ClownDisplayMode.Name` `src/ClownID/ClownDisplayMode.cs:9`, `MaterialIdDisplayMode.Name` `src/ClownID/MaterialIdCommands.cs:18`, `ZDepthDisplayMode.Name` `src/ZDepth/ZDepthDisplayMode.cs:9`, `TraceDisplayModes` `src/Shadows/TraceViewCommands.cs:13-15`

## Connected to

- **owned-by:** [plugin-load](plugin-load.md) (calls `Ensure` at startup)
- **joins:** every view command (`ClownID`, `MaterialID`, `ZDepth`, `ShadowView`, `AOView`, `NormalView`)
- **looks-like-but-is-not:** the conduits; the mode only selects *which* conduit draws

## If you change this

- **Hits:** all six view buttons (toggle behaviour); a new pass must be added to `PassNames` or switching off from it will return to the pass before it; renaming a mode creates a new mode on users' machines ([plugin-identity](../package/plugin-identity.md))
- **Does not hit:** captures (they set the mode for one ViewCapture and restore it themselves); the toolbar

## Surfaces

| Surface | Role |
|---|---|
| Rhino display-mode list | stores the modes by name and id, per user |
| toolbar view buttons | call the toggle |

## See

- Source: [`src/Common/PassDisplayMode.cs`](../../../src/Common/PassDisplayMode.cs)
