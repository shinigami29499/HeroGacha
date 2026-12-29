# What we learned from four effect demos

By the VFX lead, 29 December 2026. The owner found four demos of paid effect packs by Vefects ("found some good vfx that we can copy"). We may look and learn; nothing was bought, downloaded or taken out of them, and none of their effects is rebuilt one to one. The pictures on this page are our own.

**How far I could look.** The demos open in the built-in browser. It ran hidden, where a demo only moves on when a picture is taken. Smoke, pickup light and level up I therefore judged from single moments and from the pictures on the public shop pages. One slash I caught in the act of dying, step by step. Exact times in seconds are ours, not theirs.

## What makes them good

1. **One form for each blow.** A swing is one crescent, a thrust one long drop. The element (fire, water, stone) only changes the edge and what flies off, never the form. That is why one can read it at once.
2. **The light sits in one place.** One bright edge on the outside, two darker steps behind it. Nowhere is everything bright.
3. **Hard start, soft end.** The whole form is there almost at once. Then the tail goes first, the body thins into strands along its way, the outer edge stays longest, and a few drops outlive it.
4. **The edge dissolves along the movement,** not in round holes. So it still looks fast while it dies.
5. **A long drop is thickest near the point,** not in the middle. That gives a thrust its weight.
6. **Their smoke bombs are domes, not clouds:** one hull with stripes that wander over it, a thin rim, and a few soft puffs only at the foot. Cheap, and good for a shield.
7. **Rarity is told by height.** A common item has a spark on the ground, a legendary one a tall column. Colour only comes second, so it can also be read by people who do not see colours well.
8. **Level up is a rise out of the ground:** rings on the floor first, then ribbons that wind upwards round the figure.

## What we do not take over

- Rising arrows in the level up effect: no arrows in our game, ever.
- Full circles of light round the figure: they lie over faces and cost a lot of picture area.
- Large soft glow round everything: too expensive for the phone, and it makes the picture milky.

## Number 1: swings and thrusts, built

![Our slash, thrust and kick, and the kick as it is today](effects/slash-phases.jpg)

Film, today against new, at real speed and four times slower: `D:\AnimeArt\HeroGacha\work\vfx-slash\slashes.mp4`. It is a preview outside Unity with the real shader and stand-in figures.

- **Lielle, thrust:** one long drop of deep blue water with a white heart. At the point a ring opens, like a ripple on still water; the heavy thrust has two. That is our own idea, from her words "Still Water".
- **Lielle, slash:** one crescent that always passes low before the bodies, never over a face. Drops fly off its outer edge.
- **Lin, kicks:** one crescent of fire instead of five thin lines, with tongues that lean back and end in red. No hard edge and no dark line round it, as the owner wants it. The side kick is a short burst of fire along the leg.
- **Colours:** her water is a deep blue. Blue-green stays with the Unquiet, light blue with lightning.
- **Every swing is turned towards our camera,** because at a slant from above some of them would only be a line.

Cost, counted from the same blows:

| | Corners at most | Picture area over time |
|---|---|---|
| Lielle's three blows, today | 150 | 0.269 m²s |
| Lielle's three blows, new | 98 | 0.258 m²s |
| Lin's two kicks, today | 188 | 0.209 m²s |
| Lin's two kicks, new | 42 | 0.174 m²s |

All swings and thrusts together are one draw. How expensive the shader is for each point is not measured; that needs Unity and the phone.

**Still open:** not seen in Unity. Lielle has no body and no rapier of her own yet, so the length of the blade (0.72 m) is a guess. Her slash should be animated from below or from our side, to match the crescent.

## Next, once number 1 is accepted

2. **Smoke with a drawn edge:** few large puffs with one dark side and a thin line below, that break up from the inside. For Lin's fire and the arrival of the Unquiet; the wandering stripes of the domes for Eva's shield.
3. **Level up on the hero page** (there is nothing yet: the page only opens again, `HudRaise.cs`): a ring on the floor, then two ribbons that rise in the hero's colour, under one second, behind the figure, face free.
4. **Light by rarity:** height first, colour second, nothing that flashes. When recruiting comes back.
