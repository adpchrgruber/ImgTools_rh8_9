---
type: object
cluster: flat-id
universe: live
status: verified
entity: src/ClownID/ClownIdCaptureCommand.cs
description: render in a flat mode, snap edges to the palette, save PNG
verified: 2026-12-05
commit: a8f1d10
---

# Flat-colour capture

`CaptureFlat` renders the view in a flat-colour display mode at any size, snaps every anti-aliased edge pixel to one of the palette colours it borders, and saves the PNG; Clown ID and Material ID both use it.

## Why this shape

Display captures are anti-aliased; a mask needs every pixel to be exactly one key colour. Snapping takes the closest *neighbouring* palette colour (within 2 px) so an edge can only become one of the objects it touches, falling back to the closest palette colour. Pixels are read through Eto because Rhino's Mac System.Drawing cannot LockBits.

## Shape

- `src/ClownID/ClownIdCaptureCommand.cs:101` (`CaptureFlat`): switches mode, `ViewCapture` without grid/axes, restores mode
- Snap: `src/ClownID/ClownMask.cs:15` (`Snap`), neighbour radius `:36`
- Pixel IO via Eto: `src/ClownID/ClownIdCaptureCommand.cs:162`, `:179`

## Connected to

- **owned-by:** [clown-id](clown-id.md), [material-id](material-id.md)
- **joins:** [capture-io](../output/capture-io.md) (JSON)
- **looks-like-but-is-not:** [image-writers](../output/image-writers.md); this path saves through Eto, not the custom PNG writer

## If you change this

- **Hits:** both flat passes' PNGs and their `pixels` / `snappedEdgePixels` counts
- **Does not hit:** the traced passes and Z Depth (CPU-rendered, no snapping)

## Surfaces

| Surface | Role |
|---|---|
| Rhino ViewCapture | renders the pass |

## See

- Source: [`src/ClownID/ClownIdCaptureCommand.cs`](../../../src/ClownID/ClownIdCaptureCommand.cs)
