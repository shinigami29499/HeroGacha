# One rule for effects and sounds

The owner on 31 December 2026: "Improve current vfx and sfx make it more fit to project and more consistences. Make sure all vfx is created by unity". Every new or changed effect and sound follows this.

## Effects

1. **Made by Unity.** An effect is a mesh or particle built by the game's code and painted by a shader of `Assets/Game`. No drawn sprite sheets, no pictures from another program, no web libraries.
2. **The hero's own element and colour**, the same in the attack, the skill, the ultimate, the hit mark and the barrier: Lin fire, Tansy herbs, Lielle water, Evamor and Mor light and dark, Isveig ice, Severine ink and steel, Reinhart steel, Suyin steel and her gourd, Nashira night and stars. An effect borrowed from another hero takes the colour of who gives it.
3. **Solid things are solid, the rest is soft** (the crater is the mark, 29 December): stones, ice and iron have depth, weight and a crisp edge; fire, light, water and smoke have soft edges and no drawn outline. No flat discs or see-through sheets.
4. **Bodies and faces stay readable.** Area markers keep the exact reach of the rule.

## Sounds

1. **Every hero is heard**: the basic blow, the skill and the ultimate, each with a sound that fits the weapon and element and is not another hero's.
2. **Level:** the files are cut to -17 by `Tools/sounds.py`; how loud each is against the others is the table of `Design/sound.md`, which `bash Tools/sim/run.sh cues` compares with `Cues.cs` (run `run.sh build` first).

## Still breaking it (worst first)

- Flat floor marks: `Marks.cs`, `Pyre.Scorch`, `Domefire.Blast`, the slam's ground wave, `Thrust.Crown`, `Fx.Ring`, `Fx.Quake`, `Fx.Fan`, the counter fist's rings.
- Reinhart and Suyin have hit marks and barriers but no effect of their own for their skills and ultimates.
- Isveig's barrier is an ice-coloured ring, not ice.
- Nightfall darkens the ground only.
