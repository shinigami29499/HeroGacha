# VFX team

Lead: "Hero Gacha · VFX lead · Claude", `local_f29e9944-edd0-4c55-aae5-778284a10a73`, since 28 December 2026. Branch `claude/priceless-euclid-1872bc` (worktree `.claude/worktrees/priceless-euclid-1872bc`).

- **Area:** how every effect looks and is built (fire, smoke, light, beam, crater, ground marks, hit marks), its code, shaders and checks. Not: rules and damage, bodies and motion (fight lead), screens (interface lead), cards and characters (design lead). Looks are agreed with the design lead.
- **Owner's words:** "this kind of ing fire is out of placed.." (burn on an enemy, Lin's hand fire; pictures in `D:\AnimeArt\HeroGacha\work\fire-owner-2026-12-28`); "fire should wrap around hand both"; "like the fire cover the hand . like firestorm in fantasic 4 sth like that" (only the way of burning: the fist itself alight and glowing); "fire spell should have some form of smoke" (`smoke-reference.png`, look only); "From now the dragon is a perfect design", soft and powerful. The dragon stays.

- **28 December, later:** `fire-learn-from.webp` "our fire can learn from this" (look only, nothing from it goes in, nothing is bought): white-hot core, orange to deep red edges, soft glow round hard flames, curling puffs, rings with thin streaks, sparks, comet tails; check on our light floor, cheap on the phone. "even our beam can like learnsome think from it": **the heal beam does not ship as it is**; holy gold, white-hot core in clear steps, soft glow round a drawn edge, a swirling ring where it lands, rising sparks, with the detail sheet's note (gold edge, two hard steps of light, a few petals); show it before it goes out.
- "lin design. fire first should span more, have lil fire squirl around her arm up to near elbow" (card: design lead, keep the two alike).
- Celestia, after the fire: "her self buff aoe still kind big. put it same size with lin dom. also add pulsing effect with push enemy back . for 33 66 spell . on trigger, trigger 3 more push after  celestia teleport to safe range". Sanctuary's petals to 0.95 m, fewer marks, one gold edge; Unbroken Vow: three outward pulses after the teleport (`Holy.Pulse(Fighter who, int number, float wide)`, called by the fight lead; no chevrons) and something that shows the teleport. The fight lead does the ground mark and the push.
- Unity: never quit or restart the owner's editor; start it only if it is not running.

## The light of a draw (29 December 2026), branch `claude/vfx-recruit-light` from `main`

- **Asked by** the Interface lead for the recruiting scene (`Design/RECRUIT.md` on `claude/interface-gacha`). It belongs on a page of the interface and runs while the fight stands still.
- **Built:** `Omen.cs` (one square, `Wait`, `Gather(rank)`, `Open`, `Clear`, the times as constants, `Ready`, `Card`) and `Omen.shader` (whole look and movement, from four clocks). Pale blue, violet, gold; as many rings as the rank, so it can be read without the colour; gold holds its breath for half a second in the dark.
- **Checked:** compiles; the shader compiles with the HLSL compiler of Windows; seen with the real shader in the browser (`Tools/look/omen.py`). **Not in Unity, not on a phone.** The Interface lead sees it in the Unity turn of the new page.
- **Film and pictures:** `D:\AnimeArt\HeroGacha\work\vfx-recruit-light`.

## Where VFX stands (29 December 2026, 06:15): start here

## Evamor's weapons are light and smoke (29 December 2026, 13:20), branch `claude/vfx-evamor-weapons`, for 1.27
**State:** built and seen in the browser with the real shader on her real motion; the simulator and the compiler are clean. Not yet in Unity, cost not measured, not on a phone.
- `Spirits.cs` says what is where (no Unity parts, so the simulator and the preview run the real code), `SpiritDraw.cs` draws everything as one mesh and one draw for both sisters and for the menu figures, `Resources/Spirit.shader` paints it. At most 296 points in a picture of a fight.
- Eva's sword: a bright line, a clear body, a loose edge, a thread of water around it, drops and a star. A blow leaves a crescent of water behind the blade, measured against her body, so a dash alone leaves nothing. Her ring: three streams, open in the middle; it leans to the camera (`Opens`), because from the side it would be only a line, and grows thick where it stops a blow (`SpiritHand.Meet`, called in `Hero.Brace`).
- Mor's bow: two strands of black smoke with wisps and a few embers. It bends as she draws, comes loose for .4 s after a shot, and its string swings. The arrow lies on the string and flies as black smoke in place of the ball of fire (`Spirits.Fly` in `Hero.Bolt`); it leaves from the bow, not from her chest.
- The plain shapes from `Assets/Eva/Weapons` and `Assets/Mor/Weapons` are hidden while the shader works, and stay visible if it is missing.
- See it: `bash Tools/sim/run.sh lit ...` and `python Tools/look/spirit.py ...` (`Tools/look/README.md`). Films: `D:\AnimeArt\HeroGacha\work\vfx-evamor-weapons`.
- Open: the Unity turn (films, playground, menu figures, `measure.sh`); her skills still use the common fire and light: black smoke for Last Snow and Numbered Days, white water for Come and Try, Tipping Scale and Sheltering Night, both for Full Circle; the hit marks of both.

## Now (29 December 2026, Orca): an evade trail of their own for every hero, branch `claude/vfx-lead-4`

