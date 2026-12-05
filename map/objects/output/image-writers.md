---
type: object
cluster: output
universe: live
status: verified
entity: src/Common/ImageWriters.cs
description: PNG (grey, RGB, RGBA, 8/16-bit) and EXR writers
verified: 2026-12-05
commit: a8f1d10
---

# Image writers

Dependency-free writers for every image the CPU passes save: greyscale PNG (8/16-bit), RGB PNG (8/16-bit), RGBA PNG for the live views, and uncompressed float OpenEXR with any channels.

## Why this shape

No image library is bundled, so the same code runs on Mac and Windows. PNG uses the Up filter (depth and AO change slowly row to row). EXR channels are written in name order as the format requires.

## Shape

- PNG: `src/Common/ImageWriters.cs:14` (`WritePng8`), `:20` (`WritePngRgba`), `:34` (`WritePngRgb8`), `:41` (`WritePngRgb16`), `:47` (`WritePng16`), core `:141`
- EXR: `src/Common/ImageWriters.cs:66` (single `Z`), `:75` (channels)

## Connected to

- **joins:** [zdepth-view](../depth/zdepth-view.md), [shadow-pass](../traced/shadow-pass.md), [ao-pass](../traced/ao-pass.md), [normal-pass](../traced/normal-pass.md), [live-trace-view](../traced/live-trace-view.md)
- **looks-like-but-is-not:** the flat passes' saving (Eto)

## If you change this

- **Hits:** every CPU-made image file and the live traced views' bitmaps
- **Does not hit:** Clown ID / Material ID PNGs (saved through Eto)

## Surfaces

| Surface | Role |
|---|---|
| compositing tools | read PNG/EXR |

## See

- Source: [`src/Common/ImageWriters.cs`](../../../src/Common/ImageWriters.cs)
