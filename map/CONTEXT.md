# How to walk the map

Answer "what is X" and "what else moves if I touch X" without reading all of `src/`.

## Order

1. [AGENTS.md](AGENTS.md): resolve the name (folder names lie; the collision table does not).
2. The cluster's `_index.md`: one line per card, with its status.
3. One card: why, shape with `path:line` citations, **If you change this** (first-order Hits / Does not hit).
4. Changing something? Start at [effects/CONTEXT.md](effects/CONTEXT.md).

## Universes

- **live**: in force; implement and cite against it.
- **leftover**: present, no longer the main path; touch only if that path is in scope.
- **ghost**: named but not wired; never implement against it.

## Rules

- Source wins. If a card and the code disagree, fix the card.
- `status: verified` needs `verified:` (date) and `commit:`; otherwise `stub` or `stale`.
- Line numbers drift: cite the symbol too, so `grep` finds it when the line moved.
- After adding or changing cards: `python3 -I map/_tools/index.py objects/<cluster> processes`
  and `python3 -I map/_tools/links.py` (from the repo root). Never edit `_index.md` by hand.
- Schema and slugs: [_meta/schema.md](_meta/schema.md).
