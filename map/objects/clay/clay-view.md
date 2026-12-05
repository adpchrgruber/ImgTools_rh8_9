---
type: object
cluster: clay
universe: live
status: verified
entity: src/Clay/ClayView.cs
description: ClayView, a global clay matcap look; grey, terracotta or custom image
verified: 2026-12-05
commit: c5bb4ae
---

# Clay view

`ClayView` switches a viewport to the "Clay" display mode: every object shaded with a clay matcap (an image of a lit sphere, looked up by each surface's camera-space direction), whatever its material — a global look like Rhino's old Emap that assigns nothing to the objects.

## Why this shape

Two GPU routes were tried and dropped (2026-12-05, Rhino 9): a `DisplayMaterial` environment texture draws black, and a display mode's custom material with an Emap texture leaves meshes and SubDs in their layer colours. So the conduit shades on the CPU like the Z Depth view: per-vertex colours on mesh copies (never the document's render meshes), recomputed only when the camera, the texture or the object changes, drawn unlit with `DrawMeshFalseColors`. Colours come from a ready-made table: creating a `System.Drawing.Color` per vertex costs ~0.6 µs on Rhino for Mac and made orbiting 2.4 M triangles take ~2 s; with the table it is ~0.2 s. The grey and terracotta clays are generated in code (same maths as the PNGs in `docs/`), so no texture file ships.

## Shape

- Options: `src/Clay/ClayView.cs:17` (`ClaySettings`): `Clay.Texture` (Grey / Terracotta / Custom), `Clay.CustomPath`
- Matcap: `src/Clay/ClayView.cs:45` (`ClayTexture`), 512² colour table `:52` (`_table`), cache per setting `:64` (`Current`), lookup `:81` (`Sample`), generator `:94` (`Shade`), PNG for *Save texture…* `:90` (`Rgb`), custom image `:147` (`Load`, falls back to grey)
- Display mode "Clay", light grey background: `src/Clay/ClayView.cs:181` (`ClayDisplayMode`)
- Conduit: `src/Clay/ClayView.cs:197` (`ClayConduit`), draw `:249` (`PostDrawObjects`), re-shade `:284`, mesh copies per object and block occurrence `:309` (`Collect`)
- Toggle: `src/Clay/ClayView.cs:376` (`ClayView`), through [pass-display-modes](../plugin/pass-display-modes.md)
- Quick options prompt (Clay Options button): `src/Clay/ClayView.cs:401` (`ClayOptions`): Texture, ChooseImage, SaveTexture; redraws at once

## Connected to

- **owns:** the "Clay" display mode
- **owned-by:** [plugin-load](../plugin/plugin-load.md) (creates the conduit)
- **joins:** the Clay Options button and [options-window](../plugin/options-window.md) (both set the same `ClaySettings`), [pass-display-modes](../plugin/pass-display-modes.md) (`PassNames` includes Clay), [toolbar](../plugin/toolbar.md)
- **looks-like-but-is-not:** a pass; nothing captures it except Capture All's `_view.png` when the viewport is in Clay

## If you change this

- **Hits:** the Clay view only; the matcap maths must stay in step with `docs/clay-grey.png` / `docs/clay-terracotta.png` if those are regenerated
- **Does not hit:** captures; objects' materials; the other views

## Surfaces

| Surface | Role |
|---|---|
| people | Clay View button; Clay Options button (quick prompt); right-click Clay View for the full options window |
| Rhino display-mode list | stores "Clay" |

## See

- Source: [`src/Clay/ClayView.cs`](../../../src/Clay/ClayView.cs)
