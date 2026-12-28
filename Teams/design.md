# Design team (lead note)

Held by: Claude Code session "Design team lead" (desktop app), branch `claude/design-lead-3-396d51`, folder `E:/Project/HeroGacha/.claude/worktrees/bold-gagarin-c4ab73`, under the coordinator `local_185ab84c-8d69-403f-807b-77fc9a211ecd`, since 28 December 2026 (evening), from orca_session_id:45518e5c-5a75-43e3-82ed-96650d40f5ce.

Lead: Design team lead. Area: card and character art, 3D models, their moves and cloth. Write Celestia in prose; file, folder, session and code names stay. Picking up: read this, WORKING.md (Teams, designer) and `D:/AnimeArt/HeroGacha/README.md`. Fight lead: `local_f7fcbbfb-7911-4f4e-953b-feddba4bcc00`; interface lead: `local_e412d9c7-48c9-4f76-b998-13e12002f268`.

## Open tasks

State at the wrap-up, 28 December 2026. Older finished tasks are in this file's history in Git.

| Task | Holder | Where | Status |
| --- | --- | --- | --- |
| Three hero cards at one look and one scale | lead | `claude/design-lead-2`, pictures in `Design/cards/now/` | see "Cards" below |
| Celestia's 3D model into the game | lead; code: fight lead | export `0927158` here; code on `claude/staff-swing` `2d99f55` | see "Celestia in the game" below |
| Sleeve and staff physics | lead | - | not started; after the model is in |
| Blank mannequin for the playground | interface lead asks | - | answered yes; build nothing until the owner picks a drawing |
| Card videos | lead | `claude/card-lin` `40db255`, Celestia's joined (`ddc2c21`) | on hold by the owner until the still cards are good. Lin's last mend is not rendered (`Teams/work/card-lin.md` there); the film on disk `D:/AnimeArt/HeroGacha/work/card-lin/lin-card.mp4` is the old bad one, never show it |

Start no second worker for a task that has one. No worker of this team is open.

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

Bar since 28 December (owner: "Allow some level of art tolerance"): brief touches and small overlaps seen only frame by frame or close up are fine. Not fine: the staff through her face, anything a player sees at the game camera in normal play, a jump to the other side in one frame, the staff leaving the hand (lying down excepted, it rests beside her). Hit times unchanged; only the Blender tools and `Healer*.cs` changed. The owner said yes on 28 December (see "Celestia in the game").


A new model shows in Unity only after the live command `build`; `refresh` alone keeps the old fight body.

### Kicks, flying knee, air (owner, 28 December)

Films before and after, both facings, game camera and side. Judged by frames: every fourth frame, then every frame at the fast parts.

- All blows: hands keep the boxing guard (the hand on the far side of the kick stays by the chin), head stays down, no jumping hand or foot, support foot planted, ends in the guard with no snap.
- Roundhouse (attack 1): knee comes up and to the side first, support foot turns (heel toward the target), hips roll over, shin goes near level and snaps out, then back through the knee-up pose. Not a straight leg swung up from the floor.
- Low kick: small step out, hips turn, shin chops down into the thigh. Clearly lower than the roundhouse at game camera size.
- Side thrust kick of the front leg (attack 2 ends with it; no spin, START.md: the owner does not want the spinning kick): knee drawn up across the belly, support foot turns, hips turn over, heel drives straight out, body leans away, back through the knee-up pose. A straight line, so it reads differently from the roundhouse.
- Flying knee: visible dip and push off, hips and knee lead, chest a little back, the other leg trails, lands on bent legs and sinks before the guard.
- Thrown or launched: the hips lead, back arches, head, arms and legs follow late, nothing held stiff; lands back and shoulders first, legs drop after, flows into the down pose with no jump.

## Who decides

Owner, 28 December 2026: "Tell ur agen to not ask for obvious and to do when confident that it suit my style best, for now I dont want to baby sit too much". Decide and name it in one line in READY. Still the owner's: money, sign-ins, downloads, installs, permanent deletion, messages to people, a new class, Tests stay as they are.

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

## Cards

### The owner's words, newest last (28 December 2026, most passed on by main)

- "I want above art style. Model portion, etc , new ratio as ground rule"
- "All portion for diff char should have same ratio with card so no one feel stand out"
- "Lirlle is good" (the new hero; the standard), "But i feel like the art style not match the anime model generate for me", "lin and celes left too much blank space, u can change the pose if needed . Cook something as good as lille"
- "Fire should be soft, like that dragon vfx. Fire like her character. Powerful but gentl"
- "If need to wait. Then use flow, otherwise use pc then refine it"
- "Using old project might have bad result", "Advice creating new project then refine as we go"
- "Lin art is okay now. Celes need rework."
- "it better if celese look a bit up"
- "lin face model portal a bit smaller thatn th others", then "not just the face. u can like zoom in so ratio match"
- "and this pose look stronger" (Lin: the picture now in use)

The rule itself and every verdict: `Design/CARDS.md`.

### State of each card

Small copies are in Git, `Design/cards/now/`. All three are screen-size captures (about 530 x 708), not full size.

