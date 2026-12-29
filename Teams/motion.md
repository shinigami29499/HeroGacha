# Motion team

Written by the Motion lead only (rules: "Teams" and "Write it down as you go" in WORKING.md).

- **Task:** how every body in the fight moves. Owner, 29 December 2026: "should fight lead handle both motion and fight rule?", then "Yes, start one".
- **Held by:** Claude Motion lead, local_83e1522b-ec75-407a-ab66-bc3d131a76dc, since 29 December 2026, 21:40, from the Copilot Motion lead (`hand4-fsocp-motion-lead`), on `claude/motion-lead-5-a86726`.
- **Current handover (29 December 2026, Claude):** the robe in a fall is finished and checked in the simulator. While her body tumbles or lies, the robe is laid in rings round her legs (`Cloth.FitFallenRobe`), goes over to that in .08 s and back in .25 s, and stays above the floor. `run.sh skirt <celeste.bin> who=healer`, 60 a second: worst leg through the robe 12.0 cm before, 2.8 cm now; corners outside 1.53 before, 0.10 now; 0 of 20 wrong. At 30 a second 2.4 cm; at 120, thrown away, still up to 11.6 cm for a moment while she gets up (12 cm before). `cape`, `staff`, `robe` clean; `sleeve` "(slammed), left" still 25.6 cm (limit 24.4), older. Not seen in Unity. Look there at: knocked down, thrown up, thrown away and her defeat. Lying, the robe reads smoother and rounder than before, with fewer folds, and balloons a little while she gets up.
- **Sisters:** Interface already carries the second Evamor in `a99cd71f`; do not merge the older `claude/evamor-2-moves` over it. The integrated tree passed `spirit own` (94), `spirit spear` (26), `spirit bow` (26), `wolf` (38) and `wolf real` (36). The wolf runs used the simulator's stand-in mesh. No combat timings, reach or stats changed here.
- **Waiting:** Interface's short Unity turn compiled, but its handover records no visual run. The single live editor is not accessible from this worktree without the release handoff; do not open another editor. `Builds.cs` is in the Evamor integration and still has identical defaults for builds 1 and 2. Model's notes mark the 5.5-head measurements as not final until Lin is built and checked. Apply the confirmed values there, then book a shared visible turn to look at the robe beside Lin and all four Evamor forms.
- **Now:** Evamor and Celestia's own body are out with 1.27. Skirts lie over a raised knee (`Teams/work/fine-cloth.md`, `claude/fine-cloth`), waiting for a Unity turn. The branch also holds the cloth and hair code for Nashira; her model stays on `claude/motion-nashira`.
- **Status at closing time (29 December, 06:26). Everything is committed and pushed; this note is newest on `claude/motion-nashira`.**


### Where things stand (closing note, 29 December 2026, evening)

**Pushed, tested in the simulator only, not in the game and never run in Unity:**

1. **Skirts and Celestia's closed robe:** branch `claude/fine-cloth`, newest commit `550cfa7d`. Skirts of Eva, Mor and Lielle lie over a raised knee; Celestia has her new body with a closed robe from the Model lead; the cloth goes along when a pose is mirrored in a turn. Body and code must go into the game together. The release lead had this commit in the queue for the next Unity window after 1.28. Notes: `Teams/work/fine-cloth.md`, `Teams/work/closed-robe.md`.
2. **Evamor's second design:** branch `claude/evamor-2-moves`, newest code `e926fccb`. It contains `claude/fine-cloth`, the Fight lead's `claude/evamor-2` (`d6693949`) and the VFX lead's `claude/vfx-evamor-2` (`06e68f7b`). Done: two swords, the angel with spear and with bow, the wolf, Mor's new shots, Mor's tail of flame, the change of bodies. Notes, bones and names: `Teams/work/evamor-2.md`; rules: `Design/EVAMOR.md`.

**Half done, waiting for others:** the new bodies of Eva and Mor, the angel and the final wolf come from the Model lead, after the Design lead's sheets. Until then the sisters keep today's bodies and only poses and weapons change. The angel's wings have bones agreed (`Wing_L_0..3`, `Wing_L_Fan_0..4`, the same for R) but no movement written.

**Next steps, in this order:**

1. Unity turn for `claude/fine-cloth`: `Tools/motion/unity.sh begin 550cfa7d`, then `build`, `metas`, `skirts`, `celestia`, `columns`, `end`. Look at the skirts in run, blow and fall, and at Celestia's walk, run and turn. The Model lead also needs from this turn: that `Fighter.cs` and `Toon.shader` compile, and one picture each of Lin, the shield bearer and an enemy with a hood, at fight size and close up.
2. Unity turn for `claude/evamor-2-moves`. `FormBody.cs` and `SpiritTail.cs` still need their `.meta` files from Unity (step `metas`). Look at: does the thrust after a parry still seem to meet, now that Eva follows an enemy who is knocked away (asked by the Fight lead); spear, shield and bow of light in her hands; the change into the wolf and back.
3. When the bodies come: prefabs `Resources/Angel` and `Resources/Wolf`, the wings, the final sizes of build 2 into the second entry of `Builds.all`, and take the stand-in `Ring` out of `SpiritHand.Find` once Eva has `Sword_L`.
4. Then the owner's wish of 29 December: "K expect better model , better form as well". Look again at how every hero stands and moves, for the PC first. Wait for the final sizes, they change the poses.
5. Small: Lielle's head at rest leans up to 4.5 degrees (`OWN=1 straight 0 1 mixed 40`). The soldiers are stopped by the owner ("I Assign later").

**Only I knew this until now:**

