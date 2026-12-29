# Effects of Isveig, Severine and Nashira

VFX worker, 30 December 2026, branch `worktree-agent-ab9f31580e177c021`, on top of `9ea088eb`.

## Where Lin's fire or another hero's effect reached them

- Hit marks: they had no tone of their own, so `Hits.Land` gave every blow Lin's fire ball, and `Fx.Hit` added her smoke.
- Sweeps, thrusts, the charge of a heavy blow, the coloured copies of the body and the flakes of a light blow all used the red tone of `Fighter`.
- A blocked blow showed the shared cold sparks, a rise showed the red blessing, and a falling star left a red scorch (`Fx.Land`).
- The after-images of an evade fell through to Lin's "embers" entry in `Wakes.cs`.
- `SpiritShow.cs` listened to every hero's moves, so Severine's `parry` drew Evamor's white water and Nashira's `dark` drew Mor's smoke.
- Burning limbs, flames and the kindle effects were already for Lin alone.

## Done

- `Crafts.cs` (the pieces), `CraftsDraw.cs` (when they appear) and `Resources/Crafts.shader` (one mesh, one draw, up to 12000 corners, no allocation per picture).
- Isveig: ice sweeps and thrusts, the last axe of attack 2 flying round on its chain, splinters and crystals on a hit, axes on chains for her skill, two swung axes and a crash of crystals for her ultimate, ice around a frozen enemy, frost on a chilled one, the burst of one that breaks, her rise and evade.
- Severine: ink and steel cuts, the wide drawn cut, a single cut mark with sparks on a hit, a bright parry flash, the cut back, the stance, the ink that gathers along the line and the one cut through it, a gleam on everybody the barrier covers, her rise and evade.
- Nashira: night sweep, a light at her hand when she points, falling stars that break dark stone, the dark star that grows, draws and bursts, Nightfall with stars over a darkened circle, a shaft of light on each enemy that bursts, the dawn, her rise and evade.
- Checks: `Tools/compile.sh`, `Tools/shaders.py` (44 shaders, 0 wrong), sim build, `frost 8`, `parry 3`, `stars 8` all ok.
- Preview: `bash Tools/look/run.sh crafts <scene>`; pictures in `D:/AnimeArt/HeroGacha/work/vfx/three-heroes/`.

No fight rule, number, timing, motion, model or player text was changed. The only edits in the hero files open two things for the effects (`Hooks_`, `RiposteHalf`) and replace the calls that drew the old effects.

## Open

- The barrier of Isveig's and Severine's passive and ultimate is still the gold shell of `Holy.Barrier`, because it is how every barrier is read. A shell of their own would be a next step.
- `Cues.Moves` (`Cues.cs`) does not ask which hero acts: Severine's `parry` plays Evamor's parry sound and Nashira's `dark` plays Mor's. This is sound, not effects, so it was left for whoever owns it.
- Nightfall darkens the ground only; the darker picture edge of the design is not drawn.

## Not seen

- Nothing was seen in Unity. The pictures come from the browser preview with dark stand-in figures, without the game's bloom setting, craters and ground marks exactly as in the game.
- Whether the sweeps appear on their borrowed moves at the right place, the height of the hands for the chains, and the phone's frame time.
- `Severine` and `Isveig` have no bodies with weapons switched on (`KnightBody`, `FrostBody` are off), so the effects were laid out without them.
