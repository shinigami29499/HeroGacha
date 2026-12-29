# Blessings

Added by the Gameplay lead on the owner's order of 30 December 2026 ("refine gameplay. make it better. add more option"). Code: `Assets/Game/Boons.cs` (rules), `HudBoons.cs` (screen), words `boon.*` in `Resources/screens.txt`.

## Rules

- Story fights only. After each round that is not the last, three blessings are offered and one is taken. It holds until that fight ends.
- The team stands and waits. The suggested one is taken by itself after 12 s, after 4 s under AUTO. A menu over the fight stops the time.
- The same blessing can be taken again; the shares add up.
- "Mend" is offered only when the team is hurt (health under 80 %) or somebody has fallen. With somebody fallen, or health under 50 %, it is always there and suggested.
- The enemies grow by 5 % with each blessing taken (`Boons.FoeMore`; 6 % at first, which made a chapter harder with blessings than without).
- "Same round again" from the pause menu gives back what was taken after that round began.
- Settings: "Blessings" off gives the fight as it was, enemies too. On by default since 30 December 2026: over chapters 3 to 8 at level 4, without blessings 49 % of the fights are won, with them about as many at 5 %.

| Blessing | What it does |
| --- | --- |
| Might | One stack of attack for everybody: 10 % more damage (`Design/STACKS.md`) |
| Ward | One stack of defense for everybody: 10 % less damage taken |
| Mend | At once: 30 % of full health to everybody; the fallen stand up with 30 % |
| Surge | At once: ultimates 20 % fuller; from then on they fill 20 % faster |
| Haste | Attacks 8 % faster |

## Beside it

- **AUTO ultimates** (Settings): "Wisely" keeps an ultimate for three enemies in reach, a giant, or an enemy badly hurt, as before. "At once" uses it as soon as it can reach somebody.
- **Speed:** x1, x2, x3.
- **Hit numbers:** jump out and settle; the larger the share of health a blow takes, the larger the number.
