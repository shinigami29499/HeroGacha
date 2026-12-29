# Rules of single skills

Decided by the fight team after the owner's wishes of 27 December 2026. Movement and locks: `MOVEMENT.md`. Words in the game: `WORDS.md`.

## Sizes of an area

Three sizes, metres from the middle (`Assets/Game/Sizes.cs`). Every skill with a round area uses one of them.

| Size | Radius | Used by |
|---|---|---|
| Small | 1.4 m | Dragon Flame: inner area of the slam. Fireball. Every ball of Rain of Fire. Blast of Fire Dome (owner, 28 December 2026: the blast matches the size of her dome; dome 0.95 m, enemies stand at 1.11 m). Sanctuary: throws off when it opens; its petals reach 0.95 m like the dome |
| Medium | 1.9 m | How near an enemy must be for Sanctuary to open by itself. |
| Large | 2.4 m | Dragon Flame: whole slam. Dragon Wall. Unbroken Vow: throws off when it rises, and each of the three pushes after her jump |

Not round and so without a size: fan of the counter punch (3 m), giant fist, arrows, beam.

## Dragon Flame

No pull and no swirl before the impact: nobody is lifted, carried or stunned on leaping (owner, 28 December 2026: "remove the swirling and pull up effect"). The mark of the slam is there from the start of the leap.

Slam, large area. Inner part (small): most damage, knockdown. Outer part: less damage, thrown away from the middle.

## Fire Dome: size and floor

Lin's barrier is smaller than the common one (owner, 28 December 2026: "dom should be smaller"): ball 0.95 m in radius and 1.31 m high (common: 1.2 m and 1.65 m), ring on the floor 0.87 m, enemies kept 1.11 m away (common: 1.34 m). She crouches under it: from standing down into a crouch block in about .25 s, held with a slow breath while the dome stands (poses of the design team, `Poses.DomeCrouch` and `DomeBreath`). The blast of a broken one reaches 1.4 m, and its ring of fire ends there; only plates and sparks fly farther. Under every barrier there is only a thin glowing ring at the edge of the place it keeps free: no plates and nothing dark inside, and in snow no melted patch ("dom spear should not create cradle and lower ground").

## Celestia

- **Every heal on somebody** (Third Light, Return to Light on one who stands): one look, a holy beam that comes down vertically onto the body; no flower. The heal counts when the beam lands (0.3 s).
- **Defences that start by themselves** (Sanctuary, Unbroken Vow) knock the enemies in their area away, about 1.7 m, and stun them 1.5 s (`Celeste.Away`).
- **Return to Light:** she calls for 1.55 s (before: 0.55 s). The fallen one hangs at most 0.95 m above the floor (before: 6.2 m), comes down and needs 0.75 s from the touch of the floor until it stands (before: 0.42 s). Warrior: on one knee. Knight: broad on both feet. Assassin, ranger: low like a cat. Others: soft on the toes. Each adds up to `HolyArt.Landing`.

## Lin's plain attack: attack 1 or attack 2

- Owner, 28 December 2026: "not punch chain or kick chain. instead -> attack 1, attack 2 / both is 3 combo combined". Each time one of the two, by chance; it feeds Rising Flame as before.
  - Attack 1: front hand hook (`linhook`), back hand hook (`backhook`), karate roundhouse with the back leg (`linkick`).
  - Attack 2: front hand jab (`leadjab`), low kick with the back leg (`linlow`), side thrust kick with the front leg (`linside`). Owner, 28 December 2026: "Lin attack 2 convert to 2 kick 1 punch chain instead of current". How each kick goes: [BOXING.md](BOXING.md), "Kicks and the flying knee".
- Times, damage, push, freeze and range stand once in `Hero.LinBeats` for both: 8, 10 and 16.2 damage (34.2; five blows were 57, the same for each blow), 2.09 s of moves (five blows: 3.47 s). The kick is the heavy third blow. After the third she steps round for 0.45 to 0.75 s.
- After anything that breaks it off (stun, step, dome, flying knee) the next attack begins with its first blow.
- All six blows are own key poses in `PosesSkills.cs`; new ones need Game / Build test fight.
- The knight and the assassin keep the old five blows (`Hero.Beats`).
- Lin's short dash to a new target and the end of a longer run: the flying knee.

## The court and the picture

Owner, 29 December 2026: "less battle ground (left right drage)> i want all to be viewable in 1.25 of screen point> zoom battle default further so it does not look too far but also enough to cover ."

| | Before | Now |
|---|---|---|
| Court, side to side (`Fighter.Edge`) | 28 m | 12 m |
| What the picture can show of it, in pictures of 16:9 | 3.7 | 1.25 |
| Height of the usual picture at 16:9 | 4.7 m | 5.85 m |
| Height of the usual picture on a long phone (2000 x 923) | 4.7 m | 5.2 m, the court is 1.15 pictures wide |
| Highest picture the camera makes by itself at 16:9 | 8.1 m | 7.2 m |

- The numbers are in `CourtView.cs`; the picture's height follows from the shape of the screen.
- The usual picture shows more than before and the widest one less, so nobody gets smaller than before at the beginning of a round.
- The camera never looks past the sides of the court, and at most about 1.3 m to each side.
- Enemies who come later begin 2 to 4 m beside the court and walk in. Until they are on it nobody can choose them and they do nothing else (`Fighter.Outside_`, `Bound`).
- The depth of the court, the columns and all reaches are unchanged. The playground keeps its own picture.
- Check: `view 3` in the simulator, `CamCheck` in Unity.
