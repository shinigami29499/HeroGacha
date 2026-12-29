# Nashira's moves and cloth

- **Task:** all moves of Nashira, the first mage: stance, walk, run, attacks, skill, ultimate, reactions, fall, victory, and her cloth. Coordinator, 30 December 2026: "Nashira's moves and cloth are yours too, after Severine: body in 5de7f1fd (claude/great-jepsen-5dbf3f), bones in `Teams/work/nashira-model.md`, brief `Teams/confirmed/mage.md`."
- **Held by:** Claude Motion lead, worktree `vigilant-pascal-ef5c18` (branch `claude/vigilant-pascal-ef5c18`). A fresh session may take it over: this file is all it needs.
- **Status:** steps 1 to 6 are done outside Unity by a worker (30 December 2026, branch `worktree-agent-ade1cad16a51e3ad7`). Every move except the dash was looked at both ways in the simulator. Nothing has been seen in Unity yet.
- **Next step:** step 7, the lead's: Unity, the film and the `.meta` files of the three new scripts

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

1. [x] **Hand:** a new weight in the pose (`Pose.points`): the index finger stretched, thumb and the others closed; and an open, soft hand. Today fingers know only fist and open (`Poser`, `Open`). Pattern: `HealerBody.Close`, `Curl`.
2. [x] **`NashiraMoves.cs`** (poses) and **`NightFighter.cs`** (where they come into the fight), after `SeverineMoves.cs` and `BladeFighter.cs` (plan of Severine: `git show 325df334:Teams/work/severine-moves.md`): a test like `Slices` (her own body: `Frame.Night`, or the name of the prefab), `Moment_` for the five moments, and one line each in `HeroDodge.cs`, `HeroRush.cs`, `HeroCounter.cs`, `LielleFighter.cs` (`Resting`, `Sunken`, `Reeling`, `Winning`, `Carries`), `Exhibit.cs`.
3. [x] **Simulator:** `Draw.cs`, `Coat.cs` and `Unity.cs` learn `who=nashira` (`Job.Mage`). The playground offers no buttons for her yet: `Playground.cs`, `case Job.Mage`, needs attack 1, attack 2, Dark Star (`AskStar`) and Nightfall.
4. [x] **Cloth:** `coat` for skirt and cape in every move, `Sleeve.cs` for the sleeves. Traps to look at: the raised arm against the cape, two skirts on one ring, the hem on the floor in low poses.
5. [x] **Check** `night` in `Tools/sim`: the finger points at the place when the star lands (within 10 degrees), hands out of face, hair and trunk, both ways.
6. [x] Everything else as before: `katana`, `axes`, `blade`, `lielle`, `parry`, `frost`, `stars`, `Tools/compile.sh`, `Tools/comments.py`, `Tools/three.sh saves`.
7. [ ] Unity: copy `Logs/turn/whole-sev.sh`, film words `nashira,...`, `--need 8`; film for the owner in `D:/AnimeArt/HeroGacha/work/motion/nashira-<date>/`; commit the `.meta` files Unity makes; put back what it rewrote.
8. [ ] `Teams/motion.md`, READY; this file is removed.

**Traps:** do not change files under `Assets` while Unity films in the same worktree. `Fighter.cs`, `Hero.cs` and `HeroDodge.cs` are shared with Fight. Her stars are not drawn yet (VFX), so in the film only the landing circles show. Player texts are the UI writer's.

## What was built (30 December 2026)

- **Whose moves:** `NightHands.Fits` looks for the bone `Ribbon_lily_0_0`, which only her body has. `Poser.Night` is then set and `Hero.Conjures` is true. Everybody else, and she on a borrowed body, moves as before.
- **Hands (`NightHands.cs`):** the pose says for each hand where the fingers point, where the palm looks and whether only the first finger is stretched (`leadFingers`, `leadPalm`, `leadOne`, and the same for `rear`). The wrist bends at most 58 degrees, the forearm turns at most 88. `brow` and `yawn` bring the leading hand to her face after the head has been aimed. `Aim` settles the pointing arm on the place in the world, also while she runs.
- **Poses (`NashiraMoves.cs`)** serve both sides and are mirrored by themselves.
- **Moments (`NightFighter.cs`):** her stars leave the common shot `Shoot_`, which has a wind-up of .24 s before `point` or `sweep` is told. The finger rises in that wind-up and comes down with the star, so the whole gesture lasts .69 s until the star lands. `star`, `burst`, `bursts` and `draws` overwrite `Act`, therefore she remembers herself what her hand is doing; `burst` is the flick.
- **Changes in files that were not on the worker's list:** `Fighter.cs` has two new hooks, `Chin` (raises or lowers the head) and `Freely` (a blow whose body is shown by `Evading`), and the call `Night?.Keep()`; `Daze.cs` has `Reels_` (own arms while dizzy). All are without effect for everybody else.
- **Check:** `night <nashira.bin>` (`Tools/sim/Nashira.cs`, README there). `coat` measured sleeves with the thickness of a thigh and the shin with that of the thigh; that is put right. The skirt too is now measured against 8.5 cm thighs and 6.5 cm shins instead of 10.5 cm for both, which are the sizes `Cloth.cs` itself uses, and the limit went from 2.0 to 2.05 cm. Compared by the lead over nine moves both ways: Nashira 3 WRONG now, 16 with the old measure; Lielle 4 and 9. With the old one even a standing skirt lay 2.0 cm deep.

## Numbers

- `night`: 52 runs, 2 WRONG. Both are the same picture (Attack 2 and Star Rain to the left, picture 50): she already runs away and the forearm of the arm she takes back is turned 109 degrees. The finger is 1.3 to 2.1 degrees off the place when the star lands, 4 degrees off straight up in Nightfall.
- `coat who=nashira`: clean in every move on her feet except the run and the run after attack 2 (skirt 2.8 to 3.1 cm in a leg for a moment, 2 allowed). Falls: skirt up to 3.7 cm in a leg, a sleeve up to 6.7 cm in the trunk while she lies; Lielle has up to 7.1 cm in the same falls. `Cloth.cs` and `Sway.cs` were not touched.
- The others are byte for byte as before: `katana` 4 of 48, `axes` 0 of 50, `blade` 4 of 50, `spirit` 4 of 154, `lielle` ok, `parry` 2, `frost` ok, `stars` ok. `compile.sh`, `comments.py` and `three.sh saves` pass.

## To look at in Unity

- The recorded fall and "Defeated": the simulator does not judge them; her hands are held softly open there.
- The gallery and the team screen (`Exhibit.cs`): compiled, never drawn.
- `NashiraMoves.Dash` (a dash, a hop): written, but nothing in the playground makes her do it, so nobody has seen it.
- The stride of walk and run is the common one (`Runner.cs`); the plan wanted smaller steps.
- When she turns away right after an attack, the pointing hand changes from one side to the other while her body turns.
- At the left end of the court she goes on stepping on the spot in the simulator (walk, run, after a step aside or a shove to the left). Lielle and Severine do the same at the same distances, so it is not from her moves; whether Unity shows it is not known.
- `night` stops measuring when the playground is no longer busy, so the end of Dark Star (after picture 37) was looked at but not measured. `draw` shows it with `least=190`.
- Nightfall with many enemies: the flick was seen with one enemy only.
