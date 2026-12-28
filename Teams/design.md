# Design team (lead note)

Held by: orca_session_id:048a749e-9539-4ffd-b560-b759a7e164bd, since 28 December 2026, from orca_session_id:385643b8-cb76-454d-81ce-ba9746e3a5b9

Lead: "HG design lead", branch `claude/design-lead`, folder `C:/Users/hangu/orca/workspaces/HeroGacha/HG-design-lead`. Area: card and character art, 3D models, their moves and cloth. Write Celestia in prose; file, folder, session and code names stay. Picking up: read this, WORKING.md (Teams, designer) and `D:/AnimeArt/HeroGacha/README.md`.

## Open tasks

| Task | Holder | Branch | Log | Status |
| --- | --- | --- | --- | --- |
| Lin's boxing posture | lead (worker done) | `claude/lin-posture-join` `dec8b0b` | `Teams/work/lin-posture-join.md` | joined here (`a2719cd`, compiles, comments silent, not seen in Unity); the diff also brings the fight stack of `claude/lin-attacks`; ran in Unity on `d066a23` and passed the lead's picture review (28 December); ships with the fight lead's READY. Knees a little less deep than the owner's picture, left so. Comparison: `D:\AnimeArt\HeroGacha\work\lin-posture\game-vs-picture-d066a23.png`; the owner has not judged it |
| Lin's shoulders | done | `main` | - | out in 1.9. Pictures: `D:\AnimeArt\HeroGacha\work\lin-shoulders\unity-db46cfa`; the owner has not judged it |
| Celestia's staff and film | worker `orca_session_id:268884e2-bbbb-427e-8ce6-47ecc93e533c` ("Orca · HG design · staff swing"), on top of the finished background worker's `becfdfa` | `claude/staff-swing` | `Teams/work/staff-swing.md` there; brief `D:/AnimeArt/HeroGacha/work/briefs/staff-swing.md` | face fix looked at (28 December): face free; not passed: the staff jumps across her in one frame at both turns (film `celeste-moves-dd5a374.mp4`, 12.2 s and 17.0 s) and runs into her body in the ranged attack (18 to 20 s, was so before). Being mended. Main shows the owner the old film meanwhile; model into the game only after their yes |
| Lin's guard hands as a triangle; rounder chin and more room under the mouth on the combat face (owner, 28 December; words in the brief) | worker `orca_session_id:122f68e6-25f9-42c7-8457-1fa4b6110ba8` ("Orca · HG design · guard and chin") | `claude/guard-chin` | `Teams/work/guard-chin.md` there; brief `D:/AnimeArt/HeroGacha/work/briefs/guard-chin.md` | READY A (guard triangle) `9cbc1a4` passed the lead's look at stick figures, light-hit values sent to the fight lead; the fight lead ships the guard with their own READY after filming it (lead judges the films). Design's READY carries only the chin: take the chin files (`Tools`, `Assets/Design`) from `claude/guard-chin`, not commit `9cbc1a4`. Chin `7ad2037` passed the lead's look at the Blender pictures; the chin files are on `claude/design-lead` `453b2bd`, Unity turn booked. Guard passed the lead's look at the Unity films (`D:/AnimeArt/HeroGacha/work/lin-posture/unity-triangle-50db466`, 28 December); fight ships it. Lead: look at pictures, see it in Unity (`build`, then pictures before and after), READY to the release lead, pictures to the main session |
| Lin's lower guard, no raised block pose, common walk and run, gait per speed, weird hands when down (owner, 28 December) | done; out in 1.10, the lying hand with the fight's next build | `claude/fight-lead` | - | poses, `Design/MOTION.md`, `Design/BOXING.md` done; fight's films passed the lead's review, the raised hand while lying mended (`69b2074`, picture `D:/AnimeArt/HeroGacha/work/lin-posture/lying-hand-5ed3ff5.jpg`). Films before and after: `before-now-side.mp4`, `before-now-game.mp4` there |
| Boxing study, then mend Lin's poses (owner: "Lin posture in some move is bad. Plz go study some boxing motion then apply") | done (worker closed) | `main` | - | out in 1.6. Study and fault table: `Design/BOXING.md`. Before and after: `D:\AnimeArt\HeroGacha\work\lin-posture\boxing-study\before-after.mp4` and `before-after-hits.png`; the owner has not judged it |
| Block stance look (owner: "Mele char that csn block should have block stance ... lin walk with two arm raise"; the fight lead is in charge of the wish) | done for Lin | `claude/fight-lead` | - | look passed the lead's picture review on `30f4297` (28 December): both arms up before the face, standing and on the run, both facings. READY is with the release lead, films shown to the owner: `D:\AnimeArt\HeroGacha\work\lin-attacks\unity-30f4297`. Knight's stance not filmed. Enemy warriors bend up to 32 degrees at the back over a run (Lin 27), left so |

