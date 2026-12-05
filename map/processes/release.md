---
type: process
status: verified
description: version bump, build, Yak push, git push
verified: 2026-12-05
commit: 3032233
consumes:
  - ../objects/package/build-and-package.md
  - ../objects/package/plugin-identity.md
produces: []
---

# Release

A release bumps the version everywhere it is written, builds the `.yak`, commits, publishes to the Rhino package server and pushes to GitHub.

## Input → Movement → Output

Input: a tested change on `main`. Movement: version in four files, a CHANGELOG entry, `dotnet build -c Release`, commit, `yak push`, `git push`. Output: `ImgTools <version>` on the package server and the commit on GitHub.

## Why this shape

The version has four homes (csproj, CITATION.cff, README, CHANGELOG): the csproj is the source, the others are bumped in the same commit. Publishing needs `yak login` and a person's go-ahead; pushing needs the owner's GitHub credentials.

## Steps

1. Bump `<Version>` in `ImgTools.csproj:19`, `version:` in `CITATION.cff`, the Beta line and `.yak` link in `README.md`; add a `## <version>` entry at the top of `CHANGELOG.md`.
2. Run `dotnet build -c Release` from the repo root (writes `dist/imgtools-<version>-rh8_0-any.yak`, deletes older ones: `ImgTools.csproj:83-84`). Must be warning-free.
3. Commit, ending the message with the Co-Authored-By line.
4. Run `"/Applications/Rhino 8.app/Contents/Resources/bin/yak" push dist/imgtools-<version>-rh8_0-any.yak`, then `yak search --all --prerelease imgtools` to confirm.
5. Run `git push` (the owner's credentials; from an agent without them, start it in a terminal the owner can type into).

## If you change this

- **Hits:** what users get from the Package Manager
- **Does not hit:** the repo's behaviour

## Surfaces

| Surface | Role |
|---|---|
| owner | approves publishing; logs in to yak and GitHub |
| Rhino package server | hosts `ImgTools` |

## See

- Objects: [build-and-package](../objects/package/build-and-package.md), [plugin-identity](../objects/package/plugin-identity.md)
- Source: [`ImgTools.csproj`](../../ImgTools.csproj), [`CHANGELOG.md`](../../CHANGELOG.md)
