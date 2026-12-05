---
type: process
status: verified
description: make_ui.py writes the .rui and icons
verified: 2026-12-05
commit: a8f1d10
consumes:
  - ../objects/plugin/toolbar.md
produces: []
---

# Regenerate the toolbar

Changing a button or icon means editing `tools/make_ui.py` and running it; the toolbar and icons are generated files.

## Input → Movement → Output

Input: `BUTTONS`, `RIGHT_MACROS` and the icon drawing functions. Movement: the script renders every icon at 16/24/32 px and writes the RhinoUI XML. Output: `resources/ImgTools.rui`, `resources/ImgTools.ico`, `dist/icon.png`.

## Why this shape

Generated, not hand-edited, so icons stay consistent and GUIDs never drift. New buttons get fresh GUIDs once and keep them.

## Steps

1. Edit `tools/make_ui.py:287` (`BUTTONS`): one tuple per button, in toolbar order; new GUIDs from `uuid4` once.
2. Right-click macros reference button **indices**: `tools/make_ui.py:334` (`RIGHT_MACROS`). Re-check them after inserting a button.
3. Run `python3 tools/make_ui.py` from the repo root.
4. Run `dotnet build -c Release` so the new `.rui` goes next to the `.rhp` and into the package.

## If you change this

- **Hits:** the toolbar every user sees after updating
- **Does not hit:** commands

## Surfaces

| Surface | Role |
|---|---|
| Rhino | loads the `.rui` |

## See

- Objects: [toolbar](../objects/plugin/toolbar.md)
- Source: [`tools/make_ui.py`](../../tools/make_ui.py)
