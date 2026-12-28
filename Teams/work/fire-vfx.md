# Better fire effects (looks only)

- **Task:** the owner, 27 December 2026: "I want all fire vfx better. can u cook sth like this https://www.youtube.com/shorts/T1U6ZH0RpDk like that just an example of my detail for vfx. not that I want to change our current skill". Now: Lin's fire: the arcs of her blows (joined), then the ball round the kicking foot and the flames on fists and feet (brief `D:/AnimeArt/HeroGacha/work/briefs/fight-fire-arcs.md`)
- **Held by:** worker "fire arcs" of the Fight team, branch `claude/fire-2` (from `claude/fight-lead`), since 28 December 2026
- **Status:** arcs, kick, fist and foot fire in release 1.4; burning enemies seen in Unity and good; footprints, great punches, slam, dome and dragon ready for the lead, not seen in Unity
- **Plan:**
  1. [x] Log
  2. [x] Picture of today's arcs (`Tools/look`, left half)
  3. [x] One kick as thread fire, looked at and mended
  4. [x] The other blows: hooks, straight streaks for jab and liver, knee, both counters
  5. [x] Checks, pictures, READY
- **Result:** new `Swing.cs`, one line in `Fighter.cs` calls it. `Threads.cs` and `Resources/Thread.shader` restored (they had gone with the swirl, commit 372e601), `Threads.Layer` added. Compiles, comments check clean, `Tools/look` without WRONG, both facings. Brightness from one picture to the next at most 0.2 % at game distance (before 0.11), 1.5 % close up (before 1.0), limit 8 %. Corner points against the arcs before: hooks 1.27, jab 1.21, liver 1.17, kicks 1.23, knee and wide punch 0.95, weak point 0.84. A blow lasts 0.36 to 0.58 s (before 0.22 to 0.36), so two can lie over one another in a fast chain. Pictures: `D:\AnimeArt\HeroGacha\work\fire-vfx\arcs-*`
- **Next step:** live test in Unity (below), then the owner's yes; after that the other fire effects: slam and explosion, giant fist, fire on fists and feet, burning enemies, Fire Dome, the dragon
- **To look at in Unity:** attack 1 and 2 of Lin with stacks (none without), both facings: the arc sits at fist and foot; the far part is hidden by her body; jab and liver streak lie along the forearm; flying knee and both counters; enemies and the other heroes keep their old arcs
- **Decided by the worker:** only Lin's arcs change (other heroes and enemies keep the old ones, skills keep their own); the liver hook is a streak although its pose counts as swung; only the kick is drawn large (the weak point counts as a middle one); fire grows with her stacks as before

## Second step: the kick, the fists, the feet (28 December)

- **Result:** new `Wind.cs`: three coils and a clean line of threads round the shin, two threads along the way of the foot, three sparks; they start small, grow to the hit, and go in 0.14 s when the arc starts. One line in `Fighter.cs` calls it instead of `Fx.Charge`. `Flames.Lick`: for Lin (`Ruled`) 3 to 5 thin tongues and one thread per fist and foot instead of the patch; all in the one mesh of `Threads`. Others keep the old flames.
- **Checked:** compiles, comments clean, `Tools/sim` builds, `Tools/look` without WRONG, both facings, few stacks. Brightness from one picture to the next: game distance 0.19 % (ball 0.39), close 1.9 % (ball 3.8). Corner points: kick 186 (ball 198); a fist or foot about 76 (old flame about 75 at 30 pictures a second).
- **Sim build:** broken since the first step's commit (`Swing` was missing from the stubs), mended with stubs for `Swing` and `Wind` in `Tools/sim/Game.cs`.
- **Decided by the worker:** the wide counter punch also winds round the forearm instead of the ball; without stacks no ball and no winding (before, the ball showed without stacks too); Lin's flames in her skills are threads too, as they sit on the same fists and feet.
- **To look at in Unity:** attack 1 and 2 with stacks, both facings: the leg stays visible, the arc takes over at the hit; rear fist at guard, its tongues beside her head; flying dive and dash (the thread along the way is drawn long); skills with full fire; 0 stacks.
- **Pictures:** `D:\AnimeArt\HeroGacha\work\fire-vfx\arcs-wind-*` (old left, new right; west and few stacks: new only). The dark figure is a stand-in.

## Third step: burning enemies, the rear fist (28 December)

