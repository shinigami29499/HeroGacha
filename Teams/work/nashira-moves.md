# Nashira's moves and cloth

- **Task:** all moves of Nashira, the first mage: stance, walk, run, attacks, skill, ultimate, reactions, fall, victory, and her cloth. Coordinator, 30 December 2026: "Nashira's moves and cloth are yours too, after Severine: body in 5de7f1fd (claude/great-jepsen-5dbf3f), bones in `Teams/work/nashira-model.md`, brief `Teams/confirmed/mage.md`."
- **Held by:** Claude Motion lead, worktree `vigilant-pascal-ef5c18` (branch `claude/vigilant-pascal-ef5c18`). A fresh session may take it over: this file is all it needs.
- **Status:** planned, nothing built
- **Next step:** step 1

## What is there (all of it already on this branch)

- **Body:** `Assets/Nashira`, `Hero.fbx` = `4456f637`, build 2, no weapon. For the simulator: `python Tools/sim/mesh.py D:/AnimeArt/HeroGacha/work/nashira-model/face4/nashira/out/Hero.fbx <same folder>/materials.txt Logs/bodies/nashira.bin` (made, ignored by Git).
- **Rules:** `Assets/Game/HeroNight.cs`, `Design/MAGE.md`. Switch `Hero.NightBody` (true), `Setup.Night()`, live command and film word `nashira`. Whether players get her is `Amounts.Nashira`: off by hand until she has moves (Fight lead).
- **Cloth and hair bones:** `Cloth_Skirt` 10 chains of 4 (closed ring, both skirts hang on it), `Cloth_Cloak` 7 chains of 4 (cape from under the capelet, behind the arms), `Cloth_SleeveL/R` 3 chains of 3 (as Lielle), `Ribbon_neckL/R`, `Ribbon_armL/R_0..1`, `Ribbon_lily_0..1` (2 bones each), `Hair_tail_0`, `Hair_tail_L/M/R` (4 each), `Hair_lock_front0..3`, `Hair_lock_longL/R`. `Cloth.cs` and `Sway.cs` know all these words.

Moments (`Acts`), with their place in `ActedTo` and their length; damage and time are Fight's:

| Moment | Seconds | What happens |
| --- | --- | --- |
| `point` | .45 | attack 1, one star falls on the target |
| `sweep` | .45 | attack 2, three stars side by side; the two take turns |
| `star`, `burst`, `bursts`, `draws` | - | effects without her: no pose |
| `dark` | .35, then .25 of standing | Dark Star opens |
| `night` | .60, then .12 for each enemy | Nightfall begins, the night stars burst one by one |
| `dawn` | .45 | Nightfall ends |

## How she moves

A grown teacher: proud, theatrical, sleepy. She hardly moves her feet; the arm, the wrist and the long sleeve do the work. The raised finger is hers, and Lielle has copied it: use the same gesture (`LielleMoves.cs`, `Won` and what `hush` does there) so that the two read as teacher and pupil. She looks at the place, not at her hand.

| Move | Picture |
| --- | --- |
| Stance | upright, weight on the back leg, the far hand on her hip or folded under the other elbow, the near hand raised beside her cheek with one finger up; slow breath |
| Walk, run | she glides: small steps, chest up, both hands low and behind her, so that cape and sleeves trail |
| `point` | the finger goes up to the sky, then comes down onto the target with a straight arm; the star lands as the arm is straight |
| `sweep` | the open hand draws a flat line across, from her far side to the near one, the chest follows |
| `dark` | both hands before her as round a ball, then they close: the star opens |
| `night` | one arm straight up, finger to the sky, the head back, the cape lifts; she stays so while the stars burst, with a small flick of the finger for each |
| `dawn` | the arm sinks, the hand closes, the chin goes down |
| Reactions | stagger, blow into the belly (arms before her), stun (hand at her brow), step back when somebody comes near, falls as everybody |
| Victory | a yawn behind the back of the hand, then the finger beside her cheek and one eye to us |

## Steps

1. [ ] **Hand:** a new weight in the pose (`Pose.points`): the index finger stretched, thumb and the others closed; and an open, soft hand. Today fingers know only fist and open (`Poser`, `Open`). Pattern: `HealerBody.Close`, `Curl`.
2. [ ] **`NashiraMoves.cs`** (poses) and **`NightFighter.cs`** (where they come into the fight), after `SeverineMoves.cs` and `BladeFighter.cs` (plan of Severine: `git show 325df334:Teams/work/severine-moves.md`): a test like `Slices` (her own body: `Frame.Night`, or the name of the prefab), `Moment_` for the five moments, and one line each in `HeroDodge.cs`, `HeroRush.cs`, `HeroCounter.cs`, `LielleFighter.cs` (`Resting`, `Sunken`, `Reeling`, `Winning`, `Carries`), `Exhibit.cs`.
3. [ ] **Simulator:** `Draw.cs`, `Coat.cs` and `Unity.cs` learn `who=nashira` (`Job.Mage`). The playground offers no buttons for her yet: `Playground.cs`, `case Job.Mage`, needs attack 1, attack 2, Dark Star (`AskStar`) and Nightfall.
4. [ ] **Cloth:** `coat` for skirt and cape in every move, `Sleeve.cs` for the sleeves. Traps to look at: the raised arm against the cape, two skirts on one ring, the hem on the floor in low poses.
5. [ ] **Check** `night` in `Tools/sim`: the finger points at the place when the star lands (within 10 degrees), hands out of face, hair and trunk, both ways.
6. [ ] Everything else as before: `katana`, `axes`, `blade`, `lielle`, `parry`, `frost`, `stars`, `Tools/compile.sh`, `Tools/comments.py`, `Tools/three.sh saves`.
7. [ ] Unity: copy `Logs/turn/whole-sev.sh`, film words `nashira,...`, `--need 8`; film for the owner in `D:/AnimeArt/HeroGacha/work/motion/nashira-<date>/`; commit the `.meta` files Unity makes; put back what it rewrote.
8. [ ] `Teams/motion.md`, READY; this file is removed.

**Traps:** do not change files under `Assets` while Unity films in the same worktree. `Fighter.cs`, `Hero.cs` and `HeroDodge.cs` are shared with Fight. Her stars are not drawn yet (VFX), so in the film only the landing circles show. Player texts are the UI writer's.
