# Looking at the fire without Unity

`bash Tools/look/run.sh [blow or all] [west] [fire 0..1]` lays the fire of Lin's blows with the real `Swing.cs`, `Threads.cs` and `Blaze.cs`, and makes the page `Logs/look/page.html` that draws it with the real shaders (translated by `page.py`) over a picture of the game: as before on the left (a copy of `Fx.Arc` and `Fx.Lance` in `Look.cs`), as now on the right. The blows and where chest, fist and foot are: `Blows` in `Look.cs`, about, read off her key poses. It also prints how many corner points each blow needs, before and now. Open the page in a browser. In its console: `sheet([[20,0],[20,1]],2,700)` shows single pictures (number, 0 old or 1 new; 24 pictures to a blow), `high = 2.4; shift = .62` comes closer, `bodies = [[0,0,0,0]]` hangs a dark figure into the middle, `steps(1)` gives the largest change of brightness between two pictures in percent, `play()` goes on.

Light, tone and glow are only nearly those of Unity. No other effects, only a stand-in figure for depth. It replaces no test in the game.

`bash Tools/look/run.sh kick [west] [fire 0..1]` is one film of 84 pictures at 30 a second: stance, a roundhouse with its gathering, a jab. A stand-in of bones moves (`Film` in `Look.cs`, its places go to `frames.bin.json`). Left the threads of her blows (`Wind.cs`, `Swing.cs`), right the live fire on fists and feet (`Flames.cs`, `Pyre.cs`, `Blaze.shader`). At fire 0 the harness still draws the arc, because it calls `Begin` directly; in the game `Takes` draws nothing without stacks.

`bash Tools/look/run.sh burn` shows four stand-ins that burn with stacks alone, level 1, 3 and 6, from left to right, with the real `Alight.cs` on the right half. `bash Tools/look/run.sh halo` shows Celestia's barrier: used up blow by blow on the left, whole and struck once on the right. The drops of `Fx.Ablaze`, which the cold fire of the enemies keeps, cannot be drawn here.

`bash Tools/look/run.sh steps` shows two stand-ins that run and leave the prints of `Footfire.cs`; `TILT=0.0 bash Tools/look/run.sh steps side` shows the same seen level from the side. The drops of before cannot be drawn here.

`bash Tools/look/run.sh fan` shows the wide punch and `fist` the wake and burst of the giant fist (`Thrust.cs`), with three stand-ins where enemies would be; the fist itself is a mesh and is not drawn.

`bash Tools/look/run.sh slash water|fire` shows the swings and thrusts of `Slashes.cs` with the real `Slash.shader`: Lielle's thrust, slash and heavy thrust, or Lin's two kicks; left what the game has now, right the new one, 60 pictures a second.

`bash Tools/look/run.sh lin 1|6|12` shows Lin running, kicking and striking with so many stacks: the balls of fire on her limbs, their trails, her burning steps (right side of the page).

`bash Tools/look/run.sh slam` shows the ground wave and pillars of her slam (`Thrust.cs`); the dragon is a mesh and is not drawn.

`bash Tools/look/run.sh dome` shows the burning ring, flames and smoke at the foot of her dome (`Domefire.cs`), the flames on its edge, what flies when it breaks and the ring of its blast; the ball is a mesh and is not drawn. With it: `python Tools/look/shell.py <page of run.sh dome> <new page> storm|plates [two]`, `calm` with a page of `run.sh dome calm`, then `near.py ... 2`. The plates alone: `python Tools/look/dome.py <picture of the game> <out.jpg>`, above as on main, below as now: whole, half used up, two that overlap, three moments of the burst.

`bash Tools/look/run.sh dragon` shows the flames on her dragon (`Forge.cs`, its class alone is cut out of the file for this); a dark stand-in lies where its body goes.

`python Tools/look/area.py <picture of the game> Logs/look/area.html` shows ground markers with the real `Area.shader`. In the console of the page: `draw([[x, z, reach, shape], [way x, way z, wide, kind + sign / 10], [grown, there, pulse, thin + 2 * drawing]], …)`.

`python Tools/look/near.py <page> <picture> ...` makes close pictures of such a page with a headless Edge and prints the largest step of brightness; its first line lists the arguments. `Tools/sim/one.sh`, `Tools/touch.sh` and `Tools/film.sh` do the same kind of work for the simulator, the big check and the films.

`bash Tools/sim/run.sh clay <file.json>` writes the mesh of the crater, `python Tools/look/crater.py <file.json> Assets/Stage/ground.png <out.png> [an older Crater.shader]` draws six moments of it with the real `Crater.shader`; the light is a plain stand-in.
