# Hit reactions: knock and stun

Owner: fight team lead (from 27 December 2026; first written by the main session). Keep the owner's words unchanged. The rest may be changed; name what you change.

## The owner's words (27 December 2026)

> knock and stun logic
> u decice the wording
> all action will interrupt then do as told
> action 1: push back a bit
> action 2: thrown back
> action 3: being stunned
> action 5: airborn. knocked up the ground a bit
> action 6: being put on ground immediamty
>
> stunned while standing will start dizzying animation
> each action can be combined for a compledted chain of effect
>
> so we have 2 system (i think). character relocate (knocked airborn, pushed, throw...)
> stun (
>
> so immune logic will diff for 2
> u can get hit by a skill which have both logic. which ever u not immune to will still happened
> ex: if u get hit by knock away and stun,
> then u have immune to stun then u knock away and get back up
> if uy immune to knocked away then u get stunned
>
> this is base line so u can find flaw and uppdate the gap if u find it or invent more to fill in

## Names

| No. | Name (code and design) | What the player reads | What the body does | System |
| --- | --- | --- | --- | --- |
| 1 | Push | Push back | shoved a little, stays standing | Move |
| 2 | Throw | Knockdown | flies back, lands, gets up | Move |
| 3 | Stun | Stun, Mini stun when short | stands dizzy and does nothing | Stun |
| 4 | Pull (proposed: the owner skipped 4) | Drag | dragged towards a point | Move |
| 5 | Launch | Launch | knocked a little way up, comes down | Move |
| 6 | Slam | Knockdown | put flat on the ground at once | Move |

- **Words for the player** (owner, 28 December 2026: "instead of knock away. Say pushed back and knockdown is better"): Slam and Throw are names in code and in this file only.
- Every reaction stops what the fighter is doing, then does what it says.
- **Two systems, two immunities:** immune to Move, immune to Stun. A blow with both does the part the target is not immune to. Invulnerable means immune to both and no damage.

## Gaps, with a proposed answer for each

1. **Move and Stun in one blow:** when does the stun time start? When the body has stopped (landed, or up again), so no stun is spent in the air. The dizzy animation plays standing.
2. **Two Moves at once:** the strongest wins: Slam, then Launch, Throw, Pull, Push.
3. **Hit again in the air:** may be slammed or thrown, not launched again.
4. **Hit while down or getting up:** takes damage, is not moved.
5. **Held for ever (one stun after another):** after a stun or getting up, one second in which no new reaction starts. A balance choice.
6. **A channel that is broken** (a revival, a cast): the skill is lost and its wait starts again. A balance choice.
7. **The edge of the court:** a thrown body stops there.
8. **Who is immune to what:** list every skill and enemy that gives or has an immunity (Fire Dome, Invulnerable, big enemies).
9. **What is not a reaction:** damage, burn, poison and healing go on as before.

## A light blow by hand holds the feet

The owner, 28 December 2026:

> Fix issue where a model start walking when being hit by mele. Mele Hit that not ministun will not interrupt nor mini stun but should lock target movment for a brief moment to look more realisstic that they being hit

The rule (`Fighter.Plant`, both numbers there): a light blow by hand or foot, one that stops nothing, holds the feet of the one who is hit for 0.2 s. It takes no step and does not walk or run; head and chest jerk as before, the body does not slide, and its own attack, cast or guard goes on. It is no reaction and no crowd control: no star, no word, no immunity or breath starts or ends by it. For 0.3 s after a hold the next light blow does not hold, so several attackers cannot nail somebody down. Not held: by a shot; during a dash, a run-up or a leap; whoever is immune to Move or invulnerable, lies or is in the air; giants. The same for heroes, enemies and the hero the player leads. Checks: `LightCheck.cs` (lines "light hit", in the simulator `light 0 8`).

## How the game does it

Code: `Assets/Game/Reactions.cs` (`Fighter.React`), body motions in `Daze.cs`, checks in `ReactCheck.cs` (lines "reactions", in the simulator `react 0 4 lin`). In the demo playground every reaction has a button.

| Reaction | What happens | Used by |
| --- | --- | --- |
| Push | given distance, stays on the feet, 0.35 s | light blows that break the poise, Fire Dome, stopped dash |
| Pull | the same towards a point | only the playground so far |
| Throw | about 1.7 m, lies after 0.33 s, acts again after 1.1 s | heavy blows, Sanctuary, Unbroken Vow, outer area of Dragon Flame |
| Launch | 0.4 m up, comes down on the feet, 0.6 s | only the playground so far |
| Slam | lies after 0.2 s where it stands, acts again after 1 s | `Reaction.Slam` only the playground so far; the inner area of Dragon Flame has its own fall (`Toss`) |
| Stun | 1.5 s, dizzy on the feet, or lying after a Throw or Slam | skills |

Answers to the gaps, what is different from the proposal is marked:
1. The stun time runs from the landing. **Changed:** whoever was thrown stays down, dizzy, until the stun ends, and then gets up; it does not get up first.
2. As proposed: Slam, Launch, Throw, Pull, Push. A weaker one never replaces a stronger one that runs.
3. In the air: no Launch, but Throw and Slam. **Changed:** up to two light blows still keep a flying body up, as before.
4. Lying or getting up: damage, no Move. **Changed:** it can be stunned.
5. One second (`Breath`) after a stun or getting up: no stun, and no plain blow throws. **Changed:** skills still move the body in that second, and ultimates go through. **Added:** a second stun does not make a running one longer.
6. Cannot happen now: whoever casts an ultimate is invulnerable.
7. The edge stops the body.
8. Immune to Move: Fire Dome, Sanctuary, somebody who stands firm. Immune to Stun: Fire Dome, the breath. Both: invulnerable. The slam of Dragon Flame (`Fighter.Toss`) keeps these rules too, though it goes through the breath. Giants: Throw, Launch and Slam only push them, at most 0.6 m; they are stunned; Dragon Flame lifts them 0.4 m. A skill gives an immunity with `Fighter.Resist`. **Lin's Fire Dome** (owner, 28 December 2026: "Dom now immune to crowd control"): nothing moves or stops her under it, also no blow that cannot be parried and no push that asks for no reaction (`Fighter.Sealed`). Who strikes it by hand is only pushed back, 0.6 m, not stunned ("Lin dom now pushed back attacker only instead of stun"); the domes of the knight and the mage still stun.
9. As proposed.
