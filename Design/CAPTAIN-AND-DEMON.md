# The silver mini boss and the demon (30 December 2026, Design lead)

Owner: "i see u draft some art for soldier of both kingdom. can u draft male art captain. this one u can decide. creat an model character forr it with skill but weaker than hero have class. like mino boss. also add demo foe monster as well". Read as: a male captain who is a mini boss, with his own look and skills, weaker than a hero who has a class; and a demon enemy monster.

All skills below are proposals for the Fight lead. Health and damage are compared with a plain enemy (1 and 1), as in `ENEMIES.md`; starting values for the simulator.

## The captain of the silver kingdom (no name yet: the Story lead names him)

Not the Silver Captain of the squad. One of him in a fight.

![concept](enemies/captain-concept.jpg)
![sheet](enemies/captain-sheet.png)

- **Body:** grown man with the heroes' proportions (about 5 heads), 1.7 m, so he stands clearly above the soldiers (1.25) and needs no helmet: swept-back silver hair, short beard, stern.
- **Known by the outline:** one great left shoulder, a long blue cape on the left only, a halberd with a crescent blade, taller than he is.
- **Crest:** the round moon above one wavy line, on the breastplate and the cape. No cross, no chevron.
- **The sheet wins over the concept** where they differ (the concept's cape has a red lining and more gold; leave both out).
- Full size: `D:/AnimeArt/HeroGacha/enemies/captain/`.

Health 5, damage 1.6, class warrior.

| Move | What happens | The look |
| --- | --- | --- |
| Basic 1 | A wide sweep of the halberd, 2.2 m, everyone in the front half circle | One thin pale blue arc, gone at once |
| Basic 2 | A straight thrust, 2.8 m, one hero | A short white line along the haft, a spark at the tip |
| Skill 1, the moon sweep (every 9 s) | He draws the halberd far back for 1.5 s, then turns full circle: all within 2.5 m, damage 2.5, pushed away | A crescent shape grows on the floor as warning; then one bright ring like moonlight on water |
| Skill 2, the order (every 14 s) | He strikes the haft on the floor: for 6 s he and every soldier within 6 m get 2 attack stacks | A ripple over the floor in one wave line; a small moon lights over each soldier's chest |

What it asks: stun him while he draws back, or move him with an ultimate. No ultimate of his own, which keeps him under a hero.

## The demon: the Kiln Brute

The name and nature are the Story lead's (`story/BESTIARY.md`): a huge misfired giant of black clay, one shoulder slumped, charges and grows angrier when hurt.

![concept](enemies/brute-concept.jpg)
![sheet](enemies/brute-sheet.png)

- **Body:** 2.0 m, hunched. One great right arm that almost drags, one thin left arm under a slumped shoulder, short thick legs, small head with two blunt horns set low. No weapon.
- **Light:** orange seams and a glowing mouth of the kiln in the chest. Cinderlings and other demons take the same clay and glow.
- **Build note (changed after the first model):** the **concept** gives the shape and the detail: muscle forms and the orange scale plates. The sheet gives only colours and which arm is which; it is too flat to build from. Leave out the lightning strokes beside the figure: they are not part of him.
- Full size: `D:/AnimeArt/HeroGacha/enemies/brute/`.

Health 7, damage 1.8, no class.

| Move | What happens | The look |
| --- | --- | --- |
| Basic 1 | The great fist comes down in front of him, circle of 0.9 m | Orange cracks in the floor for a moment, a puff of ash |
| Basic 2 | A backhand with the same arm, pushes one hero | An orange streak behind the fist |
| Skill 1, the charge (every 10 s) | He lowers the shoulder for 1.5 s, the path shows, then runs 5 m and throws aside whoever is in it | Chest glows brighter while he waits; embers along the path |
| Skill 2, the heat (once, under half health) | He roars: 4 stacks more attack, 3 less defense, to the end | All seams turn from orange to yellow white, smoke off the shoulders |

What it asks: keep a stun or a shield for the charge, and finish him quickly once he burns.

## In the game (Fight lead, 30 December 2026)

Rules: `Assets/Game/FoeMini.cs`. Health and damage as above. Both are beaten by the usual rules; the captain gets up and runs off like his soldiers.

**Where the player meets them**

| Who | Story fights | Playground |
| --- | --- | --- |
| Captain | the last round (5) of chapters 8, 12 and 15 | button "Captain" |
| Kiln Brute | round 3 of chapters 62 and 64 | button "Kiln Brute" |

**For the UI writer: what each does.** The texts are yours; nothing here is player text. The two button names are stand-ins and yours too. The captain has no name yet (Story lead).

The captain of the silver kingdom:
- Basic attacks in turn: a sweep that hits every hero in the half circle before him (2.2 m), and a thrust at one hero (2.8 m).
- Skill "moon sweep", every 9 s: a circle shows for 1.5 s, then everybody within 2.5 m takes 2.5 times a plain enemy's damage and is pushed away. A stun, a push or an ultimate during the 1.5 s stops it.
- Skill "order", every 14 s: he and every soldier within 6 m get 2 attack stacks for 6 s.

The Kiln Brute:
- Basic attacks in turn: the great fist on a circle before it (0.9 m), and a backhand that pushes one hero.
- Skill "charge", every 10 s: its path shows for 1.5 s, then it runs 5 m, hurts whoever is in the path (2.5 times a plain enemy's damage) and throws them aside. A stun or an ultimate during the 1.5 s stops it.
- Skill "heat", once, under half health: 4 attack stacks more and 3 defense stacks less to the end.
- It is too heavy to throw, launch or knock down; pushes and pulls move it a little.

**Also needs a text or art from others:** no small picture for either on the screen before a fight (`Resources/Foes/highcaptain`, `kilnbrute`); the brute's seams do not turn yellow white when it burns hotter (VFX); the captain does not turn a full circle in the moon sweep, and the brute's great arm does not drag (Motion).
