# Art storage

How sessions work together (main session, child sessions, reports, shipping): [WORKING.md](WORKING.md).
Finished art lies in `D:\AnimeArt\HeroGacha` and is copied to the owner's Google Drive (`HeroGacha / Art storage`), not into Git. `Storage` holds only the old `red-hero`; how to put it back: `Storage/README.md`. Never change stored files, only copy them out.

# One 2.5D look (26 December 2026, evening): the newest notes, they replace older ones where they differ
- Aim named by the owner: Guilty Gear Strive. Figures, stage and effects must look like one drawn 3D world: hard plain tones, ink lines, no blur, nothing that looks like a flat picture stuck on.
- Stage: real 3D, built by `Assets/Editor/Stage.cs` (temples, gate, trees, lanterns, volcano; meshes in `Assets/Stage/Arena.asset`, about 104,500 corners; far pieces have no ink line). Shaders: `Stone`, `Floor`, `Flame`, `Haze`, `Sky`, common air and light in `Stage.hlsl`. Drawn textures: `Tools/floor.py` (paving), `Tools/clouds.py`, `Tools/stage.py` (stone brushwork from the owner's picture).
- Camera (`FollowCam`): low, with a shifted lens, pushes in on heavy hits. `FollowCam.Side` and `Side` in `Noise.hlsl` are now the plain place in the room.
- Effects: solid meshes made in `Fx.cs`, drawn by `Cel.shader` (swing, spikes, ring, fire column, phoenix, shield, stars) and `Puff.shader` (balls of fire and dust). They are eaten away, never faded. Painted sheets are gone (last in commit b4ea97d), the owner found them too 2D.
- The fire flicker in the vertex part of `Cel.shader` is for the fire column only; on other shapes it tears them.
- Hero: trained but slim build (`muscle` in `make_red.py`: round shoulder, biceps, triceps; stronger back, thighs and calves). The bun sits low at the back of the head, or the head looks too long. The fringe follows the owner's drawing. `palette.png` has room for 16 colours only.
- NEW VIEW, order of the owner, 26 December 2026: "re-angle our entire play screen" after a picture of GrandChase; they want that art style and, later, a gacha auto battler. It replaces the side view and the rows; older notes about rows, the shifted lens and flat figures no longer hold.
  - `FollowCam`: steep from above; goes down to her face for the finisher (there the old temple is still seen behind). Flat effects turn with `FollowCam.View`.
  - Everybody moves freely on the floor (`Fighter.Aim` = where a move really goes; `Face` turns the body less than that, so the pose stays clear). Head 24 percent larger and lifted to us.
  - Ground: `Tools/ground.py` paints `Assets/Stage/ground.png` (moss, worn slabs). Plants and stumps: `Stage.Plant`, `Stage.Stump`. Bars stand over the heads: hers green in four fields with a badge, enemies red.
  - Not done: automatic fight, a team of heroes, phone test and cost of this view.
- CHIBI IN THE FIGHT, GROWN IN THE CUTSCENE, order of the owner, 26 December 2026 (replaces the League build and the lifted head below):
  - Two models on one skeleton. `Fine(true)` shows "Full" with all bone scales 1 for everybody (close-up); otherwise "Body" with the sizes in `Joints.Wake` (about 1.4 m, large head, small chest, short limbs). `stout()` in `make_red.py` makes the limbs of "Body" thicker, because short bones shrink them. `Poser.Size` must be told the build too.
  - Never tilt her head up to the camera: the owner rejected it twice. The chin is level, the fringe is shorter in the fight, the camera slope is 44.
- EFFECTS MAY HAVE MORE DETAIL THAN THE BODIES (owner, 26 December 2026, with two tutorial videos). What we took from them: an effect is several simple layers in order, not one shape. Charge (torn stripes close in on a white core), burst (core, torn shell, petals), crown of thin rays that opens FROM THE MIDDLE so the bodies are free again, lightning lace and whirl on the floor, curling threads. Fast start, slow end. One cold second colour (violet for the hero, blue for enemies) as an accent only: a first try with much flat violet hid the fire.
- ONE FLAME FOR ALL EFFECTS, order of the owner, 26 December 2026 (replaces the layers above and the feather phoenix): they love the fire on fists and steps, everything else follows it. `Blaze.cs` collects strips of flame during a picture and draws them as one mesh with `Fire.shader`. Laid by hand: `Strip`, `Spiral`, `Wing`, `Bird`; living by themselves: `Throw`, `Burst`, `Wall`. No violet, no white stripes, no spikes, no plates. Enemies have the same fire in teal.
  - Ultimate, in `Hero.Scene` and `Fx.Quake`: red night (`_Night` in `Stage.hlsl`), flames climb, wings burst from her back, the phoenix raises its head, wide view, dive, black-white-red picture, ring of fire, the phoenix rears up, its print burns on the floor for 4 s. Small wings during the fight were tried and refused (busy, spiky, they hid her); instead the fire on fists and feet grows with the stacks.
  - LINES, owner, 26 December 2026, after a Chaos Zero Nightmare clip: thinner. Bodies: thin line in a darker tone of the part itself, never black. Effects: no ink, only a deeper tone of the fire at the edge. The guard is a clear glowing bowl with a bright rim (`Shell.shader`) with the fire running over it.
  - Learned: long feathers need a coarser tear (`grain`) than small tongues or the shape is lost; every strip needs pointed ends; nothing big in front of her at the moment of the blow. The live command `bird` draws the phoenix without playing. Cost on the phone is not measured yet.
- JOINTS AND LEAGUE VIEW, order of the owner, 26 December 2026: shoulders and joints were bad; study how League of Legends shows its champions and follow that.
  - Joints: helper bones `Fix_*` (made in `make_red.py`) stand in shoulder, elbow, hip and knee; `Joints.cs` turns them half as far as the limb and lets the twist of the upper arm run out. Weights: `arm`, `leg`, `pelvis`, `trunk` in `make_red.py`. A new body needs these bones too, or its joints pinch.
  - Look at joints without playing: `bash Tools/live.sh bones` (also `bones left`, `bones front`, `bones full`) draws every key pose large into `Logs/bones.png`.
  - View: 50 degrees down with some perspective (`FollowCam`; Riot gives no number for its angle, ours is judged by eye). Head, arms, hands and boots larger only in the fight (`Joints.Build`), true build in the close-up. Light above, dark feet (`Toon.shader`); ground duller than the fighters (`Floor.shader`).
- The owner approved this look on 26 December 2026 ("now we got a hold of the direction") and asked next for better animation after Guilty Gear, a simpler body in fights, better effects and the dome.
- Motion, learned from Guilty Gear Strive (frame counts from the thesis diva2:1769414, poses from Dustloop): wind-up 6 / 11 / 14 pictures of 60 with one pose held for most of it, the blow itself 2 to 5, hit-stop about 13 to 14 on medium and heavy blows, whoever is hit stands in the hurt pose at once and trembles. Our motion stays smooth, only its timing and poses follow this.
  - Order of the owner, 26 December 2026: recordings only for the basics, otherwise "no limit" on motion. So stance, all blows, dome, being hit, flying and winning are our own key poses (`Poses.cs`): drawn back, on the way, thrown. `Poser` puts them on the bones, `Fighter.Stage` and `Throw` choose and time them. Running, dodging, falling down and resting are still recorded.
- Effects: round dense meshes, soft edges, colour from white heat to deep red (`Cel.shader`, kinds in its head). Arcs end exactly at fist or foot (`Fx.Sweep`, `Blow.swing`). The owner does not want needles, zigzag edges or few polygons.
- Two bodies on one skeleton, both from `Tools/make_red.py` (parts in `Tools/red_parts.py`, run twice): "Body" for fights (about 14,000 faces, no small parts) and "Full" (about 30,000) for close-ups. `Fighter.Fine` switches. `--low` at the end shows the simple one in the review pictures. Enemies only have the simple one.
- Finisher: `Hero.Scene` = close-up with the full body and dark bars (`FollowCam.Close`), phoenix behind her, then the straight right.
- Block = spinning dome of hexagon plates with runes (`Fx.Shine`, `Dome.shader`), after the owner's sheet and Neji's rotation in Naruto. A blow against it stuns the attacker; a shot is thrown back (`Hero.Deflect`). Enemies throw stars from a distance (`Foe.Shoot`).
- Guard: boxing hands, front fist at mouth height, the other beside the chin, set in `Fighter.OnAnimatorIK`.
- Held poses were tried a second time and removed: the owner wants smooth motion.
- Not measured on a phone: what the 3D stage costs.

# Face, stage and fire (26 December 2026, afternoon): this replaces older notes below where they differ
- The owner wants to see her face. `Fighter.Present` turns body and face towards us (`FaceTurn`), never shows her back (`extra`), and stretches the hitting limb along the fight line (`Stretch`). The setup measures for each blow the raised pose, the turn and whether its mirror image is used (`MoveSet`). This replaces "figures face only left or right" and "never turn toward the viewer".
- Blows must read like karate for judges: raised pose, fast hit, then the stretched pose is held (`Strike.hold`), deep stance for punches.
- Lines: `Contour` in `Toon.shader` draws a line wherever one part lies in front of another, seen from us (needs the depth texture, set in `Setup.Pipeline`). Mouth and nose are painted by `Tools/paint_face.py` (run it after `make_red.py`).
- Stage: see "One 2.5D look" above. The owner's picture `Design/stage/layers.webp` is only the model for it.
- Effects: see "One 2.5D look" above. The owner's sheets `Design/fx` are only the model for them.
- Seen in Chaos Zero Nightmare and Epic Seven videos: white-hot heart with soft glow, curled tongues that dissolve from inside, a star at the contact, colour on the floor, a darker stage for a moment, embers and smoke afterwards. The owner found hard ink splashes too sharp.
- Moves of fire: Hit during a dodge = Wave, Hit while blocking = Lava, finisher = Phoenix. The Hit button shows the name.
- The owner wants blows that travel, not standing ones. `Strike.flow` plays the recorded steps into the blow while the body moves; `follow` makes her press after a hit; `hop` lifts her. Chain: jab, step hook, knee, right hook, MMA kick (the owner likes this kick: keep it as the ender). Stick towards the enemy from the third blow on: roundhouse, side kick, MMA kick. Hit while running: flying knee. Enemies use the same moves and sometimes block light blows. The owner named Battle Realms as a good example of two-character combat.
- Head: `Fighter.Nod` holds it on a spring, so it dips with the steps, coils before a blow and whips into it. The owner cares about head movement; never let her look up while running.
- Face: `Mood.cs` plays the VRoid expressions that `Tools/make_red.py` keeps (anger, shout, pain, joy, blinking). The owner wants a short, round, cute face: `cute()` in `make_red.py`.
- Hair: fringe, side strands and bun hang on bones of their own (`LOOSE` in `make_red.py`, `Sway.cs`). The braid may not cross the face.
- The stage moves a little (clouds, lanterns, fires, lava). The owner wants life in it, but no heavy cost.
- Checks: `bash Tools/live.sh show` plays every attack once into `Logs/show`, `Tools/moves.py 0` joins them; `demo` is the automatic fight, `combo` only the plain chain; `Tools/faces.py` enlarges her face from the `show` pictures. Do not build while the game plays: the hero then loses her skeleton until the next build.

# Current direction (26 December 2026): playable 2D side-view fight with 3D bodies
The owner said "Yes, playable 3D": a controllable hero (run, dodge, four-hit combo, finisher), touch controls. First only a test of whether it feels good.
- Code: `Assets/Game`; one-click setup: `Assets/Editor/Setup.cs` (menu Game / Build test fight). It runs: hero, enemy, combo, finisher, hits, hair springs, camera, touch buttons were checked by picture in the editor.
- Working live in the owner's open Unity window: `bash Tools/live.sh <word>` (refresh, build, play, demo, stop, state, window, layout, text, quit) writes `Logs/live.txt`; `Assets/Editor/Live.cs` does it. "demo" lets the autopilot fight and saves pictures in `Logs/demo`; `Tools/sheet.py <start> <step>` joins 12 of them into `Logs/look.png`. Run it with `D:/AnimeArt/env/Scripts/python.exe` (plain `python` hangs). After `refresh` wait about 9 seconds, then look for `error CS` in `Logs/editor.log`: `demo` still answers ok when the code does not compile.
- After a change in `Setup.cs` run `build`. Only one Unity may hold the project, so no command-line build while the window is open.
- Hero: Unity-chan in her "Candy Rock Star" outfit, from github.com/unity3d-jp/unitychan-crs, official. Licence texts (version 1.01, 2014) lie in `Assets/UnityChan/License`: free and paid games made with Unity are allowed up to 10 million yen of sales a year; the licence logo must be shown; no adult content. Unity mentions a newer version 3.0 that could not be opened: read it before release.
- Moves: `MOVES.md`.
- Android Build Support is not installed for 6000.6.7f1.

# The hero is our own now (26 December 2026)
The owner asked for a better body, face and dress and said "Yes, new hero". She is a clearly adult fighter made in VRoid Studio, with a closed collar, dark dress with gold edges and red hair.
- Change her: open `hero.vroid` (main folder) in VRoid Studio, export as VRM 1.0 to `hero.vrm`, then `blender -b --factory-startup -P Tools/vrm2fbx.py -- hero.vrm Assets/Hero`, then Game / Build test fight.
- `Assets/Editor/Vrm.cs` makes her human skeleton and sets colours (`_Dye` turns only the red cloth dark, gold stays). Chibi sizes: `Chibi.SizesForOwnHero` (4.1 heads, legs 43%; the owner asked for a bit less chibi); face: `Chibi.OwnFace`.
- Running is back, but low: the owner tried hops and then asked for a run with a lower posture. The run is the recorded one; `Fighter.OnAnimatorIK` sinks the hips and leans the body (`Drop`, `Lean`). A recorded low run from Mixamo would be better still.
- Look since then: like Epic Seven, bright and drawn. The owner found the ruined city very bad, so it is gone (last in commit 53ea698): `Sky` and `Ground` are a plain stage until a painted background is chosen. Thin lines in a darker tone of the colour, one soft shadow. Held poses (15 a second) were tried and refused: the owner wants smooth motion.
- Fighters never turn toward the viewer, also not to cheer: always the same side view.
- Attacks skip frames: raised pose, then at once the hit (`Fighter.Skip`), hidden by shades and a painted smear (`Fx.Shade`, `Fx.Smear`). Dodges and thrown bodies leave shades too. The step forward happens inside the skip.
- Feet: `Fighter.Stand` lifts the body whenever a recorded pose puts a sole below the floor.
- Hair (`Sway`): strands with weight, fixed length, a bend limit and collisions with head, trunk and floor; short strands keep their cut. The skirt is `Cloth`.
- Shades are kept quiet so she stands out: `Fx.DrawTrail` collects them, `Soft.shader` lays them behind all figures, without blur (the owner took the blur out); a "ghost trail" as the owner asked: copies in the figure's own colours (pass `Ghost` in `Toon.shader`), each in its own pose, fading towards the tail. Refused before: strong blur, one flat colour, too few copies. The look follows "Ghost Trail Effect" in the Asset Store (paid, not used).
- Block (hold; now the dome, see above) and counter in `Hero`: `Parry`, `Answer`. Blocked in the first .2 s: no damage and the enemy staggers. A dodge while an enemy strikes opens a counter too. The Hit button then says Counter. The guard is Mixamo's High Center Block, held at the moment both hands are up (`Setup.Guard`); the counter move is `hit5` (Mma High Kick).
- Fight physics in `Fighter`: heavy hits launch, bodies bounce once, slide, and knock over friends (`Bowl`); hits in the air keep a body up; `_Stand` in `Toon.shader` squashes, stretches and shakes the drawing.
- The spinning kick is out, the owner does not want it. The finisher is a rush of four quick punches and a heavy hook (`Hero.Rush`).
- Shown now: the hero the owner designed (`Design/ref`). Rebuild her with `blender -b --factory-startup -P Tools/make_red.py -- hero.vrm Assets/Design [folder for pictures]`, then Game / Build test fight. All sizes and colours are in that script; colours are plain fields in `palette.png`. Braid, hip panels and tassels hang on bone chains with "tail" in the name, so `Sway` moves them.
- Used only when `Assets/Design` is missing: the owner's borrowed VRoid model from `Assets/Guest` (not in git, private play only, see ASSETS.md), made with `Tools/vrm2fbx.py -- F:/838906546870784730.vrm Assets/Guest`. `Vrm.Borrowed` finds her by the folder; she keeps her own proportions and colours (`Chibi.SizesForBorrowed`, `Vrm.Lent`). Her skirt has no bones and goes with the thighs.
- Before that: `Guest` showed Mei Lin (now `Wanted = false`), because the owner wanted to judge the size. She came with 1.63 m and 5.7 heads; the owner asked for a slightly smaller body, so `Chibi.SizesForGuest` shortens body, arms and legs, slims the thighs and leaves the head. For a release `Guest.Wanted` must be false and `Assets/Guest` gone: see ASSETS.md.
- Cloth: `ClothRig` (setup) puts rings of bones into skirt and sleeves, `Cloth` (game) lets them fall, swing and stay outside legs and arms.
- Camera (`FollowCam`): looks 22 degrees down and shows 4.4 m, so a team fits; a figure fills about a third of the picture height. Figures are still drawn exactly from the side: `Side` in `Noise.hlsl` stands them upright in the picture, `FollowCam.Side` does the same for effects and bars. Everything new that belongs to a figure must go through it.
- Rows: fighters stand at different depths (`Fighter.home`), the hero in row 0. An attack crosses to the target's row inside the skip; hits count only within one row.
- Without `Assets/Hero` the build falls back to Unity-chan. The enemy is still the same model as a dark body.

# Start here (26 December 2026)

## What the owner wants
- A gacha hero game, playable offline: collect heroes by drawing them, build a team, fight.
- Battle and card art in the style of Chaos Zero Nightmare: flat anime art that moves, 2.5D look, one side view.
- (Replaced on 1 January 2027 for the proportions: `Design/MODEL_RULES.md`, "Proportion standard".) Heroes about 3.6 heads tall, up to 7 on the field: melee, ranged, spells. They must stay small enough on screen.
- Real action animation: fast, heavy hits, human poses, no stiff or odd limbs.
- Earlier they said of the last game "this is not a card game"; now they ask for "some card art". Ask whether cards are only the hero pictures or also the way to fight.

## What failed before
"Path to Origin" (web game in ShinigaCim) was cancelled today. Drawn frames, own 3D models, posed dolls and picture models never gave good action. Art was the blocker, not the engine. So action animation must come ready-made.

## Money: the owner wants only free (said on 26 December 2026)
No hired animator, no paid assets, no Spine licence. Only assets whose licence allows free use in a released game.

## Plan
1. Pick free ready-made animation first, then the look around it. Show the owner a few free candidates moving before building anything on one.
   - Recommended to the owner: anime 3D hero with flat toon shading, seen from one side, moved by free recorded human motion (Mixamo: Adobe's FAQ allows royalty-free use in games, but not passing the raw files on). The owner disliked earlier 3D heroes, so show it moving first and accept a no.
   - Second: free ready-made 2D heroes. The search found an archer with 8 animations (Chibi Archer by Ahmad Ali Zain, itch.io, art made with AI help) but no free melee anime hero.
   - Unity-chan is free under her own licence with credit; the official terms were not read yet.
2. One battle with that hero: idle, light attack, heavy attack, skill, hurt.
3. More heroes only if the owner likes that one.

## REJECTED too (26 December 2026): still paintings
The owner's words: "i want playable animation . not some lame artwork". They want bodies that move and that the player controls. Do not offer still art, cut-ins or card battles again.
The owner chose "Change the game": heroes are still paintings; camera, depth, light and effects do all the moving. Nobody walks or kicks.
- Test battle: `D:\AnimeArt\still\demo` (serve it on port 3021): `battle.js` holds the timing, depth shader, ink frame on the hit, sounds. Paintings are our own designs, made by `D:\AnimeArt\still.json`; `depth.py` makes the depth pictures from hand-set outlines.

## STOP: read this first (about animated bodies)
The owner rejected the captured-motion demo on 26 December 2026: movement, look, impact and the whole direction. Their bar is "nearly the same art" as Chaos Zero Nightmare or Epic Seven, and they want only free. Those two do not fit together: every free route was tried and refused. Do not start another free art test. First the owner must choose: pay for one hero, or change the kind of game.

## Method shown on 26 December 2026 (REJECTED by the owner)
Recorded motion on a 3D hero, corrected, captured from the side as flat pictures with outline, then timed with effects.
- Page: `D:\AnimeArt\origin\demo\steps.html` (serve that folder on port 3021). Private: the hero on it is borrowed and must never enter this game.
- Scripts in `D:\AnimeArt\preview`: `act.py` puts a recording on a hero and corrects it (lean, leg height, stretched foot, fists), `toon.py` renders the flat look, `pack.py` cuts the pictures, `D:\AnimeArt\origin\video\smear.py` paints smear and wind.
- Motion: roundhouse from the CMU collection, `135_07.bvh`, frames 700 to 868. CMU's usage terms were not read yet: read them before anything ships.
- Learned: pin every drawing to the ground line; close the fists; play the recovery as the chamber backwards.
- Still open: our own free hero, loose hair and cloth motion, a drawn face for the side view.

## State of this project and PC
- Made from Unity's own 2D (URP) template with editor 6000.6.7f1. The licence works.
- Android Build Support is NOT installed for this editor. Add it in Unity Hub (Installs, the editor, Add modules), with its SDK, NDK and JDK. Add it to 6000.6.7f1, not to a newer editor.
- Spine is NOT added and must not be: a released game needs a paid licence.
- RTX 3070 8 GB, 32 GB RAM. Other Claude sessions use the same PC. Ask before long heavy work.
- Picture model for still card drafts: ComfyUI in D:\AnimeArt\comfy, runner D:\AnimeArt\origin\video\make.py. It takes 2 to 3 minutes a picture.

## Timing of a hit (from a sheet the owner likes)
- Hold the chamber pose, then almost no in-betweens to the hit. Never ease into the hit.
- Overshoot for 2 ticks (60 a second), then ease back to the main pose.
- Freeze attacker and target on contact: light 8, medium 12, heavy 16 ticks. The target moves after the freeze.
- Fast limb leaves a smear and a wind trail in its own colours.

## Moves in use (26 Dec 2026)

Fifteen Mixamo moves are in `Assets/Moves` (not in git: raw files must not be passed on): Fighting Idle (in a fight), Idle (nobody to fight), Center Block (the one described "High Center Block"), Fast Run (In Place), Standing Dodge Forward, Lead Jab, Cross Punch, Hook Punch, Side Kick (combo end), Mma Kick (the one described "Mma High Kick", counter), Roundhouse Kick and Hurricane Kick (both unused), Head Hit, Falling Back Death, Victory. Settings: FBX for Unity, Without Skin, 60 fps. The owner is signed in to Mixamo in their own Chrome; Chrome saves to `F:\`.

## Feet (26 Dec 2026)

Every Mixamo file starts in the middle of its move, and Unity took that pose for flat feet, so feet came out bent and sunk. `Setup.Skeleton` now uses the skeleton of the Victory file (it starts standing straight) for all moves: keep that file. Running legs follow the travel speed (`pace`). Check: command line `-executeMethod FeetSource.Check`, then look at `Logs/feet.png` and `Logs/feet.txt`. The fighting stance has lifted heels in the recording itself.

## Look (26 Dec 2026): toward Chaos Zero Nightmare, our own designs

The owner asked for this direction. Muted dark world, one strong red, ink black.
- `Toon.shader` recolours the hero (silver hair, charcoal and crimson clothes; set in `Setup.Body`), adds an ink line. The enemy is the same model as a black body with glowing cracks (`_Void`).
- World: `Sky.shader` (black sun), `Ground.shader` (wet slabs), ruined city built from blocks in `Setup.Scene`, always the same.
- Heavy hit: ink burst (`Ink.shader`) and for 5 pictures everything only black, white and red (`Fx.Frame`, global `_Impact`), at most about once a second.
- Not measured on a phone yet: the noise in sky and ground may need to become a picture.

## Chibi and flat (26 Dec 2026)

- `Assets/Editor/Chibi.cs` reshapes the downloaded model at build time (sizes at the top of the file) and makes a new skeleton and avatar, so every recorded move fits by itself. Nothing is animated by us.
- Aim, measured in real Chaos Zero Nightmare battle pictures: 3.4 to 4 heads tall, legs about 35% of the height. The owner then asked twice for a smaller head and wants the original outfit without a suit over it; only the neckline stays closed (`_Cover`), because of the "never sexualised" rule.
- `Chibi.Face` makes bigger eyes and a short round chin. `Game / Face pictures` shows the face from several sides (Logs/face).
- Polish: ink line uses shared corner directions kept in the mesh tangents (`Chibi.Round`), painted hair light (`_Shine`), run and hits are turned 24 degrees to the viewer (`rotationOffset` in `Setup.Import`), or the hair hides the face.
- The owner wants it to look less 3D: flat colours with one hard shadow fixed to the picture, no perspective on fighters (`Flat` in `Toon.shader`), instant left/right flip, painted oval shadow (`Blob.shader`), no shadow maps, scenery as cut-out shapes.

## Open
- The owner said Unity's own window ("not the game but the ui") looks old and feels wonky. Not confirmed yet whether they mean the editor window or the buttons and bars in the game (`TouchPad.cs`). Checked: dark theme on, scale 100 percent, 2560x1440 at 164 Hz, RTX 3070, DX12. Done: `Live.cs` redraws only the game picture; the game sits big on top in 16:9 with the other panels below (`live.sh "layout BigGame"`); Unity's text is drawn as Bitmap, which is crisper. Old values: `live.sh "layout Old"` and `live.sh "text SDF"` (stop the game before a layout change). Side effect of Bitmap: the words on the game's buttons are thinner in the editor. Still to try: G-Sync fixed refresh for unity.exe; the game is capped at 60 pictures a second, which does not divide evenly into 164 Hz. `Tools/window.ps1` saves a picture of only this Unity window to `Logs/window.png`; `state` also shows how evenly the window runs.
- Not done: play by hand with touch, sound, own enemy, phone test, the licence logo in the credits. The autopilot never got hit: enemies may be too easy.

## View (26 Dec 2026)

The owner asked for a 2D view: `FollowCam` is a side camera with a narrow lens, everyone fights on one line (x), fighters facing left are mirrored with the animator parameter "Mirror" so the chest always shows. The owner said it looked old and felt wonky; fixes: colour grading and glow (`Setup.Look`), foot IK on every state, hair carried by the body in `Sway`, no hair shadows on the face, `Ground.shader`. The hero model is from 2014, which still limits the look.

Effects by weight: `Strike.weight` (0 normal, 1 combo end, 2 counter, 3 finisher) sets how many, how long and how coloured the afterimages are (`Fx.Trail`), and how often the pose bursts outwards on a hit (`Fx.Echo`). The dash has its own dense trail with speed lines.
Block: dome while the guard is up, red for a late block, gold for a perfect one. Every blocked enemy is stunned with stars over the head: 0.8 s, after a perfect block 1.5 s, also while being hit.
Defeat: Falling Back Death. Enemies then dissolve (`_Gone` in `Toon.shader`), the last one falls in slow motion; "Try again" waits until the hero's fall was seen.
Very flat look (the owner asked "very very flat"): `Areas` in `Toon.shader` turns the pictures into plain colour areas, hair and skin are one colour each (`Vrm.Flat`, `_One`), one hard shadow, an even outline, no light edge on the hero, no depth at all in the drawn body (`Side` with 0).

## Skills, running, body, effects (26 December 2026)

- She fights by herself (`Hero.cs`); the stick only leads her. Skill 1 Flame Fists: every hit adds 5 % speed and 4 % damage, up to 12 times, lost after 4 s without a hit. Skill 2 Fire Dome: rises by itself when a blow or shot would hit, stuns, sends shots back, heals 5 a second for 4 s, rests 9 s. Skill 3 Ember Step: 40 % chance to step aside; after a step or a block she strikes back. Skill 4 Dragon Flame: cutscene, then a slam that stuns and burns everybody within 3.4 m; ready every 14 s, by itself while Auto is on. All numbers stand at the top of the skill block.
- Running turns the whole body into the direction (`Fighter.Head`), only chest and head look a little to us; the bent recorded sprint is raised to 9 degrees. `show` takes pictures of all eight directions (`Logs/show/run-*`).
- Phoenix: `Phoenix.cs` (feathers, wing bones, beat) and `Phoenix.shader`; live command `bird` draws it into `Logs/bird.png` without playing.
- Effects have a dark line and a shadow side (end of `Cel.shader`). The background has the same more quietly: line and shadow around the slabs (`Tools/ground.py`), shadows of the plants (`Cast.shader`).
- Building bodies, learned from the owner's video (youtube ZZeHMUVg9I4): one drawing per layer, first the bare body, judge its outline in a pose in plain grey, then dress it piece by piece, paint with the colours of the sheet, animate last. `Tools/silhouette.py` makes the grey outline after `bones front`. Use this order for the next hero. The red hero herself was NOT rebuilt this way: only her outline was checked.

## Team of seven, classes, endless rounds, new interface (26 December 2026)

Asked for by the owner; where older parts of this file differ, this part is right.
- Classes (`Kit.cs`): melee = warrior, knight, assassin; range = mage, ranger; support = healer, supporter. One hero each, all with the same body for now. Each has an attack, a skill with a waiting time, a passive and an ultimate; numbers and texts stand together in `Kit.cs`. The warrior keeps the kit the owner designed.
- `Hero.Team` holds all seven, `Hero.One` is the leader: the stick and the camera follow the leader. Only what touches the leader shakes the camera or slows the time.
- Rounds (`Arena.cs`): no end. 4 + 2 x round enemies, at most 8 at once, health x1.10 and damage x1.25 a round, a giant every fifth round, 25 % healing between rounds. In tests the automatic team started to lose health around round 11 and fell in round 16. Nobody has judged the balance by hand.
- Interface (`Hud.cs`, `Slab.cs`): built in code with Unity's own UI. Touching a card makes that hero the leader and calls the ultimate when it is ready. Pause menu, page of heroes and skills, end page. "Auto" only means that ultimates are called by themselves; it starts switched off. Signs come from `Tools/ui.py`, portraits from the live command `faces` (deleting `Assets/UI/faces.png` and building also makes them anew).
- No cutscene for ultimates at the moment: the owner dislikes the close-up model. A strip with portrait and name slides in instead. The complete model stays in the project.
- Effects after three sheets of the owner (`Design/fx/barrier`, `counter`, `slam`): barrier of hexagon plates (`Dome.shader`, `Forge.Plates`), flying fist and dragon (`Forge.cs`, `Molten.shader`), burst floor (`Crack.shader`). The dragon took the place of the phoenix.
- The body of the fight was rebuilt layer by layer after the owner's video (`Tools/make_red.py`).
- Running looked slanted because the import turned the recording by 24 degrees. That offset is gone; `Stride.cs` measures where the feet push. On the screen the stick is corrected for the slanted view (`TouchPad.World`).
- Weight: Unity makes lighter versions of the body at build time (`Chibi.cs`), the leader is drawn with version 1, the others with 2, afterimages with the lightest. That took a full fight from 2.8 million to under 0.9 million triangles. Still not tried on a phone.
- Checks: `live.sh touch` touches the buttons and plays late rounds until the team falls (result in `Logs/demo/log.txt`), besides `show`, `demo` and `combo`. Wait until `state` says "playing False" before building.

## Five heroes, Lin, one fire, painted interface (26 December 2026, late)

Asked for by the owner; where older parts of this file differ, this part is right.
- Five heroes in a game, not seven. The first hero is called Lin. Until the owner designs more heroes the team is five times Lin; do not invent others. The other six classes in `Kit.cs` are old drafts and are not in the game.
- Rule for every hero: one skill with a short waiting time and one ultimate, both on the hero's block; two passives, only on the hero page; the plain attack does not count. Every class also has a passive of its own that fits how it fights, told in a strip on the hero page (`Kit.Own`); classes without one show nothing. Warrior: Last Ember (owner: "increase defense and attack as hp go down", for now). It grows evenly from nothing at full health to 40 % more damage dealt and 40 % less taken at 20 % health and below (`Kit.EmberMight`, `EmberGuard`, `EmberFull`), and the line around her picture slowly warms to orange. It replaced the life steal. It does not count for shots the dome sends back, nor for burn and poison on her.
- Lin: skill Fire Dome (7 s, rises by itself or by touch, then heals 20 in 4 s), ultimate Dragon Flame (100 mana; mana grows with time and with hits), passives Rising Flame and Ember Step.
- One fire: all fire takes its colours from `Lava.hlsl` (deep red, red, orange, yellow, cream). Never give an effect its own fire colours again; before this, six different ramps made her spells look like different fires. `Leaf` in the same file is the same ramp in green for healing.
- Healing (`Fx.Cure`, `Fx.Mend`, `Fx.Leech`): ring on the floor, green ribbons, crosses, a green number. Only shown when health is missing.
- Interface: straight boxes only. `Tools/ui.py` paints signs (`icons.png`, 256 px a sign) and frames, plates, bars (`frames.png`, drawn in nine pieces). Portraits come from the live command `faces` (512 x 640 each), the four skill pictures are shot from the real effects by `live.sh skills`. Letters: Roboto.
- Balance: enemies hold through some light blows (`Foe.Firm`) and a hit no longer resets their waiting time; before, nobody ever got a blow in. Health x1.12 and damage x1.10 a round, starting at x2.2. In tests with automatic ultimates single heroes fell in round 12. Nobody has judged it by hand.
- The camera keeps the hero nearest to us above the blocks.

## Light interface, soft fire, duels, weather (26 December 2026, night)

Asked for by the owner; where older parts of this file differ, this part is right.
- NO FLASHING. The owner reacts badly to it. Never brighten or darken the whole picture in a jump, no one-frame pictures, no popping stars. Hit light (`Fx.Light`, `Fx.Glimmer`) swells and fades, stars of light appear at most twice a second, lightning rises in 0.2 s, fades for over a second and comes at most every 7 seconds. Measured over a test fight: the brightness of the picture changes by about 10 % at most, apart from menus.
- Screen shake can be switched off in the pause menu (`FollowCam.Shaking`).
- Interface in the manner of Chaos Zero Nightmare, own design: no frames in the fight, cards with a coloured stripe, squared digits, thin bars; light grey pages over a soft picture of the fight. Shapes are drawn by `Slab.shader`, signs and digits by `Tools/ui.py`. The painted gold frames are gone.
- A skill that triggers by itself (`Skill.auto`, now Fire Dome) is a round medal with a blue ring and the word AUTO and cannot be touched. What can be touched is a card.
- Fire: `Lava.hlsl` melts from yellow over orange to red, no lines and hardly any shadow on flames, edges fade away. Soft grey smoke behind it (`Smoke.shader`, `Fx.Puffs`), bloom in `Setup.Look`.
- Less ink: thin light outlines, soft shadow edge, lighter lines on the stage, a cool mist over the ground (`Stage.hlsl`).
- Fight as in Battle Realms: everybody looks for an own opponent (`Hero.Pick`, `Foe.Pick`), both circle each other (`Fighter.Circle`, `Hero.Spin`), after a chain there is a moment of footwork (`breath`), further enemies spread around or wait in a second ring. The feet really step in the stance (`Fighter.Stepping`). Bodies are no walls any more, the fallen block nobody, neighbours are pushed apart softly (`Apart`).
- Those who fight from afar keep away (`Fighter.Aloof`): from round 2 on every fourth enemy is a thrower. The classes for range use the same rule as soon as such heroes are in the game. In tests throwers stayed 4.5 m away, others 1.9 m.
- Light (`Light.hlsl`, `Weather.cs`): every weather has one sun or moon with a real direction. Clouds cover only a part of the sky: `Open` looks from a place towards the sun whether there is a gap, so patches of light wander over ground, stones and figures, and soft beams (`Beam.shader`) stand where a gap is. Rain never means dark. `Weather.Open` computes the same clouds for the figures; keep both alike. Every figure is shaded, and throws its shadow, away from what lights it most: sun, moon, fire bowl or lightning (`Weather.Lit`, `_Key`, `_Drop`). No light sources or shadow maps of the engine.
- Weather, chosen in the pause menu: evening, rain, thunder, snow, night. Night has the moon behind the court, bright edges on the figures and its reflection in the puddles. Rain has puddles that show sky and fires.
- Lightning (`Weather.Thunderbolt`, `Fx.Struck`): small arcs gather on the spot for 0.6 s, a branched bolt comes down, the floor cracks and glows blue, two rings, stones, dust and smoke. Everybody within 1.9 m loses 28 % of the full health and is stunned, heroes too (owner). Only a standing Fire Dome or a dodge keeps it off.
- Status on the bars: a stunned fighter has a thin yellow bar with a star above the health bar, which runs empty with the stun (`Fighter.StunLeft`, `StunFull`), also at full health. The short flinch after a blow never shows it. A shorter stun does not cut a longer one.
- The part of the health that burn (orange) and poison (violet) will still take is marked at the end of the health bar, over the heads and on the hero blocks (`Hud.Toll`), never more than the health left.
- Poison: `Fighter.Poison(by, seconds, damage a second)`, beside `Ignite`. No hero uses it yet; the owner decides who gets it. `touch` checks all this (`status` lines in the log, pictures `status0` to `status2`).
- Running and circling (`Fighter.Lock`): a fighter runs until it is really in range and runs again only when the other is clearly farther away. Heroes 2.1 / 2.9 m, enemies 2.3 / 3.1 m, second ring 3.4 / 4.2 m. Never use one distance for both, or they jump between run and circle. A new opponent starts with running.
- In range the feet never stop, and nobody goes faster than the steps can show (`Fighter.Stride`, 1.95 m/s), pushes of neighbours included. Runners go around others (`Past`), nobody walks against the edge of the court (`Kerb`, `Outward`). `touch` logs `footwork` lines for heroes, enemies and throwers. Measured: sliding fell from 3 to 4 % of the time to 0, running on the spot from 4.3 % to 0 (when a blow ends the body now moves in the same picture).
- Defence (owner, 26 December 2026): a normal blow only makes the target flinch and stops nothing; the mini stun is the exception. It counts in normal blows of the one who strikes (`Fighter.Normal`), never in plain damage, so stacks and late rounds change nothing. All numbers are in `Defence`: poise, a single hard blow, protection after a stun. Heavy blows always go through. `touch` logs shares per round and per blow. Measured on enemies: 61 % flinch, 11 % mini stun, 15 % heavy, 13 % deadly.
- Every touch gets a small soft ring of fire with four embers (`Touches.cs`), above all pages and also while paused. It swells and fades, and quick taps on one spot get fainter. `touch` checks it (`tap` lines).
- Team columns (owner, 26 December 2026): each team stands in three columns, column 1 nearest to the enemy. Melee may stand in 1 or 2, ranged and support in 2 or 3. By default Warrior and Knight stand in 1, Assassin in 2, the rest in 3. No rows and no limit: whoever shares a column is spread evenly. Rule, distances and saved places are in `Formation.cs`. Since 29 December 2026 each column gives something (`Design/COLUMNS.md`).
- Between rounds the heroes go back to their columns. The enemies come in from the right as a team, and the fight begins when they stand (`Arena.Fighting`). Later ones follow from the right.
- Enemies: throwers from round 2; from round 3 also a knight, an assassin and a warrior on guard, with a class sign at the bar. Plain enemies carry no sign and do not stop dashes.
- Class behaviour for both sides is in `Ranked.cs`. The assassin dashes to the last column at the start of a round (if columns 2 and 3 are empty there is no dash). A warrior near the path stops it with a short stun and both fight each other. The knight holds the front. Ranged fighters stay behind their melee and must shoot at a knight nobody fights in melee.
- The player sets the columns under Pause, "Heroes and skills", "Team positions". It counts from the next round, or at once if nobody fights.
- The game stays five times Lin. `Arena.Mixed` gives a team of Knight, Warrior, Assassin, Mage and Healer, only for the check at the end of `touch`.
- A new burn or poison never shortens or weakens one that is running (`Fighter.Lay`). Zero seconds takes it away.
- Drawn pictures in the interface (26 December 2026): blocks, medal, ultimate card, ultimate band, hero page and team positions show the designer's drawings. `Tools/cards.py` cuts them out of `Assets/Art/<hero>` into `Assets/UI/Resources/Cards/<hero>`: one sheet `fight.png` (1024 x 1024) for the fight, and `portrait` and `skill0` to `skill3` for the hero page, loaded only while it is open. Never edit those files by hand; change the crops in the script and run it again.
- New hero: an entry in `HEROES` in `Tools/cards.py`, then `art` and `faces` in `Kit.cs`. The fields of the sheet are the same for every hero and also stand in `Hud.cs`; change both together. Heroes without drawings show Lin's portrait and the old skill pictures; a missing drawing falls back to the old render (`Resources/OldPictures`).
- Skill cards: the picture fills the card, with name, cost and at most five lines of text on a soft fade below (`Slab.Ramp`). `touch` opens the hero page twice more and logs whether its five large pictures are drawn and given back (`hero page` lines).
- Status on the bars (owner, 26 December 2026, "like poe"): a stun is a short, thin white bar with a star above the health bar, on a dark ground (`Fighter.StunLeft`, `StunFull`). Burn (orange) and poison (purple) lie on the health bar itself at full height, over heads and on the blocks: burn at the end of the health that is left, poison before it, a thin dark line before each (`Hud.Toll`). What stays in the normal colour is the health left afterwards. Poison is never green: too close to healthy life. Enemy bars are deep red so that orange stands out.
- Dragon Flame landing (owner, 26 December 2026: "more impact", and a crater that stays for a moment): the contact holds for 0.07 s, then the floor gives way, dust rolls out low, stones fly and bounce once, soft curling fire rises and settles (`Fx.Slam`, `Blaze.Column`), no spikes or ring. The camera gets one push down (`FollowCam.Kick`, second value), strong only for the leader. The crater (`Crater.cs`, `Crater.shader`) uses the picture and light of the floor, stays 3.4 s and closes in 0.9 s, at most four at once; embers glow about 2 s. Its materials are made by `build`.
- Never draw a mesh with a negative size: Unity shows it inside out. Use a mirrored mesh.
- `touch` measures the slam (`slam:` lines, pictures `slam0` to `slam4`). In the `demo` log, `ms` is the last picture without a saved screenshot; saving one costs about 65 ms and is not the game being slow.
- The dragon's body winds by itself wherever its path looks straight (`Dragon.Wind` in `Forge.cs`); only the head is led. The health bar cuts burn and poison each to the health that is left, then both together; the `status` check in `touch` uses the same rule.
- Ground marks (owner, 26 December 2026: "environment impact for any spell or environment like lightning"): `Marks.cs` with a pass of `Crater.shader`, a fixed pool of at most 12 marks beside the four craters, oldest closes first. Lightning leaves a black hole with scorch lines, the giant fist cracks, shots and fire small burns, normal blows nothing. Looks only, they never block walking. `touch` checks them (`marks:` lines, pictures `mark0` to `mark5`).
- Fire behind a limb (`Flames.cs`): a tongue drawn long by a dive or a dash winds, narrows to nothing and is torn by its length, and burns out in about 0.2 s, also in slow motion. Never count its age only by old places: after hanging in the air that gives straight logs with a cut end.
- One slow `demo` is no proof: other programs on the PC can double `ms`. Measure old and new in turn before blaming a change.
- Fire Dome on the ground (owner, 26 December 2026: the barrier needs a ground sphere where it is drawn): the circle of plates reaches about a third past the dome, or the dome hides it from our slanted view. A bright line at its foot shows that it stands in the floor. It leaves a dark scorched ring with embers for 2 s. In `touch`, the slam and the marks wait for a fight with at least 6 enemies left, and the lightning strikes a free, visible spot.
- Two lines of `touch` can say WRONG by chance: "after five holes ... 5 later" when somebody slams in that moment, and the distance of ranged heroes (2.5 to 2.9 m, limit 2.6 m). Repeat once before looking for a fault. The distance itself is small for heroes who should stay away.
- **Celestia's holy light.** `Holy.cs` plays it, `HolyArt.cs` holds shapes and times, `Resources/Holy.shader` the colours. The light is one mesh and one draw call. `Entrance.cs` moves the drawn body when Return to Light calls somebody back. The word `holy` plays every effect once and writes pictures, brightness changes and draw calls to `Logs/holy`. A model for her needs a bone called `Lantern` at the end of the staff.
- **Close combat for those who fight from afar** (`Ranked.Close`, `Holder`): begins when an enemy who fights hand to hand has chosen exactly this one and stands within 1.7 m, ends beyond 2.5 m after half a second. Then no shots, only weak blows by hand (a third of a shot), and they break away; skills still work unless `Skill.afar` is set. Somebody else's enemy beside them does not count. They look for places away from enemies and behind their own melee (`Bad`, `Retreat`).
- **Warriors** go for whoever is on an ally of the last column (`Help`) and step into the way of a dash. **Last Ember** (`Kindle.cs` for the glow and the sparks) grows as health falls: at 20 % health 40 % more damage, 40 % less taken, 20 % of the damage back as health. **Gentle Flame** gives the healer 1 % of full health a second (`Kit.mend`).
- **Stands firm:** `Fighter.Firm` / `Stand(seconds)`. Nothing moves the body along the floor, the others give way. Heroes are firm in a dome, the Knight also behind his wall. The dome stays where it was drawn.
- **Blows:** flinch (nothing breaks off), mini stun (always 0.35 s, no bar, no stars, no chain), thrown (giants, returned star), stun (only skills through `Stagger`, at least 1 s, stars and bar). `Fighter.Frame` gives the `Poser` of a body, `Hero.Rise(share, false)` revives without the old light.
- **Leap of Dragon Flame** (`Hero.Spring`, `Pays`, `Glide`; `Plunge` in `Fighter.cs`): from up to 7 m onto the place where most enemies stand together, 1.2 s in all: crouch, arc, short hold, dive at a slant. The place is fixed when the fall begins; from close by she leaps back a little first, so it is never straight up and down. The knight's slam is the old one. `Flames.Drag` says how far the flames go along with the body. Checks: `Leap` in `Autopilot.cs`, pictures `leap0` to `leap3`.
- **Celestia** the healer (code, files and folders say `Celeste`) fights at place 5 of the normal team. Rules and numbers: `Celeste.cs`; what she does in the fight: `HolyHero.cs`; light: `Holy*.cs`; revival: `Entrance.cs`; checks: `HolyCheck.cs` (part of `touch`). Until she has a model of her own she wears Lin's body: `HolyDress.cs` with the palette from `Tools/celeste_dress.py`. Her card is cut by `Tools/cards.py` from `Design/celeste/owner-picture.png`.
- **Texts over the fighters** (`Texts.cs` decides, `Print.cs` draws): rules call only `Texts.Number` and `Texts.Say`. At most 24 at once from a fixed pool, two meshes. Burn, poison and healing are summed. The colours of words, numbers and stun stars stand in `Texts`. Switches in the pause menu: `Texts.Numbers`, `Texts.Words`. Critical blows: `Kit.often`, `Kit.times`, rolled in `Fighter.Chance`; never burn, poison or giants.
- **Restart of a round:** `Arena.Redo` begins the same round again with health, mana and fallen as at its beginning (used by Team positions).
- **Bars are drawn only in the picture:** a check must bring the fighter there first (`InPicture`). **Banner of an ultimate** (`Hud.Call`, `Hud.Under`): low and small above the cards, fades while the hero or the landing place is behind it.
- **Sign of every blow** (`Hits.cs` decides, `Hitmarks.cs` and `Resources/Hit.shader` draw): `Fighter.Take` calls `Hits.Land` for every blow that lands, so none is without an effect; at most 32 at once, the smallest and oldest gives way. The stars of light (`Fx.Solid` with `Flash`) stay limited to two a second and are never the only sign of a blow. Steps of a blow end in front of the body, or the fist strikes the air behind it. Checks: `HitCheck.cs`, pictures `hit0` to `hit5`.
- **Hero page** (`HudBook.cs`, texts laid out by `Prose.cs`, explained words and numbers in `Glossary.cs`, checks in `BookCheck.cs`): key words are marked in the skill texts as `[stun:Stuns]`, numbers as `@name` out of the rules. Press and hold opens the explanation. `link.xml` keeps the constants in the build for the phone.
- **Balance:** the word `balance` plays the real game by itself, teams with Celestia and five Lins in turns, up to 25 minutes; result in `Logs/balance/log.txt`.
- **Words** (rules in `Design/WORDS.md`, one session writes all of them): an explanation says what a word means in the whole game and names no hero or skill; the numbers come from the skill where the word stands, and those from the constants of the rules. Checks: `WordCheck.cs`.
- **Heroes page** (`HudBook.cs`, `HudParts.cs`, `HudTeam.cs`): every hero once, large cards; from a hero's page arrows, small portraits or a swipe lead to the next. The owner turned down a look of iron and coloured glass on 27 December 2026 and keeps the light one with small diamonds.
- Errors in the log in the one frame when scripts are swapped while the game stops are harmless; errors during play are not.
- **Ground of a crater:** `Crater.Ground(at)` is the height of the drawn ground, `Crater.Level(at)` the evened one for a body, `Crater.Shift(at)` how far away the lowered ground is seen on the flat floor. The rules know only the flat floor (`transform.position`). Everything that is only drawn on or around a fighter uses `Fighter.Drawn`, never for distances. `Fighter.Settle` makes the body follow, `Poser.Sole` each foot. Check: `GroundCheck.cs`, lines `ground` in the log of `touch`, pictures `ground0`, `ground1`.
- **Pages fade** in and out over 0.35 s of real time (`HudFade.cs`), so that a page never opens in one bright step. Check: lines `soft,`.
- Evade (27 December 2026): Lin steps aside or slips behind the attacker, with after-images and the word "Evaded", then strikes a weak point: always critical, 2 burn stacks, one target (`DodgeCheck`).
- Block (27 December 2026): Lin blocks 15 % of hits without the dome (`Hero.BlockChance`). Every block, also in the Fire Dome, is answered by a fire punch that hits all in front, 1 burn stack each, no stun.
- Burn (27 December 2026, owner's rule): 5 stacks make 1 level, no upper limit, only levels do damage. Every attacker keeps an own entry on every target, damage follows their attack. Every second basic hit gives 1 stack, Dragon Flame 1 level. Since 28 December 2026 every level has its own 8 s that nothing restarts; a new stack restarts only the time of the stacks (6 s); the sign shows the longest time.
- Lin's fire on fists and feet shows her stacks of Rising Flame: none at 0, full at 12.
- Fire Dome: nobody moves whoever is in it, enemies inside are pushed out but do not fall, a stunned hero cannot raise it. It is a ball around the middle of the body, its outline a true circle in every view (`Dome.shader`, `BallCheck`), in the old design with plates. The owner did not want it set down on the ground.
- Dragon Flame: a cyclone (reach `CycloneWide`) stuns and drags enemies to the landing point, the slam throws them out and stuns them (`Cyclone.cs`, `CycloneCheck`).
- Stun and falls (`Daze.cs`, `DazeCheck`): stunned = dizzy on the feet; knocked away = has to stand up before acting; both = dizzy on the floor first. The mini stun stays a short flinch.
- Sanctuary is a normal skill: touch it, or Celestia uses it when an enemy threatens an ally below 80 %, after 8 s unused, or at once when a melee enemy gets at her. Enemies pushed off by it lose their target and leave both heroes it covers alone for 3 s while anybody else is within 6 m.
- Unbroken Vow also ends a stun Celestia already has.
- Ground markers (`Areas.cs`, approved by the owner on 27 December 2026): every area skill uses the same marker; shape = where, colour and edge = who, growing surface = when. Always pass the skill's own reach constant. Each hero skill has a drawing of its own in it (`Areas.Add`, `HeroAreas.cs`).
- Edges of effects come from `Ink.hlsl`: thin and dark, like the figures. Measured cost: nearly none (8.3 ms a picture in the demo).
- Lin runs upright on key poses of our own (`Runner.cs`), not on the recording.
- Moving cards: the drawn layers are moved by code (`Puppet.cs`, `joints.json`). Videos were tried and refused by Windows (error 0xc00d36b4), also in Baseline.
- Unity keeps method names like `Start` for itself: with parameters it logs "Script error".
- `touch` can lose the fight before the menu checks; they now start with a living team. The owner sometimes clicks in the window while a check runs.
- Builds for the phone: `RELEASE.md`. The newest APK is in the owner's Google Drive under `HeroGacha / Latest`, every version under `HeroGacha / App versions`. The first one, 1.1, was built on 27 December 2026: 65 MB, 8 minutes, with the Unity window closed. No server and no update notice for now (owner).
- Fire Dome has a barrier (27 December 2026, owner's rule): hits wear down the barrier, not Lin. Broken: a blast of fire with 2 burn stacks on all within `Fx.BlastWide`. Time over: it spins, then one wide punch, stronger the more was absorbed. Blows it stops never trigger her passive counter, which rests 1 s after a block and 1 s after an evade.
- Bottom row (owner): no glow for a ready ultimate, only the banner "READY"; status signs above the portrait; role on every hero (elements were removed on 31 December 2026).
- Kept art is copied to the owner's Google Drive (`HeroGacha / Art storage`), not to Git any more.
- A paused game has a frame time of 0. Never divide by it: blows froze for good that way (`Fighter.Tick`). `touch` pauses often and logs `STUCK`, `IDLE` and how far fallen bodies are dragged.
- About 7 ms a picture on the PC. Still not tried on a phone.

# 28 December 2026: where older parts of this file differ, this part is right
- Art style since 27 December (owner): thin lines, flat muted colours, light from behind.
- A far blow is a run first: crouch, low run, braking step, hit.
- The 1 s rest of Lin's passive counter begins when the counter reaches somebody: hit, evaded or blocked.
- Dragon Flame: a leap and a slam with an inner (1.4 m) and an outer area (2.4 m). No pull, no swirl and no stun on leaping (owner: "remove the swirling and pull up effect"); what older notes say of the cyclone is history.
- Every real stun lasts 1.5 s (`Defence.Held`); the mini stun stays 0.35 s.
- Sanctuary: 50 % less damage for 5 s.
- Camera (`CamDrag.cs`): one finger moves the view, the automatic camera returns after 2.5 s; two fingers (PC: the wheel) change the size of the picture, which stays until the app is closed. Check: `CamCheck.cs`.
- The player does not walk a hero (owner, 28 December): no stick and no W A S D. `TouchPad.Stick` is only set by a check (`TouchPad.Demo`).
- Lin's Fire Dome pushes back who strikes it and is immune to crowd control (`Fighter.Sealed`); the two other domes stun.
- Critical hits: 15 % chance, twice the damage (`Kit.Often`, `Kit.Times`).
- What glows by itself uses `Shine` in `Ink.hlsl`, which takes the weather's grading out again (`Weather.Glowing`); the sun's beams are drawn before the effects.
- The game is called **Afterquiet** since 1.22 (28 December 2026). The package id `com.herogacha.game`, folders, file names, the signing key and the download address keep the old name: with another id or key, installed games would stop updating.
- Screens since 1.22: a title once after each start of the app, then a home screen with the leading hero, Story (the only game mode), Heroes, Team, Playground, News, Records (the story of the world), help and settings. The checks skip the title and go straight into the fight. Eight Story chapters are read, each with a button into today's fight; nothing is locked yet. Coins, levels, draws and saved progress are not built (`Teams/confirmed/game-rules.md`).
- Since 1.23 (28 December 2026) the hero cards are 5:7 (668 x 936) still pictures, the ones the owner approved; the moving cards are out of the game. A Windows version is made with every release (`RELEASE.md`). Since 1.30 (30 December 2026) the Windows game updates itself; that version is unzipped by hand once.
