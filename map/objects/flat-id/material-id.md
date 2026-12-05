---
type: object
cluster: flat-id
universe: live
status: verified
entity: src/ClownID/MaterialIdCommands.cs
description: one flat colour per Rhino material: view and capture
verified: 2026-12-05
commit: 3032233
---

# Material ID

Material ID is Clown ID keyed by the Rhino material an object shows instead of the object: `MaterialID` view and `MaterialIDCapture` (PNG + JSON colour → material key).

## Why this shape

It reuses the Clown ID conduit and capture so both passes stay identical in look and edge snapping; only the key and the JSON differ. Objects without a material are mid grey (`ClownColors.ForMaterial`), the background black.

## Shape

- Display mode: `src/ClownID/MaterialIdCommands.cs:16` (`MaterialIdDisplayMode`, name `:18`)
- Toggle: `src/ClownID/MaterialIdCommands.cs:29` (`MaterialID`); capture `:54` (`MaterialIDCapture`), `:94` (`Capture`), JSON `:144`
- Conduit in material mode: `src/ClownID/ClownIdConduit.cs:30` (`byMaterial`), created at `src/ImgToolsPlugin.cs:68`
- Default-material grey: `src/ClownID/ClownColors.cs:34` (`ForMaterial`)

## Connected to

- **owns:** the "Material ID" display mode
- **joins:** [material-keys](material-keys.md) (the key), [flat-capture](flat-capture.md)
- **looks-like-but-is-not:** [clown-id](clown-id.md)

## If you change this

- **Hits:** the colour of every material if [material-keys](material-keys.md) changes how keys are made
- **Does not hit:** Clown ID colours; Rhino's own material display

## Surfaces

| Surface | Role |
|---|---|
| `_materialid.json` | colour → material name, id, objects, pixels |

## See

- Source: [`src/ClownID/MaterialIdCommands.cs`](../../../src/ClownID/MaterialIdCommands.cs)