- **Task:** owner, 29 December: "Each hero evade should have have own ghost trail effect". Held by `orca_session_id:d9ab7a12-b249-417e-94c5-bbbff2d84f7c`, worktree `.claude/worktrees/vfx-lead-4`.
- **Built:** `Wakes.cs` has one entry for each look, `Ghosts.cs` lays the images, `Ghost.shader` draws them, `Flake.shader` draws the small things that come off (one mesh, one draw for all heroes). Lin: copies of ember that burn away through round holes, sparks rise. Celestia: still copies of light that get thin, a few petals sink. Lielle: watery copies that sink and break into round drops.
- **Where:** dodge (Lin, Lielle), Celestia's jump after the vow (`Ghosts.Jump`: one pose, four images along the way; before, two of three stood on top of each other at the goal), Lielle's dash (her second set of copies, `Fx.Shade`, is gone there). Her ultimate and the dashes of the others keep `Fx.Shade`: they are attacks.
- **Checked** on the state joined with `main` of 1.26.2: compiles; simulator `dodge 0 2 lin` and `mixed`, `lielle 4`, `vow 4`, `linc 0 2 lin` without WRONG, `holy 0 2 mixed` only the old line "no body to judge"; the real shaders in the browser on the heroes' own models. In Unity: see below.
- **Cost, by the preview:** the trail of a dodge covers 0.65 (Lin) and 0.76 m2s (Lielle) against 0.96 before, because the images go earlier; each point is drawn once, as before. At most as many images as before, one more draw while small things fly. Time on the graphics chip: not measured.
- **Film and pictures from Unity:** `D:\AnimeArt\HeroGacha\work\vfx-evade-trails` (`trails.mp4`, half speed; `trails.jpg`; single pictures in `unity`). `six-looks-close.jpg` there is an old try, not a plan.
- **Found in the Unity turn (29 December, 12:00 to 12:20), both corrected:** films at twice the size never showed any after-image, because a layer laid with `Graphics.DrawMesh` is only in the first of the four pictures a film draws; the layer is a real renderer now (`Fx.layer`). The colour of the images was too pale, because a command buffer does not turn a colour into linear light; `Ghosts.cs` does it now. `Fx.Shade` still hands its colours on as before, so the copies of attacks look as they did.
- **Unity turn:** on a25775e6: no shader error in the log; `touch` with `dodge,leap,lin,celeste,playground` without WRONG; films of all three seen and accepted. Graphics chip, mean for a picture: fight 1.42 ms (main: 1.47), crowd 1.49 (main: 1.54), draw calls 291 and 341 (main: 294 and 342). The fights were not the same, so: not dearer, no exact saving. **Not on a phone.** `playground` alone takes 8 minutes.
- **Only real moves** (owner, 29 December: "For hero with no dash (yet) then dont make one :))"): a trail belongs to a move the hero has. Nothing is kept ready for Eva, Mor and Nashira; each gets an entry in `Wakes.cs` when she is in the game with such a move. Ranged classes have no dodge (`Design/STATS.md`), so Celestia's only evade is the jump after the vow. No hero of today uses the fall back (`Hero.Roll`, ranger); it is as it was.

## Where VFX stands (29 December 2026, 06:15)

**1.25.1 is out (29 December 2026, 05:21), with ca055784.** In it: Lin's flowing fire with trails, flat burning steps, soft ground markers, rounder burning enemies, the new Fire Dome (ON; `Storm.On = false` in `Storm.cs` brings the old one back, film word `plates`), full precision in the first pass of `Crater.shader`. The critical blow is out.
- Coordinator, 29 December: dome and fire accepted for 1.25.1 without waiting for the owner. The owner has not seen them yet.
- Settled: the fire covers fist and foot completely (owner: "like if I have this burning effect, i woulnd't be able to see the hand nor foot. make sense ? since it is covered in fire"). The small swirls on the forearm are gone because they read as thin hooks; tell the owner so.
- Films: `D:\AnimeArt\HeroGacha\work\vfx-1251-films` (dome old and new side by side, Lin with 6 and 12 stacks, markers, the last film with the flat steps, a burning enemy).
- Cost on the PC, graphics chip, mean per picture: fight 1.41 ms and 307 draw calls, crowd 1.41 ms and 329; with Celestia's own body 1.41 ms and 308, 1.43 ms and 341. `main` of that night (1c1fbea0): fight 2.21 to 2.41 ms and 507 to 526, crowd 2.33 ms and 637. The fights were not identical: not dearer, no exact saving. **Not measured on a phone.**
- Checks in Unity on 3adabdb7: areas, hits, dome without a fault. `ball` WRONG six times, because it also measured the height of the dome while it rises, and the new fire climbs from the ground on purpose; standing it is full. The check is corrected on `claude/vfx-126`, not run in Unity yet.

