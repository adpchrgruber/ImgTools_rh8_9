---
type: object
cluster: plugin
universe: live
status: verified
entity: src/Shadows/OptionsDialog.cs
description: ImgToolsOptions: Shadows, AO, Normals, Clay, Capture All, JSON switch
verified: 2026-12-05
commit: a1a1f54
---

# Options window

`ImgToolsOptions` opens one floating Eto window holding every option of the traced passes, the Clay texture (choose an image, save the clay as PNG), the Capture All selection, scale and aspect lock, and the JSON switch; right-click on a View button, Clay View or Capture All opens it.

## Why this shape

Each control writes its setting immediately and redraws, so the live views update while you adjust and the captures use the same values (what you see is what you save). One instance at a time (`_open`). The window has no Owner: assigning `RhinoEtoApp.MainWindow` fails to compile against the Eto version referenced.

## Shape

- Command: `src/Shadows/OptionsDialog.cs:12` (`ImgToolsOptionsCommand`)
- Single instance: `src/Shadows/OptionsDialog.cs:35` (`ShowFor`)
- Capture All scale + aspect lock: `src/Shadows/OptionsDialog.cs:121`; Clay section `:126` (quality `:155`)
- Control helpers that save + redraw: `src/Shadows/OptionsDialog.cs:264` (`Drop`), `:280` (`Stepper`)

## Connected to

- **joins:** [saved-settings](saved-settings.md) (reads/writes every key), [capture-io](../output/capture-io.md) (`WriteJson`)
- **looks-like-but-is-not:** the capture commands' own command-line options, which set the same settings

## If you change this

- **Hits:** nothing directly; it only edits [saved-settings](saved-settings.md). Adding a setting means a control here and an option in its capture command
- **Does not hit:** Clown ID, Material ID and Z Depth (no options here; Z Depth uses `ZDepthRange`)

## Surfaces

| Surface | Role |
|---|---|
| people | edits options |
| toolbar | right-click on Shadow/AO/Normal View and Capture All |

## See

- Source: [`src/Shadows/OptionsDialog.cs`](../../../src/Shadows/OptionsDialog.cs)
