---
type: process
status: verified
description: a view button switches passes and back to the ordinary mode
verified: 2026-12-05
commit: a8f1d10
consumes:
  - ../objects/plugin/pass-display-modes.md
produces: []
---

# Toggle a pass view

A view button switches the active viewport into its pass, straight from another pass if one is on, or back to the last ordinary display mode when its pass is already on.

## Input → Movement → Output

Input: the active viewport and the button's display mode. Movement: `PassDisplayMode.Toggle` compares the current mode, remembers it if it is not a pass, and switches. Output: the viewport's display mode, and a command-line line saying on/off.

## Why this shape

One shared memory per viewport, not one per button: with per-button memories, Clown ID → Z Depth → off returned to Clown ID (fixed in 1.6.1).

## Steps

1. Command: e.g. `src/ClownID/ClownIdCommand.cs:22` (`RunCommand`), `src/Shadows/TraceViewCommands.cs:63` (`Toggle`).
2. Shared toggle: `src/Common/PassDisplayMode.cs:80` (`Toggle`); pass list `:64` (`PassNames`), which includes Clay.

## If you change this

- **Hits:** all seven view buttons
- **Does not hit:** captures

## Surfaces

| Surface | Role |
|---|---|
| people | click the View buttons |

## See

- Objects: [pass-display-modes](../objects/plugin/pass-display-modes.md)
- Source: [`src/Common/PassDisplayMode.cs`](../../src/Common/PassDisplayMode.cs)