**1.26: `claude/vfx-126`** holds `claude/stacks` 6a15845a, `claude/motion-critical` 32b51c3e (with 1.25.1, its interface and the critical blows), the slashes (Lielle only), the aiming mark and the points below. All of it compiles. Seen in Unity on 775e5d45: the aiming mark, the flames, the breaking dome. **Newer than that Unity turn, seen only in the browser:** the points under "After the first Unity turn".
- Aiming mark (`Aim.cs`): `Aim.At(hero, place)` in every picture, `Aim.Off()`, `Aim.Now` for checks. Lin: her blow with inner and outer reach, and a thin edge at 7 m; Lielle: a ring round the feet of the target; Celestia: none. Compiles, seen in the browser. It is wired into the drag on `claude/interface-126` 74bd5f48 (HudAim.cs); next: look at it in Unity.
- Done, seen in the browser: standing still, round flames rise from fists and feet, higher with more stacks (`Flames.cs`, `calm`); they go down as soon as she moves, when the trails begin, so both never burn at once. In `Blaze.shader` no tongue comes loose as a dot any more.
- Done, seen in the browser: the breaking dome. Its shell tears into broad round pieces (`Firedome.shader`, `force`), round flames fly off it (`Domefire.Scraps`, in the mesh of the live fire, so without a draw of its own).
- Fight lead, 29 December: Unity turn for 1.26 at about 05:40 with `claude/stacks` 0384e54e (holds ac9b4a2f, so everything of VFX); films a critical blow, the flames on fists and feet and the breaking dome, and sends the place.
- **After the first Unity turn** (films and pictures: `D:\AnimeArt\HeroGacha\work\motion\unity-126`; fight lead: "It reads well"):
  - Lin's flames on fists and feet and the trails look right in `hard-lin`. The rising flames while she stands: see the second Unity turn below.
  - Aiming mark: nearly white, Lin's colour only in the inner circle, reach line faint, stays round over a crater (`Areas.Kind.Aim`). The ultimate lands 0.0 m from the place shown.
  - Fan of Lin's burning counter: round corners, round tongues.
  - Breaking dome: the puffs that sat round her like flowers and the thin slivers on the ground are gone; low round flames run out along the ground as far as the rule reaches (`Domefire.Blast`), and no scrap flies over her face.
  - Lielle is water: hit marks (`Hits.Look.Water`) and cold flames (`Cool.Water` in `Blaze.cs`, drawn in `Fire.shader`) in the grey blue of her rapier. Before, her strongest blow burst in the enemies' teal.
  - Lielle, fight lead's film `hard-lielle2`: the swirl of a heavy wind-up covered half of her. Her slash is now the only large shape (`SlashDraw.Owns`): no swirl, no coloured copies of the body behind heavy blows, no loose tongues; hit marks and a few flakes remain, and her strongest blow (Parting Smile) keeps its burst at the enemy with the low ring on the ground, in water blue (design lead: "is good, keep it"). Wish of the design lead for later: at most a thin gleam along the blade while she draws back, never anything round on the hand. She stays switched off until the design lead has seen her.
  - Straight light blows of lightning, enemies and Lielle could open to an even V, an arrowhead. The pair of tongues behind now turns to one side and the middle one is always long (`HitShape.hlsl`). Look at it with `WATER=2 bash Tools/look/run.sh hits`; the cold flames with `run.sh cold`.
  - Critical blow of Lin (`hard-lin`, build f998c618): accepted. One broad stroke of fire with a short flash, gone after about 7 pictures; Lin stays visible and the number is readable. Critical blow of Lielle: not judged yet. `hard-lielle2` (build 8967d785) is older than 5b83c3c6 and still shows the teal swirl, and her enemy stands at the edge of the picture; film her again with the enemy inside it.
  - Mistake to avoid: a comment put into the middle of a long line switches off the code behind it, and it still compiles. It happened three times on 29 December (Areas.cs; in Fx.cs the smoke of the breaking dome and the place of the sparks). Comments go to the end of the line; look at the diff for it before pushing.
  - Second Unity turn on 77372081 (films: `unity-126\late`, folders `fire` and `lielle`), judged by VFX and the fight lead. Accepted: the breaking dome, Lielle's Attack 1 and Attack 2. Two things corrected afterwards, **seen only in the browser**: Lin's flames while she stands were only nubs on the balls, so fists looked like gloves; they are about 1.4 times as high now and stay behind the ball (`Flames.cs`). The burst of Parting Smile covered Lielle's face for about three pictures; tongues that fly back at the one who strikes stay short now (`Blaze.Burst`, for enemies too).
  - Third film (`unity-126\late\lielle-end`, with 1941a229): the burst of Parting Smile goes into the enemy, her face stays free; accepted. The revival on the training ground wound Lin's orange fire round Lielle; hers is water blue now (`Fx.Bless`, `water`), not seen in Unity yet. In a fight Celestia revives with her own light, so no player saw it there. Open: on the training ground Celestia and the others still rise in orange fire.
  - Next in Unity: film Lin standing with 12 and with 2 stacks, Lielle's revival (first pictures of `Victory`), the pale aiming mark, sparks of Celestia and an enemy, a little smoke round the breaking dome; checks `areas,hits,dome,ball`; then `measure` (the cost of 1.26 is not measured, and never on a phone).
- First Unity turn: `film stacks 3,stacks 12,Dome breaks,burning 3,lielle`, the drag with the aiming mark, checks `areas,hits,dome,ball,lin`, then `measure`.
- With the interface lead: the new Fire Dome picture, `Design/cards/waiting/lin-skills.jpg` on `claude/design-lead-3-396d51`, already drawn.
- Critical blow: back in; the stroke lasts .24 s longer than the blow stands still (`Strike.freeze`).
- Wishes for Lielle's slashes go to the motion lead first.

**1.27: Evamor's weapons.** Picture `Design/cards/waiting/evamor.jpg`, notes `Design/cards/TWINS.md` (bc6f7578 on `claude/design-lead-3-396d51`).
- Eva's sword: no handle or guard, a core line from her fist, a narrow blade of white water-light whose edge and tip run out into drops and a few stars, about 1.1 m. Her ring: water-light, turning, open in the middle, about .45 m, before her open hand, two or three thin streams.
- Mor's bow: strands of soft black smoke with few orange embers, thick in the middle, loose wisps at the ends, about 1.1 m; the string a thin dark ray with a pale edge.
- Swirls of white water and black smoke only for the ultimate or the change of form.
- The plain shapes are ready on `claude/model-lead-390293` (1fa3db68, 29 December 2026, seen in Blender only): `Assets/Eva/Weapons/Sword.fbx` (1.15 m, 124 triangles, bone Sword), `Assets/Eva/Weapons/Ring.fbx` (.58 m, 960, bone Ring), `Assets/Mor/Weapons/Bow.fbx` (848, bone Bow; Mor is drawn at .892). Origin = place of the bone, axes of the standing body. Picture: `D:\AnimeArt\HeroGacha\work\evamor-model\weapons\shapes.png`.
- Plan: the sword and the ring are drawn live along the line of the shape, as flat strips turned to the camera (water-light in clear steps, thin edge, tip running out into drops), and the plain shape itself is hidden, or it would show through as solid metal. The bow keeps its dark strands and string as a body; smoke and a few embers lie on them. One mesh and one draw for each weapon at most, measured before it goes in.

