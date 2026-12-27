# State of the work

Written by the main session only, kept true all the time. Last change: 27 December 2026, 15:50. How to pick up: [WORKING.md](WORKING.md), "Picking up after a stop".

## Next step

1. Now: `claude/interface-e197ac` (`6e51fab`) is merged into the local `main`, not pushed. Live tests run since about 15:50; results in `Logs/live-6e51fab`. Good: push. Commit the four new `.meta` files of Lin's squares with it. Leave the uncommitted files there alone (below).
2. When the Fight team lead reports READY (branch `claude/rules-30db51`): the same. The build log should say `run: ok, from the recording`.
3. A test is `bash Tools/live.sh build`, then `touch`, `demo`, `show`, `combo`; the end of `Logs/demo/progress.txt` is `--- end`. After a test that hung, compile or restart Unity first: the editor keeps old values between plays.
4. Good: push, bring START.md and ASSETS.md up to date with the texts below, then order APK 1.3 from the release lead when both are in. Wrong: the exact lines go to the lead.

## Game

- `main` has version 1.2 (build 2). Game code last tested on `26fde05`: `touch` ran to the end, 326 ok, 14 WRONG. All 14 have an answer in the branches below, none is confirmed in Unity yet.
- Nothing of the branches below was played in Unity or on the phone.

## Teams

| Team | Session | Branch, folder under `.claude/worktrees/` | State |
| --- | --- | --- | --- |
| Main | local_a4b52b19-3a37-4872-af5c-d1177acc397a | `claude/wonderful-jones-648e01` | notes, Lin's squares |
| Fight | local_7b4b30c7-db77-4216-b75e-dca98d03b760 | `claude/rules-30db51` | at work: joined rules, Celeste, markers, camera, words; four lines for the camera; Fire Dome rule |
| Interface | local_1f35bd18-1559-4f19-982d-59e2e6f09ce3 | `claude/interface-e197ac` | READY `6e51fab`: Heroes page, What's new, sharp corners, Lin's squares, words, release code |
| Design | local_4f44660a-4681-4433-bb4b-5434ae25ca4d | `claude/lin-art-5c379c` | waits; looks after Celeste's 3D model |
| Release | local_7d82a21d-3bea-4bc0-a823-d90fd629ab12 | `claude/apk-63ff67` | READY `2e34f1a`, is in the interface branch; waits for the order for 1.3 |
| Celeste's 3D model (design) | local_566573b7-c273-480e-9e73-87219f578c58 | `claude/celeste-model-9471d5` | renders the film of her moves; not in the game before the owner says yes; then its work is handed to a worker of the design lead |

Closed on 27 December, work joined into the leads' branches: Celeste and effects (`holy-2cc73f`), Ground markers (`markers-e0b62e`), Free camera (`camera-0ddf8e`), Words (`words-7033e2`), Celeste's art (`celeste-art-2abe3f`). Older `claude/*` branches are history.

## Open wishes of the owner

- Fire Dome: "lin fire dom now no longer aaply damage when time run out". Time over: no punch, no damage, it closes softly. Broken by hits: the blast with 2 burn stacks stays. Rounds reached before and after are measured. With the fight lead.
- Free camera: "allow screen drag to tempori disabled auto camera and move by user wannted direction". Built, untested.
- Heroes page and What's new: layouts chosen by the owner (C and A), built, untested.
- Download of the APK with check and notice: `hero.shinigami.id.vn` works from outside, starts with Windows (not tried after a restart). Address and key lie in `E:\Secrets\HeroGacha`, the server in `E:\Project\HeroGacha-Releases`. Nothing is offered there yet.
- Celeste's new model: the owner judges the film first.

## Waiting for the owner

- The film of Celeste's new model: `D:\AnimeArt\HeroGacha\celeste\model\celeste-moves-fc07d78.mp4` (branch at `fc07d78`). Yes or changes? Seen by the design lead: the staff crosses the face in a few frames, the legs show through the slit of the robe.
- Opus 5.6 for the Fight team lead after 19:30?

## For the notes at the next merge

- START.md: art style since 27 December (thin lines, flat muted colours, light from behind); the art lies in `D:\AnimeArt\HeroGacha` and Google Drive, not in `Storage` (lines 1 to 5 are old). A far blow is a run first: crouch, low run, braking step, hit. The 1 s rest of the passive counter begins when the counter hits, is evaded or is blocked. Dragon Flame pulls enemies within 2.8 m off the ground, slam 2.5 m. Every stun lasts 1.5 s. Sanctuary: 50 % less damage for 5 s. Camera drag (`CamDrag.cs`): one finger moves the view, the automatic camera returns after 2.5 s; stick area `TouchPad.Zone`; check `CamCheck.cs`.
- ASSETS.md: Lin's four squares, Google Flow, Nano Banana 2.1, from our own cards and prompt, 0 credits, Google's star stays. `Lin Fast Run.fbx`: Mixamo "Fast Run", from the owner, free in games, the raw file is not passed on.
- `Lin Fast Run.fbx` with its `.meta` waits in `Logs/hold` of the main folder. Put it into `Assets/Moves` together with the merge of `claude/rules-30db51`, not before: older code turns the run by 151 degrees with it. Never in Git.

## Good to know

- Backup of the signing key, the address and `Assets/Moves`: `I:\My Drive\HeroGacha private`, 42 files compared on 27 December. A new PC: `RECOVERY.md`.
- Uncommitted in the main folder and not ours to commit: `Fight.unity`, `Arena.asset`, two `loop.mp4.meta`, `ProjectSettings`, `Packages` (written by Unity and the owner's AI assistant package), `AGENTS.md`, `CLAUDE_GLOBAL.md`, `HEROGACHA_*.md`, `SESSIONS_HANDOVER.md` (older handover, replaced by this file).
- Google Flow of the owner: Lin https://flow.google.com/project/b0e369c4-da02-4686-861a-f22f0532fd7b, Celeste https://flow.google.com/project/c134984d-1c1c-4865-9231-81080d6e3440. 245 credits left; using them needs the owner's yes.
- Do not touch: the old cloudflared service of this PC, existing DNS records, ShinigaCim, the signing key.
- Plan limit on 27 December, 15:38: 81 percent of the 5-hour limit, new at 19:30. No stronger model for a lead before that.
