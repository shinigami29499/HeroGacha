# The first mage: now Solenne, fire spells (1 January 2027)

**Read this first.** The page below is the rule page of the dark mage Nashira. Since 1 January 2027 the mage is **Solenne**, high sorcerer of the red kingdom, and her spells are fire (owner: "high soccerer, excel in fire spell"). The rules, times and distances below stay; only the look and the marks changed (Fight lead 155b):

| Was | Is | What changed in the rules |
|---|---|---|
| Star Rain (stars) | Meteor Fall (fireballs) | nothing |
| night star | scorch (a defense stack down, 8 s, up to 3) | nothing; internal names in code (`NightStars`, `Source.NightStar`) are kept |
| Dark Star | Sun Well | the burst also leaves `Hero.DarkBurn` (5 burn stacks, one burn level)  on each enemy in the middle |
| Nightfall | Crimson Dawn | nothing (a first try with a burn level on every burst made her ten points stronger in chapters 4 to 9, so the fire there is the damage itself) |
| Out of Reach | Out of Reach | nothing |

Burn counts for Solenne on her own entry like every hero's (`Fighter.Sear`, `Hero.Flame`). The names are drafts in `Kit.cs` until the UI writer writes them. **VFX still owes** the fire look for the moments named below (`point`, `sweep`, `star`, `dark`, `draws`, `bursts`, `night`, `burst`, `dawn`): they still draw violet stars and a night sky.

# The first mage, dark element: rules on paper

Fight lead. **Built on 30 December 2026** (`Assets/Game/HeroNight.cs`, check `sim.exe stars 8`). Brief: `Teams/confirmed/mage.md`. She is not offered to the player yet: `Amounts.Nashira` becomes true when her body has moves of its own and her stars are drawn. The names and texts of her skills in `Kit.cs` are Fight's drafts until the UI writer has written them.

**In one sentence:** she stands far behind, points, and stars fall on groups; whoever carries her stars, the whole team hits harder.

## Values of the class (nothing changes)

Health 90, no defense, very high attack, 10 % of the enemy's defense ignored, reach 8 m, threat 1000, 4.8 m a second on foot. One attack every 1.35 s with 26 damage. She aims at warriors first, then at the nearest enemy, and backs away from whoever comes close, as far heroes do today.

## Night stars

- **A night star is one defense stack down (10 % more damage taken from everybody), up to 3 on one enemy, for 8 s.** A new star renews the time of all of them.
- They are no fifth kind of stack. As defense down they follow the rule of stacks, work for the whole team and are counted by the sign that exists.
- They add up with Lielle's defense break, and two Nashiras share the same three. The limit of 10 stacks holds.
- The first draft had 4 defense down for a star and up to 5 stars; that was on the old scale, where a stack was worth 1 %.

## Skills

| | What happens | Numbers |
|---|---|---|
| **Attack 1: the finger points** | One star falls on the target. | 26 damage within 1.4 m, 1 night star. The star falls for 0.45 s and is aimed a little ahead of whoever walks |
| **Attack 2: the hand sweeps** | Three stars fall side by side, across her line of sight. The two attacks take turns. | 14 damage each within 1.4 m, 2.2 m apart, 1 night star. Each enemy is hit by one star at most |
| **Skill: Dark Star** | A small dark star opens in the middle of the thickest group, draws the enemies in and bursts. | Every 10 s, up to 8 m away. Draws from 3 m around, 1.5 s, at 2.5 m a second. Burst: 18 damage within 1.4 m, 1 night star |
| **Ultimate: Nightfall** | The sky goes dark over a wide circle. Everybody in it gets 1 night star. Then the night stars burst, one enemy after the other, those with the most stars first. | Charge 50 s. 4.5 m around the thickest group or the place the player chooses. 20 damage for each star. The night stars are used up. She is invulnerable until the end, about 1.6 s with four enemies |
| **Passive: Out of Reach** | While no enemy is within 4 m of her, she has 2 attack stacks. They go at once when somebody comes closer and return after 2 s of peace. | Uses the sign for attack up |

