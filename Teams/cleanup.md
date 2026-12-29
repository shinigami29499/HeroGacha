# Code clean-up lead

- **Task:** "start improve code. remove dead code, remove stpid code but not break the game." (owner, 30 December 2026; `Teams/confirmed/improve.md`, row "Code")
- **Held by:** code clean-up lead, session started by the coordinator, since 30 December 2026
- **Status:** working, since 30 December
- **Plan:**
  1. [x] Read the brief and rules
  2. [x] Find why the old clean-up was held
  3. [ ] Scan for dead code (worker)
  4. [ ] Remove in small commits
  5. [ ] Prove the game behaves as before
  6. [ ] Note what went and why; report READY
- **Result:** nothing changed yet
- **Next step:** read the worker's scan (shared notes folder, `deadcode-scan.md`), then remove

## Proof that nothing changed

Baseline on the untouched code: both compiles pass, 18 simulator modes with fixed seeds, run twice. All repeat byte for byte except `progress` (its five lines of random draws differ). Script and results, in this session's temporary folder: `simset.sh <repo> <outdir>`, `base/`.

## Files not to touch

- `Assets/Game/Hud*.cs`: the new Interface lead (`local_65e325a8-93e7-4c09-806c-cc8a6a885453`, `claude/gifted-lehmann-df5795`) is rebuilding the screens. Dead code found there goes to that lead as a list.

- `Arena.cs`, `Hero.cs`, `Fighter.cs`, `Texts.cs`, `Print.cs`, `Saved.cs`, `Resources/screens.txt` (and `Hud.cs`, `HudSettings.cs`): the Gameplay lead (`local_be924120-afc2-4011-a5b7-0c8663727677`, `claude/musing-lalande-272e06`) is editing them. Tell that lead before changing one.

## The old clean-up (`claude/cleanup` `934d75f9`)

Held because its full check in Unity showed "fallen, hips 108.9 cm WRONG" and 269 `MissingReferenceException`; `main` showed neither. Only part of the cause was found (`Ranked.Duel` throws for a foe destroyed while alive). Its branch is far behind `main` and is not merged or copied. What it saved on the phone (small meshes, ASTC) is not taken over: this job is dead and clumsy code only.
