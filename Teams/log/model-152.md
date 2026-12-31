# Model 152: Tansy (owner, 1 January 2027)

- **Task:** Tansy only: model from `D:/AnimeArt/HeroGacha/work/tansy-owner-2027-01-01/sheet.webp` (`Design/MODEL_RULES.md`, 90%), her skills "life per sec regeneration and damage reduction buff" (`Design/story/OWNER.md`), her markers, a film.
- **Held by:** Model lead 152 (session started by local_6e43f630), since 2027-01-01.
- **Status:** working. Stop at 90% of the week (81% at the start and after the model).
- **Plan:** 1 [x] compare with the sheet; 2 [x] parts rewritten, build `d` in `Assets/Tansy` (475 bones); 3 [x] orange eyes (`paint_eyes.py Assets/Tansy healer`); 4 [x] skills, two markers, checks changed, compiled in `Tools/sim`; 5 [ ] Unity turn; 6 [ ] score, READY.
- **Result:** pictures beside the sheet: `D:/AnimeArt/HeroGacha/work/model-152/d.jpg`, `d-all.jpg`. Sim: attacks and vow ok; skirt when running 4.7 of 1178 corners outside (11.3 before `Cloth.cs`), still WRONG when she is thrown down, as with the old body.
- **Next step:** `heavy.py ... -- bash D:/AnimeArt/HeroGacha/work/model-152/turn.sh` (needs 5 GB free), then read `run.txt`, `side/`, `wide/`, `checks/` there.
- **Skill plan (draft words, the UI writer replaces them):**
  - Third Remedy (every third attack): the ally with the lowest health is healed 3% of full health a second for 5 s, in place of 8% at once and a 6% barrier. No ground marker.
  - Herb Screen: the damage reduction buff, 4 defense stacks for 5 s on every ally within reach (was 5 stacks on two). Cleanse stays; the push and stun stay around Tansy only. Own marker: a ring of herb leaves (new `Areas.Add`), used by nobody else; the petals stay for Celestia, who comes back. Unbroken Vow uses the petals too today.
  - Code: `Celeste.cs` (numbers, texts), `HolyHero.cs` (Gleam, Cover, Hallow), `HeroAreas.cs:28`, `Areas.cs`, `Area.shader`, `Glossary.cs:130`, checks `HolyCheck.cs`, `AreaCheck.cs:34`, `WordCheck.cs:15`, `PlayCheck.cs`, `Crush.cs:97` (reads SanctuaryStacks), sims `Tools/sim/Game.cs:33`, `Attacks.cs:10`.
- **How:** quick build and turnaround, 38 s, 1.1 GB: `python -I .claude/scripts/heavy.py "model-152: Blender" --need 2.5 -- sh D:/AnimeArt/HeroGacha/work/model-152/quick.sh <name>`, then `heads.py <name>`. `build.sh` also draws the posed pictures (110 s, run it in the background). Unity turn: copy `work/lielle-151/turn.sh`, change hero words to `healer`. ComfyUI on port 8188 belongs to somebody who is using it: leave it.
- **Known differences from the sheet:** the sheet's back view shows the braids behind her, its front and both sides show them in front; built in front. The hood is rounder at the back.
