# Isveig, the frost warrior: her kit

Fight lead, 30 December 2026. The brief is `Teams/confirmed/frost-warrior.md`. The owner's words are "new model . + weaspon. warrior. cook a hero"; everything on this page is our own idea and can change when the owner has seen it. Rules: `Assets/Game/HeroFrost.cs` (she) and `Assets/Game/Chill.cs` (cold on an enemy). Her name is Story's and stands in the code exactly as **Isveig**. **The names of the skills are working names**: the UI writer names them and writes the texts. The texts in `Kit.cs` are drafts.

She is a **warrior**, like Lin: 120 health, high defense, the same walk, the same choice of targets, the same class passive (the lower her health, the more attack, defense and life steal). Lin burns and gets faster; **she controls**: she fetches enemies with her chains, slows them, freezes them and breaks them.

She is not offered to the player yet (`Amounts.Frost` is false). Her body is in the game since 30 December 2026 and was seen in Unity; her strength is measured (`Teams/fight.md`). It becomes true when she has moves of her own and her effects are ice, not fire.

## Chill and ice

- **Chill:** stacks on an enemy, 5 at most, for 4 s; a new stack starts the time of all again. Each makes the enemy walk 6 % slower.
- **Frozen:** with 5 stacks the enemy freezes: a real stun of 1.5 s. The stacks are used up. An enemy who has just been stunned cannot be stunned again for a moment, as always; it keeps the stacks and freezes right after that.
- A crushing blow is not broken off by chill. Only her ultimate does that, as every ultimate.

## The two basic attacks

Three blows each, one of the two by chance. Damage and time are Lin's: 8, 10 and 16.2.

| | 1 | 2 | 3, the heavy one |
|---|---|---|---|
| Attack 1 | right axe | left axe | both axes down |
| Attack 2 | left axe | right axe | one axe flies round on its chain, 2.2 m in front of her |

The dash into a new target and the end of a longer run are a leap with both axes, as strong as Lin's knee.

## Passives, skill and ultimate

| Working name | What it does |
|---|---|
| Frostbite, passive 1 | Every basic hit gives 1 stack of chill. |
| Haul, skill, every 7 s | Both axes fly out up to 6 m and hook two enemies: those who fight from afar first, then the farthest. 24 damage and 2 stacks of chill each, and they are dragged to her. She cannot be hurt meanwhile (0.8 s). It comes by itself when somebody stands more than 2.6 m away. |
| Shatter, passive 2 | An enemy that freezes has 3 defense stacks less for 5 s, so the whole team hits it harder (since 30 December; before, only she did 30 % more damage). Every hero gets a barrier of 15 % of their own full health for 4 s (before, only she, 10 %). When a chilled or frozen enemy falls to her, it breaks: 16 damage and 2 stacks of chill to everybody within 2.5 m. |
| Winter's Ring, ultimate, 46 s | Both axes swing round her on their chains four times: 9 damage and 1 stack of chill each to everybody within 4 m, and they are drawn closer. Then both axes come down: 50 damage, and everybody is frozen. She cannot be hurt until the end (about 2.6 s). |
| Class passive | The same as Lin's Last Ember. It may have a name of its own for her, as Lielle's and the wolf's have for the assassin. |

## For Motion and VFX: the moments

What is no blow is told by `Hero.Acts(name, seconds)`, as for Evamor: `Act`, `ActFor` (seconds until it happens), `ActAt` (the place), `ActOn` (the enemy).

| Name | When | Seconds |
|---|---|---|
| `haul` | both axes fly to the enemies | 0.35 |
| `hauled` | the chains drag them in | 0.45 |
| `ring` | she begins to swing | 0.30 |
| `turn` | one turn, four times | 0.34 |
| `crash` | both axes come down | 0.50, then 0.45 to stand up |
| `shards` | an enemy breaks at `ActAt` | 0.12 |

- `Fighter.Froze` (who, by whom) is called when somebody freezes; `Fighter.Frozen` is true as long as the ice holds; `Fighter.ChillStacks` and `ChillTime` say how cold somebody is.
- The basic blows stand in `Hero.cs` (`Axes1`, `Axes2`) and her leap in `HeroFrost.cs` (`Vault`). They carry recorded moves of the common body until Motion gives them poses of her own (`Strike.pose`).

## For the interface

- `Job` is who a hero is, `Kit.Class` and `Hero.Class` is the class. Two heroes can now have the class Warrior: `Job.Warrior` is Lin, `Job.Frost` is she.
- The filter by class in the hero list compares the hero, not the class, so with her it would show "Warrior" twice. It should go by `Kit.Class`.
- The team, the levels, the shards, the draws and the home hero go by `Job` and need nothing.
- Chill has no sign over an enemy yet: `Fighter.ChillStacks`, 0 to 5, and `ChillTime`.

## Checked

`bash Tools/sim/run.sh frost 8`: every rule above in eight fights. `progress`: both warriors keep a level and shards of their own, and an old saved game stays as it is. Her strength against a Lin in the same place: see `Teams/fight.md`.