- **Result:** new `Alight.cs`, `Fx.Ablaze` calls it for red fire: tongues at thigh, shin, hip, forearm and shoulders on the outline, one or two threads winding up from level 2 and 4, small sparks. Stacks alone: two small tongues. Level 1: four places, level 2 to 3: five, level 4 on: six; taller up to level 6. The cold fire of enemies on heroes keeps the old drops. `Threads.Room` keeps fire off a face.
- **Rear fist:** `Flames.Lick`: near the face the tongues start at its edge and go up and back, or away from it where that would cross it; the thread along the way ends before the face (it was the line across her nose, left by the fist coming back from a punch).
- **Cost of one burning enemy:** before, 3 to 7 drops at a time, each 495 corners and a draw of its own (about 1650 to 3300 corners), and a particle every 0.15 s. Now at most 208 corners, no draw of its own (all enemies lie in the one mesh of `Threads`), no particle.
- **Checked:** compiles, comments clean, `Tools/sim` builds, `Tools/look` without WRONG. Brightness from one picture to the next: burn 0.03 % at game distance, 0.13 % close; Lin's film 0.14 % and 1.8 %. Everything moves with `Time.time`, so it stands still while `Fx.Paused` (HitCheck).
- **Read by the worker:** "1 to 6 stacks" as the burn level on the badge (5 stacks make one level).
- **To look at in Unity:** an enemy at level 1 and at 6, many burning at once, a lying and a giant enemy; her guard from both sides.
- **Pictures:** `D:\AnimeArt\HeroGacha\work\fire-vfx\burn-*` and `guard-*` (stand-ins).

## Two short checks first (brief fight-fire-2, 28 December)

- **`linc`, "answer to a block by chance: 1 hit WRONG, stacks 2 and 0": game fault, mended (561fe35).** A thrown star arrived in the picture in which the counter started. She was safe only from her next picture on, so she evaded the star, the punch was gone and only the weak-point blow of the evade landed. She is safe at once now. `linc 0 256 lin`: no block or evade line WRONG; left are two lines that were there before (times differ by 333 ms; next one within the rest). Mixed, 64 fights: 10.73 rounds before, 10.70 after.
- **Unity, "hits alone ... covers 0 %": game fault, mended (e094e6a).** While the game is paused the camera shake did not die down and got a new random offset every picture, so the whole view trembled (51 to 78 % of the sign's square moved by itself). The offset holds still now, also in the player's pause. The line says "not judged" instead of WRONG when more than a quarter of the square moves and the sign reads small. No limit raised. Not run in Unity.

## Fourth step: her steps (28 December, db0cbb6)

- **Result:** new `Footfire.cs`; `Fx.Track` calls it for red fire: five tongues that lick back against the way, a rim where the foot pushed off, dim red on the floor, two sparks. It ends in stages, the bright middle first. Same life (0.62 s), same places, same rhythm. The cold fire of enemies keeps the drop.
- **Cost:** 100 corners for a print and no draw of its own (before 495 corners and a draw).
- **Decided:** width about 0.3 m, height up to 0.24 m (the drop was 0.35 m); the thrown crescent's track on the floor uses the same prints.
- **Pictures:** `D:/AnimeArt/HeroGacha/work/fire-vfx/steps-game.jpg`, `steps-side.jpg` (before: `lin-attacks/unity-7705b57/fk.jpg`, `a2s.jpg`). Brightness from one picture to the next at most 0.23 %.

## Fifth step: the punch after a block and the giant fist (28 December, 3522341)

- **Result:** new `Thrust.cs`. Wide punch: dark red rays on the floor, a clean bright bow at the front, a torn darker one behind it, tongues that lean forward; the fist of fire burns away sooner. Giant fist: a wake of thin threads, a forward spray where it bursts instead of `Boom`. Every giant blow of red fire that lands: streaks and two bows on the way of the blow instead of a burst of balls and a wall of flames (two puffs of dust instead of four).
- **Same:** area of the hit (3 m, 55 degrees each side), times, size of both fists, marks on the floor, signs, damage.
- **Decided:** the slam keeps its own burst and wall (they are changed in the next step), only the ones at each enemy hit are gone; a giant blow of cold fire keeps both.
- **Cost:** wide punch at most 390 corners, each spray and the wake 242, all in the one mesh of `Threads`; most in one picture with three enemies hit 1048. Gone: the broad strips, nine thrown tongues, and per giant hit a burst of 8 and a wall of 9 to 13 tongues.
- **Pictures:** `punch-fan-game.jpg`, `punch-fan-side.jpg`, `punch-fist-game.jpg` in the same folder (before: `bc.jpg`, `bcs.jpg`). The fists are meshes and not in these pictures.
- **To look at in Unity:** film "Block and counter" (and side); steps: "run 0" to "run 315", "long dash", "Flying knee". The giant fist is no longer on Lin's buttons: only the counter of the other classes and the Autopilot picture "fist" fly it.

## Sixth step: her slam, her dome, her dragon (28 December, 8cde5d5, 8703365 and the next)

- **Slam (Dragon Flame only):** instead of a burst, a wall of flames, a column and three pillars of broad strips: a clean ring running out to 2.9 m, tongues on it, a torn darker ring and rays, strands that twist round each other with dark between, the same small for the three. Smoke from 14 puffs a second to 6. The dragon, the crater and the dust stay.
- **Fire Dome:** the flames on its edge, what flies when it breaks and the ring of the blast are threads. The clean ring ends at 1.4 m, the reach of the rule. Plates and marks stay.
- **Dragon:** mane, back and tail are threads, and short wisps stream off its flanks. Body, head, whiskers and claws stay.
- **Cost:** all in the one mesh of `Threads`, at most 2592 corners in one picture for the slam, 908 for the dome, 524 for the dragon; fewer than the old strips of the slam (about 3500 by count of its calls, not measured).
- **Pictures:** `slam-game.jpg`, `slam-side.jpg`, `dome-game.jpg`, `dragon-game.jpg` in `D:/AnimeArt/HeroGacha/work/fire-vfx/`. Meshes (dragon, plates) are not in them. Brightness from one picture to the next at most 2.2 % (slam, close), 0.8 % dome.
- **To look at in Unity:** the Autopilot pictures of the cyclone ("cyclone0..7", "slam0..4") or a film of "Dragon Flame"; "Dome breaks" with "side".

Limits: skills, times, sizes, hit areas and behaviour stay. The design stays our own, the reference only shows the level of detail. Heroes, bars and numbers stay readable. Phone: little overdraw, no flashing (at most 8 % brightness from one picture to the next). Free only, no downloads.

The owner's picture of today: `D:\AnimeArt\HeroGacha\work\fire-vfx\owner-now-2026-12-27.png` (Dragon Flame's cyclone: flat orange bands with a few ragged edges, one tone).

