# The first mage, dark element: rules on paper

Fight lead, 29 December 2026, for 1.28. Direction: `Teams/confirmed/mage.md`. No code yet. Every number is a starting value for level 1; the simulator decides. Names of the skills are the UI writer's and the Story lead's; here they are only working names.

**In one sentence:** she stands far behind, points, and stars fall on groups; whoever carries her stars, the whole team hits harder.

## Values of the class (nothing changes)

Health 90, no defense, very high attack, 10 % of the enemy's defense ignored, reach 8 m, threat 1000, 4.8 m a second on foot. One attack every 1.35 s with 26 damage. She aims at warriors first, then at the nearest enemy, and backs away from whoever comes close, as far heroes do today.

## Night stars

- **A night star is 4 defense down, up to 5 night stars on one enemy (20 defense down), for 8 s.** A new star renews the time of all of them.
- I decided against a fifth kind of stack. As defense down the night stars follow the rule of stacks, work for the whole team, are counted by the sign that exists, and need no new explanation.
- They add up with Lielle's 30 defense down; the limit of 60 holds.

## Skills

| | What happens | Numbers |
|---|---|---|
| **Attack 1: the finger points** | One star falls on the target. | 26 damage within 1.4 m, 1 night star. The star falls for 0.45 s |
| **Attack 2: the hand sweeps** | Three stars fall side by side, across her line of sight. | 20 damage each within 1.4 m, 2.2 m apart, 1 night star. Each enemy is hit by one star at most |
| **Skill: Dark Star** | A small dark star opens in the thickest group, draws the enemies in and bursts. | Every 10 s, up to 8 m away. Draws from 3 m around, 1.5 s, at 2.5 m a second. Burst: 30 damage within 1.4 m, 2 night stars |
| **Ultimate: Nightfall** | The sky goes dark over a wide circle. Everybody in it gets 2 night stars. Then the night stars burst one after another, those with the most stars first. | Charge 50 s. 4.5 m around the thickest group, at most 3 s. 15 damage for each star, never below 30 for one enemy. The night stars are used up |
| **Passive: Out of Reach** | While no enemy is within 4 m of her, she has 20 attack stacks. They go at once when somebody comes closer and return after 2 s of peace. | Uses the sign for attack up |

**The choice for the player:** Nightfall uses up the night stars that make the team stronger. Early it hurts little; late it hurts a lot, but the team loses its 20 defense down.

**AUTO:** Dark Star with three or more enemies within 3 m of each other. Nightfall as all ultimates: three enemies, a giant, or one that is badly hurt.

**Dark Star draws no giants** and nobody who cannot be moved; they only take the burst. Enemies that are drawn can still strike. It interrupts no crushing blow; Nightfall does, like every ultimate.

## Together with the others

- **Lin's dome** pushes enemies out. The push wins: whoever is being pushed is drawn again only after landing. Dark Star never opens closer than 2.4 m to a dome that stands. Afterwards the group lies close together, right for Dragon Flame. This is the strongest pair in the game and needs measuring first.
- **Lin's burn** is not changed by night stars, as the rule of stacks says.
- **Celestia's Sanctuary** protects heroes, Dark Star moves enemies, so they do not disturb each other. Gentle Flame lowers the attack, night stars lower the defense: two signs at most.
- **Evamor's buff** (up to 35 attack stacks) and Out of Reach (20) add up to 55, inside the limit of 100. If Eva draws enemies to herself, they still go for Eva after the star lets go of them.
- **The word:** Mor's Numbered Days uses marks, with another effect. So hers are called night stars (coordinator, 29 December 2026).

## On a phone

- Only one great circle at a time: Nightfall waits until the circle of another ultimate is gone.
- The ground inside the circle and the edge of the picture grow dark, by a third at most. Heroes, enemies and health bars keep their brightness.
- One burst every 0.12 s, at most 25; what is left bursts with the last one. No shaking of the camera for the single bursts, one light push at the end.
- Dark Star is a dark core with a bright violet rim, so that it reads on dark ground, too. Each falling star has its landing circle from the start.
- One sign for each enemy, with the number of defense down. No little stars above every head.

## What is there and what is new

| There | New |
|---|---|
| Class, targets, backing away, blow by hand (`Job.Mage`) | Two attacks in turn for a far hero; today there is one |
| The bolt with damage around the impact (`Bolt`) | A star from above instead of a flying ball; the falling balls of `Rain` already do this |
| Stacks with time, limit and sign (`Stacks.cs`) | A source that piles up to five times, like Rising Flame |
| Landing circles (`Areas.cs`) | Drawing enemies in: the only really new rule of movement |
| Ultimate that drops balls in turn (`Rain`) | Order by night stars, use of the night stars, the dark sky (VFX lead) |
| | Out of Reach: distance to the nearest enemy, 2 s of peace |

Fire Dome, Kindle and Rain of Fire of the draft mage go. Without a dome she has no protection of her own; that is meant.

## What I measure before the numbers stand

- Today's draft mage in place of one Lin: 9.5 rounds, 25.8 damage a second, on her feet 79 % of the time. Aim: 9 to 10 rounds and no more damage of her own than Lin (26.6), because the night stars help all others on top.
- With and without night stars, to see what they are worth for the team. If they are worth more than 10 % of the team's damage, a star becomes 3 defense down.
- Dark Star followed by Dragon Flame: not more than half of a full round falls to it.
- Out of Reach: active between 40 and 80 % of the time. Outside of that it is no reward but a gift or a dead letter.
- Chapter 6, where enemies walk to a goal: Dark Star holds them back. If that alone wins the chapter, whoever walks past is drawn only half as fast.

## For the coordinator to know

1. "Marks as stacks" is built here as defense down, not as a kind of its own. The reasons are above.
2. The team needs somebody in front. With her and Celestia two heroes have 90 health and no defense; as a pair they are fragile, and that is right for the class.
3. Work after the owner's yes: drawing enemies in and the simulator first, then the poses (motion lead: pointing, sweeping, raising the hand to the sky), then the sky and the stars (VFX lead).