- Two small lines of mine are in the Fight lead's files: `Sign(...)` in `HeroTwins.cs` (Veils_) and `HeroForms.cs` (Swap_). They delay her next blow by about 0.4 seconds so that the look can be seen. The Fight lead is measuring whether that costs too much.
- The pose of a hero is mirrored in the middle of a turn: the hips leap by about 177 degrees in one picture while the root turns smoothly. Whatever hangs on a body must notice that (`Cloth.Leaps`).
- The training place raises a fallen hero after 2.4 seconds and Evamor as soon as both sisters are down; a check of a fall has to hold that back (`Lately` in `Tools/sim/Wolf.cs`).
- Tools, now in `Tools/motion` (run them from the root of the worktree; they write into `Logs/`): `moves.sh` draws moves side by side (first line tells how), `wolf.sh`, `skirts.sh`, `lining.py`, `ghost.py` (Mor without legs, until her body is there), `union.py` (a conflict in `sim.csproj`: keeps both sides), `unity.sh` (the Unity turn; it writes its films to `D:/AnimeArt/HeroGacha/work/motion/unity-evamor`, and `mark.txt` there must first get the number of lines of the main folder's `Logs/editor.log`).
- The bodies for the simulator lie in `D:/AnimeArt/HeroGacha/work/motion/sim-bodies`; the tools expect them in `Logs/film`. `wolf2.bin` is the Model lead's wolf, `wolf.bin` the stand-in of tubes, `robe.bin` the new Celestia. The simulator wants whole paths to them.

- **Older branches, as of 29 December, 06:26:**
  - `claude/motion-critical` `9093e0c8`: my part of 1.26 (Lielle, critical blows, Celestia's mended stance, Lielle's defeat). Joined into `claude/stacks` (fight lead, `34df84a9` or newer), which is the base from now on.
  - `claude/motion-127` `5bd1956b`: the same plus Celestia's critical push, softer sleeve and new sleeve lining. For 1.27, simulator only.
  - `claude/motion-nashira`: `claude/motion-127` plus Nashira's model `c67621b7` and her hair, coat and cloak. For later, simulator only.
  - Switches in `claude/stacks`: **Celestia's own body was off** (`Celeste.OwnBody`; on again since 29 December, afternoon); **Lielle's own body on** (`LielleMoves.OwnBody`, fight lead, `74e74767`).
  - Lielle's defeat: seen in Unity on `ec2522ac` and accepted by the design lead, hair included (`work/motion/unity-126/late/lielle-end`). The grey inner side of her hair gets strand lines from the model lead; do not change the fall.
  - **The one next step:** in the next Unity turn run `unity.sh falls` (`work/motion/unity-126`) on `claude/stacks`, for Lin's defeat and an enemy's, whose legs change too. `Tools/live.sh` has changed there: "build" makes Lielle's body itself, "dress" is only Celestia; check the `lielle` step in `falls` against that first.
- **Running programs, workers:** none.
- **Next step:** the Unity turn (queued with the Release lead): the skirts, then Celestia's closed robe in falls, beside Lin and all four Evamor forms. Later: Lielle's head at rest leans up to 4.5 degrees (`OWN=1 straight 0 1 mixed 40`).

- **Test output (29 December, relayed by the coordinator from the owner):** after a Unity turn keep only what the owner needs to see, delete the other frames and films of the turn, and copy no test output to the Drive.

- **Celestia's shot (29 December, late).** Owner: "either u throw spell from hand or the staff. u don't throw both like that". Both hands stay on the staff; it is now drawn back and then swung forward, so its head points at the enemy when the light leaves (`HealerMoves` `draw`, `send`; same timing). The bolt leaves from the `Lantern` bone at the staff head; the light on her hand is the VFX lead's repair (`claude/vfx-celestia` `88dffc26`). Simulator only.

- **Celestia's card body (29 December, late).** From the Model lead: `D:/AnimeArt/HeroGacha/work/handover/celestia-card/Hero.fbx`, scripts on `claude/model-lead-5-df2c8d`, not in `Assets/Celeste` yet. In the simulator it works with the cloth code after one change (`HealerCloth` `Closes` .3 to .52, the wider sleeve closes more on a raised arm): `skirt who=healer` 0 of 20 wrong, `robe` clean on the old and the new body. Drawn: walk, shot, Third Light, push, knockdown, hair moving. Not seen in Unity.

- **To do with the new base (Model lead, 29 December):** the build 2 numbers in `Builds.cs`/`Joints.cs` need Shoulder 1.06 (was .92). It concerns Lin and the sisters, not Celestia. Those numbers are not on this branch; add it where they are, together with the new bodies.

## Handover, 29 December 2026, late evening: start here

Everything is on `claude/motion-lin`, committed and pushed. It holds Motion's `34e86a26`, the Fight lead's `84c69e55` and the angel's poses (`claude/motion-angel`). Game, editor and simulator compile. **Nothing on it has been seen in Unity.**

**Done and checked in the simulator:**

- **Walk and run** (the critique): everybody now leans against the camera's slant while standing, walking and running (`Fighter.Stage`, `HealerFighter.Upright`), so nobody looks as if falling over near the edge of the screen. The hips lean less than the chest, the shoulders and arms swing more (`Runner.cs`). Film for the owner, before and after: `D:/AnimeArt/HeroGacha/work/motion/walk-2026-12-29/walk-before-after.mp4`. The Unquiet were drawn running as well (`run.sh foes <bin> <out> do=run see=game`) and keep their outline.
- **Lin's fists** (`Fist.cs`): drawn close in the stance, facing both ways. The fingers are closed and no thumb sticks out. Not looked at yet: Attack 1 and victory, and the thumb from below.
- **The angel's skill "At Your Side"**: `Rallies_` uses the poses "shelter" and "taunt". Barrier and call come at the same moments as before. Drawn facing right and looked at; `spirit "great two"` is ok for spear and bow. For the Fight lead: `ed7f3098` on `claude/motion-angel` is that change alone, on top of `84c69e55`.

**For the Release and Model leads:** Lin's new body (`13aea0ea` on `claude/model-ready`) needs this branch. The remark "not compiled" about it is out of date.

**Open faults in the checks:**

- `guard`: Lin's Attack 2 facing right, the rear fist is .20 beside the middle of the face. `lielle`: "after the ultimate she stays with it", 16 of 18. Both were ok on this branch before `84c69e55` was joined, and both already show on `claude/motion-angel`, which differs from the Fight lead's branch only in the angel's skill. So they came with that merge; the cause has not been looked for.
- `straight 0 2 mixed`: the chests of the Knight and of the Mage lean 3.2 and 3.3 degrees while standing, limit 3. Before the merge it was Lielle's head with 3.2.

**Next:** judge the films of the shared Unity turn; then the redesign of Lin's motions on her new body, stance first (`bash Logs/film/lin_all.sh` is a scratch script of this worktree: a page of every motion). Celestia waits for her new body.

## For the shared Unity turn (29 December 2026, 23:30)

The Release lead runs one Unity turn for all teams. Our part is this branch: the crushing blow, the victory poses, Fight's end-of-fight hold and camera, Celestia's closed robe in falls, Lin's stance. `98cfce4b` is taken back. Game, editor and simulator code compile. Clean: `blow 3`, `chin`, `straight 0 2 lin`, `guard`, `light 0 8`, `play 0 2 mixed`, `skirt` and `robe` with `celeste.bin`, `staff`. `twins 3 60` and `fights 0 2 mixed` ran to the end. **Correction:** the earlier word that `play` and `light` were clean was wrong. They had been called without their numbers and crashed at once; `run.sh` ends with 0 even then, so look for "Unhandled exception" as well as "WRONG".

Films: `film giant,Crushing blow`; `film won,lost` (new: three seconds of the first round, then one side falls); `film Stand,Attack 1,Attack 2`; `film healer,side,Defeated,Get up,Holy shot`.

Must not go in: `claude/motion-lin` (Lin's fists, not compiled) and Celestia's card bodies. The angel's poses "shelter" and "taunt" are in the code, but nothing asks for them.

## Redesign of every motion (Lin may start, Celestia waits)

**29 December 2026, 23:15.** Celestia is on hold again, her motions, her cloth and her staff clearance: the owner finds "too much cloth affect physic", so Design redraws her outfit and Model rebuilds her. `card4.bin` below is out of date with that. Lin goes ahead.

**Branches.** `claude/motion-lead-5-a86726` at `fb9b561c` is the commit for the Unity turn. Everything new for Lin goes on `claude/motion-lin`.

**Lin's fist** (owner's picture of a thumb sticking out, passed on by the Model lead, `work/handover/owner-face-2026-12-29/9.png`): until now her fingers came from the recordings alone. `Fist.cs` on `claude/motion-lin` closes both hands in code, the thumb across the bent fingers, for Lin only (`Poser.Bare`). Compiled, and drawn in the stance (see the handover above). To check: a close-up of both fists in the stance, Attack 1 and victory, and that no fingertip goes through the palm.

**Celestia's short dress** (coming from the Model lead: one `Cloth_Skirt` ring of 10 chains with 4 bones, no cape, sleeve or tassel bones). The game knew her body by its cape bones; without them she would have lost the staff grip and her own moves. On `claude/motion-lin` it now goes by the bone `Staff`, and her free hand gathers a robe only where there is one. This has to go into the game together with that body. Compiled.

**The critique of the walk** (another model's words, shared by the owner, passed on by the coordinator on 29 December 2026; `D:/AnimeArt/HeroGacha/work/motion/critique-2026-12-29/unquiet-walk.png`). It is advice, not an order.

- **Whose walk it is:** the picture shows the plain body of the playground (`Assets/Base`; smooth egg-shaped head, no cap, no light), not an Unquiet. That body moves as Lin does (`Playground.EnterPlain`). So the points are taken up first in Lin's walk and run (`Runner.cs`). The enemies run through the same `Runner`, so they are drawn before and after as well.
- **From the code, not yet seen in frames:** pelvis and chest lean the same way by almost the same angle (walk 2 to 7 degrees, run 4 to 10, and the recording adds to it), so the trunk is one stiff board and the bend sits in the hip. In the run the front foot comes down only a little ahead of the hips. In a walk hips and shoulders turn against each other by only 6 and 5 degrees. At the edge of the picture the camera adds up to 17 degrees of lean outwards, which `HealerFighter.Upright` takes back for Celestia only.
- **To try, after a look at the frames:** less lean in the pelvis and the rest spread up the spine; hips a little further back over the feet; more counter-turn of the shoulders; arms that hang loosely and swing further, away from the sides; the correction against the camera for everybody who walks or runs. It stays a forward run, without a tilt to the left or right.
- **Left as they are:** proportions, thin neck, smooth joints (coordinator). The owner gets a before and after.

**The angel's new skill** (Fight lead, `7f4d7dfe` on `claude/fight-lead-5-cd9f04`, `Rallies_`): two poses are drafted in `EvamorMoves.cs`, "shelter" and "taunt". Nothing asks for them yet. Not compiled and not drawn. The skill is called "At Your Side". Agreed with the Fight lead (`40a0bd02`, `RallyDraws` .40 s): once the poses are checked, this team changes `Rallies_` in `HeroForms.cs` itself: "shelter" in place of "heaven", hold .12 s, `Signs__("taunt", .28f, .20f, .30f, transform.position)`, and .28 s later the existing `Acts("taunt")` and the draw. `Over_` comes after the taunt has recovered only if the pose would be cut off, and no later than needed, because nothing can hurt her until then.

**29 December 2026, 23:05.** The coordinator says the owner approved the new models of Lin and Celestia, so the redesign starts for these two, Lin first. The other heroes wait for their models. State:

- The new sizes stand in `Builds.cs` as build 2 (from `FORM = 2` in the Model lead's `Tools/hero_base.py`). No body in `Assets` uses them yet.
- Lin's approved body for the simulator: `D:/AnimeArt/HeroGacha/work/lin-model/form/turn-20261229-221420-WvoXjT/out`, turned into `Logs/film/lin2.bin`. Celestia's: `2e764153` on `claude/model-lead-5-df2c8d`, turned into `Logs/film/card4.bin`; a later one with the same sizes ships.
- Next: when `heavy.lock` is free, first compile and check the commit for the Unity turn, then run `bash Logs/film/lin_all.sh <lin2.bin> <folder> 2` for a page of every motion she has, judge them, and pose them anew. The redesign goes on a branch of its own, apart from the commit for the Unity turn.


Owner, 29 December 2026, relayed by the coordinator: "i think ur model and motion of the unquiet is very good. So i will let u decide the motion from now on. after model confirm please redesign current motion (all) as u see fit. no limit". **Start only when the coordinator says the owner has confirmed the models.** Fixed: the hit moments and reach of the fight rules; no body leans left or right; no chevron shapes; the fight camera decides what reads.

**The mark, the Unquiet** (`Unquiet.cs`): each body has one stance of its own that reads by its outline, the arms hang where they leave the light free, a missing arm never strikes, and there are few poses, each clean. The same for every hero: one outline per hero, told apart at fight size without colour.

**Order of work** (one hero at a time, each with simulator film, checks and a Unity turn):

1. **Lin** (hot, forward, never still). Motions: stance and bounce, walk, run, Attack 1, Attack 2, dash, flying knee, threat, block and its three answers, dome, evade and counters, light hit, victory, defeat, Dragon Flame and the other skills. Change: stance judged again on the new body; bigger wind-up and follow-through in the hips for every punch and kick; her own flinch, block and victory in place of the shared ones.
2. **Celestia** (upright, soft, hopeful). Motions: stand, walk, shot, push, heal, Third Light, Sanctuary, Vow, Return to Light, stun, victory, defeat, getting up. Change: each of the four spells gets its own gathering gesture with the staff (now they share `gather` and `lift`); victory and defeat of her own; getting up by planting the staff.
3. **Lielle** (narrow, still, sudden). Motions: stance, walk, run, dash, two thrusts, lunge, slash, skill, ultimate, evade, hit, stagger, victory, defeat. Change: longer stillness before the thrust and a quicker blade; her own hit and stagger (common ones now); the lunge turned so that we do not see only her back facing right.
4. **Evamor** (two that move as one). Motions: stances, walk, run, Eva's sword and shield, Mor's bow, the calls, one alone, the other coming back, hit, thrown, victory. Change: each sister's rhythm set off from the other's; plain poses, skirts kept down, no low camera.
5. **Shared reactions and falls** (all heroes and the field): hit, crushing blow, push, pull, slam, throw, launch, stun, lying, getting up. Change: weight and order (head first, then chest, then arms), and no body lying above the floor (6 to 8 cm now).
6. **The Unquiet** stay the mark; touched only where a hero's new reaction needs an answer. The soldiers are parked (owner).

  - Never done: in a Unity turn run `unity.sh falls` (`work/motion/unity-126`) on `claude/stacks`, for Lin's defeat and an enemy's, whose legs change too. `Tools/live.sh` has changed there: "build" makes Lielle's body itself, "dress" is only Celestia; check the `lielle` step in `falls` against that first.
- **Running programs, workers:** none. No lock and no Unity turn is held.

## Who owns what

- **Mine:** `Poses.cs` (with `Poser`), `PosesSkills.cs`, `Gait.cs`, `Footwork.cs`, `Runner.cs`, `Sway.cs`, `Cloth.cs`, `HealerBody.cs`, `HealerCloth.cs`, `HealerMoves.cs`, `HealerFighter.cs`, `HolyDress.cs`, `RapierHand.cs`, `LielleMoves.cs`, `LielleFighter.cs`, `Tools/play_moves.py`, and in `Tools/sim` the files `Staff.cs`, `Sleeve.cs`, `Robe.cs`, `Draw.cs`, `Cape.cs`, `Chin.cs`, `Guard.cs`, `Blade.cs`.
- **Shared, ask the fight lead first:** `Fighter.cs`, `Hero.cs`, `HeroDodge.cs`. When a blow counts, reach and numbers are the fight lead's.
- **Model lead's:** `Assets/Celeste/*`, `Assets/Lielle/*`, `Tools/make_celeste.py`, `Tools/celeste_parts.py`; settle bones, weights and exports there. Asked for (29 December): bone names, rest pose, the open hand and the origin of the bone `Staff` stay the same; agreed. Lielle's skeleton is final.
- **Design lead's:** the verdict on looks. The closed hand (`HealerBody.Closed`) has the design lead's turns from `Design/models/celestia-grip.md`; the hand in the model stays open.

## Job 1: Celestia's own body, for 1.25.1

Owner: "hand should be close like grabing the staff"; "why is celes model still haven t go in yet?"; "The physic on her sleeve and staf still bad". Off behind `Celeste.OwnBody`. The switch goes on only after the film is good.

### What is wrong (from the films of 28 December, `D:/AnimeArt/HeroGacha/work/owner-fixes-2026-12-28`)

1. **The staff is not in her fist.** Her fingers come from Lin's boxing recording, a tight fist with no room for a shaft. The staff stands in front of the knuckles; only the fingertips touch it.
2. **The check could not see that.** `Grasp` measures from a calculated point of the palm, not from the fingers. `Gap` is 0 whenever the second hand is not on the staff. The simulator's `staff` leaves out every picture in which she lies: "Defeated" counted 0 pictures.
3. **The robe swings up to her hips** when she turns round quickly (`third light, right, from the side`, pictures 38, 45, 73).
4. **The sleeves stand up like cups** on a raised arm: their rest shape turns with the forearm. Plan of the design lead: `Design/celeste/PHYSICS.md` on `claude/design-lead-3-396d51`, changes 1 to 3.

### What was done (29 December 2026)

- **Fingers** (`HealerBody.Close`): four fingers and the thumb close round the shaft, 150 degrees round it. The numbers are the design lead's (`Design/models/celestia-grip.md`).
- **Turning round** (`Pass`): the old hand brings the staff to the middle, both hold it, the new hand takes it. It leapt to the other hand in one picture before.
- **Falls** (`Floor`): she lies with the staff in her hand, along her body. It does not leap when she rolls over and no end goes into the floor.
- **Weight** (`Weigh`): a staff that is only carried stays behind when she sets off and rocks 2 degrees with her steps. Off in blows, spells and falls: no hit comes later.
- **Robe** (`HealerCloth.Drape`): it goes round with her hips, no longer with her as a whole, and is left behind by 1.1 m/s at most. The hem flew up 43 to 55 cm in turns, now 5 cm; 27 cm at most when she is thrown.
- **Sleeves** (`Hang`, the fight lead's): the wide side sinks round the arm, the hem trails and comes to rest without swinging over; on a raised arm the sleeve slides down and its wide end lies up to 30 % closer. If it still reads as a cup in the game, the model needs a second joint in each strip (model lead).
- **Soft hands** (`Soft`, the fight lead's): fist and second hand go to a new best place gently, and at once when the staff would stand before her face.
- **Hits** (`HealerFighter.Glide`): a hit wrote the common flinch into her pose for one picture and her arms jerked. She goes on from her own pose now.

What was joined: the fight lead's version is the base for sleeves, soft hands and the measures "in her body" and "too near her face"; mine for fingers, passing the staff, falls and robe. The other way of doing each thing is out of the code.

### Checks (on the joined code)

`staff`, `robe` and `sleeve` (the fight lead's): every run ok, both sides, with new falls (thrown forward, thrown up and stunned, dizzy on the floor) and new limits for `staff`: at most 5 cm in her body, at most .2 s before her face while standing. `cape`, `chin`, `guard`, `vow` ok. Game and editor code compile, `comments.py` ok.

Still WRONG, and the same in the fight lead's version without my work: `holy 0 2 mixed` "called Healer", and with `OWN=1` also "after the vow" and "lightning on Unbroken Vow"; `linc 0 3 mixed` "1 of 3 judged". `daze`: bodies thrown away lie 6 to 8 cm above the floor (run before the join only; same on `67df973d`).

What is left, by the numbers: the staff passes across her face for about .17 s in every turn, because it goes from hand to hand there; falling, up to 27 cm too near her face for about .17 s, and up to 4 cm in her body (4.6 cm for a moment in Third Light).

Not checked: anything in Unity. The simulator cannot play recordings, so stances from recordings (Idle and Victory when no enemy is left, common falls) are not judged; hair stands still in its pictures.

### Films without Unity

`draw` in `Tools/sim` puts her real model on the real game code in seconds, no Blender, no lock. How: `Tools/sim/README.md`. The films of this state, from the game camera and from the side: `D:/AnimeArt/HeroGacha/work/motion/celestia-joined-2026-12-29` (`celestia-2026-12-29` is before the join).

### Steps

- [x] Fingers, staff from hand to hand, falls, weight
- [x] Sleeves that hang, robe that stays calm in turns
- [x] Checks `staff` and `robe`
- [x] Joined with the fight lead's repair
- [x] New model file (`d80bf64b`), all checks again
- [ ] Unity turn: `build` first (new models show only then), commit the new meta files of `Assets/Lielle` and `Assets/Unquiet`, film Defeated with `wide`; a whole fight and each move close up; `live.sh healer`, `celeste` check, films of walk, run, turn, stop, every spell, being hit, launched, falling; `live.sh dress`; frame time with the new cloth on the phone build
- [ ] Films to the design lead (looks) and the coordinator; then `Celeste.OwnBody` on, or 1.26

### Open

- `Tools/play_moves.py` (films in Blender) still has the old hand, staff and cloth. Do not judge by its films; use `draw`.
- "fallen: hips 108.9 cm" was seen once in Unity by the fight lead and never explained.
- Bodies thrown away lie 6 to 8 cm above the floor (`daze`), every hero.
- Getting up she carries the staff level beside her; planting it and pulling herself up on it would look better.

## Job 2: Lielle, for 1.26

Branch **`claude/motion-lielle`**: job 1, `claude/stacks` (`077d3688`, the rules of 1.26) and her final body (`ea97edda`). Her own body is behind `LielleMoves.OwnBody`, off: until it is on, nothing changes in the game.

### What is there

- **The rapier** (`RapierHand.cs`) sits on the bone `Rapier` of her right hand and stays there whichever way she faces. The fingers close round the grip, the blade turns in the fist (up to 35 degrees), the wrist bends the rest, the forearm turns along. The point stays 3 cm above the floor.
- **No leaps:** from one picture to the next the blade turns 28 degrees at most, in a blow 60. A long way round goes low and past her outside; when she lies, above her. A blade that is only carried gives way to her own body.
- **Her own key poses** (`LielleMoves.cs`): stance, deep stance, walk (blade beside her), run (blade trailing), dash, stop, the two thrusts, the lunge, the slash from below, the thrust of the skill, the ultimate, victory. Every pose stands there twice, because the blade leads when she faces left and is in the hand nearer to us when she faces right.
- **The gesture of her card:** a finger at her lips, the blade lowered, while the ultimate gathers and when she has won (`Lips`).
- **Evading:** the common dodge, but no guard before her face; the blade stays low and on the enemy (`Slips`).
- **Falls:** the common ones; the blade sinks to the floor beside her while she lies.
- **Where it hooks in** (`LielleFighter.cs`): `Own` (key poses of a blow), `Resting`, `Sunken`, `Winning`, `Carries` in `Fighter`; one line each in `HeroLielle`, `HeroDodge`, `HeroCounter`, `HeroRush`; `Ranked.dashed` is protected now. All of it only when the body carries a blade.
- **Building and loading:** `Setup.Assassin` (menu "Build Lielle"), `Arena.Of`, `Tools/live.sh lielle` to look at it, `Tools/live.sh dress` to go back.

### Checks

`bash Tools/sim/run.sh blade ["button,button"] [loud]`: every button and everything that is done to her, both ways: is the blade in her body or under the floor, does it slip in the hand, is the fist closed, does it leap, does a thrust point at the enemy. 44 runs, 0 wrong. "Defeated" is not judged: only Unity lets her fall.

Two limits are wide on purpose: 75 degrees a picture in a blow or a dash, and 70 (not 40) while she is thrown about, because the arm itself is flung that fast. The highest value seen there was 67.

Celestia's `staff`, `robe`, `sleeve`, `cape`, `chin`, `guard`, `vow` and the rules `lielle`, `classes`, `stacks` are clean on this branch. Game and editor code compile. Still wrong, and not from here: `holy 0 2 mixed` "called Healer" and `linc 0 3 mixed` "after an evade by hand 0 answers" (the same on the base `e5b8f03d`).

Films without Unity, both ways, from the game camera and the side: `D:/AnimeArt/HeroGacha/work/motion/lielle-2026-12-29` (36). Her hair stands still in them; in the game `Sway.cs` moves it.

### Steps

- [x] The rapier in the closed hand, her own poses, the check, films
- [x] Building and loading of her body, off
- [ ] Unity: `build`, `live.sh lielle`; film a fight and each move. Look at the hair in the dash and in the skill, at Defeated, and at the frame time
- [ ] The design lead's verdict, then `LielleMoves.OwnBody` on, with the release lead

### Open

- `far = .70f` in her basic attacks: the blade is .92 m long and goes right through the enemy at that distance. About 1.2 m would show the point landing. Reach is the fight lead's; asked.
- Facing right, the lunge shows her back, because the hand with the blade is the one nearer to us. For the design lead to judge.
- Being hit and staggering she has the common poses, with the blade.

**The design lead's verdict (29 December 2026) and what was done:** in victory her head leans about 8 degrees towards the finger at her lips, the chin a little lower, and she stands so for 1.7 s instead of 1.2 (`Hero.cs`, `Cheers`). All thrusts to the right turn hips and chest 22 to 30 degrees more towards us and the free arm goes back lower, so face and dress stay visible. In the run-up her own dash pose places the feet (`Skims`): the shared footwork had set the front foot far ahead of the fast body, which looked like a slide. Pictures: `D:/AnimeArt/HeroGacha/work/motion/lielle-2026-12-29/thrusts-opened.png` and `victory-head-tilted-*.png`.

## Job 3: Evamor, for 1.27

Plan only. Nothing is built before the coordinator says so. From `Teams/confirmed/twins.md` (branch `claude/elastic-antonelli-8d5ed8`): Eva, black, 1.18 m, long sword and ring shield of white light; Mor, white, 1.02 m, bow of black smoke. Both look like children: plain poses, nothing suggestive, no low camera, and the skirt never shows what is under it, also in falls and throws.

**What can be used again.** `RapierHand` for Eva's sword: make length, grip and the turn in the fist a setting; her sword is longer against her body (about .88 m), so the point needs more room above the floor. The poses that stand twice (`LielleMoves.Two`), since sword, shield and bow also stay in their hands. The gliding walk of `HealerFighter` for Mor.

**What is new.**

1. **Two bodies, one hero.** Mor walks, Eva keeps her place before her with one arm out. Each has her own feet; the pair turns round its own middle, so Eva walks the longer way. To settle with the fight lead: which body holds the place in the row, how far apart they may be, what happens when one is thrown away.
2. **The bow.** Both hands on one thing: the bow hand points, the other draws to the cheek. The string breaks when the arrow leaves and the hand springs back. The curve of the bow is an effect: the VFX lead needs two points (bow hand, string hand) and how far it is drawn, 0 to 1.
3. **The shield.** A ring at the outstretched hand, square to the attacker. The VFX lead needs its middle, its direction and the moment of a blow.
4. **Weapons that come and go.** Hands are open outside a fight and close when the weapon gathers. A sword of light has no grip, so the hand closes less than round the rapier.
5. **Skirts.** Bell-shaped, to be kept down in falls and throws: a limit on how far the hem may rise, with its own check, before any film.

**Poses.** Mor: stance, draw, loose, walk, run, skill, ultimate. Eva: stance with the arm out, two attacks, block, walk, run, skill, ultimate. Both: hit, stagger, thrown, lying, getting up, the moment the other falls, coming back, victory hand in hand.

**Order.** Skeletons from the model lead (small bodies: leg and arm lengths differ from the others, `Poser` counts in leg lengths and should fit), then the pair walking, then Eva's sword and shield, then the bow, then the change when one falls, and films after each.

## Job 4: Lin's boxing stance, for 1.25.1

- **29 December, evening (Claude).** Owner, with a fight picture: "this look weird as f" (`D:/AnimeArt/HeroGacha/work/lin-model/owner-weird-2026-12-29.png`). Her stance was part of it: the front arm stuck out straight and the feet stood wide apart in depth, which from the game camera reads as a lifted leg. Changed `Boxer` and `BoxerLow`: front elbow bent, fist closer and higher, feet closer, a little taller; stance B and the rear fist beside the chin stay. `chin`, `straight`, `guard`, `linc`, `dodge`, `light`, `play` clean; punches and kicks drawn. Before and after: `D:/AnimeArt/HeroGacha/work/motion/lin-stance-weird-2026-12-29/before-after.png`. The change is moderate; head and body shape are the Model lead's. Not seen in Unity.

Owner, 29 December 2026, with a picture: "bad posture. triangle hand better. bad boxing pose." and "please go watch some miketyson, muhamed alii pose".

- **Built:** stance B, after Ali ("i would pick ally"). Tall, front hand long, rear fist beside the chin, back straight, a light bounce from foot to foot. Stance C (the triangle, `7f2d9ce1`) was built before the owner chose and is replaced.
- **In the code:** `Boxer`, `BoxerLow` and `Bounce` in `PosesSkills.cs`, with `Raised`, `RaisedLow` and the poses of her punches and low kick, which stood too deep and too bent for a tall stance; `LinReel`, `LinFold`, `Feet` and the line of "idle" in `Fighter.cs`; her place after a dodge in `HeroDodge.cs`.
- **When she holds it:** standing, stepping in the stance, between blows and after a light hit. Every punch and kick starts from it and comes back to it; in a punch the free hand stays at the chin, in a kick the front hand does and the rear arm swings back (`Design/BOXING.md`, K2).
- **The run keeps its swinging arms:** the owner decided that on 28 December ("Walk and run motion of lin shouldnt have her hand raise guard"). Steps in the stance are not that walk and keep the guard.
- **Sheet the owner chose from:** `D:/AnimeArt/HeroGacha/work/motion/lin-stance-2026-12-29/lin-stances.png`. In the game the rear fist stands further to the side than on the sheet, and she bends less.
- **The shared turn (29 December 2026, after the 1.25 build, over by 05:00):** commit `7ce6e6f4` on `claude/turn-1251` holds effects, motion and the interface, without the effect of a critical blow (`bc6ce100`, reverted there for the release lead; whoever joins critical blows later has to revert that revert). The motion lead begins with it and films `lin` and `foes` with the script below; the VFX lead then moves `unity-turn` to a newer commit on top of it and films; then the motion lead films `celestia`, runs the checks "areas,hits,dome,ball,celeste,light hit,lin,run,playground" with her own body on, then `dress` and `end`.
- **Result of the shared turn (04:02 to 04:44, main folder back on `main`, lock off):** `ca055784` on `claude/turn-1251` is named to the release lead as ready for 1.25.1. Seen in Unity: Lin's stance and blows (feet stay put, face free), the four big enemies upright, Celestia's own body, the menus with the new cards, the new fire. Lin's free fist went down under the jaw, because its flame covered her mouth beside the chin.
- **Checks in Unity (on `3adabdb7`; `ca055784` adds two effect files and was only filmed):** `hits, dome, areas, run, columns, playground, light hit` without a fault. `ball` 6 WRONG (the new dome rises in another shape than the check expects; VFX lead). `lin` (burn damage) and `celeste` (2 of 4 shots landed) once each, fine on the repeat, cause not looked into. `buttons and menus` 3 WRONG, new is only `page, toWarrior: 104 x 104` (interface lead).
- **Cost on the PC, graphics chip, mean per picture:** fight 1.41 ms with and without Celestia's own body, crowd 1.43 with and 1.41 without. Not measured on a phone.
- **Celestia's own body:** film `celestia-own-body.mp4`; switched on for 1.25.1 (`68033c06`), then off again before the release: she looked as if she sat; not measured on a phone. Not seen in Unity: her defeat (outside the picture). In Unity the second hand was at times 4 to 5 cm off the shaft: struck in the middle of a cast she folds back and that arm is too short. Mended on `claude/motion-lielle` (1.26), the staff comes back with her; new check `run.sh staff real 0 8` (whole fights).
- **Celestia, for 1.26:** her face is lifted 7 degrees at rest and walking (coordinator: she stands for hope), level while a hand is up at her shoulder, else the staff goes through her head in Third Light (`HealerBody.Lifted`); drawn in the simulator, not seen in Unity. Open: her defeat seen in Unity with the camera on her. Her skin colour stays (coordinator); the design lead gets one close Unity picture of her beside Lin from the 1.26 turn, and only if she still looks grey there the shadow from her hair is looked at.
- **Soldiers, after 1.26** (fight lead, `claude/watch` `77265f41`, off behind `Foe.Watches`): missing are a stance and slow walk behind the shield (`Watch.Guard` while `InLine`, 1.5 m a second, .95 m apart) and a spear thrust over the shield in front (`Watch.Spear`, lands 2.9 m away, wind-up .62 s, almost no step). Code: `FoeWatch.cs`, `Drill_`, `Thrust_`.
- **All films, pictures and results of the turn:** `D:/AnimeArt/HeroGacha/work/motion/unity-2026-12-29` (`unity.sh` and `rest.sh` made them).
- **In the Unity turn:** `D:/AnimeArt/HeroGacha/work/motion/unity-2026-12-29/unity.sh` does it step by step: `begin <commit>`, `lin`, `celestia`, `foes`, `checks`, `end`. The films land beside it. The film of Celestia goes to the coordinator before `Celeste.OwnBody` is switched on.
- **Only seen in the simulator:** no Unity picture yet; hair and belt hang still there and the fists are closed by the simulator, not by the recording.

## Job 5: every body stands straight

Owner, 29 December 2026: "from the front and fro the back then stand straight don't till left or right". Rule and limits: `Teams/confirmed/game-art.md`.

- **Check:** `Tools/sim/Straight.cs`, `run.sh straight <first seed> <seeds> <team> [seconds] [loud]`; with `OWN=1` Celestia wears her own body. Before the change it found 36 faults in two fights (Lin's chest usually 26 degrees to the side while standing).
- **Changed for all:** `Guard` and `Sink` bend 2 degrees instead of 7 to 11; `Cheer`; the sway of the head while standing; the tilt while stepping sideways (`Footwork.cs`); the knight's shield stance. Celestia's own body was straight already.
- **Not covered:** the check only meets the usual enemy. Shield bearer, giant, eldest and eater were straightened by their numbers (`Unquiet.cs`) and have to be looked at in Unity.

## Job 6: critical blows in close combat, for the version after 1.25.1

The owner, 29 December 2026: "addd some animation for critical hit on mele as well tks". Branch `claude/motion-critical`, on top of 1.25.1's motion branch. Lin first, then Lielle, then the others.

- **The blow** (`Poses.Hard`, `Fighter.Throw`): made from the usual blow by code, so every blow drawn with key poses has it. Hips and shoulders wind up further and longer, turn further into the hit, and after the stop the arm sweeps on in the way of the turn. The moment of the hit and the length of the attack are the same as before: the stop of 0.10 to 0.25 s was already in every blow (six tenths of it if the other only flinches).
- **Who is hit** (`Take`, `Flinch`, `Poses.Harsh`): head and chest are thrown further back. Whoever only flinches goes back about a fifth of a metre, unless it is in a blow of its own. Giants and whoever cannot be moved only shudder.
- **The roll at the start** (fight lead, joined on 29 December 2026 from `claude/stacks` `6a15845a`): `strike.fate` is settled when a blow in close combat begins, for the one it is aimed at; `Fighter.Fated` reads it. Check: `run.sh fate 1 26 150`.
- **To look at it:** simulator with `CRIT=1` before the command, Unity with the word `hard` among the names of a film. Then every blow looks critical and the damage stays as it is.
- **Checks:** `straight`, `linc`, `dodge`, `play`, `chin` are fine with and without `CRIT=1`. `guard` allows the back 10.5 degrees in attacks, because the way back of a critical blow is wider; with `CRIT=1` `light` marks the step back.
- **Lielle:** the branch holds hers too (`claude/motion-lielle` is merged in). A thrust stays in its line and the whole body sinks back before it; drawn back like a fist, the blade went through her dress. After the stop the blade is torn out to the side.
- **State for the next Unity turn:** this branch holds 1.25.1 (`ca055784`), `claude/stacks` (`1a152dfc`), Lielle's motion and model, the critical blows and the VFX lead's critical effect again (its removal `7ce6e6f4` is reverted). Compiles; simulator checks `fate, guard, straight, linc, lielle, blade, staff, staff real, play, dodge, chin` fine. Not seen in Unity. Look there at: Lielle standing, walking, dashing (hair), her thrusts to the right, victory, defeat; critical blows of Lin and Lielle (film word `hard`) with the effect; frame time.
- **After the 1.26 turn, on `claude/motion-127`** (simulator only, not in the turn): Celestia's push as a critical blow (`HealerMoves` `brace`, `shove`: her whole weight on a long step) and her raised sleeve, whose deep edge now falls (`HealerCloth.Falls`; the white outside came through the blue lining, mended by the model lead (`231e3e12`, taken into this branch): 727 pixels of white over the same pictures of six moves before, 4 now; open: one picture from Unity for the design lead, who likes the shape). Pictures: `celestia-critical-push-1.27.png`, `celestia-sleeve-1.27.png` in `D:/AnimeArt/HeroGacha/work/motion`.
- **Celestia at the edge of the picture** (she looked as if she sat): the join changed nothing, her pose was the same in the film of the first turn. The camera, 12 m away and 44 degrees down, makes whatever is upright lean outwards, up to 17 degrees. Mended in `f998c618` (on `claude/motion-critical`): `HealerFighter.Upright` leans her a few degrees against it over feet that stay, knees usually 10 instead of 24 degrees bent. Simulator: in the picture at most 7 degrees off upright instead of 16. Checks: `straight` now has the camera of the game, `draw … aside=-3.4 see=leftmost` shows her at the left edge. Open: single pictures at rest with knees bent up to 26 degrees; in `sleeve` "(slammed), left" shakes 25.6 cm (limit 24.4) as she hits the floor. Her switch is off, see below.
- **New bodies, after the turn** (model lead, `claude/model-lead-390293`: `Assets/Eva`, `Assets/Mor`, `Assets/Nashira`; nothing run in Unity yet): the skeleton of Lin and Lielle, hair on `Hair_tail_0` with `_R/_M/_L`. Eva: scale 1, `Sword` under the right hand, `Ring` under the left. Mor: drawn at .94 (first .892), `Bow` under the left hand. Nashira: scale 1, no weapon, points with the right index finger; `Cloth_Skirt` is her coat (8 chains), `Cloth_Cloak` her cloak (7 chains on the upper chest). Coat and cloak: done, see "Nashira's cloth". No wide leg moves until the skirts are seen in Unity. **Wait with hair and skirts** (model lead, 29 December, 05:58): the new export of all three is there, `c67621b7` on `claude/model-lead-390293` (06:08), good for moves; hair and skirts only once the design lead has accepted it, the model lead tells us; skirt bones and front hair of the sisters and the bones on their heads change place, names and number stay; the body skeleton, `Sword`, `Ring`, `Bow` stay, so moves can go on. Nashira: only the shape of her back hair. Show nobody pictures of the present ones.

## The 1.26 turn in Unity (29 December, 05:30)

Films, pictures and `checks.txt` in `D:/AnimeArt/HeroGacha/work/motion/unity-126`; `unity.sh` there runs every step.

- **Fight lead's checks** (on `f998c618`; `lin, bottom row, status, celeste, light hit`): all ok but `celeste, attack: 4 bolts, 2 landed` (3 in a later run, right after a broken build); no fault in the game (fight lead): a bolt does nothing on somebody who has fallen, blocks or evades, and the check counts all three on `claude/stacks` now.
- **Lielle** (`lielle2`, `hard-lielle2`, on `8967d785`, her own body switched on with `live.sh lielle`): stance, dash, Parting Smile, victory and both critical attacks, without Lin's fire. With the design lead for the verdict. Every compile switches `LielleMoves.OwnBody` off again, so run `live.sh lielle` after the last build. Open: after her defeat the rapier stands upright in her hand (`lielle/defeated`); the playground has no button for her walk, so it is not filmed.
- **`celeste` again on `8967d785`:** 4 of 4 bolts landed; new WRONG "lightning on Unbroken Vow: stops at 0 %, she had fallen before it" (`checks3.txt`), a fault of the check, mended in `0b666280`.
- **`reactions`, `dome`, `columns` on `8967d785`** (`checks2.txt`, a partial run): one WRONG, "dome of the warrior, pushed out: … turned round on the spot 4 times", a fault of the check, which added up all enemies; mended by the fight lead; "reactions, enemy, None" not judged, nobody was free.
- **The turn ended at 05:52:** lock off, main folder on `main`, Unity open and not playing, no new error since the clean build. Building Lielle made Unity change ten import settings, `Assets/Lielle/*.meta` (picture size 2048 to 1024, four values of `Hero.fbx.meta`); they lie uncommitted in the main folder, told to the release lead.
- **No `.meta` in Git yet** for the new scripts Aim, HeroAim, HudAim, HudCard, LielleFighter, LielleMoves, RapierHand, Stacks: Unity makes them at the next build and they go in with it.
- **Next turn:** `claude/stacks` from `61a82d6a` on has `8967d785` and `5b83c3c6`.
- **To film again in the next turn** (VFX lead): Lielle's Attack 1 and Attack 2 as critical blows, with the enemy fully inside the picture; in `hard-lielle2` it stands at the edge. That build still has the teal swirl round her hand and the teal hits, gone since `5b83c3c6` (`claude/vfx-126`): judge only the motion in `lielle2` and `hard-lielle2`. First make sure the build contains `5b83c3c6`. Lin's critical blow is right (VFX lead). The fight lead filmed them again after the turn, with the new effects: `unity-126/late/lielle`.
- **Critical blows** (`hard-lin`): blow, flash and number are there.
- **Celestia's defeat** (`defeat`, camera on her): clean, hair, robe and halo lie on the ground.
- **Cost on this PC,** graphics card, mean, with her own body: fight 1.41 ms (before 1.41), crowd 1.51 (before 1.43). Not measured on a phone.
- **Trap:** `measure.sh` leaves the game playing. A `live.sh refresh` then recompiles in the middle of play and gives tens of thousands of errors in `Fighter.Settle`, and the build after it does not run. Always `live.sh stop` first (`unity.sh next` does it now).

## Lielle's defeat and Victory (29 December, for 1.26)

Design lead: stand, dash, Parting Smile, both attacks and Victory accepted; her defeat was not. Mended in `7300dcb3`, simulator only; pictures in `D:/AnimeArt/HeroGacha/work/motion/lielle-defeat`.

- **Hair** (`Sway.cs`, `down`, `flat`): for everybody without a cape who lies. The long hair forgets its cut and is no longer pushed behind her; the floor holds it. Before, it stood up over her belly.
- **Legs** (`Fighter.Rests`, called by `Sink`): the last pose of the recorded fall has one leg in the air. Thigh, shin and foot sink; for everybody who has fallen for good. A shin or toe under the floor would lift the whole body (`Stand`).
- **Rapier** (`RapierHand.Drop`): the fallen lets go, it lies beside her and points past her head. Whoever is only knocked down keeps it.
- **Victory:** `Upright`, as Celestia.
- **Design lead (06:10): accepted in the simulator, may go into 1.26. If the Unity film shows the same, the fight lead may switch her on without asking again.** Done, see the status at the top.
- **To film in the next turn:** `unity.sh falls` in `work/motion/unity-126` (written, not run yet): Lin's defeat, a whole round ("field", for the defeat of an enemy), Lielle's defeat and Victory. Look at Lielle's hair on the floor: we see its inner side, in the simulator one smooth pale sheet with a rim. If it looks like a blanket in Unity too, let the strands fall closer together (`Sway.cs`) or ask the model lead for the strand lines of the outside on the inner side.
- **New in the simulator:** `draw … hair` and `fall=` (README there): the real hair code and the recorded fall. The playground lifts her up again 2.4 s after she fell, so its last pictures are not the end pose of a fight.

## Nashira's cloth (29 December, 06:25, branch `claude/motion-nashira`, on top of `claude/motion-127`)

Accepted by the design lead in `c67621b7`; blush, chin, ear, hood edge, boot plates and moth still change, no bones. Only in the simulator, on Lin's moves (she has none of her own yet); nothing run in Unity. She may be shown as a model in progress, the sisters may not.

- **`Cloth.cs`:** a sheet whose front gap is more than 1.4 times the others is open (her coat 1.8, cloak 4.9; closed skirts at most 1.14), so nobody has to name it. Open sheets: the ends are not tied; more room for thick trousers and boots; also the surface between the points keeps clear of the legs (`Between`), otherwise a knee came through the panel; the leg has the last word; the speed of the cloth is capped, or a step flings the coat up. The cloak keeps clear of trunk, legs and arms and leaves an arm to the back.
- **`Sway.cs`:** her long hair stays on the cloak (`cloak`), without Celestia's other rules.
- **Lielle's skirt:** drawn with old and new code, the same to the last pixel (Attack 1, knocked down). Run afterwards and ok: `fate`, `lielle`, `cape` (also with `OWN=1`), `staff` (`OWN=1`), her defeat drawn. Not run again: `guard`, `straight`, `dodge`, `chin`, `blade`, `vow`.
- **Check:** `run.sh coat <nashira.bin>`. Cloak clean everywhere. **Open:** in Lin's wide lunges (Attack 1 and 2) the coat still gets up to 5.4 cm into a thigh, and a piece of it stretches by half; 4 WRONG. Settle that on her own moves. In the lunge a strand of hair still dips into the cloak.
- **Unity:** look at the cost on the phone; an open coat needs many more tests than a skirt (limb places are now read once per picture for all).
- **Eva and Mor:** skirt bones stay as in `c67621b7`, but the cloth gets a new shape; tune it when that is in. Their hair becomes shorter and wavy, its bones move: wait. The model lead sends the commit when the owner is back.

## Celestia must not look as if she sat

Done in the simulator on 29 December 2026, see `Teams/work/celestia-stance.md`. What follows is the list from before.

Her switch stays off until this is good (coordinator; the film stays for the owner, who may decide otherwise: `edge2/chapter 4.mp4`, about 8 to 9.5 s, in her flower at the left).

1. **Feet under the hips as the game's camera shows it**, at rest and while she draws a shot (`HealerMoves` `stand`, `breath`, `draw`); now they stand in front of hips and shoulders in the picture. The front leg straight.
2. **The front panel of the robe hangs straight down over both legs, closed.** It swings over the front knee and looks like a thigh, with the dark leg beside it like a lower leg. To check: is the panel too stiff, or does the leg push it out (`HealerCloth`, `Drape`)?
3. **Judge only small pictures at the size of the fight**, facing left and right, in the middle and at the edge, beside Lin. Large close-ups misled twice. In the simulator: `draw … aside=-3.4 see=leftmost` (`aside=3.4 see=rightmost`), then made small; then `film "chapter 4"` in Unity.
4. Still open there: knees bent up to 26 degrees in single pictures at rest; `sleeve` just over the limit in "(slammed), left" (25.6 cm, limit 24.4) and "Third Light, left" (11.2, limit 10.9).

Known already: straighter knees alone hardly change the picture, the lean against the camera (`HealerFighter.Upright`) changed most. A straighter `gather` pose puts the staff into her body in Third Light.

## The crushing blow (29 December, owner: "the giant monster slam feel no power")

Done and checked in the simulator, not seen in Unity yet. `Poses.Slam` in `Poses.cs`, with a one line hook in `Fighter.Throw`, a stretch as it rises and a squash at the hit. The hit lands at the same moment as before (`blow`: ok). Over the wind-up: a sink to gather, a slow heave, down into the legs, a leap of about 35 cm for the giant, a dead stop at the top, then the fall in 0.22 s (it was 0.7 s). At the hit it stays low and then pushes itself up slowly. It applies to every enemy that uses the crushing blow.

The impact (short stop, camera, crater, cracks, stones, dust) is the VFX lead's commit `47c7597d` on `claude/vfx-slam`, on the same beat.

## Victory poses (29 December, owner: "have victory pose for each char and monster diff")

Done and checked in the simulator, not seen in Unity yet. Lin sets both fists against each other before her chest (`Poses.Salute`); Lielle, Celestia, Eva and Mor keep the ones they had. The enemies are in `Poses.Gloat`: the fighter flings both blades up, the shield bearer knocks on its shield, the caster sways with spread arms, the giant beats its chest, the Eldest raises its one arm, the Lantern Eater leans back and holds the lights in its belly. The soldiers are in no fight yet and have none; without a case of their own they would do what the fighter does. Time and camera at the end of a fight are the Fight lead's `c19a6896`.

Films: `D:/AnimeArt/HeroGacha/work/motion/slam-and-victory-2026-12-29`. An enemy is drawn in the simulator with `run.sh foes` (`Tools/sim/Foes.cs`); its model comes from `mesh.py` and `Assets/Unquiet/<kind>`.
