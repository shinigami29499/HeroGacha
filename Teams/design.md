# Design team (lead note)

Held by: orca_session_id:385643b8-cb76-454d-81ce-ba9746e3a5b9, since 28 December 2026, from local_4f44660a-4681-4433-bb4b-5434ae25ca4d


Celeste is renamed Celestia (owner: "rename: celeste -> celestia"). Write Celestia in prose; file, folder, session and code names stay.
Lead: "Hero Gacha · Design team lead", branch `claude/lin-art-5c379c`. Area: card and character art, 3D models, their moves and cloth. Written 27 December 2026. Picking up: read this, WORKING.md (Teams, designer) and `D:/AnimeArt/HeroGacha/README.md`.

## Now

| Open task | Held by | State |
| --- | --- | --- |
| Celestia staff never before her face, then a new film | worker `local_85b6ad3b-ec0a-49da-95af-45fa5af60dcd` | stopped for the Unity test (`8f076b6`): quick run 1 crossing in 4600 of 4746 (3899 before); still to run ~30 + ~30 + ~90 min and the film; release lead says when |
| Lin's run, head down | lead | merged (`2c5c9ea`), before/after picture shown to the owner; waits for the owner's judgement, then remove log and copy |
| Six new blow poses (`PosesSkills.cs`) | worker `local_d1e4cdf2-2159-413e-82bd-9a0b2da09115` | pictures from Unity (`D:\AnimeArt\HeroGacha\work\poses-skills\game-6daaf03`) shown to the owner; waits for the judgement|
| Celestia's own model into the game | lead | waits for the owner's yes to the new film; steps in `Design/celeste/model/PLAN.md` on `claude/celeste-model-9471d5` (`7ce3b72`) |

- Celestia's moves film of `fc07d78`: the owner judged "Fix staff first". Leggings also show through the robe slit (not chosen for fixing).
- Lin's square skill pictures: done (`5a9500a`); the owner has not judged them in the game.

## Open ideas (start only when the owner asks)

- Celestia: the halo gap belongs at the upper left but moves or is missing (`portrait5`, `third`, `sanctuary`, others in `Design/celeste/celeste-art.md`).
- Celestia: the back view of the model sheet misses the halo gap.
- Celestia: the robe is bluer in the main picture than in the avatars.
- Lin: nothing open.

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
- "ur work is only for lin" was said while the squares were painted; since then this session leads all design.

## Storage

Originals in `D:/AnimeArt/HeroGacha`, copied with robocopy (never `/MIR`) to `I:/My Drive/HeroGacha/Art storage`. Prompts in `recipes/` there and in `Design/celeste/`.

## Workers at work

