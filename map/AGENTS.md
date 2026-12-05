# ImgTools edit map

Catalog of the plug-in's parts. The source in `src/` is the truth; cards cite it and never restate it.

## Names that collide

| You read | It means |
|---|---|
| `src/ClownID/` | Clown ID **and** Material ID (both are flat-colour ID passes) |
| `ClownIdConduit` | draws Clown ID, and Material ID when built with `byMaterial: true` |
| `src/Shadows/` | every ray-traced pass: Shadows, AO, Normals, plus the options window and live traced views |
| `ShadowCaptureCommand.cs` | also holds `AOCaptureCommand` and `TraceCapture` (save + JSON helpers) |
| `ShadowBvh` | the BVH every traced pass uses, not only shadows |
| `DepthConduit` / `ZDepthConduit` | the Z Depth view **and** the probe every capture uses to learn the exact camera |
| `src/Common/Depth*.cs` | camera, mesh collection and probe shared by Z Depth and the traced passes |
| "pass view" | a display mode toggled by a toolbar button (`ClownID`, `MaterialID`, `ZDepth`, `ShadowView`, `AOView`, `NormalView`, and `ClayView`, which is a look, not a pass) |

## Clusters

| Cluster | Holds | Index |
|---|---|---|
| plugin | load, display modes, toolbar, options window, saved settings | [objects/plugin](objects/plugin/_index.md) |
| flat-id | Clown ID, Material ID, material resolution, flat capture | [objects/flat-id](objects/flat-id/_index.md) |
| depth | Z Depth view, CPU depth raster, capture probe | [objects/depth](objects/depth/_index.md) |
| traced | trace scene, BVH, shadows, AO, normals, denoise, lights, live views | [objects/traced](objects/traced/_index.md) |
| output | output paths, JSON sidecars, image writers | [objects/output](objects/output/_index.md) |
| clay | the Clay view (global matcap look) | [objects/clay](objects/clay/_index.md) |
| package | build, Yak package, plug-in identity | [objects/package](objects/package/_index.md) |

Movements: [processes/](processes/_index.md). Before a change: [effects/CONTEXT.md](effects/CONTEXT.md).
How to read a card: [CONTEXT.md](CONTEXT.md).
