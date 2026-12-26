# Words: how texts of skills and explanations are written

One session writes all of them: `Kit.cs` and `Celeste.cs` (skills), `Glossary.cs` (explained words). The page draws them, `WordCheck.cs` checks what they say, `BookCheck.cs` whether they fit.

## Two levels, never mixed

- **Explanation** (opens on press and hold): what a word means in the whole game, for every hero, enemy and future skill. Never a hero, a skill or the effect of one skill. It tells what happens, never how long, how much or how likely (owner, 27 December 2026).
- **Skill text**: what is special here. Which effect, how much, how many, how long, where.

## Style

- Order: when, what, how much, how long, where. One thought to a line.
- Short plain sentences, about 12 words at most. No flowery lines.
- One word for one thing, the same as over the heads (`Texts.cs`). If a rule and a text disagree, the rule counts.
- A named move, like the giant fire fist, is no general word. The skill text says in a sentence what it does.
- "Hit" for everything that strikes, "Enemies", "All heroes", "the ally". Percent of health is always a part of the full health.
- Damage is the usual number, before stacks and other bonuses.

## Notation

- `[stun:Stuns]`: the word in its colour, with its explanation.
- `[near m=@vowwide:Enemies nearby]`: the same, and the explanation tells how far this skill reaches. Only metres, and only for `area` and `near`, because the skill text does not say them.
- `[on:After evading:]` when; `[n:12]` a number; `[dim:...]` a quiet addition. No mark inside a mark.
- `@domestun`: a number out of the rules, listed in `Glossary.Fact`. Never type a number of the rules. A new rule gets a named constant, then a line in `Fact`.
- Only in explanations: `{within $m m of|close to}`. The first part if the skill gives `m`, else the second. Without `|` it is left out. The sentence must be right both ways.

## The words

| Mark | Name | | Mark | Name |
|---|---|---|---|---|
| `stun` | Stun: unable to act | | `counter` | Counter |
| `mini` | Mini stun | | `crit` | Critical hit |
| `knock` | Knock away | | `speed` | Attack speed |
| `burn` | Burn | | `stacks` | Stacks |
| `poison` | Poison | | `area` | Around the impact (m) |
| `block` | Block | | `near` | Nearby, around a hero (m) |
| `evade` | Evade | | `range` | Range |
| `safe` | Invulnerable: cannot be damaged | | `mana` | Mana |
| `immune` | Immune: not affected by something the skill names | | `wait` | Waiting time |
| `less` | Less damage taken | | `ultimate` | Ultimate |
| `heal` | Heal | | `passive` | Passive |
| `leech` | Life steal | | `weak` | Lowest health |
| `revive` | Revive | | `pull` | Drag, to one point |
| `more` | More damage | | `regen` | Healing, bit by bit |
| `push` | Push away, nobody falls | | `point` | Weak point: always critical |

Immune and invulnerable are two things. Always say to what somebody is immune: "immune to stuns".

Not used: resistance (say less damage taken), dodge (evade), cannot be hurt (invulnerable), knocked out (stunned).

## States, for the icons

Each icon shows the name and the explanation of its word (`Glossary.Of`). How strong and how long stands in the skill text.

| State | Mark | From today |
|---|---|---|
| Bad: Stun | `stun` | dome, slam, fist, Celeste's skills, lightning |
| Bad: Burn, with its level | `burn` | Rising Flame, Ember Step, Dragon Flame, fireballs |
| Bad: Poison | `poison` | nobody yet |
| Good: Stacks, with their number | `stacks` | Rising Flame |
| Good: More damage | `more` | Rising Flame, Last Ember, Dragon Blessing |
| Good: Attack speed | `speed` | Rising Flame, War Song, Dragon Blessing |
| Good: Less damage taken | `less` | Last Ember, Return to Light, Dragon Wall |
| Good: Life steal | `leech` | Last Ember |
| Good: Block | `block` | Fire Dome, Sanctuary |
| Good: Invulnerable | `safe` | Unbroken Vow |
| Good: Immune | `immune` | Fire Dome, to push and knock away |
| Good: Healing | `regen` | Fire Dome, Return to Light |

No icon: mini stun, knock away and drag are over at once; Gentle Flame is always on.

## Good and bad

- Bad explanation: "Stacks: every hit adds one, up to 12. Together +60% attack speed." That is one skill of Lin's.
  Good: "The same effect added up. The skill says how often, and when they are lost."
- Bad explanation: "Unable to act for 1.6 s." The time stands in the skill text.
  Good: "Unable to act."
- Bad skill text: "Stuns and burns everybody around." How long, how far?
  Good: "Enemies around the impact take 34 damage. They are stunned for 2.4 s and burn for 4 s, 6 health a second."
- Bad: "resistance and healing for 8 s". Good: "for 8 s: 30% less damage taken, heals 2% every second".

## A new hero

1. Name every number of the rules as a constant and add it to `Fact`.
2. Write the texts. A new word only if at least two skills could use it; otherwise a sentence in the skill.
3. Add an example with its rule to `WordCheck.examples` for its numbers.
4. Run `touch`: every text must fit its card at 20 or larger, every explanation its panel.
