# How every effect in the game looks

Set by the VFX lead on 28 December 2026, on the owner's order for better effects ("make my game 1000 more better ... better vfx"), who left open questions to the leads. Lin's dragon and the hero models are the measure (`Teams/confirmed/game-art.md`).

## Ground markers: one of its own for each skill (owner, 31 December)

Owner: "add rule for unique ground marker per hero skill with ground marker skill".

- Every hero skill that draws a ground marker has a marker of its own, used by no other skill and no other hero. A hero with two such skills has two different markers.
- They differ in shape and pattern, not only in colour or size, and each keeps to its hero's theme.

## A ground marker of its own for every hero skill (owner, 31 December)

Owner: "add rule for unique ground marker per hero skill".

- Every skill and ultimate of every hero that draws a ground marker has its own: a player can tell from the shape alone whose it is and which skill. A marker in the hero's colours that two skills share does not count.
- A new hero or a new skill is not finished until its marker is made.

## One rule for effects and sounds (31 December 2026)

The owner: "Improve current vfx and sfx make it more fit to project and more consistences. Make sure all vfx is created by unity". Every new or changed effect and sound follows this and the rules below. Where this section and an older line differ (Celestia is now Tansy, with herbs), this one holds.

- **Made by Unity.** An effect is a mesh or particle built by the game's code and painted by a shader of `Assets/Game`. No drawn sprite sheets, no pictures from another program, no web libraries.
- **The hero's own element and colour**, the same in the attack, the skill, the ultimate, the hit mark and the barrier: Lin fire, Tansy herbs, Lielle water, Evamor and Mor light and dark, Isveig ice, Severine ink and steel, Reinhart steel, Suyin steel and her gourd, Nashira night and stars. An effect borrowed from another hero takes the colour of who gives it.
- **Every hero is heard**: the basic blow, the skill and the ultimate, each with a sound that fits the weapon and element and is not another hero's.
- **Level:** the files are cut to -17 by `Tools/sounds.py`; how loud each is against the others is the table of `Design/sound.md`, which `bash Tools/sim/run.sh cues` compares with `Cues.cs` (run `run.sh build` first).

**Still breaking it, worst first:**

- Flat floor marks: the skill markers have the hero's colour and shapes (`Areas.Theme`, `Area.shader`). Not yet: `Pyre.Scorch`, `Domefire.Blast`, `Thrust.Crown`, `Fx.Ring`, `Fx.Quake`, `Fx.Fan` (all Lin's, already fire) and the small scorched spots of `Marks.cs`.
- Reinhart and Suyin: skills have steel plates, the gourd and crossed cuts (`Crafts.cs`); not yet seen in a fight, and their ultimates beyond Unbroken Wall and Three Crossings have none.
- Isveig's barrier: ice shards on the ring (seen in the browser preview only).
- Nightfall darkens the ground only.

## The rules

1. **One strong shape first.** Somebody who sees one picture for a moment can name it: a halo, a flame, a beam, a ring. If it needs a second look, take parts away.
2. **Two or three tones, in clear steps.** A bright heart, a middle tone, a deep edge. No milky veil over the picture.
3. **A thin dark edge in the colour of the effect** (deep gold for light, deep red for fire heat on stone), never black and never thick. **Fire has no drawn edge:** the owner turned down the cut-out look. Its dark red tips do the same work.
4. **One accent at the moment of impact**, one or two pictures long, and only one.
5. **Quick start, soft end.** Full size within about 0.1 s, then it lets go. Nothing stands still and nothing repeats in a way the eye can catch.
6. **The body stays free.** Face, hands and health bar of everybody can be seen. What stands in front of a body is low or clear.
7. **It is as large as what it does.** A push of 1.4 m is not drawn 2.3 m wide. The reach is shown by the ground mark, once.
8. **Colour says who:** fire orange to deep red is Lin, holy gold with white is Celestia, cold blue-green is the enemy and nobody else (no fire and no gold on them), plain blue is lightning, green is only the number and bar of a heal. **Magenta is only the heavy attack that has to be broken**, and nothing else.
9. **No chevron arrows, ever.** No flower in a heal.
10. **Cheap on the phone.** One draw for each family of effects, small squares close round the shape, no large soft veils. Brightness of the picture changes by at most 8 % from one picture to the next. A new version may not cost more than the one it replaces.
11. **A calm picture** (outside review, 28 December 2026). At most 3 words and 8 numbers at once. What the heroes do who do not lead is drawn smaller. From 0.6 s after a slam only the dragon may still stand before a body; the rest lies on the ground.

## Where each effect stands, from worst to best

Judged on films from the game of 28 December 2026 (`D:\AnimeArt\HeroGacha\work\vfx-ranking-2026-12-28`), before the new versions.

| | Effect | What is wrong | State |
|---|---|---|---|
| 1 | Sanctuary (petals round Celestia and an ally) | sixteen pale petals and a lace of lines hide half the picture; far wider than its reach | new, seen in Unity on 28 December 2026, not released |
| 2 | Unbroken Vow (66 and 33 %) | two rings, twelve long leaves, a veil and the bud at once; drawn twice as wide as the push | new, seen in Unity on 28 December 2026, not released |
| 3 | Celestia's shot and its hit | seen from above it is a pale squid; on the body it is a loose heap of petals | new, seen in Unity on 28 December 2026, not released |
| 4 | Hit marks of light blows | almost not there at the size of the phone | new, seen in Unity on 28 December 2026, not released |
| 5 | Fire in the middle of the crater | one flat orange lake with a hard rim, next to a crater that is drawn well | next, once the new crater is on `main` |
| 6 | Barrier (the closed bud) | hid the body; the owner turned it down | new, seen in Unity on 28 December 2026, not released: halo in six parts |
| 7 | Lin's fists, feet and steps | smooth balls; the owner: "need more refined. and trail effect" | drawn curling flames in clear tones, a trail on every limb that moves (rule: `Teams/confirmed/game-art.md`); flat burning steps; 1.25.1, seen in Unity, not by the owner yet |
| 7b | Burning enemies | pointed flames, dots | fewer, round flames in the same drawing, smoke; 1.25.1, seen in Unity |
| 7c | Critical blow from close by | only a slightly larger sign | flash, one broad curved stroke, dust on the floor; taken out of 1.25.1, comes with 1.26 |
| 7d | Ground markers | hard, even line | soft, uneven edge, brighter inside; 1.25.1, seen in Unity |
| 8 | Heal beam | was a plain pale strip | new, seen in Unity on Lin, not released: stepped heart, gold edge, ring |
| 9 | Blue wave and shots of enemies | not judged close up yet | look at in the next Unity turn |
| 10 | Lin's dome and its burst | plates with gaps; the owner: "current is decent but the sphere is not completed" | closed ball of climbing fire, Lin seen inside; on in 1.25.1, seen in Unity; the scraps of its burst still have points |
| 11 | Stars over a stunned head, dust | clear and small | keep |
| 12 | Crater stone, Lin's dragon | the measure for the rest | keep |
| new | Heavy attack: ring and break (1.25) | was not there | new, seen in Unity on 28 December 2026, not released; rule from the fight lead |
| new | Lin's recovery after her dome | neon green ribbons and crosses, the colour of nobody | warm fire bands and sparks, seen in Unity from afar only |
