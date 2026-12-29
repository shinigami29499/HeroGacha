# Crater mark: Fire Dome and ground rings (VFX worker, 30 December 2026)

Plan steps 2 and 3 of `Teams/vfx.md`, "Batch after 1.30".

## Done

- **Fire Dome:** before her the fire of the near half is nearly gone and behind her it is calm and dark (`Firedome.shader`, a window where her body is seen); the orange light on her is weaker. At its foot the floor is broken (`Crater.Foot`: glowing cracks, standing slabs, loose pieces; the middle stays open), a few stones hang at its sides and behind, sparks come off the ball and fall (`Domefire.cs`).
- **Ground rings:** when a marker of ours with a circle lands (`Areas.cs`), the floor breaks along its rim: cracks across and along the line, standing pieces, chips (`Crater.Rim`), for 2.2 s. The marker is drawn as before, so its outer line has not moved. Danger, Help, Break and Aim markers are unchanged.
- **Preview:** `foot.py` adds the broken floor to a page of `run.sh dome` (before `shell.py`); `run.sh rim <reach>` with `rim.py` shows the rim. `shell.py` had stopped drawing the new shell (`_ScaledScreenParams` missing); fixed.

## Seen

In the browser preview only, on a playground screenshot with stand-ins. Pictures: `D:/AnimeArt/HeroGacha/work/vfx/batch-after-130` (`crater-dome-before.jpg`, `crater-dome-after.jpg`, `crater-ring-top-before-bottom-after.jpg`).

## Not seen

- Nothing in Unity: no Lin inside the dome, no bloom or lamps, no rain or snow, no phone cost.
- `touch areas` and `touch dome` not run.
- Two domes that overlap, and a broken rim in an open crater (the rim lies on the flat floor and does not move with the hole).

## Remaining flat or see-through effects (not done)

- Floor marks of `Marks.cs`: scorch spots, the dent with cracks, lightning burns: painted flat.
- The burnt ring of the dome (`Pyre.Scorch`) and its blast (`Domefire.Blast`, flames only, no stones).
- Ground wave of the slam and `Thrust.Crown` rings; `Fx.Ring` (thin ring of light); the half ball of heat and the ring of the knight's slam (`Fx.Quake`).
- The wide punch's low crescent (`Fx.Fan`) and the counter fist's rings: no mark on the floor.
- Celestia: Sanctuary's ring on the floor, the pushes and the sun of the vow (`HolyArt`): light without weight (stays soft, could throw chips at its rim).
- Help, Danger and heavy-attack markers: flat on purpose (rules).
- Slashes, water and Evamor's signs: not looked at here, others work on them.
