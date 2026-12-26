# Words: how texts of skills and explanations are written

One session writes all of them: `Kit.cs` and `Celeste.cs` (skills), `Glossary.cs` (explained words). The page draws them, `WordCheck.cs` checks what they say, `BookCheck.cs` whether they fit.

## Ground rules

Learned from League of Legends (Riot's own ability texts), Slay the Spire and writing on keywords in card games. The owner's words of 27 December 2026 come first.

**Explanation** (opens on press and hold): what a word means in the whole game.

1. Say what it does, nothing else. One sentence, 2 to 8 words: "Unable to act." Only a word with rules of its own, like burn, gets more, four short sentences at most.
2. Never what one sees anyway: no stars, no bars, no colours.
3. Never how long, how much or how likely. Never a hero or a skill. (Rules of the word itself may hold a number: 5 stacks become 1 level.)
4. Do not explain the word with itself, and give no examples.
5. A new word only if at least two skills could use it.

**Skill text**: what is special here.

1. Start with the verb. The hero is the one who acts: "Leaps", "Deals", "Stuns", never "Enemies are stunned by".
2. The trigger stands first, in colour, with a colon: "After a block:". A skill the player can touch tells its effect first.
3. The number stands beside its effect: "Stuns for 2.4 s", "Deals 34 damage".
4. Over time, always the same way: "2 damage/sec for 6 s", "heals 5 health/sec for 4 s". The rate first, then the time. Never a sum the player has to divide.
5. The number the player sees is finished: no sum to work out. It is the usual damage, before stacks and other bonuses.
6. One line, one thing that happens, in the order in which it happens.
7. One word for one thing, the same as over the heads (`Texts.cs`). Use the known word, do not describe it again.
8. Same effect, same sentence, in every skill.
9. No flowery words, nothing vague ("briefly", "massive"). If it can be left out and nobody misses it, leave it out.
10. Nothing false. If a rule and a text disagree, the rule counts.

Percent of health is always a part of the full health.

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

| Bad | Good |
|---|---|
| Stands dizzy and cannot act. Stars and a white bar show it. | Unable to act. |
| Not affected by what the skill names, for example a stun. | Unaffected by the named effect. |
| Unable to act for 1.6 s. (in an explanation) | Unable to act. |
| Stacks: every hit adds one, up to 12. (one skill of Lin's) | The same effect, added up. |
| Burns for 6 s, 2 health a second. | 1 burn level: 2 damage/sec for 6 s. |
| Heals 20 health in 4 s. | Heals 5 health/sec for 4 s. |
| Enemies around the impact take 34 damage. They are stunned for 2.4 s. | Deals 34 damage around the impact and stuns for 2.4 s. |

## A new hero

1. Name every number of the rules as a constant and add it to `Fact`.
2. Write the texts. A new word only if at least two skills could use it; otherwise a sentence in the skill.
3. Add an example with its rule to `WordCheck.examples` for its numbers.
4. Run `touch`: every text must fit its card at 20 or larger, every explanation its panel.
