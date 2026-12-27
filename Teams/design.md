# Design team (lead note)


Celeste is renamed Celestia (owner: "rename: celeste -> celestia"). Write Celestia in prose; file, folder, session and code names stay.
Lead: "Hero Gacha · Design team lead", branch `claude/lin-art-5c379c`. Area: card and character art, 3D models, their moves and cloth. Written 27 December 2026. Picking up: read this, WORKING.md (Teams, designer) and `D:/AnimeArt/HeroGacha/README.md`.

## Now

- Celestia's 3D moves: worker branch `claude/celeste-model-9471d5`, `7ce3b72` (code and film as in `fc07d78`), READY. Worker closed by the main session; its branch belongs to the lead, its note is `Teams/work/celeste-model.md` there. Film `Design/celeste/model/celeste-moves.mp4`, code steps in `PLAN.md` there (same branch). Not joined, not in the game. Waits for the owner's yes.
  - Flaws seen by the lead: staff crosses her face in some attack and heal frames; leggings show through the robe slit.
  - The owner judged it: "Fix staff first". The staff worker does that now (835 of 4746 moments still crossed at its last report, 3899 before); its film render waits for the Unity test. Then the owner sees a new film. Only after the yes: join, settle Fighter.cs, Hero.cs, Joints.cs with the Fight lead.
- Lin's square skill pictures: done (`5a9500a`, in `Assets/Art/lin`), used by `Tools/cards.py`. The owner has not judged them in the game.
- At work: the Celestia staff worker (branch `claude/angry-moser-adf22d`, see Workers at work). No other art worker is running. The example child "Design · Celeste · halo art" was stopped and archived on the owner's "okay close it"; how far it got in Flow was not checked.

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

Owner: "fix lin running motion. head tit down a bit like a boxing master. need to kee head down". Photo (posture example only, never into Git or game): `D:\AnimeArt\HeroGacha\work\lin-run\owner-head-down-2026-12-27.png`. Lin only, chin tucked, eyes on the enemy, no bobbing. Done by worker `local_d1e4cdf2-2159-413e-82bd-9a0b2da09115`: commit `2c5c9ea` on `claude/dazzling-noyce-362a2c` (log `Teams/work/lin-run.md`), sent to Fight lead (merge), test lead (Unity check, film for owner) and main. Waits: Unity check, owner's judgement; then remove log and copy, close worker.

## New wish: two basic attacks and one animation per skill (design in charge)

Owner: "each model should have . 2 basic attack animation. which both should share same keyfram timmer (like lin for now) each other skill should have 1 animation". Both basics of a hero share wind-up, hit and recovery times. Step 1: table by worker `local_d1e4cdf2-2159-413e-82bd-9a0b2da09115` (`Teams/work/move-table.md` on its branch). Files and order to settle with the Fight lead (asked). Own key poses need no yes; new recordings need the owner's yes before download. Films to the owner before done; then READY to test lead, tell main.

Addition, owner: "movement animation shared same for all all character . animation fall into defined type I mention some special charac with diff animation will be defined as we developing the game, if not mention then use common". One common animation per movement type of `Design/MOVEMENT.md`; own ones only when the owner names them (so far Lin's flying knee as dash, Lin's head-down run). The table lists the common set first.

Table done: `3ffb0c3` (`Teams/work/move-table.md` on `claude/dazzling-noyce-362a2c`), attacks and skills; movement set added in `c50373e` (one walk and one run exist for all; missing: a common dash and any teleport; no recording needed). Order: Lin chains equal (fight), Celestia second shot, her Sanctuary and Return to Light, Lin counters and Dragon Flame, trigger poses, drafts after the owner's design. Own reading: each skill gets its own animation, not borrowed. Waits for the Fight lead's answer on files.

Split with the Fight lead (27 December 2026): our worker writes only the new file `Assets/Game/PosesSkills.cs` (+ .meta), a `skills` dictionary in `partial class Poses`; fight keeps times and rules. Start only after the Fight lead's word (commit on `claude/rules-30db51`). Order: `shoot2`, `sanctuary`, `rebirth`, `coverfist`, `evadeblow`, `dragon`. Lin's chains are equal already (`5bca802`); common dash is the fight team's; teleport only when used.
