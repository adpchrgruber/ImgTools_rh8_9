---
type: object
cluster: clay
universe: live
status: verified
entity: src/Clay/ClayView.cs
description: ClayView, a global clay look; Fast (Rhino-lit) or Matcap; grey, terracotta or custom image
verified: 2026-12-05
commit: a1a1f54
---

# Clay view

`ClayView` switches a viewport to the "Clay" display mode: every object shaded with a clay matcap (an image of a lit sphere, looked up by each surface's camera-space direction), whatever its material — a global look like Rhino's old Emap that assigns nothing to the objects.

## Why this shape

Two qualities, one look at a time (`ClaySettings.Quality`):

- **Fast** (default): `DrawMeshShaded` with a matte clay-coloured `DisplayMaterial` (the clay's lit-side colour) under the Clay mode's own Rhino lighting. Rhino caches these meshes on the graphics card: 44 fps on the 300-object, 2.4 M-triangle test scene (Shaded 39).
- **Matcap**: per-vertex colours from the matcap on mesh copies (never the document's own), drawn unlit with `DrawMeshFalseColors`; recomputed when the camera, texture or object changes. `DrawMeshFalseColors` re-sends every colour each frame: 5.7 fps on the same scene. Colours come from a ready-made table, because creating a `System.Drawing.Color` per vertex costs ~0.6 µs on Rhino for Mac (800 ms for 1.3 M vertices).

Dead ends (Rhino 9, 2026-12-05), so nobody repeats them: a bare `DisplayMaterial` environment texture draws black; one built from a `Material` with Reflectivity 1 draws fast but as chrome reflections mixed with Rhino's own environment; a display mode's custom material leaves meshes and SubDs in layer colours; `DrawMeshShaded` ignores vertex colours; a matcap via texture coordinates with `LightingSchema.None` drew once, then dark for new materials (textures load asynchronously, brightness unexplained). Switching automatically to Fast while navigating (`IsDynamicDisplay`) worked, but the change of look was distracting; dropped for the explicit Quality option.

## Connected to

- **owns:** the "Clay" display mode
- **owned-by:** [plugin-load](../plugin/plugin-load.md) (creates the conduit)
- **joins:** the Clay Options button and [options-window](../plugin/options-window.md) (both set the same `ClaySettings`), [pass-display-modes](../plugin/pass-display-modes.md) (`PassNames` includes Clay), [toolbar](../plugin/toolbar.md)
- **looks-like-but-is-not:** a pass; nothing captures it except Capture All's `_view.png` when the viewport is in Clay

## If you change this

- **Hits:** the Clay view only (both qualities share the mesh copies and `ClaySettings`); the matcap maths must stay in step with `docs/clay-grey.png` / `docs/clay-terracotta.png` if those are regenerated
- **Does not hit:** captures; objects' materials; the other views

## Surfaces

| Surface | Role |
|---|---|
| people | Clay View button; Clay Options button (quick prompt); right-click Clay View for the full options window |
| Rhino display-mode list | stores "Clay" |

## See

- Source: [`src/Clay/ClayView.cs`](../../../src/Clay/ClayView.cs)
