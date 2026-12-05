---
type: object
cluster: plugin
universe: live
status: verified
entity: src/ImgToolsPlugin.cs
description: loads at Rhino start, creates the display modes and conduits
verified: 2026-12-05
commit: 3032233
---

# Plug-in load

`ImgToolsPlugin` loads with Rhino, makes sure every pass display mode exists and switches on one display conduit per live view.

## Why this shape

A display mode selected without its conduit draws a plain Shaded copy, so the plug-in loads at startup (`LoadTime => AtStartup`) rather than on first command. Conduits are created once and stay enabled; each one checks per frame whether its mode is active.

## Shape

- Load at startup: `src/ImgToolsPlugin.cs:39` (`LoadTime`)
- Ensures modes, then creates conduits: `src/ImgToolsPlugin.cs:41` (`OnLoad`), Clown `:65`, Material `:68`, Shadows/AO/Normals `:69-71`, Z Depth `:73`
- Z Depth cache invalidation events: `src/ImgToolsPlugin.cs:74-78`
- Conduits are exposed as properties (`ClownConduit`, `MaterialConduit`, `DepthConduit`, `ShadowConduit`, `AoConduit`, `NormalConduit`); `DepthConduit` doubles as the [capture probe](../depth/capture-probe.md)

## Connected to

- **owns:** the conduit instances
- **joins:** [pass-display-modes](pass-display-modes.md), [clown-id](../flat-id/clown-id.md), [material-id](../flat-id/material-id.md), [zdepth-view](../depth/zdepth-view.md), [live-trace-view](../traced/live-trace-view.md)
- **looks-like-but-is-not:** the commands; Rhino discovers `Command` subclasses itself, nothing registers them here

## If you change this

- **Hits:** every live view (a conduit not created here never draws); every capture (they read `ImgToolsPlugin.Instance.DepthConduit` for the probe); [saved-settings](saved-settings.md) (`Instance.Settings`)
- **Does not hit:** the toolbar (`.rui` is loaded by Rhino from next to the `.rhp`); command names

## Surfaces

| Surface | Role |
|---|---|
| Rhino | calls `OnLoad` at startup, `OnShutdown` on quit |

## See

- Source: [`src/ImgToolsPlugin.cs`](../../../src/ImgToolsPlugin.cs)