| Worker | Branch | Log | Copy outside Git |
| --- | --- | --- | --- |
| "Design · Celeste · staff off her face" (`local_85b6ad3b-ec0a-49da-95af-45fa5af60dcd`), from `claude/celeste-model-9471d5` | `claude/angry-moser-adf22d` | `Teams/work/celeste-staff.md` on that branch | `D:\AnimeArt\HeroGacha\work\celeste-staff\` |

The owner's words for it: "Fix staff first". Film render only when Unity is free. After joining, the lead removes log and copy.

## New wish: Lin's run, head down

Owner: "fix lin running motion. head tit down a bit like a boxing master. need to kee head down". Photo (posture example only, never into Git or game): `D:\AnimeArt\HeroGacha\work\lin-run\owner-head-down-2026-12-27.png`. Lin only, chin tucked, eyes on the enemy, no bobbing. Done by worker `local_d1e4cdf2-2159-413e-82bd-9a0b2da09115`: commit `2c5c9ea` on `claude/dazzling-noyce-362a2c` (log `Teams/work/lin-run.md`), sent to Fight lead (merge), test lead (Unity check, film for owner) and main. Unity check done (pictures `Logs/live-f0c4a06/lin-run-before-after.png` in the main folder); waits for the owner's judgement.

## New wish: two basic attacks and one animation per skill (design in charge)

Owner: "each model should have . 2 basic attack animation. which both should share same keyfram timmer (like lin for now) each other skill should have 1 animation". Both basics of a hero share wind-up, hit and recovery times. Step 1: table by worker `local_d1e4cdf2-2159-413e-82bd-9a0b2da09115` (`Teams/work/move-table.md` on its branch). Files and order to settle with the Fight lead (asked). Own key poses need no yes; new recordings need the owner's yes before download. Films to the owner before done; then READY to test lead, tell main.

Addition, owner: "movement animation shared same for all all character . animation fall into defined type I mention some special charac with diff animation will be defined as we developing the game, if not mention then use common". One common animation per movement type of `Design/MOVEMENT.md`; own ones only when the owner names them (so far Lin's flying knee as dash, Lin's head-down run). The table lists the common set first.

Table done: `3ffb0c3` (`Teams/work/move-table.md` on `claude/dazzling-noyce-362a2c`), attacks and skills; movement set added in `c50373e` (one walk and one run exist for all; missing: a common dash and any teleport; no recording needed). Order: Lin chains equal (fight), Celestia second shot, her Sanctuary and Return to Light, Lin counters and Dragon Flame, trigger poses, drafts after the owner's design. Own reading: each skill gets its own animation, not borrowed. Waits for the Fight lead's answer on files.

Split with the Fight lead (27 December 2026): our worker writes only the new file `Assets/Game/PosesSkills.cs` (+ .meta), a `skills` dictionary in `partial class Poses`; fight keeps times and rules. Start only after the Fight lead's word (commit on `claude/rules-30db51`). Order: `shoot2`, `sanctuary`, `rebirth`, `coverfist`, `evadeblow`, `dragon`. Lin's chains are equal already (`5bca802`); common dash is the fight team's; teleport only when used.

New (from the Fight lead): Lin's Fire Dome stance, owner: "lin dom / lin body animation change: refer this motion. like from standing then like that. dom should be smaller". Held by worker `local_d1e4cdf2-2159-413e-82bd-9a0b2da09115`: `Poses.DomeCrouch`/`DomeBreath` done (`0ae1a31`), tested by the lead, sent to the Fight lead to wire and test in Unity. Motion file `D:\AnimeArt\HeroGacha\work\lin-dome\` (Mixamo, never in Git).

New (from the Fight lead): block looks, proposal only. Owner: "block = just a block animation. some have shield some not. we need to decide the animation or how it work per char". Held by worker `local_d1e4cdf2-2159-413e-82bd-9a0b2da09115` (`Teams/work/block-looks.md` on its branch). Proposal goes to the Fight lead. The knight has no design: its points are asked of the owner, not guessed.

New (from the Fight lead): Lin's two basic attacks redesigned. Owner: "lin need redesign basic attack / not punch chain or kick chain. instead -> attack 1, attack 2 / both is 3 combo combined / 1: front hand hook, back hand hook, then mma med kick / 2: front hand jab, back hand liver shot then mma round house kick". Held by worker `local_d1e4cdf2-2159-413e-82bd-9a0b2da09115`: liver shot pose + check of the five recordings; commit goes to the Fight lead, who builds. Owner sees a film before it counts.

Owner 28 December, 05:30: "stop doing task at 6:00am . logur work ... and stand by".

New: Lin posture. Owner: "lin model fix. this is more like good posture for boxing / also apply to her running motion as well . also I want current detoild of her model to be slightlt smaller and have more curveness" (picture `D:\AnimeArt\HeroGacha\work\lin-posture\boxing-guard-2026-12-28.webp`). Held by worker `local_d1e4cdf2-2159-413e-82bd-9a0b2da09115` (`Teams/work/lin-posture.md` on its branch). Poses/run files are the Fight team's: patch only until agreed. No Blender before the release lead frees it. Owner sees a picture before it counts.

State at the 6:00 stop (28 December):
- Lin posture: `be390cd` on `claude/lin-posture` (on `claude/lin-dome` `a34d0ef`). Compiles with `Teams/work/lin-posture.patch` applied, comments.py silent; stick picture shown to the owner; not seen in Unity. Left: put the patch's Fighter.cs change on a branch from `3617c7c` (Fight lead agreed), Blender rebuild with `make_red.py` for the shoulders, Unity pictures.
- Liver shot: `3d60ae2` on `claude/liver-shot`, with the Fight lead. Open owner points: front hand hook has no recording; Mma Kick is head high.
- Block looks: `c694657`, with the Fight lead for the owner.
- Celestia staff: `905e7b3`; quick check 3000 of 4746 moments without crossing; baseline, full run, film left. Waits for the release lead to free Blender.
- Six new blow poses: pictures with the owner, not judged.
- Update: Lin posture applied as `d9e56a5` on `claude/lin-posture-fight` (from `3617c7c`); this one is joined, not `be390cd`. Sim says WRONG for Lin's run posture until RunCheck.cs gets new limits (told to the Fight lead).
- Celestia staff at the stop: `f0eac16`, not READY. Quick check (6 views): 1 crossing in 4746; hand-to-staff gap grew 0.176 to 0.200 m; no staff-in-body baseline, no 16-view run, no film.
