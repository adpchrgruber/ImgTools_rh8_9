# Schema

Closed node types for this map. Slugs are kebab-case file names; one card per file.

## object (a noun)

Frontmatter: `type: object`, `cluster:` (one of plugin, flat-id, depth, traced, output, package, clay),
`universe:` (live, leftover, ghost), `status:` (stub, verified, stale), `entity:` (owning source
path), `description:` (one line, shown in `_index.md`), and when verified `verified:` (YYYY-MM-DD)
and `commit:` (short hash).

Sections, in order: one sentence; Why this shape; Shape (with `path:line` + symbol citations);
Connected to; If you change this (Hits / Does not hit, first order only); Surfaces; See.

Template: [object.md](../_templates/object.md).

## process (a verb)

Frontmatter: `type: process`, `status:`, `description:`, `consumes:` / `produces:` (links to
object cards), and when verified `verified:` and `commit:`.

Sections: one sentence; Input → Movement → Output; Why this shape; Steps (cited); If you change
this; Surfaces; See.

Template: [process.md](../_templates/process.md).

## effects

[effects/CONTEXT.md](../effects/CONTEXT.md) is a catalog only: "changing X, open these cards",
plus what points into the repo from outside (Rhino, the package server, GitHub).
