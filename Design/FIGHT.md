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

1. Pull-up, small area around the place where she starts (owner, 27 December 2026: "fix issue that lin pull up char at end location instead or around her on start"), with its own mark on the ground (six arms that wind inwards). The mark is there from the crouch, before anybody leaves the floor. Whoever is caught hangs in the whirl and is carried along with her leap to the landing (`Cyclone.cs`, `Middle_`). Nobody at the landing is pulled up.
2. Slam, large area. Inner part (small): most damage, knockdown. Outer part: less damage, thrown away from the middle. Whoever was carried along comes down in the inner part.

## Celestia

- **Every heal on somebody** (Third Light, Return to Light on one who stands): one look, a holy beam that comes down vertically onto the body; no flower. The heal counts when the beam lands (0.3 s).
- **Defences that start by themselves** (Sanctuary, Unbroken Vow) knock the enemies in their area away, about 1.7 m, and stun them 1.5 s (`Celeste.Away`).
- **Return to Light:** she calls for 1.55 s (before: 0.55 s). The fallen one hangs at most 0.95 m above the floor (before: 6.2 m), comes down and needs 0.75 s from the touch of the floor until it stands (before: 0.42 s). Warrior: on one knee. Knight: broad on both feet. Assassin, ranger: low like a cat. Others: soft on the toes. Each adds up to `HolyArt.Landing`.

## Rising Flame: fists or feet

- A chain is five punches or five kicks, by chance. Times, damage, push, freeze and range of each blow stand once in `Hero.Beats` for both, so neither chain is better.
- Lin's short dash to a new target and the end of a longer run: the flying knee.
