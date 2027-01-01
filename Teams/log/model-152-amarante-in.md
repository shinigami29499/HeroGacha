# Amarante joined (branch `claude/model-152-amarante-in`)

The team's log is `Teams/log/model-152.md` on `claude/model-152-solenne-in`.

- **1 January 2027, build `k6`** (`7c689c4a`) joined with 1.53 (`1aab5e40`), in Severine's place. Compiles, `coat who=amarante` ok, `attacks 4` 0 WRONG. Film `amarante-k6/`, pictures `c1.jpg` to `c4.jpg` in `D:/AnimeArt/HeroGacha/work/model-152/` (nine frames from each of twelve clips).
  - Good: stockings even, coat, fur, tassels, falls, shorts closed in the frames looked at.
  - Not fixed: facing right under the game camera, half of her crown is light olive with a hard edge down the middle.
  - Real fault: in Attack 1 to the left a dark dot stands between her brows in the angry face (`c4.jpg`, first picture). The builder had seen it in Blender only.
  - The shoulder plates show hard horizontal stripes from the side.
- **Sword, `SWORD=long`:** 50 runs, 10 WRONG (`katana-k6.txt` beside the films). Both ways: Attack 1 (blade leaps, 78 to 83 degrees), Attack 2 (leaps, up to 8 cm in her body, right also 7 cm in the floor), thrown up (leaps, body 8 cm, floor 7.7 cm), Third Lesson and Clean Cut (67 degrees askew in a scabbard she does not have; Clean Cut left also leaps). In the run she holds the sword upright before her face. One worker takes these when a builder slot is free.
- **Build `r`** (`393380f8`, joined as `a3046497`), her builder's 20 scores average 89.1. Checks: compiles, `coat` ok, `attacks 4` 0 WRONG. Film `amarante-r/`, pictures `d1.jpg`, `d2.jpg`. **Refused:** facing left her whole crown is light blonde in the game, from both cameras; facing right a hard border between brown and nearly black. The evened normals of the crown put the whole head into the two edge lights of `Toon.shader` ("burning city" and "sun or moon behind them"). `k6` was better here. Way out: a strength for the edge lights per material (1 for everyone, low for her hair), and the crown's normals smooth and natural again. The dark dot between her brows did not show in the frames looked at. Cape sleeves, fur and plates are better than in `k6`.
- **Sword poses:** a worker is on `claude/model-152-amarante-poses`.
- **Build `t`** (`bbaf1f51`) and the **long-sword poses** (`c0513313`) joined (`c4935251`). Checks: compiles, `katana` with `SWORD=long` 0 of 50 WRONG, `attacks 4` 0 WRONG, `coat` ok. Film `amarante-t/` with both skills, pictures `i1.jpg` to `i4.jpg`. **Body accepted as the base:** hair brown from every side, painted detail visible (she is in `Hers` now; `_Backlight` .2 on her hair, 1 for everyone else), run with a free face, skills without a scabbard. **Not READY:** scores average 89.4, ten of twenty parts under 90.
  - Fault: in Attack 1 to the left her left hand goes through her belly (`i4.jpg`). The sword worker mends it and adds a measure for hands.
  - Builder, round 6: dark block of the fringe, fur like torn paper, bow, hair ends, wrist guards.
- **For whoever owns Lielle:** her rapier shares the code in which Amarante, facing left, never came back to her guard. Not checked for Lielle.
- **Build `u3`** (`a6d19e32`, her builder's average 90.05, six of twenty parts at 89) joined (`2d2b162e`). Checks: compiles, `katana` with `SWORD=long` 0 of 50 WRONG, `coat` ok, `attacks 4` 0 WRONG. Film `amarante-u3/` (stand, run, both attacks, Answer in Kind, Come Closer, heavy hit), pictures `j1.jpg`, `j2.jpg`. **Body accepted:** fringe brown with strands, fur soft, bow full, hair brown from both cameras and both sides. Cause of the black fringe: the outline grows along the normals, so the back of a thin lock must have normals that look inwards (holds for every hero with thin hair or cloth).
- **Still missing for READY:** her left hand through her belly in Attack 1 to the left (sword worker), then one more film of both attacks. Not checked: hero pages, phone, the ultimate's camera, defeat.
- The effects around her are still Severine's (pale and dark): for the Fight and VFX leads with her kit.

## READY: Amarante (1 January 2027)

Branch `claude/model-152-amarante-in`, 1.54 merged in. Model `u3` and long-sword poses (`0ecda0df`).

- **Score against the sheet:** 90.05 on average by her builder's eye over twenty parts; compared with the sheet by the lead, no second score given. At 89: fur, long hair, gloves and guards, shoulder plates, sash, lace.
- **Differences from the sheet:** fur rim calmer, its shade more violet; hair ends straighter from behind; engraving of the plates flatter; belt clasps closed instead of openwork; fingers shorter; from the steep game camera the fringe tips are a little darker.
- **Checked after the merge:** compiles; `katana` with `SWORD=long` 50 runs 0 WRONG; `coat` ok; `attacks 4` 0 WRONG; nothing borrowed and no secret in the branch.
- **Seen in Unity before the merge** (`amarante-v/`, pictures `l1.jpg`, `l2.jpg`, `m1.jpg` to `m4.jpg`; `amarante-u3/`): stand, walk, run, both attacks, all four skills, heavy hit, victory, defeat, both ways, both cameras. The left hand no longer goes through her. The hand that seems loose behind her in Attack 2 to the right is attached: a white light of the blow covers the sleeve.
- **Known and left:** the right hand goes 4.5 to 6.5 cm into her in Attack 2 and Third Lesson and up to 13.5 cm in the falls by measure; it does not show in the frames looked at. After her defeat one hand stays a little raised.
- **Not checked:** hero pages, phone, the ultimate's own camera, the other graphics levels.
- **For others:** Fight lead: her kit, Severine out, a player with Severine gets Amarante (read in code: saves name heroes by class; not tested). Until then her skills and effects are Severine's. Story text `claude/story-154-4a4490`, its `eaf7b4de` only in the release that holds her. UI writer: `role.` line, patch notes, and the Severine lines in `playground.txt` (12), `notes.txt` (5), `screens.txt` (3). Joining with Solenne's branch touches `Vrm.cs` on both sides.
