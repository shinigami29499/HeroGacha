# Elements

Fight lead, 30 December 2026. The owner: "add counter element pro and cons" (`Teams/confirmed/balance.md`). Which elements there are, who beats whom and which enemies have them is our own idea. Code: `Assets/Game/Elements.cs`, the only place. Check: `sim.exe elements`.

## The rule

Two circles of three. Every element beats one and loses to one.

| Element | Hero | Strong against | Weak against | Why |
|---|---|---|---|---|
| Fire | Lin | Ice | Water | Fire melts ice |
| Ice | Isveig | Water | Fire | Ice stills water |
| Water | Lielle | Fire | Ice | Water puts out fire |
| Light | Celestia, Severine | Dark | Spirit | Light drives out the dark |
| Dark | Nashira | Spirit | Light | The dark swallows spirits |
| Spirit | Evamor | Light | Dark | Spirits pass through light |

- **Strong:** 20 % more damage. **Weak:** 20 % less. It works for both sides: an enemy of ice does 20 % less to Lin, one of water 20 % more.
- It counts for every hit, for burn and for bleed. It does not touch healing, barriers, stun, push or how hard a blow shakes its target. A crushing blow takes the same part of the health as before.
- It is no stack: it counts on top of them, like the defense of a class, and has no part in their limit.
- Severine has light because she guards others; before, no page said which element she has.

## The enemies

In a story fight two of three enemies and the giant have the first element, every third enemy the second one. The page before a fight can show both (`Elements.Of(chapter)`).

| Fight | Most, and the giant | Every third |
|---|---|---|
| 1 | Ice | Ice |
| 2 | Dark | Ice |
| 3 | Light | Fire |
| 4 | Spirit | Ice |
| 5 | Water | Light |
| 6 | Ice | Spirit |
| 7 | Fire | Water |
| 8 | Dark | Fire |

In the endless fight every round has one element, in the order fire, ice, water, light, dark, spirit. The playground and the checks with a fixed team have none.

## For the other teams

- `Kit.element` is the element of a hero, `Fighter.Element` that of anybody in the fight, `Elements.Beats`, `Fears` and `Sign` the rule, `Elements.Edge` the number.
- **Interface:** the element of a hero is now `Kit.element`; `Hud.Element(Kit)` still goes by names and shows fire for Isveig, Severine and Nashira. Needed: signs for ice and dark, the sign of an enemy beside its health bar, both elements of a fight on the page before it, and what beats what on the hero page and in the help.
- **UI writer:** the words for the rule. Working words: strong, weak.

## The 102 chapters

The Story lead chose the elements of all 102 fights: `Design/story/FIGHT-ELEMENTS.md` on `claude/upbeat-tereshkova-a85563` (`bb341c07`), C# lines in the order of the chapters. They replace the eight lines of `Elements.Fights` in the same step as the new chapters come in, before the strength of the chapters is measured again. Not earlier: they belong to other fights than the eight of today.
