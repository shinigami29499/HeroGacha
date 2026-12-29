# VFX: Lielle's ultimate (30 December 2026)

Owner (29 December): "make lielle ulti vfx more impressive".

## Done
- `Assets/Game/Deluge.cs` (what is where), `DelugeDraw.cs` (mesh, one draw), `Resources/Deluge.shader` (water, soft outline, lit from above). `HeroLielle.cs` only calls them; rules and hit timing unchanged.
- Crouch: water winds in from all round, ring and wet floor under her. Wind-up: rings shut behind the target. Blow: lance through the target, column of tongues and billows, low crown, drops, `Crater.Dig` (size 1.05, no embers), light and camera kick. After, about 1.5 s: water in the hole, ripples, rain, mist.
- Rings live only while held each picture, so a fallen target, a stun or a new target lets them go in 0.16 s. The other parts end by their own time.
- Preview scene: `bash Tools/look/run.sh deluge` (`near.py ... 0` before, `... 2` after).

## Checked
- `Tools/compile.sh` clean, `python Tools/shaders.py` 43 shaders 0 WRONG, sim build, `sim/run.sh lielle 2` ok.
- Harness: rings nobody holds are gone; no values that are not numbers.
- Pictures: `D:/AnimeArt/HeroGacha/work/vfx/batch-after-130/lielle-ulti-{before,after,after-peak}.jpg`.

## Not seen
- Unity, the game camera, her real body, a phone, frame time.
- The crater's stones and cracks together with the water (the preview cannot draw them); how the pool sits in the hole.
- Rain or night weather over it; a second target in a real fight.
