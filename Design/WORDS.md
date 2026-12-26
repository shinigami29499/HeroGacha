# Words: how texts of skills and explanations are written

One session writes all of them: `Kit.cs` and `Celeste.cs` (skills), `Glossary.cs` (explained words). The page draws them, `WordCheck.cs` checks what they say, `BookCheck.cs` whether they fit.

## Two levels, never mixed

- **Explanation** (opens on press and hold): what a word means in the whole game, for every hero, enemy and future skill. Never a hero, a skill or the effect of one skill.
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
- `[stun s=@domestun:Stuns]`: the same, and the explanation shows the number of this skill. Values: `s` seconds, `m` metres, `p` percent, `x` how many times, `d` health a second. Several: `[burn s=@slamburn d=@slamfire:burn]`.
- `[on:After a dodge:]` when; `[n:12]` a number; `[dim:...]` a quiet addition. No mark inside a mark.
- `@domestun`: a number out of the rules, listed in `Glossary.Fact`. Never type a number of the rules. A new rule gets a named constant, then a line in `Fact`.
- Only in explanations: `{for $s s|for the time the skill names}`. The first part if the skill gives `s`, else the second. Without `|` it is left out. The sentence must be right both ways.

## The words

| Mark | Name | Values | | Mark | Name | Values |
|---|---|---|---|---|---|---|
| `stun` | Stun | s | | `counter` | Counter | |
| `mini` | Mini stun | | | `crit` | Critical hit | x p |
| `knock` | Knock away | | | `speed` | Attack speed | |
| `burn` | Burn | s d | | `stacks` | Stacks | x |
| `poison` | Poison | s d | | `area` | Around the impact | m |
| `block` | Block | | | `near` | Nearby (around a hero) | m |
| `dodge` | Dodge | p | | `range` | Range | m |
| `safe` | Immune | s | | `mana` | Mana | s |
| `less` | Less damage taken | p s | | `wait` | Waiting time | s |
| `heal` | Heal | | | `ultimate` | Ultimate | |
| `leech` | Life steal | | | `passive` | Passive | |
| `revive` | Revive | p | | `weak` | Lowest health | |

Not used: resistance (say less damage taken), evade (dodge), cannot be hurt (immune), knocked out (stunned).

## Good and bad

- Bad explanation: "Stacks: every hit adds one, up to 12. Together +60% attack speed." That is one skill of Lin's.
  Good: "The same effect added up, at most 12 times. The skill says what each one gives, and when they are lost."
- Bad skill text: "Stuns and burns everybody around." How long, how far?
  Good: "Enemies around the impact take 34 damage. They are stunned for 2.4 s and burn for 4 s."
- Bad: "resistance and healing for 8 s". Good: "for 8 s: 30% less damage taken, heals 2% every second".

## A new hero

1. Name every number of the rules as a constant and add it to `Fact`.
2. Write the texts. A new word only if at least two skills could use it; otherwise a sentence in the skill.
3. Add an example with its rule to `WordCheck.examples` for each new word with values.
4. Run `touch`: every text must fit its card at 20 or larger, every explanation its panel.
