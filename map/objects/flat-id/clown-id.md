---
type: object
cluster: flat-id
universe: live
status: verified
entity: src/ClownID/ClownIdCommand.cs
description: one flat colour per object: view and capture
verified: 2026-12-05
commit: 3032233
---

# Clown ID

Clown ID draws every object in one flat, unlit colour hashed from its id: the `ClownID` view and `ClownIDCapture` (PNG + JSON colour → object key).

## Why this shape

The colour is a hash of the object id (`ClownColors.For`), so an object keeps its colour across sessions and files without storing anything. Drawing replaces Rhino's own object drawing in `PostDrawObjects` (in `PreDrawObject` the pipeline keeps the first material for every object) and caches meshes per object serial: re-fetching them each frame made orbiting ~9× slower.

## Shape

- Toggle command: `src/ClownID/ClownIdCommand.cs:20` (`ClownID`)
- Colour hash, dark colours lifted off the black background: `src/ClownID/ClownColors.cs:15` (`For`), `:27`
- Conduit (shared with Material ID): `src/ClownID/ClownIdConduit.cs:16`, mesh collection `:147` (`CollectRenderMeshes`)
- Capture: `src/ClownID/ClownIdCaptureCommand.cs:61` (`Capture`) → [flat-capture](flat-capture.md); JSON `:193` (`BuildJson`)

## Connected to

- **owns:** the "Clown ID" display mode
- **joins:** [flat-capture](flat-capture.md), [pass-display-modes](../plugin/pass-display-modes.md)
- **looks-like-but-is-not:** [material-id](material-id.md): same conduit class with `byMaterial: true`, different colour key

## If you change this

- **Hits:** every object's colour if `ClownColors.For` changes (old JSON keys stop matching); [material-id](material-id.md) if the shared conduit changes
- **Does not hit:** Z Depth and the traced passes

## Surfaces

| Surface | Role |
|---|---|
| people | pick a colour in Photoshop/Affinity for a selection |
| `_clownid.json` | colour → object id, name, layer, pixels |

## See

- Source: [`src/ClownID/ClownIdCommand.cs`](../../../src/ClownID/ClownIdCommand.cs)
