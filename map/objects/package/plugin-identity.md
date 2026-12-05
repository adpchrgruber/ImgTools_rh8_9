---
type: object
cluster: package
universe: live
status: verified
entity: Properties/AssemblyInfo.cs
description: GUIDs, names and keys stored outside the repo
verified: 2026-12-05
commit: c5bb4ae
---

# Plug-in identity

The identifiers that Rhino and the package server store on users' machines: the plug-in GUID, display-mode names, toolbar GUIDs, settings keys, command names, the package name and the GitHub URL.

## Why this shape

Nothing inside the repo references these from outside, so changing one breaks silently: a new plug-in GUID installs as a second plug-in; a renamed display mode leaves the old one behind; new toolbar GUIDs lose people's toolbar layout; a renamed settings key resets the option. This card is the outside-in list.

## Shape

- Plug-in GUID `332994ff-d035-44ee-964c-d8c908fb6b22`: `Properties/AssemblyInfo.cs:22`
- Website / repo URL: `Properties/AssemblyInfo.cs:15`, `ImgTools.csproj` `RepositoryUrl`, `CITATION.cff`
- Display-mode names: see [pass-display-modes](../plugin/pass-display-modes.md)
- Toolbar GUIDs: `tools/make_ui.py:302-307` and per button in `BUTTONS`
- Settings keys: see [saved-settings](../plugin/saved-settings.md)
- Package name `ImgTools` on the Rhino package server; replaced ClownID and ZDepth (both yanked)

## Connected to

- **joins:** [build-and-package](build-and-package.md), [toolbar](../plugin/toolbar.md), [saved-settings](../plugin/saved-settings.md), [pass-display-modes](../plugin/pass-display-modes.md)

## If you change this

- **Hits:** every installed copy: Rhino plug-in registry, display modes, toolbar layout, saved options
- **Does not hit:** nothing inside the repo — which is exactly why it is easy to break

## Surfaces

| Surface | Role |
|---|---|
| Rhino (per user) | stores GUID, modes, toolbar layout, settings |
| Rhino package server | package `ImgTools` |
| GitHub | `adpchrgruber/ImgTools_rh8_9` |

## See

- Source: [`Properties/AssemblyInfo.cs`](../../../Properties/AssemblyInfo.cs)