**Later:** smoke with a drawn edge, then the light of a level-up, then of rewards and recruiting (order of the Vefects demos; the smoke waits for the coordinator's word on the slashes); dragon scraps; more gold at the edge of Celestia's shot; numbers and effects of heroes who do not lead smaller; fire in the middle of the crater; blue enemy shots and the slam from close up; unused parts of the fire atlas; lilac step dust; cost on the phone.

Do not delete `Logs/look/film` in this worktree (a safety check refused it).

## Swings and thrusts (29 December 2026, 01:45), branch `claude/vfx-slash`, for 1.26

- Coordinator's order after the owner's four demos: learn, build our own, page and film of number 1 first, then wait. Page: `Design/EFFECTS_STUDY.md`. Film: `D:\AnimeArt\HeroGacha\work\vfx-slash\slashes.mp4`.
- `Slashes.cs` (what is where), `SlashDraw.cs` (one mesh, one draw; `Takes` is asked in `Fighter.cs` before `Swing.Takes`), `Resources/Slash.shader`. Lielle: water; Lin's kicks in the plain attacks: fire. Her punches keep the threads of `Swing.cs`.
- Compiles; seen only in the preview (`run.sh slash water|fire`), never in Unity. Cost in the preview: fewer corners and less picture area than today; the shader itself is not measured.
- Joined with Lin's new fire (02:20): the crescent of a kick ends in the ball on her foot and has the colours of `Blaze.shader`; the trail of that foot goes out when the crescent begins (`Flames.Hush`), so one blow has one trace. `run.sh lin 12`, side 2 of `near.py` shows both layers. Film: `D:\AnimeArt\HeroGacha\work\vfx-slash\kick-with-new-fire.mp4`. For Unity: `film lielle` and `film stacks 1,stacks 12`.
- Kept off the branch for 1.25 (`claude/priceless-euclid-1872bc`) on purpose. Next: the coordinator's word, then a film in Unity, then number 2 (smoke).

## Lin's fire: balls, trails, steps, dome (29 December 2026, 01:55), in the 1.25 branch

- Owner's words and what must stay: `Teams/confirmed/game-art.md`. Films (today against new, preview without Unity): `D:\AnimeArt\HeroGacha\work\vfx-lin-fire`, `lin-run-and-strike.mp4` (1, 6, 12 stacks) and `dome.mp4` (its plates are a mesh and are not drawn there).
- Why they were gone: only the fists called `Trail`, the feet never did; steps waited for three stacks (`Paces`); the plates of the dome went in 6a720de3 and only a thin ring was left.
- `Flames.cs` (ball `Pyre.Orb`, trail `Pyre.Tail`, evenly in time), `Footfire.cs` (print, 1.15 to 1.55 s), `Domefire.cs` (new: ring, flames, smoke, glows out in 2.2 s), `Blaze.shader` (kinds 5 ball, 6 trail, 7 burnt ground; smoke now has a dark body and a lighter top, before it had the brightness of the floor). No new draw call.
- Gone for it: the painted circle of the dome in `Marks.cs` and `Crater.shader` with its own draw call. The check of the marks looks at `Domefire` now.
- Picture area over the same 3.2 s, today and new: 1 stack 3.9 and 5.8 m2s, 6 stacks 11.2 and 11.1, 12 stacks 17.7 and 17.6. The dome from start to glow-out: 12.5 m2s new; its old circle alone was about 10 (reckoned, not measured). Only the leader leaves prints, as before.
- Coordinator, after the films: right; the fire on the fists should read as a ball at 6 and 12 stacks, the figure must stay readable at 12. Done in the preview: rounder ball with a clear edge, one narrow flame on top, trails thinner and shorter while no blow lands. Look at both again in Unity.
- Not seen in Unity. Film there: `stacks 1`, `stacks 6`, `stacks 12`, `Dome breaks`; then `touch` with `areas,hits,dome,lin`.

## 1.25.1 (29 December 2026, 03:50): built, waits for the Unity window

Branch `claude/priceless-euclid-1872bc`, with 1.25 (24b1c166) and the motion lead's stances (30a8cc8d) inside. One Unity turn for both leads: `D:\AnimeArt\HeroGacha\work\vfx-turn-4\turn4.sh <commit> "<film words of the motion lead>"`, then `checks4.sh`. The release lead gives the window; the tested commit is due at 05:15.

- **Lin's fire, look B** (clearly drawn; the coordinator was asked and had not answered by 03:50, B was the agreed choice then). `Blaze.shader`: `Tones` (five clear tones), `Curl` (one rolling round flame); `Ball`, `Tail` and `Flame` are made of them. A trail on every limb whenever it moves: its old places stay where they were (before, 72 % of the body's way went along). Prints get smaller and redder as they go out. Film of the three looks: `D:\AnimeArt\HeroGacha\work\vfx-lin-fire\three-looks.mp4`.
- **Ground markers** (`Area.shader`, `Blob.shader`): edges fade to both sides, are a little uneven, brighter inside; enemy warnings keep their strength.
- **Burning enemies** (`Alight.cs`): fewer, rounder flames, no embers and dots, a little smoke from the first stack on.
- **Critical blow** (`Hits.Stroke`, `HitShape.hlsl` size 7, `Fx.Rolled`): flash, one broad curved stroke, dust on the floor; only fist and foot of a hero, never more than three at once. In a commit of its own (bc6ce100), so it can be left out. The body's part comes from the motion lead later: flash and stroke start with `Fx.Hit`, strongest in the 0.08 s of standing still.
- **Closed dome** (`Firedome.shader`, `Storm.On` false): bands round the whole ball, an outline that burns all round, a thin glow between; it stays closed when it is worn; the pointed flames on its rim are left out. It is switched on only if it is clearly better in Unity. Film of both (made when the heavy lock is free): `D:\AnimeArt\HeroGacha\work\vfx-dome\dome-old-and-closed.mp4`.
- Checked: compiles; the real shaders in the browser with a stand-in figure and her new stance; simulator `gone 3`, `straight 0 4 mixed 60`, `linc 0 2 lin`, `dome 0 2 lin`, `watch react 0 2 lin` without `WRONG`. After a merge run `Tools/sim/run.sh build` first: the simulator keeps its old build without a word.
- Not checked: anything in Unity, Lin herself, the phone.
- Cost by the preview, same 3.2 s, attack 2, the rejected balls and look B: 11.4 and 12.4 m2s at 1 stack, 15.7 and 16.5 at 6, 23.0 and 24.0 at 12. No new draw call, but each pixel of a ball costs more. If `perf` says dearer than 1.24, take it from the smoke first.