## What makes the reference look detailed

A film of 27 s, "5 Fire Spells in Unreal Engine 5", five spells: a beam, a slash, a round shield, falling rocks, a whirl around a rock. Watched picture by picture on 27 December. We copy none of these shapes. The points, most important first:

1. **Many thin threads, not one band.** A stream of fire is 20 to 40 hair-thin streaks that run along the flow, each with its own length, width and brightness, with dark gaps between them. Our bands are one wide body with a torn edge.
2. **Five tones, very unequal in size.** Cream (little, only in the threads and at the root), yellow, orange, saturated red, almost black crimson. The dark red lies behind and outside, so the bright threads stand out. We show mostly one orange.
3. **Three sizes of form at once.** Large: two to four arms that give the direction. Middle: single flame curls at the rim, each a small hook that bends the way it flies. Small: sparks as short thin lines along their flight, and dark flakes.
4. **Layers with their own speed.** Dark layer slow, bright threads fast, curls at the rim slower and jerky, sparks fastest. 
5. **Clean lines beside torn ones.** The slash is framed by two thin smooth bright arcs, the torn flames lie between them. The eye reads the clean line, the rest is richness.
6. **The ground answers.** Dim red light on the floor, a ring like a glowing thread with an uneven outline, cracks that stay hot a moment longer.
7. **It ends in stages.** The bright core goes first, then orange, then dark red curls that shrink, last sparks and flakes. Nothing fades as a whole.
8. **Quick in, long out.** Full size after 0.1 to 0.2 s, then it rests, then stage 7.

What we do differently: our own shapes, the thin dark drawn line of our figures, no white glare over the bodies, flat colours without a wide glow (phone, readability).

## Log
- 27 December, evening: reference watched, points written down. Next: our own code.
- Threads, first try: one broad cream surface. Cured with less body, more noise, 14 threads for an arm and less heat.
- Found by measuring: the ends of some strips were no numbers (power of a sine just below 0). Cured with `Whirl.Hump`; `Tools/look` now says WRONG when that happens.
- Measured outside Unity, 1.2 s leap: brightness changes at most 0.8 % from one picture to the next (old 0.5 %, limit 8 %); fire covers 9 to 13 % of the picture (old 6 to 8 %), its shader asks for 4 noises a point instead of 5.
- 27 December, night: "need better squirl instead of just 2d". `Whirl.Lay` lays bands on the wall of a column (range 1.4 m, 2.1 m high) that opens towards the top: 6 strands, 7 clean lines, curls, sparks. Strands behind the middle are darker and hidden by the bodies, those in front brighter. `Threads` sorts by distance. 1024 corner points instead of 1320, brightness steps 0.8 % (limit 8 %). `Tools/look` can draw dark figures into the middle now: `bodies = [[x, y, z, lean], ...]`. If too full or too bright: width .16 / .25 and heat .80 / .62 in the loop "The strands". Next: the live test and the owner's yes, then the arcs of the kicks.
- 28 December: task taken over (arcs of Lin's blows).
- 28 December: `Swing.cs` built and looked at outside Unity. Square patches where strips lay in one another (drawn by distance, piece by piece): cured with `Threads.Layer`. Old `Tools/look` could not build from a fresh checkout (`look.csproj` was ignored by Git, `Whirl.cs` gone): project file added, cyclone view replaced by the arcs.
- 28 December: fire-2: two checks, footprints, great punches.
- 28 December: fire-2: slam, dome, dragon.