Start no second worker for a task that has one.

## What the lead looks at before a task counts

### Posture

Owner: "lin model fix. this is more like good posture for boxing / also apply to her running motion as well"; "head tit down a bit like a boxing master. need to kee head down". Picture: `D:\AnimeArt\HeroGacha\work\lin-posture\boxing-guard-2026-12-28.webp`.

Pictures from Unity, game camera, both facings, beside the owner's picture:
- Stance: knees bent with feet staggered, back rounded, head low and forward, both fists up in front of the face without entering face or chest, elbows close. The owner's picture crouches deeply; the key pose may be too upright.
- Run in eight directions: the same guard, head down, no bobbing, no double hunch in the first quarter second.
- Attack 1, attack 2, flying knee, liver shot, middle kick: no jumping hands or feet, head does not lift, neck does not look broken.
- Dodge and counter, heavy hit, getting up: ends in the boxing guard.

Numbers: lines "run of Lin" and "run of the leader (warrior)" without WRONG (head 16 to 23 degrees ahead, nodding under 3.5, chest 22 to 34, fists over 0.15 legs above the upper chest, hips over 1.02). The limits are estimates. Limits of other heroes are unchanged.

### Shoulders

Owner: "I want current detoild of her model to be slightlt smaller and have more curveness".

- Before and after with the same camera: front, side, back, three-quarter; relaxed and guard; also at game camera size.
- Shoulder muscle smaller (width measured before and after) and rounder in outline, not boxy.
- No gap or cut-through at armpit, arm band or top; works with the boxing guard.
- Nothing else changed: head, other body parts, bones, materials; triangle count about the same.
- The model files in `Assets/Design` are rebuilt, not only the script.

### Celestia's staff

Owner: "Fix staff first. The staff no longer crosses the face; then you see a new film".

- 0 crossing moments of 4746 in the full 16-view run (before 3899; last quick run of 6 views: 1).
- Hands stay on the staff: grip gap not larger than the baseline (0.176 m in "moves out of a walk", 0.04 to 0.07 elsewhere).
- Staff in body or cape not worse than a baseline, which is still missing.
- Hit times unchanged; only the Blender tools and `Healer*.cs` changed.
- The film, watched frame by frame: face free, no staff through the body, no jumps between poses.
- The model goes into the game only after the owner's yes to the film (`Design/celeste/model/PLAN.md` on `claude/celeste-model-9471d5`).

A new model shows in Unity only after the live command `build`; `refresh` alone keeps the old fight body.

## Who decides

Owner, 28 December 2026: "Tell ur agen to not ask for obvious and to do when confident that it suit my style best, for now I dont want to baby sit too much". Decide and name it in one line in READY. Still the owner's: money, sign-ins, downloads, installs, permanent deletion, messages to people, a new class, and Celestia's model going into the game (their yes to the film first). Tests stay as they are.

## Other wishes

| Wish | State | Proof |
| --- | --- | --- |
| Lin's run, head down | in `main` and 1.3; kept, the boxing posture goes further | `2c5c9ea` |
| Six blow poses (second shot, Sanctuary, rebirth, two counters, Dragon Flame) | in `main` and 1.3; kept as built (lead, 28 December); look at Celestia's three again once her model is in the game | `0ffc35a`; `D:\AnimeArt\HeroGacha\work\poses-skills\game-6daaf03` |
| Lin's dome stance | in `main` and 1.3; no judgement recorded | `0ae1a31` |
| Lin's square skill pictures | in `main` and 1.3; kept | `5a9500a` |
| One common movement set | table done; common dash and teleport open (fight team) | `c50373e`, `Teams/work/move-table.md` |
| Two basic attacks, one animation a skill | partly: table and six poses in `main`; Lin's attack 1 and 2 with the fight team; draft heroes wait for the owner's design | `3ffb0c3`, `0ffc35a` |
| Lin's attack 1 and 2, design part | liver shot pose done, not in `main` (fight team). Open with the owner: front hand hook has no recording, "Mma Kick" is head high | `3d60ae2` |
| Block looks | Lin decided: `Poses.Cover` plus a short jolt, not the recorded block; the fight lead's worker builds `Poses.CoverJolt` on `claude/play-moves` (also turns the gold flame at Celestia's hand into light); not seen yet. The knight's block and design wait for the owner (eight questions) | `c694657`, `Teams/work/block-looks.md` |

