# Celestia: sleeves and staff

Research, 28 December 2026. Owner: "The physic on her sleeve and staf still bad. Do some resarch, throe in game for now. Refind after rseach". Her model goes into the game as it is (fight lead); this is what to change after that. Nothing below is built yet.

## Short answer: does her look cause it?

Partly. Nothing from the plan below has been tried yet, so it is not proven that her look has to change.

| Part of her look | How hard it makes the physics |
| --- | --- |
| Wide bell sleeves | The hardest part. Each is a closed ring of loose cloth on a forearm that moves all the time, close to her body and the staff. |
| Long staff | The ring stands at face height, so the code has to keep moving it out of the way. Its missing weight is not caused by the look; that is code still to be written. |
| Long robe and capelet | The least trouble. They hang from the hips and shoulders, which move slowly. |

**Smallest change that removes most of it:** sleeves that fit the forearm and end in a small cuff, with the same colours and gold edge. The loose sleeves, and their fault, are then gone completely. If the staff should change too, cut it so that the ring ends at shoulder height; that removes most of the keep-off-the-face work.

What a new look costs: her model, her card and every picture that shows the sleeves are made again. Trying the sleeve drape (change 1 below) first costs much less.

## What looks wrong (frames of `celeste-moves-469556f-game.mp4`)

- **Sleeves** read as stiff buckets. The wide end stays a round open shape that points wherever the forearm points. With the arm raised it stands up like a cup over her hand; in the guard it looks like a hard cuff.
- **Staff** reads as pinned to the screen. It stays bolt upright while she walks and stands, has no weight, and in blows and turns it jumps to its new place.

## Why (from the code, `claude/celestia-body`)

- `HealerCloth.cs`: the rest shape of a sleeve turns rigidly with the forearm (`aim = anchor.TransformPoint(rest)`). Gravity (`weight` 12) is small against the pull back to that shape (`hold` 9): the first ring sags about 1 cm, the last about 10 cm. So the cloth never hangs, it only wobbles around a tube.
- The sleeve is pushed off the forearm and the trunk only, not off the upper arm.
- `HealerBody.cs`: the staff direction is computed afresh every frame from the pose and the "not before her face" rules. Speed limits stop big jumps, but nothing gives it inertia or a sway.

## How games usually do it

Spring bone chains with a few settings per chain: stiffness (pull back to the rest pose), gravity with its own world direction, drag, and capsule colliders on the body ([VRM spring bones](https://vrm.dev/en/api/spring/spring_and_scaling), [how the settings work](https://wiki.virtualcast.jp/wiki/en/vrm/setting/spring)). We already have our own version of this. The point that matters: gravity must win over the rest shape at the free end. No source was found on how mobile anime games treat wide sleeves in particular. For a carried staff the searches found only two-hand IK notes, nothing about weight.

## Changes, in order

1. **Sleeve drape** (most of the gain): the rest shape hangs instead of riding the arm. For each ring, keep the point where it sits on the forearm axis, and turn its offset from that axis towards world down, more for each row (row 1: 0.2, row 2: 0.55, row 3: 0.85), only on the lower half of the ring so the upper side still lies on the arm. An arm held level then has a bell that hangs under it; a raised arm lets it slide down the forearm.
2. **Upper arm** capsule (radius 0.045) for the sleeve, beside forearm and trunk.
3. **Softer free end:** `hold` 9 to 6 and `weight` 12 to 16 for the sleeves; let the last ring stretch to 1.2 (now 1.12).
4. **Staff inertia:** a critically damped spring on the staff's direction (about 0.15 s to settle), switched off from the wind-up to the hit so hit times stay as they are. The fist stays on the shaft, so both hands follow.
5. **Staff walk sway:** tip the head 2 to 3 degrees with each step and 1 cm up and down, in step with the walk.

`Tools/play_moves.py` mirrors `HealerCloth.cs` and `HealerBody.cs`: change both together, or the Blender films lie. The face rules stay as they are (0 crossings, checked by `Tools/celeste_faces.py`).

## How it is checked

A before and after film from the game camera and from the side, same moves (standing, walk, hurry, ranged attack, push, heal, hit, lying). Look at every fourth frame, then every frame at blows and turns. Count face crossings again.
