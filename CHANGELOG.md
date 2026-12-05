# Changelog

## 1.8.0-beta — 2026-12-05

- **Fast Clay view.** New *Quality* option for Clay: **Fast** (the default) draws a matte clay
  material with Rhino's own lighting from cached meshes, as fast as Shaded (44 fps on the
  300-object test scene, against 5.7 for the matcap); **Matcap** keeps the exact matcap and
  custom images. In Clay Options and the options window. One look at a time, never switched
  automatically.

## 1.7.1-beta — 2026-12-05

- **Clay Options button** next to Clay View (`ClayOptions`): a quick prompt to switch between grey
  and terracotta clay, choose a matcap image, or save the clay texture as a PNG; the view updates
  at once.
- **New Clay View icon** in the same three-shape motif as the other passes, shaded in clay.

## 1.7.0-beta — 2026-12-05

- **Clay view.** `ClayView` and a toolbar button shade every object with a clay matcap, a
  global look like Emap that assigns nothing to the objects. Grey (default) or terracotta clay,
  or any matcap image; *Save texture…* writes the clay as a 512 × 512 PNG. Options in the
  options window (right-click Clay View).
- **Capture All size like ViewCaptureToFile.** `Scale` multiplies width and height,
  `LockAspectRatio` keeps the viewport's proportions, `ViewportSize` resets; the prompt shows the
  final size. Scale and the lock are in the options window too and are remembered.

## 1.6.1-beta — 2026-12-03

- **Fix: stepping through the pass views.** Clicking from one view button to the next and then
  switching off returned to the previous pass instead of the normal view. All six pass views
  now share one memory of the viewport's last ordinary display mode: another pass button
  switches straight over, the active one switches back to Shaded/Rendered/… .

## 1.6.0-beta — 2026-12-03

- **Material ID pass.** `MaterialID` (live display mode) and `MaterialIDCapture`: like Clown ID,
  but one flat colour per Rhino material, so every object in the same material shares a colour.
  Materials resolve from object, layer or block parent and are keyed by render material (plain
  per-object copies grouped by name); no material = mid grey. JSON colour → material key.
  Toolbar buttons next to Clown ID; included in Capture All (`_materialid.png`).

## 1.5.1-beta — 2026-11-26

- **JSON files can be switched off.** *Write a JSON file next to each image* in the options
  window (and `Json` in `CaptureAll`) turns off the JSON next to every capture and Capture
  All's `_passes.json`. On by default.

## 1.5.0-beta — 2026-11-26

- **Capture All.** One command and toolbar button saves the view as it looks plus Clown ID,
  Z Depth, shadows, AO and normals at once, same size and camera, with matching file names and
  a `_passes.json` listing them. Shadows, AO and normals share one scene preparation. Pick the
  passes in its options or in the options window.
- **AO looks as before again.** Back to 64 rays without smoothing by default: the denoised
  version was faster but flatter. Denoising stays as an option (now gentler: two passes); the
  live AO view uses it only for its quick first image.
- Z Depth's file format is now remembered between sessions.

## 1.4.0-beta — 2026-11-26

- **Faster ambient occlusion.** Edge-aware denoising (on by default) smooths the grain across
  each surface while keeping edges and creases sharp, so 16 rays (the new default) look like
  64: about 5× faster. On a 300-object, 2.4-million-triangle scene at 1920×1080: 17.7 s → 3.5 s.
  `Denoise` option in AOCapture and the options window; the live AO view uses it too.
- **Faster scene preparation.** The ray-tracing BVH builds on all cores (3.6 s → 1.3 s on that scene).
- Test scene `docs/test-scene-300.3dm`: 100 meshes, 100 NURBS, 100 SubDs.

## 1.3.0-beta — 2026-11-26

- **Normal pass.** `NormalCapture` saves each visible point's smooth surface normal as colour,
  in camera space (OpenGL green-up or DirectX green-down) or world space, as an 8-bit or
  16-bit RGB PNG or a float EXR (R, G, B = normal, A = coverage). `NormalView` and a toolbar
  button show it live; its options are in the options window (right-click Normal View).

## 1.2.0-beta — 2026-11-26

- **Live Ambient Occlusion view.** `AOView` and an **AO View** toolbar button switch a viewport
  to the new *Ambient Occlusion* display mode, traced live like the Shadows view.
- **Options window.** Right-click the Shadow View or AO View button (or run `ImgToolsOptions`)
  for every Shadows and AO option: light, cast/form, softness, rays, colours, AO radius,
  anti-aliasing. Changes show at once in the live views and are used by the captures.
  AOCapture's options are now remembered too; the AO radius is saved with the document.
- **Faster tracing.** Packed BVH, nearest-first traversal and adaptive soft-shadow sampling:
  soft shadows about 2× faster, AO about 12% faster, same images.
- **Fix:** the live views showed nothing on Rhino 8 for Mac (its viewport draws bitmaps from
  their bottom edge).

## 1.1.0-beta — 2026-11-26

- **Live Shadows view.** `ShadowView` (and a toolbar button) switches a viewport to the new
  *Shadows* display mode, which shows the shadow pass live. It is traced in the background
  with the same code and options as `ShadowCapture`: a quick image while you orbit, then
  full resolution when the camera stops. It updates when the model, sun, lights or options
  change.
- `ShadowCapture` options are now remembered between Rhino sessions and shared with the view.

## 1.0.0-beta — 2026-11-26

First beta of **ImgTools**, which replaces the separate **ClownID** (0.9.3-beta) and **ZDepth**
(0.9.1-beta) packages.

- **One package** with the Clown ID and Z Depth passes, unchanged: `ClownID`,
  `ClownIDCapture`, `ZDepth`, `ZDepthCapture`, `ZDepthRange`. One **ImgTools** toolbar.
- **New: `ShadowCapture`**, the raw shadows of the sun and/or the document's lights as a
  greyscale mask, ray traced on the CPU so it is exact at any size. Hard shadows, or soft ones
  with `Softness` (the light's size in degrees) for penumbras that blur with distance. Respects
  *Casts/Receives shadows*, clipping planes, spot cones, and casters outside the frame.
- **New: `AOCapture`**, an ambient occlusion pass with an adjustable radius and smooth falloff.
- Uninstall ClownID and ZDepth before installing ImgTools: the command names are the same.
- Tested on Rhino 9 for Mac.

## Earlier

For the history of the Clown ID and Z Depth passes, see the changelogs of
[ClownID](https://github.com/adpchrgruber/ClownID_Rh8) and
[ZDepth](https://github.com/adpchrgruber/ZDepth_Rh8_Mac).