## Open ideas (start only when the owner asks)

- Celestia: the halo gap belongs at the upper left but moves or is missing (`portrait5`, `third`, `sanctuary`, others in `Design/celeste/celeste-art.md`).
- Celestia: the back view of the model sheet misses the halo gap.
- Celestia: the robe is bluer in the main picture than in the avatars.
- Celestia: leggings show through the robe slit (the owner did not choose it for fixing).

## Flow and credits

- Lin: https://flow.google.com/project/b0e369c4-da02-4686-861a-f22f0532fd7b
- Celestia: https://flow.google.com/project/c134984d-1c1c-4865-9231-81080d6e3440
- 245 credits on 27 December, reset shown as 26 January. Credits need the owner's yes. Nano Banana 2.1 pictures have cost 0.
- Claude in Chrome was not connected; the built-in browser is signed in to Flow. Each download there opened a save dialog.

## What the owner said about pictures

- "use nano banana whenever possible" (card and character art).
- "plz don't ask me save location every time". Downloading needs the owner's yes first.
- Art rule: thin lines, flat muted colours, light from behind. Heroes adults, never sexualised. Own designs.
- Lin: always serious lone warrior, loves small things, smaller head, slightly muscular.
- Lin's red set: "Yes, looks good".

## Storage

Originals in `D:/AnimeArt/HeroGacha`, copied with robocopy (never `/MIR`) to `I:/My Drive/HeroGacha/Art storage`. Prompts in `recipes/` there and in `Design/celeste/`.

## Handoff to a fresh lead

The main session asked for it on 28 December 2026 (new rules in WORKING.md: workers are subagents, this lead's history is over 150k). Order: finish the two open tasks (staff; guard and chin), close their worker sessions, then mail the main session a `question` that this note is ready. Not ready yet.

Conventions and decisions that are not written elsewhere:
- Review pictures and films yourself before anything counts. A film: cut it with ffmpeg, a contact sheet of every fourth frame, then consecutive frames at turns and fast moves.
- A new or changed `Assets/Design/Hero.fbx` shows in Unity only after the live command `build`; `refresh` alone keeps the old fight body. Shoulder turn that worked: main folder `git checkout -B unity-turn main`, `bones front` and `bones front full` (copy `Logs/bones.png` after each), merge the commit, `build`, the same pictures, one `demo`, `stop`, back to `main`, `build`, `quit`, remove the heavy lock. The demo is done when `Logs/demo/end.png` is new, not when play mode ends.
- With the fight lead, name one file split in one mail and do not accept theirs in the same hour you send yours: two splits crossed once. Poses are data in `Poses.cs` and `PosesSkills.cs`; `Fighter.cs`, `Stance.cs`, `Runner.cs`, `RunCheck.cs`, `Daze.cs`, `Tumble.cs` are usually the fight lead's.
- Release lead since 28 December 2026: `orca_session_id:9143f8c0-7c8d-4fc0-89bd-8d21444bfaae` (READY, window done, queue bookings).
- Fight lead since 28 December 2026: `orca_session_id:89cba57f-d86f-4a27-baac-6b48d1243251` (branch `claude/fight-lead-2`).
- Design READY for code or model goes to the release lead; pictures and one line to the main session. Workers' briefs live in `D:/AnimeArt/HeroGacha/work/briefs/` and name the lead's session id: a fresh lead must mail running workers its own id.

Open points:
- Celestia's staff: face free in `becfdfa`; the jump at turns and the clipping in the ranged attack are with `claude/staff-swing`. Main shows the owner the old film; the model goes into the game only after their yes, and then by `Design/celeste/model/PLAN.md` on `claude/celeste-model-9471d5` (export by design, code by the fight lead). `claude/angry-moser-adf22d` is not joined into `claude/design-lead`.
- Guard triangle and chin: `claude/guard-chin`. After READY A send the fight lead the light-hit hand values (`LinReel`, `LinFold` in `Fighter.cs`).
- Not judged by the owner: posture, boxing moves, shoulders, guard and motion films.
- Knight's block and design wait for the owner (`Teams/work/block-looks.md`).

