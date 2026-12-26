# Art storage

Finished art, kept safe from later changes. One folder per hero. Do not edit files here: copy them out. Unity does not load this folder.

## red-hero (saved 26 December 2026)

The hero the owner designed: bun, braid, red sash, corset, hip plates, red panels.

- `drawing`: the owner's design sheet and its cut-out views.
- `model`: the finished 3D model with bones, colours and Unity settings, a copy of `Assets/Design`.
- `source`: `hero.vroid` and `hero.vrm`, the VRoid hero she is built from. Only on the owner's PC, not in git.
- `scripts`: the Blender scripts that build her.

Put her back into the game: copy everything in `model` to `Assets/Design` and `Design.meta` to `Assets/Design.meta`, then in Unity use Game / Build test fight.

Build her again: `blender -b --factory-startup -P Storage/red-hero/scripts/make_red.py -- Storage/red-hero/source/hero.vrm <output folder>`

Licences: see "The owner's own design" and "Hero" in ASSETS.md. No borrowed models and no Mixamo moves are stored here.
