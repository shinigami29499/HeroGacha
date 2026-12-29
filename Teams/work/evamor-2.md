# Evamor, second design: how she moves

- **Task:** owner, 29 December 2026, evening (`D:/AnimeArt/HeroGacha/work/briefs/evamor-2-words.md`). The Fight lead is in charge of the whole wish; the rules stand in `Design/EVAMOR.md` on `claude/evamor-2`.
- **Held by:** Motion lead, orca_session_id:0a415650-2394-4574-b617-1dee4d9b199c. Branch `claude/evamor-2-moves`, folder `.claude/worktrees/evamor-moves`, on top of `claude/fine-cloth` and main 1.27.1.
- **Settled with the Model lead (all names):** wolf: `Wolf_Root`, `Wolf_Hips`, `Wolf_Spine_0`, `_1`, `Wolf_Chest`, `Wolf_Neck_0`, `_1`, `Wolf_Head`; `Wolf_Jaw`, `Wolf_Ear_L/_R`; front leg `Wolf_Shoulder_L`, `Wolf_UpperArm_L`, `Wolf_LowerArm_L`, `Wolf_Hand_L`, `Wolf_Fingers_L`; hind leg `Wolf_Thigh_L`, `Wolf_Shin_L`, `Wolf_Hock_L`, `Wolf_Toes_L`; `Wolf_Tail_0` to `_5`; mane on `Wolf_Neck_0`, 8 chains of 3 rows. Final size in the file, no `Chibi.Make`. Shoulder 1.05 m, nose to tail root 1.9 m, until the Design lead's sheet. Angel: Eva's skeleton, single bones `Spear`, `Shield`, `Bow`, wings `Wing_L_0` to `_3` and `Wing_L_Fan_0` to `_4`, built in the measure of the grown body. Eva: `Sword` and `Sword_L`; `Ring` goes away in the same file.
- **Settled with the Fight lead:** the wolf's rules run on the ordinary Fighter, whose body is not drawn; my `WolfBody` draws the wolf and reads the Fighter. Names of the moves are in `Design/EVAMOR.md`, "Names of the moves": a blow carries its name in `Strike.pose`, everything else comes through `Hero.Acts(name, seconds)`.
- **Plan:**
  1. [x] Eva with two swords: hands (`SpiritHand.cs`), both blades drawn (`Spirits.cs`), five blows, guard, run, dash; parry, strike from behind and the hold of the Black Veil are written. Until her new body is there the second sword sits on the bone `Ring`.
  2. [ ] The wolf: body moved by code (`WolfBody.cs`), a plain stand-in for the checks
  3. [ ] The angel: spear and shield, bow, wings, arrival from the sky
  4. [ ] Mor: marked shot, way out, dark arrow, three volleys
  5. [ ] Join with the Fight lead's code, checks, Unity turn, READY
- **Checked:** `spirit` 88 runs, 0 wrong.
