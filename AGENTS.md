# ImgTools

Rhino 8/9 plug-in (C#, RhinoCommon) that renders image passes for compositing — Clown ID,
Material ID, Z Depth, Shadows, Ambient Occlusion, Normals — live in the viewport and as files, plus a Clay view.
What leaves this repo: `dist/imgtools-<version>-rh8_0-any.yak`, published to the Rhino package server.

## Where things live

| Path | What it holds |
|---|---|
| `src/` | the plug-in. Folder names are historical: see [map/AGENTS.md](map/AGENTS.md) before trusting them |
| `map/` | the edit map: one card per part, how things flow, what a change hits |
| `tools/make_ui.py` | generates the toolbar (`resources/ImgTools.rui`) and icons; never edit those by hand |
| `ImgTools.csproj` | version, package metadata, the Release build that writes the `.yak` |
| `docs/` | example passes and the test scenes (`test-scene.3dm`, `test-scene-300.3dm`) |
| `README.md`, `CHANGELOG.md` | user-facing docs; every release adds a CHANGELOG entry |

## Route by task

| If you are | Go to |
|---|---|
| changing any pass, command or the toolbar | [map/effects/CONTEXT.md](map/effects/CONTEXT.md), then the cards it names |
| asking "what is X" / "where does X live" | [map/AGENTS.md](map/AGENTS.md) |
| releasing a new version | [map/processes/release.md](map/processes/release.md) |
| testing a change in a running Rhino | [map/processes/test-in-rhino.md](map/processes/test-in-rhino.md) |

## Rules that bite

- Never change the plug-in GUID, display-mode names, toolbar GUIDs or settings keys without a
  migration: Rhino stores them on users' machines ([plugin-identity](map/objects/package/plugin-identity.md)).
- Build with `dotnet build -c Release` from the repo root; it must stay warning-free.
- Every capture lines up pixel for pixel with a render of the same view and size. Keep it so.
