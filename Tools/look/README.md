# Looking at the fire without Unity

`bash Tools/look/run.sh fight <stacks> <1, 2 or run> [left]` shows Lin's real attack 1, attack 2 or run: the bones come out of the simulation (`Tools/sim`, scenes "Attack 1", "Attack 2" and "Run"; `KEEP=1` takes those of the last time), her fire is the real `Flames.cs`, `Footfire.cs` and `Pyre.cs`, the hits are `HitShape.hlsl`. It makes the page `Logs/look/page.html`, which draws all of it with the real shaders (translated by `page.py`) over a picture of the game, and prints corner points, puffs and the pictures in which a blow lands. Side 2 of the page holds both, fire and hits; the struck enemy is reddish. Open the page in a browser. In its console: `sheet([[20,0],[20,1]],2,700)` shows single pictures (number, side), `high = 2.4; shift = .62` comes closer, `bodies = [[0,0,0,0]]` hangs a dark figure into the middle, `steps(1)` gives the largest change of brightness between two pictures in percent, `play()` goes on.

Light, tone and glow are only nearly those of Unity. No other effects, only a stand-in figure for depth. It replaces no test in the game.

`bash Tools/look/run.sh burn` shows four stand-ins that burn with stacks alone, level 1, 3 and 6, from left to right, with the real `Alight.cs` on the right half. `bash Tools/look/run.sh halo` shows Celestia's barrier: used up blow by blow on the left, whole and struck once on the right. The drops of `Fx.Ablaze`, which the cold fire of the enemies keeps, cannot be drawn here.

`bash Tools/look/run.sh steps` shows two stand-ins that run and leave the prints of `Footfire.cs`; `TILT=0.0 bash Tools/look/run.sh steps side` shows the same seen level from the side. The drops of before cannot be drawn here.

`bash Tools/look/run.sh fan` shows the wide punch and `fist` the wake and burst of the giant fist (`Thrust.cs`), with three stand-ins where enemies would be; the fist itself is a mesh and is not drawn.

`bash Tools/look/run.sh slash` shows Lielle's thrust, slash and heavy thrust (`Slashes.cs` with the real `Slash.shader`) on the right side, 60 pictures a second.

`bash Tools/look/run.sh lin 1|6|12` shows Lin running, kicking and striking with so many stacks: the balls of fire on her limbs, their trails, her burning steps (right side of the page). A third number turns her (degrees). Her real fist and shoe, measured on the model, are painted pink there: `python Tools/look/covered.py <page>` counts what still shows of them, 0 is right; it takes pages of `fight` too.

`bash Tools/look/run.sh deluge` shows Lielle's ultimate (`Deluge.cs` with the real `Deluge.shader`) with stand-ins for her and the target; `near.py ... 0` is it without the water (her thrust alone), `... 2` as now. The hole and stones of `Crater.cs` are not in this picture.

`bash Tools/look/run.sh slam` shows the ground wave and pillars of her slam (`Thrust.cs`); the dragon is a mesh and is not drawn.

`bash Tools/look/run.sh dome` shows the burning ring, flames and smoke at the foot of her dome (`Domefire.cs`), the flames on its edge, what flies when it breaks and the ring of its blast; the ball is a mesh and is not drawn. With it: `python Tools/look/shell.py <page of run.sh dome> <new page> storm|plates [two]`, `calm` with a page of `run.sh dome calm`, then `near.py ... 2`. The plates alone: `python Tools/look/dome.py <picture of the game> <out.jpg>`, above as on main, below as now: whole, half used up, two that overlap, three moments of the burst.

`bash Tools/look/run.sh dragon` shows the flames on her dragon (`Forge.cs`, its class alone is cut out of the file for this); a dark stand-in lies where its body goes.

`CRIT=1 bash Tools/look/run.sh hits` shows critical blows of fire, light and cold beside a usual one. The pages also run in the browser pane of the app (`sheet(...)` in its console); that is light and needs no heavy lock.

`python Tools/look/area.py <picture of the game> Logs/look/area.html` shows ground markers with the real `Area.shader`. In the console of the page: `draw([[x, z, reach, shape], [way x, way z, wide, kind + sign / 10], [grown, there, pulse, thin + 2 * drawing]], …)`.

`python Tools/look/near.py <page> <picture> ...` makes close pictures of such a page with a headless Edge and prints the largest step of brightness; its first line lists the arguments. `Tools/sim/one.sh`, `Tools/touch.sh` and `Tools/film.sh` do the same kind of work for the simulator, the big check and the films.

`bash Tools/sim/run.sh clay <file.json>` writes the mesh of the crater, `python Tools/look/crater.py <file.json> Assets/Stage/ground.png <out.png> [an older Crater.shader]` draws six moments of it with the real `Crater.shader`; the light is a plain stand-in.

`python Tools/look/omen.py <out folder> [<card picture>]` shows the light of a draw with the real `Omen.shader`: common, rare and great side by side, with a card, a film in real speed and a row of pictures for each (about 15 s). The times come out of `Omen.cs`.

`python Tools/look/wake.py <out folder> lin=<file>[,old][,right=<m>][,high=<m>] ...` shows the after-images of an evade on the hero's own model, with the real `Ghost.shader` and `Flake.shader`: pictures, a film for each and one sheet (about 20 s for six films). `old` draws the trail as it was before 29 December 2026. The files come from `bash Tools/sim/run.sh wake <model.bin> <file> <button> who=lin|lielle|celestia` (`Tools/sim/Wake.cs`), the models from `Tools/sim/mesh.py`. Give the simulator full paths: it runs in a folder of its own. It also prints how much of the picture the trail covers.

## Single pictures without a browser

`still.py` draws the live fire of `frames.bin` on one core in about 0.3 s a picture, so it needs no heavy lock. `still_paint.py` holds the formulas of `Blaze.shader` by hand: change both together. `still.py <out.jpg> <pixels per metre> <columns> <frames.bin,picture,x,z,width,height[,brightness of the floor]> ...`; `frames.bin.json` must lie beside it. `still_dome.py <out.jpg>` does the same for the new Fire Dome (`Firedome.shader`). They show the drawing; the real shader is checked with `run.sh` and in Unity.

`STORM=1 run.sh dome` adds the smoke of the new dome. `heavy.sh <what for> <command>` waits for the heavy lock, runs the command and gives the lock back.

`python Tools/look/spirit.py <out folder> <name>=<file>[,high=<m>][,floor=<how light>][,every=<n>][,row=<picture>+<picture>...] ...` shows Evamor with the light of her weapons, with the real `Spirit.shader`. The files come from `bash Tools/sim/run.sh lit <model.bin> <out.bin> <name> who=eva|mor way=right|left most=<pictures>` (names in `Tools/sim/Sister.cs`), the model files from `mesh.py Assets/Eva/Hero.fbx Assets/Eva/materials.txt <file> bare`: without `bare` the plain shapes of the weapons would lie inside the light.
