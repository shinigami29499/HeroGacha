# The crater: what is still missing

Owner, 28 December 2026: "the cradle should be more outlinerd sharper" ("cradle" is the crater). The fight lead's outlines on the rim, slabs, stones and cracks are right. Two things are still soft or plain. Picture: `crater-compare.jpg` (painted over the preview of 3930afbc).

## The fire in the middle

- Now: soft blobs that fade into the earth.
- Wanted: clean shapes with a hard border and a dark drawn line round them, about as wide as the line on the slabs, colour `#2E100C`.
- Three flat steps inside, no gradient: `#D6461C` at the border, `#FF7C1E`, `#FFB636` in the hottest part.
- Fewer and larger patches than now: no specks and no tiny holes (less of the fine noise).
- As it cools, the shapes shrink. They do not turn pale.

In `Crater.shader` this is the embers in the ground (`kind.x < .5`, the glow `g`): a hard threshold instead of the soft bed, and a line at that threshold.

## The small debris

- Now: little cubes.
- Wanted: chipped stones with five to seven corners, uneven, a smaller top face over a darker side, the same drawn line. The side toward the fire catches an orange rim.
- The large slabs stay as they are.
