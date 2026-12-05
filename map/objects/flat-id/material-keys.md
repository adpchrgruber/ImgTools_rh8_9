---
type: object
cluster: flat-id
universe: live
status: verified
entity: src/ClownID/MaterialKeys.cs
description: which material an object shows and its stable key
verified: 2026-12-05
commit: 3032233
---

# Material resolution

`MaterialKeys.Resolve` answers "which material does this object (or block part) show, and what is its stable key" for Material ID.

## Why this shape

Rhino resolves materials from the object, its layer, or a block's parent; block parts set to *by parent* take the instance's material, so two instances of one block can differ. Keys follow the Materials panel: a render material that exists in the document keys by its id. Plain (legacy) materials assigned per object are copied by Rhino once per object, and a layer's plain material is handed out as a temporary render-material wrapper with a new id on every call — so those fall back to `RenderMaterialInstanceId`, then a hash of the name. Without this, 50 "Wood" objects became 50 colours.

## Shape

- `MaterialRef` (key + name): `src/ClownID/MaterialKeys.cs:11`
- Resolve (object / layer / parent): `src/ClownID/MaterialKeys.cs:41`
- Only trust render materials in the document: `src/ClownID/MaterialKeys.cs:68` (`InDocument`)
- Legacy fallback and name key: `src/ClownID/MaterialKeys.cs:78` (`Legacy`), `:92` (`NameKey`)
- Block traversal: `src/ClownID/MaterialKeys.cs:99` (`Leaves`)

## Connected to

- **owned-by:** [material-id](material-id.md)
- **joins:** `ClownIdConduit.CollectRenderMeshes` (live view) and `MaterialIdCaptureCommand.Capture` (palette) — both must resolve identically or capture edges snap to the wrong palette

## If you change this

- **Hits:** Material ID colours in view and capture; the JSON `id` field
- **Does not hit:** Clown ID; the traced passes

## Surfaces

| Surface | Role |
|---|---|
| Rhino material tables | read only |

## See

- Source: [`src/ClownID/MaterialKeys.cs`](../../../src/ClownID/MaterialKeys.cs)