## Fire that flows, dome that climbs (29 December 2026, 04:03): 55e10c5a, waits for the films in Unity

- The commit of the shared turn is on `claude/turn-1251` (effects, motion lead's stances, interface; the critical blow bc6ce100 is reverted there and comes back after 1.25.1: revert the revert 7ce6e6f4). Lock and order: motion lead films first, then `JOINED=1 turn4.sh` in `D:/AnimeArt/HeroGacha/work/vfx-turn-4`, then their checks with "areas,hits,dome,ball" among them. Over by 05:00, READY by 05:15.
- Lin's fire (coordinator and design lead: "must flow, not look like stones"): few large flames without lines between them, the dark rim only round the whole; trails part into long round tongues and end in smoke; at 6 stacks the fire sits on the limb, at 12 long trails run behind arms and legs. Fist and foot stay covered: the owner's whole sentence says so, the coordinator took the opposite wish back.
- Dome: the fire climbs from the ground, thins towards the top (where all tongues would meet in a star), the edge changes in width, the even line of Fx.Ball is left out for it. Single flames set on the edge looked like drops and are out. `Storm.On` is false until both were seen in Unity.
- Evamor's weapons for 1.27: `Design/cards/waiting/evamor.jpg` and `Design/cards/TWINS.md`, bc6f7578 on `claude/design-lead-3-396d51`.
- Critical blow, when it comes back: take its length from `Strike.freeze` (.10 to .25 s, six tenths of that for a flinch), join `claude/motion-critical` 4b0d632a; the motion lead renames their film word to "hard".

## Slashes for 1.26 (29 December 2026, 03:52)

- Branch `claude/vfx-126`, 4fdca3fe: `claude/stacks` (3c2c4c17), 1.25.1 as of e8488c5c and `claude/vfx-slash`. Only Lielle's rapier (water) uses `Slashes.cs`; the fire crescent of Lin's kicks had points and is left out. Compiles, simulator right, shader seen in the browser, not seen in Unity (film words: `lielle,Attack 1,Attack 2`).
- What still changes in 1.25.1 has to be merged into it; then tell the fight lead the commit.

## Lin's fire is round (29 December 2026, night), turned down by the owner

- Owner's words and the rule: `Teams/confirmed/game-art.md`, first section on Lin's fire. Film: `D:\AnimeArt\HeroGacha\work\vfx-lin-fire\lin-round-fire.mp4` (attack 1, attack 2, run; 1, 6, 12 stacks; preview without Unity).
- `Flames.cs`: the same closed ball on all four limbs; `Trail` runs evenly along the way, ends where the limb turns back, stays after the hit until it has burnt out; `Smokes`. `Footfire.cs`: one round patch, stops shrinking at 62 % and fades, two puffs. `HitShape.hlsl` `RoundHit`. `Blaze.shader`: ball, trail and smoke new; smoke lies under all fire (`under` in `Pyre.cs`).
- Gone: `Swing.cs`, `Wind.cs` (thread arcs of her basic attacks), the arm swirls, sparks and flakes of her fire hits. `Fighter.Carries`: the ball and its trail are the whole fire of the blow.
- Checked in the preview: no pixel of hand or foot shows at 1, 6 and 12 stacks, both sides. The comet of a punch is short; her head and the ball cover much of it.
- Cost in Unity (`perf`, 73ccd3c0 against main 1c1fbea0, mean of all pictures; not the same fight, because the enemies differ): fight, GPU 1.43 and 1.56 ms against 2.41 and 2.21, draw calls 299 and 297 against 526 and 507; crowd, GPU 1.61 against 2.33 ms, draw calls 341 against 637. Most of that comes from the simpler bodies of the Unquiet; the fire was not measured alone. By the preview its picture area on limbs and prints is larger than before (9.8 / 13.0 / 19.3 m2s at 1 / 6 / 12 stacks against 3.9 / 11.2 / 17.7), without the thread arcs, sparks and flakes that are gone. Not measured on a phone.
- Checks in Unity (`touch areas,hits,dome,ball,lin,celeste`, then `lin,celeste` again): areas, hits, dome, ball without `WRONG`. In `lin` and `celeste` single lines were `WRONG` in one run and right in the other: chains (1 of 3 judged), dash to a blow, Return to Light on the weakest. "A weakened enemy takes 0.00" is `WRONG` on main too. No error in the log. Results: `touch.txt`, `touch2.txt`, `touch-main.txt` in `D:\AnimeArt\HeroGacha\work\vfx-turn-3`.
- Seen in Unity on 29 December 2026 (`D:\AnimeArt\HeroGacha\work\vfx-lin-fire\lin-round-fire-in-game.mp4`): balls round and closed at 1, 6 and 12 stacks, figure and face readable at 12, clear arc behind the kick, prints and smoke as ordered.
- Open, next: burning enemies (`Alight.cs`) and the rim of the dome (`Domefire.cs`) still have pointed flames (`Pyre.Lick`) and embers. An enemy with stacks alone carries exactly two tiny flames on its feet; the owner's "lil dot flame on foot" may mean those too. A first try lies in `D:\AnimeArt\HeroGacha\work\vfx-turn-3\burning-round-start.patch` (still too slim: use wide round clumps). The lilac dust of quick steps looks hard-edged beside the round prints.

## The Unquiet in Unity (29 December 2026)

- All six bodies build and fight (`body-<kind>` in `D:\AnimeArt\HeroGacha\work\vfx-turn-3`). Before, none was built: nothing is skinned to the feet of the caster under its robe, and `Chibi.Make` stopped there; mended in `Chibi.cs` (7d1b788d).
- The cold light sits inside the cap and is the brightest spot of each; the eater's chest is empty with fire-coloured remains, as drawn.
- Chapters 6 and 8 run and were filmed (`chapters`).

## Lin's hands and feet are closed in fire (29 December 2026), in the 1.25 branch

- Owner's words: `Teams/confirmed/game-art.md`. `Flames.cs`: the ball sits in the middle of the fist (wrist to knuckles) and, long, along the sole from heel to toe; `Cover` is what it must hide, shares measured on `Assets/Design/Hero.fbx`; it grows with a fist or foot that grows in a blow, and is drawn in front of wrist and ankle. `Blaze.shader`, `Ball`: closed up to `Pyre.Solid` of its size, whatever the noise and the face do.
- Checked in the preview (`Tools/look/covered.py`): no pixel of a hand or foot shows at 1, 6 and 12 stacks in guard, run, kick and blow seen from the battle camera; with 1 and 12 stacks also turned by 180 and 90 degrees. Not seen in Unity: look there at the open hand of other poses and at the feet in a jump.
- Picture area over the same 3.2 s: 1 stack 4.0 to 4.3 m2s, 6 stacks 9.7 to 9.7, 12 stacks 16.5 to 16.4. No new draw call.

## Lin's Fire Dome: a ball of streaming fire (29 December 2026), in the 1.25 branch

- Owner, with a picture (`D:\AnimeArt\HeroGacha\work\dome-owner-2026-12-29\reference.png`, Vefects "Fire Storm Smoke Bomb", to learn from only): "lin can u do bomb like this? if not keep current".
- `Storm.cs` and `Resources/Firedome.shader`, our own drawing: long slanted bands in clear steps round one smooth ball, dense behind her and at the outline, few and torn before her. Wear: slower, darker, larger holes. A blow: a bright ragged wave from where it hit. By force: torn outwards; at the end of its time: faster, then out. Size, outline, times and rules as before.
- **Seen in Unity on 29 December 2026: switched off, the plates stay.** Alone it is strong. Where three or four domes stand together, its bands hide the fighters in them, and bands and rim flames are pointed, which the owner has just turned down for Lin's fire. Next try: round billows instead of bands, thinner before the fighters. Pictures: `D:\AnimeArt\HeroGacha\work\vfx-turn-3\q-d2.jpg`.
- Switch: `Storm.On` (false: the plates of `Dome.shader`). In a film: the word `storm` beside the others shows the new shell.
- Two draws for each dome instead of three. The cost on the phone is not measured.
- Film, today beside new, preview without Unity: `D:\AnimeArt\HeroGacha\work\vfx-dome\dome-today-and-new.mp4`. Made with `Tools/look/shell.py`. Films in Unity: `lin-fire` and `round` in `D:\AnimeArt\HeroGacha\work\vfx-turn-3`.

## The design lead's view of the films (29 December 2026)

- Done for 1.25 (2c65da9d): hand trails half as wide and a third shorter in a run from 6 stacks, small prints with one stack, smoke as few large puffs, no clean circles at the burst, uneven tongues on the arch.
- For 1.26, on `claude/vfx-slash`: Lielle's water cooler and greyer (light CFDAE6 to C2DEF0, body 84A2BF to 6F95BD, edge 2D4258, heart white), rapier 0.92 m from the middle of her fist, uneven ripples open in one place; Lin's side kick with the tongues of the low kick, thick at the heel, thin towards the hip, ending in red.

## Order of work

1. New fire: burn, hand fire, feet and steps, dome, dragon strike, ultimate. Done when close pictures and a short film from the game are with the coordinator, for the owner to judge. Nothing ships before.
2. Crater sharper and outlined, ground marks without chevrons. The fight lead has them in its running Unity turn (`claude/owner-fixes`): wait, then look.
3. Heal beam releasable alone on `main`, without Celestia's body; READY to the release lead.
4. The rest of the design lead's sheet (`Design/detail/detail-sheet.jpg`, branch `claude/design-lead-3-396d51`), one at a time.

## Standing order, 28 December 2026, late (owner away, coordinator)

- Owner: "make my game 1000 more better ... better vfx"; open questions are decided by this lead. Tested and good on film: READY to the release lead without waiting for a yes.
- The language of all effects and the ranking from worst to best: `Design/EFFECTS.md`.
- Barrier: A, the halo behind the head in six parts (`HolyArt.Barrier`, `Sixths` in `Holy.shader`). The bud is gone.
- Redone, seen only in the preview outside Unity: Sanctuary (seven low petals, tips at 0.95 m, one gold edge, one ring to 1.4 m), Unbroken Vow (halo and one ring), her shot and its hit (star with a tail), `Holy.Pulse` and `Holy.Blink` (same names as the stubs on `claude/celestia-next`: this branch's version wins). Hit marks (a star of light at contact, light blows a little larger) are seen in the preview, not in Unity yet.
- Preview: `bash Tools/look/run.sh halo|sanct|vow|shot|pulse|hits|burn|steps|kick`; the last three run the real `Pyre.cs` and `Blaze.shader`.
- Outside review (`Design/REVIEW.md` on `claude/elastic-antonelli-8d5ed8`), passed on by the coordinator. Done: arrow marks off the circle of Dragon Flame (same lines as on `claude/owner-fixes`); at most 3 words and 8 numbers (`Texts.cs`); blows of heroes who do not lead 20 % smaller (their fire was already at 45 %); after the slam of the dragon only the dragon itself still stands before the bodies from 0.6 s on. The neon green healing was not Celestia's: it is Lin's own, after her dome (`Fx.Cure`), and is now warm fire without crosses.
- **Heavy attack for 1.25** (rule: fight lead), drawn and seen in Unity: a solid magenta rim round a cracked plate; the cracks light up from the middle to the edge over 2.6 s. Magenta is used for nothing else in the game. Calls: `int id = Areas.Show(Areas.Kind.Break, Areas.Sign.None, at, 3, 2.6f)`; broken in time: `Areas.Shatter(id)` and `Fx.Broken(at, 3)`; not broken: `Fx.Heavy(at, 3)`; enemy gone: `Areas.Drop(id)`. Film scenes: "light break", "light heavy".
- **Unity turn of 28 December, 23:34 to 23:53** (films, pictures and checks: `D:\AnimeArt\HeroGacha\work\vfx-turn-1`; one clip of everything: `effects.mp4` there). Seen and good: Lin's fire, burning enemies, halo, Sanctuary, heal beam, vow, push, step, shot, dome, heavy attack and its break. Corrected in the turn: the glow of a fire was cut off by the floor, the smoke was too dark, the star of the break was hidden.
- Cost of a fight (`perf`, 0050d067 against main 22554029; not exactly the same fight, 14 fighters at the end against 16): draw calls 510 against 505, set-pass calls 377 against 376, GPU 1.99 ms against 2.05 ms, all on the PC. The first run had 505 set-pass calls: values of `Toon.shader` that are set for each material have to stand in its `Properties` too, or Unity stops drawing the figures together.
- Checks: slam, text, hits, marks, celeste, areas, dome, ember, lin, run on 26f8adb7 (before the last two small commits). All ok but one: the edge of the ground circles was found too far inside on 7 of 46 rays (fans and lines at most 0.9 %, real skills exact). Heroes stood across the upper edge in that run, which is the likely cause; not proven, to be run again.
- Never `live.sh refresh` while the game still plays (after `touch` and `measure.sh` it does; first `stop`): the scripts are exchanged under it and Unity's log fills with errors that are none.
- **Joined with the fight lead's `claude/next-125` (8d73ed2c), 29 December, 00:40; since 00:55 with c1f98327, compiles.** The fight lead has given the word; waiting for the window after 1.24. The turn is ready as a script: `D:\AnimeArt\HeroGacha\work\vfx-turn-3\turn3.sh <commit>` (bodies, then the films `domes`, `field`, `foe` with each body, `chapter 6`, `chapter 8`), afterwards `touch areas,hits,dome,ball,lin,celeste` and `measure.sh <label> "crowd"` and `"fight"` against main: the crowd has the same load on both. `chapter N` films use the rules of a chapter without a story fight (`Trial.Filmed`), so nothing is won or saved. No builds and no headless pictures while somebody measures speed. In the Unity turn:
  - `bash Tools/live.sh unquiet` builds the bodies; the film words fighter, shield, caster, giant, eldest, eater dress the dummy.
  - Cold light: the brightest spot, its glow inside the opening of the cap (design lead). Eater: 1 light of its own, up to 7.
  - Lanterns of chapters 6 and 8 (`Trial.Show`, `Crush.cs`), now at x = -5.5: seen from the camera? The chest lights up at once when a light is torn off, 0.8 s before the flying light arrives; ask the fight lead to wait for it if it looks wrong.
  - Fall and blows of the Unquiet, `domes`, `field`, Dragon Flame's circle; then the checks and the cost with the same fight.
- **Coordinator, 29 December, 00:33** (saw the second film: halo "exactly right", send READY; it was sent before):
  - Dragon Flame's circle: plain strokes of even width, nothing pointed. Alone on top of e9ae616d as `claude/vfx-124` (b4e652c0), for 1.24 if it still fits; the same change is on this branch. Seen in the preview `area.py`, not in Unity.
  - Two domes one over the other: done with the dome below.
  - The Unquiet have no fire and no gold: `Hits.Look.Unquiet`, blue-green of their light, for their blows, their block and when they knock a hero over; the heart of a cold blow is no longer golden. Lightning stays blue. A hero who blocks with the arms throws no cold flames any more. Their fall (`Fx.Fade`, one call in `Foe.Update`): motes of their light rise, the light goes out last, a thin wisp of smoke is left. Blows seen in the preview `run.sh hits`; the fall is not seen yet. For 1.25.
- **The dome, 29 December, not in 1.24** (READY for 1.24 stays at e9ae616d; the design lead accepted all of it from stills). Order of the design lead. Compiles, seen only in the preview `python Tools/look/dome.py <picture> <out.jpg>` (real shader, above main, below now), not in Unity:
  - Plates before and behind the hero much thinner in the middle, lines finer than the rim, the sign before her faint, no plate over the outline.
  - Breaking by force: plates fly out less far, fall to the floor, half as big, gone after about 0.28 s instead of 0.34.
  - Two domes that overlap: only the rims stay (`Fx.Neighbours`, `_Near0`, `_Near1`), no flames of one rim before the other dome.
  - The design lead accepted it from the preview; the rim gets thinner towards the floor and closes there as a fine line (`dome-preview-2.jpg`). They judge the cold light when the first body stands in a scene: the brightest spot, but its glow stays inside the opening of the cap.
  - Next Unity turn: `film field,domes,Dome breaks` (`domes`: two overlapping domes with real heroes and the flames on the rim, one bursts after 3 s; do the flames cover heads?), `touch` with the ball check, the dome check and lin, `measure.sh` against main with the same fight.
- **Cold light of the Unquiet** in `Toon.shader`: `_Lamp` 1 lights field 6 of 16 of the palette, `_Lamps` 0 to 7 the Lantern Eater's fields 9 to 15; off for every other body. This light goes out last when they dissolve. Not seen yet: the bodies come with the fight lead.
- **READY for 1.24 after the second Unity turn, 29 December, 00:13 to 00:26** (`D:\AnimeArt\HeroGacha\work\vfx-turn-2`: `round.mp4` a whole round, `effects2.mp4` the corrected effects, sheets, checks).
  - Seen and good: Lin's face and arms free of fire, halo full, half and last piece, Sanctuary, star of the break on the enemy and gone at once. The flame on the enemy's shoulder still reached the cheek and is gone for good.
  - Who is who in a round of five against six: yes, except while fire domes stand; two at once hide the heroes in them. That was so before these changes. **Next work: the dome** (plates before Lin half as dense, the one plate that sticks out).
  - Checks: areas (0.9 %, passed twice, so the fault of the first turn was heroes standing over the rim), hits, lin, ember, celeste. "Enemy beside her is stunned" after the vow failed once and passed twice; the fight lead repaired the check (6bb34793: it waits until the enemy can be stunned again).
  - Cost, PC only, main aac28f35 against b7402b44: draw calls 481 against 523, set-pass calls 359 against 387, GPU 2.06 against 2.26 ms, main thread 8.96 against 9.42 ms. The fights were not the same (enemies left at the end 10 against 3), and main alone gave 505 the evening before, so it is not known how much of it is the effects. To be measured with the same fight and on a phone.
  - Also seen: when the dragon goes, flat pale yellow scraps fly about; to be redone.
- **READY of 9beb85dd was taken back.** The coordinator looked at the films and asked for four corrections. They are written, compile, and look right in the preview (`run.sh halo`, `burn`, `kick 1`; the star of the break has no preview), but are NOT seen in Unity yet:
  1. Fists: `Pyre.Face(head, reach)` makes all fire burn away before a head (`Blaze.shader`, `bare`). The large flames burn behind the forearm (`deep` in `Flames.Hands`), the veil and the light before the fist are weaker, the swirls thinner. With few stacks the fire is smaller (.5 to .85 up to a third), with 12 as before.
  2. Burning enemy: nothing before the face; the flame on the shoulder is lower and leans outwards.
  3. Halo: strong gold in two steps, dark edge at least a pixel wide, clear gaps, larger stars, a brown shade against light stones.
  4. Break: the call is now `Fx.Broken(Fighter who)`, the star sits on that enemy and is gone after 0.28 s, also in slow motion.
  - Next: (done, see above) a turn: `film stacks 2,stacks 12,burning 6,light sanctuary,light barrier,light barrier half,light barrier last,light break,field`, then `touch areas,hits,lin,ember`. `field` is the first round as it is played, five heroes and six enemies, whole picture: can one tell who is who? That film decides about READY.
  - Design lead, 29 December: Sanctuary had to be corrected before the release. Done, seen in the preview only: five petals instead of seven (none before the body), warm white and nearly solid at the tip, clear at the foot, thin gold edge, a fold, a dark shade on the floor under them. Also done: the smoke of the fists starts at the tip of the flame and is weaker; the star of the break is two thirds as large.
  - Design lead accepted Sanctuary from the preview. To look at in the film: the two tall side petals seem to end in a straight cut; if so, round the tips (no reason to hold the release). They still judge the burning enemy, smoke, star and halo from the Unity film: send them its place.
  - Design lead, for a later version: plates of the dome before Lin half as dense as at the edge, one plate sticks out at the upper right; more gold at the edge of the shot.
  - For 1.25 (fight lead, `claude/next-125`): `Lanterns.cs`, compiles, not seen yet: a ring of small lantern flames on the floor at `Trial.Light`. Chapter 6: `Lanterns.Keep(Trial.Light, through - Trial.Through, through)` in every picture, one flame goes out for each enemy who gets through, the last one flutters. Chapter 8: `Keep` with 6 less the swallowed ones, and `Lanterns.Swallow(Lanterns.Flame(left), giant)` when a light is taken. The light inside the giant belongs to its model (design lead). Needs a film scene.
  - Rules: nothing is ever fixed to a face (the new enemies have only a cold light in a cap there); cold blue-green belongs to the new enemies alone, no hero uses it.
  - Fire, burn, barrier and heal are for 1.24, the heavy attack with its rule for 1.25.
- **Open:** the areas check once more; Dragon Flame's slam filmed at 0.6 s; damage numbers of heroes who do not lead at 70 %; cost on a phone. Then the fire in the middle of the crater, once `claude/owner-fixes` is on `main`, and blue shots of enemies close up.

## Now (step 1): Lin burns

- Owner, 28 December: "bad fire . i want sth more of a burning . some of the original design is good, but idk u keep them . for this plz like cook sth u think is best". Free hand for VFX; show a film with idle, running and a punch before it goes in.
- Flames are no longer sprites: `Resources/Blaze.shader` fills one square per flame with moving noise (flames, forearm swirls, trail, light, floor light, smoke, embers: one mesh, one draw, `Pyre.cs`). `Flames.Hands` places them; `Alight.cs` (enemy burn) and `Footfire.cs` use the same flames. The fists glow in `Toon.shader`. Only the puffs of a burst are still sprites (`Cels.shader`, `Drawn.png`; the other cells of `fire_atlas.py` are unused and can go once the owner has said yes).
- `Tools/flame_look.py` shows the same sums outside Unity; change shader and script together. Preview: `D:/AnimeArt/HeroGacha/work/vfx-fire-burning`.
- **Not released.** To do: film in Unity, design lead's view, owner's yes, cost on the phone, brightness step, dragon slam and ultimate, dome break.
- Before this: the sprite fire (up to `6293c888`), seen in Unity and turned down by the owner as flat stickers.
- `live.sh holy` finds no team since 1.22 starts on the home screen (needs a fix in `HolyShow.cs`); the beam was filmed with a temporary scene in `FilmCheck.cs`, not committed.
- `Holy.Pulse` and `Holy.Blink` (stubs on `claude/celestia-next`, 46af6149): details in the fight lead's messages: pulse reaches `wide` (2.4 m), must read within 0.45 s. Ground rays: taper both ends if touched (design lead's wish).
- Fight lead's handover: `vfx-handover.md` in the coordinator's shared notes folder. Crater and chevron-free marks are done on `claude/owner-fixes`; still open there: the crater's middle fire (drawn edge, three flat steps) and chipped stones (`Design/crater`).

## Step 3, heal beam

- Branch `claude/vfx-heal-beam` (pushed): `main`, the two beam commits of the fight lead (`9faa7257`, `13879057`), then `e28984a8`: the look from the owner's picture (white-hot heart in three clear steps, drawn gold edge, soft glow, swirling ring, rising sparks). No flower and no petals (the petals of the first draft are out again, design lead and owner). Nothing of Celestia's body.
- Seen in Unity on Lin in the playground (`beam.mp4` in the folder above); largest step of brightness in the preview without Unity 7.7% (limit 8%). Next: design lead and owner; only then READY to the release lead.