- **Lin**: `lin.jpg`. The owner's pick (first Flow test, project of Lin, titled "Woman warrior posing with flames"), the whole picture zoomed 15 percent and cut to 5:7 (`D:/AnimeArt/HeroGacha/work/card-style/round-3-lin.png`; the pick itself `owner-pick-lin-pose.png`). The owner has not seen the zoomed set yet or has given no word.
- **Celestia**: `celestia.jpg` (`D:/AnimeArt/HeroGacha/work/card-style/round-4-celestia.png`). Staff upright, flower of light over the palm, honey-gold ground, and now looking a bit up: the face alone was repainted on the PC (`work/card-style/lookup/head.py`, `head2.py`, `head3.py`, then a pixel fix of the nose light and blush; full picture `lookup/card-final.png`). The face is flatter than before and the jaw and collar show a slight seam when enlarged. Sent to main, no word from the owner yet. The Flow picture without the repaint is `round-2-celestia-margin.png`.
- **Lielle** (the new hero, so the owner calls her): `lielle.jpg`. Approved as the standard, do not repaint. No name of skills, no model, no moving card: a new class is never filled in by guessing.
- All three side by side: `three.jpg` (`work/card-style/three-cards-3.jpg`).

Nothing of the new cards is in the game. Before they go in: the owner's yes, full-size files, and for Lielle a hero-page entry without name or skills (interface lead), her `ASSETS.md` line, `Tools/cards.py` crops for 5:7.

### Flow and credits

- Card project, use only this for new pictures: "Hero Gacha - cards" https://flow.google.com/project/2f4ce340-0452-4911-a9e9-bd138ccdef12 (holds Lielle, the references, the saved card rule and verdicts).
- Old projects, leave as they are: Lin https://flow.google.com/project/b0e369c4-da02-4686-861a-f22f0532fd7b , Celestia https://flow.google.com/project/c134984d-1c1c-4865-9231-81080d6e3440
- **Credit floor: the balance stays above 190.** Practice only, buy nothing. Balance 250 at the last reading; Nano Banana 3 pictures cost 0.
- Reached through Claude in Chrome (the owner's browser is Edge; "Okay use cic then"), from a scratch folder, brief on stdin: `claude -p --chrome --model claude-sonnet-5-6 --allowedTools "mcp__claude-in-chrome__*,ToolSearch" --disallowedTools "mcp__claude-in-chrome__javascript_tool"`. The javascript block is required on every run. Limits go into the brief: own new tab, only the named project, no sign-in, buy nothing, read the balance first.
- 2K download does not work: Flow says "downloaded", no file arrives in Edge's folder `F:/`. Three tries. So full size is missing for all three.
- Flow puts a visible sparkle mark on each picture; it is not removed.
- Flow would not lift a head by editing or redrawing from the card (2 edits, 3 redraws).

### Local painting

Animagine XL 4.0, `D:/AnimeArt/paint.py` (run from `D:/AnimeArt`; `SMALL=1`, `PAUSE=seconds`), one heavy job at a time under the lock folder `D:/AnimeArt/HeroGacha/work/heavy.lock` (`mkdir`, write `who.txt`, remove only your own). Lielle comes from `D:/AnimeArt/HeroGacha/rapier/draft/rapier2-hush-24.png`, job `rapier/jobs/drafts2.json`. Never run: `work/card-style/lin2.json`, `cel2.json`.

## Next step

1. Wait for the owner's word on the three side by side; write it into `Design/CARDS.md` and the card project's saved rule.
2. Celestia in the game: see below (the fight lead sends a film from Unity).
3. Then the sleeve and staff research.

## Waits for the owner

- A word on the zoomed Lin and on Celestia looking up.
- A working full-size download: the 2K download from Flow fails, so no card is at full size. Pressing Download in Flow themself may work.
- The playground drawing (decides the blank mannequin).

## Still running

Nothing of this lead: no monitor, no background job, no worker, no Chrome helper, and the heavy lock is not held by design. One empty "New tab" may be left in the owner's browser from the Chrome runs.

## Celestia in the game

Owner: "The physic on her sleeve and staf still bad. Do some resarch, throe in game for now. Refind after rseach". This is the yes to the model, as it is.

- Done: export with eye and face pictures into `Assets/Celeste` (`0927158`, main merged on this branch; no Unity meta files yet).
- Fight lead (mailed, `orca_session_id:89cba57f-d86f-4a27-baac-6b48d1243251`): code from `claude/staff-swing`, plan `Design/celeste/model/PLAN.md` there, merge conflicts only in `Poses.cs` and `Sway.cs`. They send the design lead a film from Unity before it goes to the release lead.
- After it is in: research how games move loose sleeves and a carried staff (looking only, nothing downloaded or bought), refine, send main a before and after film.
- Let through in her film, not new faults: the robe flap crosses the staff in the ranged attack, small touches in side views, the sash tassel shows through the flap.

## Also with others

- Lin's in-game fire on hands and steps: "too sharp", wanted soft like the dragon effect. Passed to the fight lead.

## Storage

Originals in `D:/AnimeArt/HeroGacha` (worktree of branch `art-storage`), copied with robocopy (never `/MIR`) to `I:/My Drive/HeroGacha/Art storage`. The owner's reference picture of Lielle stays out of Git (`rapier/ref/owner-ref.jpg`).

## Conventions

- Review pictures and films yourself before anything counts. A film: cut it with ffmpeg, a contact sheet of every fourth frame, then consecutive frames at turns and fast moves.
- ffmpeg `drawtext` crashes on this PC: write frame numbers with PIL.
- A new or changed hero model shows in Unity only after the live command `build`; `refresh` alone keeps the old fight body.
- Poses are data in `Poses.cs` and `PosesSkills.cs`; with the fight lead, agree one file split in one mail.
- Release lead: `orca_session_id:9143f8c0-7c8d-4fc0-89bd-8d21444bfaae`. Fight lead: above. Interface lead: `orca_session_id:b41847e2-bfb5-47ca-a371-837138d42bd8`. Main: `orca_session_id:7f390958-ba90-45a5-b8f7-7ea4dad754b5`.
- Worker worktrees of the two card videos remain under `E:/Project/HeroGacha/.claude/worktrees/` (nothing deleted).
