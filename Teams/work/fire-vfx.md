# Better fire effects (looks only)

- **Task:** the owner, 27 December 2026: "I want all fire vfx better. can u cook sth like this https://www.youtube.com/shorts/T1U6ZH0RpDk like that just an example of my detail for vfx. not that I want to change our current skill"
- **Status:** waiting for the live test and then for the owner's yes, since 27 December 2026, evening
- **Plan:**
  1. [x] Watch the reference, write down what makes it detailed
  2. [x] Look at our fire: `Blaze.cs`, `Whirl.cs`, their shaders
  3. [x] Redo ONE effect: the cyclone of Dragon Flame. [ ] Shown to the owner in the running game
  4. [ ] After the owner's yes: the other fire effects, one after another: arcs of the kicks, slam and explosion, giant fist, fire on fists and feet, burning enemies, Fire Dome, the dragon
- **Result:** new `Threads.cs` and `Resources/Thread.shader` (fire out of thin threads, five tones, one draw), `Whirl.cs` lays the cyclone with it. Compiles; looked at outside Unity with `Tools/look`; not seen in Unity. Picture and page with old and new: `D:\AnimeArt\HeroGacha\work\fire-vfx\cyclone-new-preview.jpg`, `cyclone-old-and-new.html`
- **Next step:** the test lead shows the cyclone to the owner. Too bright or too full: the numbers in the arms of `Whirl.Lay` (width .300, threads 14, heat .70). After the yes: step 4, beginning with the arcs of the kicks

Limits: skills, times, sizes, hit areas and behaviour stay. The design stays our own, the reference only shows the level of detail. Heroes, bars and numbers stay readable. Phone: little overdraw, no flashing (at most 8 % brightness from one picture to the next). Free only, no downloads.

The owner's picture of today: `D:\AnimeArt\HeroGacha\work\fire-vfx\owner-now-2026-12-27.png` (Dragon Flame's cyclone: flat orange bands with a few ragged edges, one tone).

## What makes the reference look detailed

A film of 27 s, "5 Fire Spells in Unreal Engine 5", five spells: a beam, a slash, a round shield, falling rocks, a whirl around a rock. Watched picture by picture on 27 December. We copy none of these shapes. The points, most important first:

1. **Many thin threads, not one band.** A stream of fire is 20 to 40 hair-thin streaks that run along the flow, each with its own length, width and brightness, with dark gaps between them. Our bands are one wide body with a torn edge.
2. **Five tones, very unequal in size.** Cream (little, only in the threads and at the root), yellow, orange, saturated red, almost black crimson. The dark red lies behind and outside, so the bright threads stand out. We show mostly one orange.
3. **Three sizes of form at once.** Large: two to four arms that give the direction. Middle: single flame curls at the rim, each a small hook that bends the way it flies. Small: sparks as short thin lines along their flight, and dark flakes.
4. **Layers with their own speed.** Dark layer slow, bright threads fast, curls at the rim slower and jerky, sparks fastest. 
5. **Clean lines beside torn ones.** The slash is framed by two thin smooth bright arcs, the torn flames lie between them. The eye reads the clean line, the rest is richness.
6. **The ground answers.** Dim red light on the floor, a ring like a glowing thread with an uneven outline, cracks that stay hot a moment longer.
7. **It ends in stages.** The bright core goes first, then orange, then dark red curls that shrink, last sparks and flakes. Nothing fades as a whole.
8. **Quick in, long out.** Full size after 0.1 to 0.2 s, then it rests, then stage 7.

What we do differently: our own shapes, the thin dark drawn line of our figures, no white glare over the bodies, flat colours without a wide glow (phone, readability).

## Log
- 27 December, evening: reference watched, points written down. Next: our own code.
- Threads, first try: one broad cream surface. Cured with less body, more noise, 14 threads for an arm and less heat.
- Found by measuring: the ends of some strips were no numbers (power of a sine just below 0). Cured with `Whirl.Hump`; `Tools/look` now says WRONG when that happens.
- Measured outside Unity, 1.2 s leap: brightness changes at most 0.8 % from one picture to the next (old 0.5 %, limit 8 %); fire covers 9 to 13 % of the picture (old 6 to 8 %), its shader asks for 4 noises a point instead of 5.
- 27 December, night: "need better squirl instead of just 2d". `Whirl.Lay` lays bands on the wall of a column (range 1.4 m, 2.1 m high) that opens towards the top: 6 strands, 7 clean lines, curls, sparks. Strands behind the middle are darker and hidden by the bodies, those in front brighter. `Threads` sorts by distance. 1024 corner points instead of 1320, brightness steps 0.8 % (limit 8 %). `Tools/look` can draw dark figures into the middle now: `bodies = [[x, y, z, lean], ...]`. If too full or too bright: width .16 / .25 and heat .80 / .62 in the loop "The strands". Next: the live test and the owner's yes, then the arcs of the kicks.