**The choice for the player:** Nightfall uses up the night stars that make the team stronger. Early it hurts little; late it hurts a lot, but the team loses up to 3 defense stacks down.

**AUTO:** Dark Star with three or more enemies within 3 m of one place, or with all that are left. Nightfall as all ultimates: three enemies, a giant, or one that is badly hurt.

**Dark Star opens in the middle of the group,** not on one of its enemies, so that nobody at the edge escapes; Nightfall does the same.

**Dark Star draws no giants** and nobody who cannot be moved; they only take the burst. Enemies that are drawn can still strike. It interrupts no crushing blow; Nightfall does, like every ultimate.

## Together with the others

- **Lin's dome** pushes enemies out. The push wins: whoever is being pushed is drawn again only after landing. Dark Star never opens closer than 2.4 m to a dome that stands. Afterwards the group lies close together, right for Dragon Flame. This is the strongest pair in the game and needs measuring first.
- **Lin's burn** is not changed by night stars, as the rule of stacks says.
- **Celestia's Sanctuary** protects heroes, Dark Star moves enemies, so they do not disturb each other. Gentle Flame lowers the attack, night stars lower the defense: two signs at most.
- **Evamor's attack stacks** and Out of Reach (2) add up, inside the limit of 10. If Eva draws enemies to herself, they still go for Eva after the star lets go of them.
- **The word:** Mor's Numbered Days uses marks, with another effect. So hers are called night stars (coordinator, 29 December 2026).

## On a phone

- AUTO leaves 1.1 s between two ultimates of the team, as for everybody. Nightfall does not wait for the circle of another ultimate; whether that is too much for the eye is to be judged in the game.
- The ground inside the circle and the edge of the picture grow dark, by a third at most. Heroes, enemies and health bars keep their brightness.
- One burst for each enemy, every 0.12 s; from the twelfth on they burst together. No shaking of the camera for the single bursts, one light push at the end.
- Dark Star is a dark core with a bright violet rim, so that it reads on dark ground, too. Each falling star has its landing circle from the start.
- One sign for each enemy, with the number of defense down. No little stars above every head.

## How strong she is (AUTO, 72 fights each on the same seeds)

In the fourth place beside three Lins and Celestia, with the first numbers (three stars of 20 damage, Dark Star 30 damage and 2 night stars, Nightfall 25 for each star):

| Chapter | Nashira | Lin |
|---|---|---|
| 4 | 78 % | 53 % |
| 5 | 82 % | 65 % |
| 6 | 82 % | 54 % |
| 7 | 96 % | 56 % |
| 8 | 86 % | 65 % |

That is as strong as Evamor. But in the strongest team (Lin, Nashira, Lielle, Evamor, Celestia) she won 144 of 144 fights, in 46 instead of 67 s. No single part was the cause: without the night stars, the pull, Nightfall, or with weaker attacks it was 83 to 92 %. So three numbers were trimmed a little, to those in the table above:

| | First numbers | Now | A second Lin in her place |
|---|---|---|---|
| Three Lins, chapter 4 | 78 % | 76 % | 53 % |
| Three Lins, chapter 7 | 96 % | 90 % | 56 % |
| Strongest team, chapter 4 | 100 % | 86 % | 72 % |
| Strongest team, chapter 8 | 100 % | 97 % | 85 % |

One value of 72 fights is right to about 10 points. Two night stars at most instead of three made no sure difference, so it stays at three, which makes Nightfall worth waiting for. Out of Reach makes no difference that can be measured.

## What is still missing

- **Motion:** pointing (attack 1), sweeping (attack 2), opening the star, raising the hand to the sky. She stands or uses the common throw today.
- **VFX:** the falling stars, the dark star that draws and bursts, the night sky, the burst of a night star. The moments are named: `Hero.Acted` with `point`, `sweep`, `star`, `dark`, `draws`, `bursts`, `night`, `burst`, `dawn`, each with its place and seconds. Today only the plain landing circles show.
- **UI writer:** names and texts of the four skills; a night star is explained as one defense stack down.
- **Interface:** nothing new is needed; the sign for defense down shows the night stars.
