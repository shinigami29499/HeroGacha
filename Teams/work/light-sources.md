# Fire and holy light keep their own colour

- **Task:** the owner, 28 December 2026: "Fix light source. Fire and holy beam is light source. Them before tint by battle ground color is bad. Plz fix this". Brief: `D:/AnimeArt/HeroGacha/work/briefs/light-sources.md`
- **Held by:** Claude worker "light sources" of the Fight team, branch `claude/light-sources` (from `claude/fight-lead-2`), since 28 December 2026
- **Status:** ready for the lead, not seen in Unity, since 28 December 2026
- **Plan:**
  1. [x] Log
  2. [x] List of glowing effects: shader, blend, where ground / weather / fog / grade gets in
  3. [x] Numbers before and after, swatch picture
  4. [x] Mend at the cause
  5. [x] Unity turn prepared, report
- **Result:** mended in 2cbe303 (film helper 0747650). C# compiles, comment check clean, 34 shader stages pass Windows' HLSL compiler with a stub for URP. Not compiled by Unity, not seen running
- **Next step:** the Unity turn below

## Log
- 28 December: log made. Next: the list.
- 28 December: list and numbers done. Next: the mend.

## Glowing effects and what gets into their colour

All are drawn before the grading (bloom, weather exposure, colour filter, saturation). RenderSettings.fog is off; no effect uses scene lights or `Air()` for its own glow.

