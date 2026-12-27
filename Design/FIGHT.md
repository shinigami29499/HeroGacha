# Rules of single skills

Decided by the fight team after the owner's wishes of 27 December 2026. Movement and locks: `MOVEMENT.md`. Words in the game: `WORDS.md`.

## Sizes of an area

Three sizes, metres from the middle (`Assets/Game/Sizes.cs`). Every skill with a round area uses one of them.

| Size | Radius | Used by |
|---|---|---|
| Small | 1.4 m | Dragon Flame: pull-up, inner area of the slam. Fireball. Every ball of Rain of Fire |
| Medium | 1.9 m | Sanctuary: throws off when it catches a blow |
| Large | 2.4 m | Dragon Flame: whole slam. Dragon Wall. Blast of Fire Dome. Unbroken Vow: throws off when it rises |

Not round and so without a size: fan of the counter punch (3 m), giant fist, arrows, beam.

## Dragon Flame

1. Pull-up, small area with its own mark on the ground (six arms that wind inwards). The mark is there from the crouch, before anybody leaves the floor.
2. Slam, large area. Inner part (small): most damage, knockdown. Outer part: less damage, thrown away from the middle. Who stands only in the outer part was not pulled up.

## Rising Flame: fists or feet

- A chain is five punches or five kicks, by chance. Times, damage, push, freeze and range of each blow stand once in `Hero.Beats` for both, so neither chain is better.
- Lin's short dash to a new target and the end of a longer run: the flying knee.
