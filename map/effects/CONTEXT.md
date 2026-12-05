# Change-impact index

Catalog only: "changing X, open these cards". The cards hold the Hits / Does not hit. If this
index and a card disagree, fix the card.

## Inside the repo

| If you are changing | Open |
|---|---|
| how a pass looks (colours, encoding, background) | the pass card ([clown-id](../objects/flat-id/clown-id.md), [material-id](../objects/flat-id/material-id.md), [zdepth-view](../objects/depth/zdepth-view.md), [shadow-pass](../objects/traced/shadow-pass.md), [ao-pass](../objects/traced/ao-pass.md), [normal-pass](../objects/traced/normal-pass.md)), then [live-trace-view](../objects/traced/live-trace-view.md) for traced passes |
| an option of a pass | [saved-settings](../objects/plugin/saved-settings.md), [options-window](../objects/plugin/options-window.md), the pass card, [live-trace-view](../objects/traced/live-trace-view.md) (its key) |
| which material an object counts as | [material-keys](../objects/flat-id/material-keys.md), [material-id](../objects/flat-id/material-id.md) |
| edge snapping of ID masks | [flat-capture](../objects/flat-id/flat-capture.md) |
| capture framing / alignment with renders | [capture-probe](../objects/depth/capture-probe.md), [depth-raster](../objects/depth/depth-raster.md) (`DepthCamera`), [trace-scene](../objects/traced/trace-scene.md) |
| ray-tracing speed or correctness | [bvh](../objects/traced/bvh.md), [trace-scene](../objects/traced/trace-scene.md), then benchmark with [test-in-rhino](../processes/test-in-rhino.md) |
| AO grain / smoothing | [ao-pass](../objects/traced/ao-pass.md), [denoise](../objects/traced/denoise.md) |
| lights for shadows | [shadow-lights](../objects/traced/shadow-lights.md), [shadow-pass](../objects/traced/shadow-pass.md) |
| a live traced view not updating | [live-trace-view](../objects/traced/live-trace-view.md), [live-trace-refresh](../processes/live-trace-refresh.md) |
| view buttons / switching between passes | [pass-display-modes](../objects/plugin/pass-display-modes.md), [toggle-pass-view](../processes/toggle-pass-view.md) |
| adding a new pass | [pass-display-modes](../objects/plugin/pass-display-modes.md) (`PassNames`), [plugin-load](../objects/plugin/plugin-load.md), [capture-all](../processes/capture-all.md), [toolbar](../objects/plugin/toolbar.md), [options-window](../objects/plugin/options-window.md) |
| file names, JSON sidecars | [capture-io](../objects/output/capture-io.md), [capture-all](../processes/capture-all.md) |
| PNG / EXR output | [image-writers](../objects/output/image-writers.md) |
| the Clay view, its matcaps or custom images | [clay-view](../objects/clay/clay-view.md), [options-window](../objects/plugin/options-window.md) |
| Capture All's size (scale, aspect lock) | [capture-all](../processes/capture-all.md), [saved-settings](../objects/plugin/saved-settings.md) |
| a toolbar button or icon | [toolbar](../objects/plugin/toolbar.md), [regenerate-toolbar](../processes/regenerate-toolbar.md) |
| the version or the package | [build-and-package](../objects/package/build-and-package.md), [release](../processes/release.md) |

## Outside pointing in

These break silently: nothing in the repo refers to them. Owner confirmed (2026-12-05) there are no
other consumers (no ComfyUI workflows or compositing templates depend on pass names or files).

| Outside | Depends on | Card |
|---|---|---|
| Rhino plug-in registry (every user) | plug-in GUID | [plugin-identity](../objects/package/plugin-identity.md) |
| Rhino display-mode list (every user) | the seven display-mode names (six passes + Clay) | [pass-display-modes](../objects/plugin/pass-display-modes.md) |
| Rhino toolbar layout (every user) | toolbar and button GUIDs | [toolbar](../objects/plugin/toolbar.md) |
| Rhino plug-in settings / `.3dm` files | settings keys, `ZDepth` and `ImgTools.AO` sections | [saved-settings](../objects/plugin/saved-settings.md) |
| Rhino package server | package name `ImgTools`, version | [build-and-package](../objects/package/build-and-package.md) |
| GitHub `adpchrgruber/ImgTools_rh8_9` | repo URL in csproj, AssemblyInfo, CITATION | [plugin-identity](../objects/package/plugin-identity.md) |