| shader | what | blend | what gets in |
| --- | --- | --- | --- |
| Resources/Thread | Lin's arcs, burns, steps, slam, dome, dragon mane | premultiplied | ground through alpha .80; grade; sun beams over it |
| Fire | flame strips | premultiplied | ground through alpha down to .70; grade; beams |
| Cel | arcs, balls, rings, flashes | premultiplied | flash branch alpha .55 (rest additive); grade; beams |
| Puff | fire balls (and dust) | opaque, alpha to mask | grade; beams over it (drawn before the beams) |
| Glow | sparks, embers | opaque | grade; beams |
| Kindle | Last Ember glow | additive | ground adds fully, white on snow; grade; beams |
| Molten | dragon, giant fist | premultiplied, solid | grade; beams |
| Shell, Dome | barrier, Fire Dome | premultiplied, clear on purpose | ground through; grade; beams |
| Crack, Crater | burst floor, lava | premultiplied | halo of Crack additive; grade |
| HitShape (Resources/Hit) | signs of blows | premultiplied | grade |
| Resources/Holy | every holy light | premultiplied | **recoloured violet-grey in snow** (`_Air.z`); ground through low alpha; grade; beams |
| Beam (the weather's sun beams) | not an effect | additive, queue Transparent+50 | **the sun's colour laid over every effect** |
| Flame | fire bowls of the stage | opaque | grade (stage, not in the brief) |

Surge (dust), Smoke, Rock, Area (markers), Stun, Ghost, Soft are no light sources.

## Numbers

Script and picture: `D:/AnimeArt/HeroGacha/work/light-sources/calc.py`, `swatches.png`. Ground colours taken from `Logs/holy` pictures of the main folder (darkest: night floor 5 %, brightest: snow floor 95 %). Vignette and noise are not in it; bloom of a thin effect is taken as 0.3 of the full value.

```
exposure and filter undone with power 1.15
gain per weather: {'Evening': [1.0, 1.0, 1.0], 'Rain': [1.155, 1.014, 0.865], 'Thunder': [1.306, 1.114, 0.857], 'Snow': [1.126, 1.042, 0.867], 'Night': [1.22, 1.042, 0.867]}

WITHOUT a sun beam
| effect | evening dark/bright before | after | snow bright before | after | night dark before | after | largest channel spread over 5 weathers x 2 grounds, before > after |
| --- | --- | --- | --- | --- | --- | --- | --- |
| fire crimson | b43f37 / b95b55 | b23529 / b44137 | b15a5a | b23a2f | a93b38 | b23225 | 35 > 21 |
| fire red | dd6b30 / de6e37 | dd6b2e / dd6b30 | d46c3c | da6c33 | d1682a | da6a24 | 21 > 16 |
| fire orange | eea841 / eea841 | eea841 / eea841 | e4a647 | e9a945 | e0a538 | e8a934 | 22 > 17 |
| fire yellow | f5d475 / f5d475 | f5d475 / f5d475 | ecd27e | f0d478 | e6d275 | edd56f | 21 > 13 |
| tongue rim | dd764e / e18e74 | dc7142 / df805c | d88d7b | dd7a50 | d1734e | d9703e | 45 > 35 |
| holy gold ring | daba80 / dcbd88 | daba80 / dcbd88 | cbac72 | dabf87 | ccb884 | d6bb7d | 43 > 15 |
| holy petal | a999a4 / c2b5b8 | a999a4 / c2b5b8 | b2a6c1 | c8bac6 | 9d97ae | a699a8 | 41 > 35 |
| holy haze | afa18a / c8bdad | afa18a / c8bdad | c0bab7 | cac1b4 | a29f91 | aba18d | 46 > 43 |
| ember glow | a97c73 / cdb5ae | a57165 / c3a49c | c5b3b8 | c39e9b | 9e7979 | a26f69 | 69 > 65 |

WITH a sun beam at the place of the effect
| effect | evening dark/bright before | after | snow bright before | after | night dark before | after | largest channel spread over 5 weathers x 2 grounds, before > after |
| --- | --- | --- | --- | --- | --- | --- | --- |
| fire crimson | be634c / c27463 | b3382b / b54338 | b9746e | b23b30 | b58096 | b33832 | 83 > 22 |
| fire red | e18048 / e1814c | dd6b2f / dd6b31 | d7815a | da6c33 | d59393 | da6a27 | 77 > 14 |
| fire orange | f0b053 / f0b053 | eea841 / eea841 | e6af61 | e9a945 | e3b896 | e8a934 | 67 > 17 |
| fire yellow | f6d77e / f6d77e | f5d475 / f5d475 | edd58a | f0d478 | e8d9aa | edd56f | 44 > 13 |
| tongue rim | e1885d / e59b7c | dd7445 / df825e | db9988 | dd7c52 | d5989c | da7855 | 78 > 42 |
| holy gold ring | dec087 / e0c38e | dabb81 / dcbe88 | d0b381 | dabf88 | d1c5b0 | d6bd84 | 63 > 13 |
| holy petal | b5a4a8 / cabbbb | b1a0a6 / c7b9ba | baafc5 | c9bbc7 | acaec7 | aea7ba | 44 > 38 |
| holy haze | baaa90 / cfc2b0 | b7a88f / cdc0af | c6c0bc | cdc3b7 | b0b3b7 | b3afac | 60 > 54 |
| ember glow | b58c7c / d3bbb1 | ae7f6c / c8ab9f | cab9bd | c6a4a0 | ad9cac | ac8d98 | 81 > 78 |

filter alone (opaque core, no ground, no beam): largest difference to evening, 0..255
fire crimson Rain 11>3 Thunder 18>4 Snow 9>2 Night 10>6
fire red Rain 13>6 Thunder 21>9 Snow 10>4 Night 12>10
fire orange Rain 13>7 Thunder 21>11 Snow 9>5 Night 14>12
fire yellow Rain 13>8 Thunder 21>12 Snow 9>5 Night 15>8
```
- 28 December: film helper `LightFilm.cs` (0747650); mend (2cbe303); table redone with the shader's snow coverage. Next: Unity turn.

## Mend

- Beams of the weather are drawn before the effects (`Beam.shader`, queue Transparent-70); fire balls just after them (`Puff.shader`, Transparent-65, still writes depth).
- `Shine` in `Ink.hlsl` with the global `_Own` (set by `Weather.Glowing`): the weather's exposure and colour filter are undone for what glows (evening is the measure and unchanged), and on snow the light covers more. Saturation is not undone (2 to 4 %). Thunder's red gain is 1.31: a little more bloom there, not limited.
- Holy light is not recoloured on snow any more; it still covers more there.
- Less ground through: threads alpha .80 to .94, flame strips .70 to .92, Cel flash .55 m to m, Crack halo covers, Kindle premultiplied instead of added.
- Cost: no more draws, passes or full-screen work; a few multiplies per glowing pixel.
- Still takes the ground: soft see-through things (holy haze, petals, ember halo, barrier, dome) by what they let through; floor glows of Crater (8 %); sun beams still lie over Crater's floor glow and the stage's fire bowls; rain and snow drops fall in front of effects (meant).

## Unity turn

`LightFilm.cs.meta` is written by Unity: commit it. Worst cases: night (strongest, bluest beams) for fire, snow for holy light, thunder for the filter.

Before: check out 0747650 (helper without the mend). After: 2cbe303 or later. On each:

```
bash Tools/live.sh refresh
bash Tools/live.sh "film weather night Attack 1,Attack 2,Dome breaks,Dragon Flame,Burning 6"    # then weather evening, thunder, snow; pictures in Logs/film-<weather>
bash Tools/live.sh holy                                                                          # Logs/holy: evening, snow, night
bash Tools/measure.sh light-<before|after> "fight crowd"
```

Keep the film folders under another name before the second run (the same weather overwrites). "Dragon Flame" as a button name was not checked: the film's `log.txt` says `no such button WRONG` if not. Look in the log for `Shader error`.

To look at: the same fire in all four films; no sun beam over fire; Last Ember's glow on snow; her guard and Fire Dome still let her be seen (snow covers more); holy petals and circle still readable on snow without the violet; impact flash not too solid over the struck one; brightness lines of `holy` within 8 %.
