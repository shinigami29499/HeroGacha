---
name: hero-modelling-notes
description: Short notes on painted shade on cloth, hair cards and knee and elbow bending, for whoever builds hero models with the Blender scripts.
---

# Hero modelling notes

Three short extracts, chosen from the pack `arjun988/blender-skills` (MIT, `LICENSE.txt` beside this file) and rewritten for this project on 30 December 2026. They are checklists, not techniques tried here: try one on one hero and judge the render before using it everywhere. The parts that assume a live Blender connector were left out. Our hero scripts (`Tools/make_*.py`) run without a window.

For likeness to the card (face, chin, nose, brows) these notes have nothing: follow the accepted face picture from the Design lead. For building from a picture, use the skill for that.

## Painted shade on cloth

From `stylized-style`. Against cloth that looks like one flat colour in one bell shape:

1. Lay the flat base colours first.
2. Draw the light and shadow shapes by hand in the texture, not as a baked gradient.
3. Warm highlights on edges, cool shadows.
4. Paint the ambient occlusion too.
5. Paint folds rather than simulate them.
6. Keep detail little and suggestive, and keep it in the texture, not in the mesh.

## Hair

From `hair-groom`. Against hair that reads as a helmet of flat slabs:

- Set the hairline and the parting first.
- Plan region by region: bangs, crown, sides, back. For each, one main flow direction, a number of clumps and a range of lengths.
- Primary masses first, loose strands last.
- Never give every card the same width. Mix thin, medium, wide and wispy.
- Give a card 2 to 4 segments along its length, taper the tip and turn each card a little.
- A close-up hero takes 80 to 200 cards in layered shells, a standard one 30 to 80, a distant one 8 to 20.
- Look at the silhouette from the game camera's angle. Check there that the fringe leaves both eyes clear.

## Knees and elbows

From `character-artist` and `rigging`. This helps a joint bend. It does not give a leg its shape.

- Three edge loops across each knee and elbow.
- Blend the weights across the joint: no hard step from 1.0 to 0.0 at the middle of the bend.
- At most 4 bone influences per vertex.
- Test in a deep crouch and with the arms fully raised.
