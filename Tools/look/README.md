# Looking at the fire without Unity

`bash Tools/look/run.sh` lays the cyclone with the real `Whirl.cs`, `Threads.cs` and `Blaze.cs`, and makes the page `Logs/look/page.html` that draws it with the real shaders (translated by `page.py`) over a picture of the game: old on the left, new on the right. Open it in a browser. In its console: `sheet([[20,0],[20,1]],2,700)` shows single pictures (number, 0 old or 1 new), `steps(1)` gives the largest change of brightness between two pictures in percent, `play()` goes on.

Light, tone and glow are only nearly those of Unity. No bodies, no other effects, no depth. It replaces no test in the game.

`python Tools/look/area.py <picture of the game> Logs/look/area.html` shows ground markers with the real `Area.shader`. In the console of the page: `draw([[x, z, reach, shape], [way x, way z, wide, kind + sign / 10], [grown, there, pulse, thin + 2 * drawing]], …)`.
