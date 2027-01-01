# Remodel plan: every combat model to the proportion standard

Owner, 1 January 2027: "Please document this as project standard. Make plan to re model all current comat model." The standard: [MODEL_RULES.md](MODEL_RULES.md), "Proportion standard". Plan only: nothing is rebuilt yet.

## Where the models are now

Measured on 1.55 (`Hero.fbx` of each, in Blender, centimetres). All heroes stand on one skeleton (`Tools/hero_base.py`): same joints in every file.

| | Now | Female target | Male target |
| --- | --- | --- | --- |
| Head, chin to crown | about 23 | 30 (+30 %) | 30 (+30 %) |
| Height to the crown | about 167 (165 to 177 with hair) | 168 | 174 |
| Heads tall | about 7.3 | 5.6 | 5.8 |
| Floor to hip joint | 87 | legs 81 | legs 84 |
| Hip joint to neck joint | 50 | torso 49 | torso 52 |

- The crown is partly estimated: skin hidden under hair is cut out of some models. The build script has to measure it on the base head, before the cut.
- Every hero changes by the same amount. The biggest change is a much larger head on a slightly shorter body (women).
- Male: Reinhart (built on the female base today) and Anselm (no model yet). There is no male base.

## Steps, in order

| # | Step | Who | Done when |
| --- | --- | --- | --- |
| 0 | Done: the open points are settled (`MODEL_RULES.md`, "Settled points") | | |
| 1 | Female base in `hero_base.py` to 5.6 H; a male base at 5.8 H; a check script `Tools/proportions.py` that measures head, height, torso, legs and feet, compares the male face with the female one above the mouth, and fails outside the tolerances | Model lead | both plain bodies pass the script |
| 2 | Proof pair: Lin and Reinhart, with pictures front, 3/4 and from the fight camera | Model lead | the pair passes the script and the 90 % rule; shown to the owner in the game |
| 3 | What leans on the old skeleton: joint sizes (`Joints.cs`), cloth and hair (`Cloth.cs`, `Sway.cs`), weapon grips and sizes, the key poses written in metres in the `*Moves.cs` files, recorded motion on the new avatar, the face crops of the fight cards | Model, Motion | films of the proof pair: idle, walk, run, both attacks, skills, falls |
| 4 | Women: Amarante, Solenne, Lielle, Suyin, Tansy, Celestia, Isveig, Eva, Mor | Model lead | each passes step 2's checks |
| 5 | Anselm, built to the male base from the start | Model lead | same |
| 6 | One release with all heroes together | Release lead | the three release checks |
| 7 | Every human-like enemy: the Unquiet fighter, shield and caster; the silver soldiers, archers, alchemist and captains; the golden soldiers (`unquiet_parts.py`, `golden_parts.py`, `captain_parts.py`); the angel; and the plain playground body | Model lead | same script, male or female target |

- **All heroes ship together.** Moves and joint code are shared, so old and new bodies side by side would break poses, and the roster would not read as one set.
- **Nothing is built twice.** Models still waiting (Anselm, Eva's true form, the Isveig upgrade) are built straight to the standard, after step 2.
- **Left as they are** (not human-like): the wolves, Mor's wolf form, the stone giants and the Kiln Brute.
