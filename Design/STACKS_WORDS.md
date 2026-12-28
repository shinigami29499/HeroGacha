# Words for 1.26: attack stacks and defense stacks

By the UI writer, 29 December 2026. Rule: `Teams/confirmed/stacks.md` (`63335e5b` on `claude/elastic-antonelli-8d5ed8`). **For 1.26 only.** Nothing here goes into 1.24 or 1.25. Numbers are names for `Glossary.Fact`; the fight lead's final values count.

**In the game files since 29 December 2026** on `claude/words-126`, which stands on the fight lead's `claude/stacks` (`a556cd83`). From now on the files count, not the drafts below. Still open there: the signs `snapped` and `cracked` for the two "down" states (they come with `claude/interface-look`; until then the whole sword and shield stand in), everything of Lielle's in `LIELLE_TEXTS.md`, and the playground lines for Attack down and Defense down, which need their boards first.

## The decision

There are two kinds of stacks, **attack stacks** and **defense stacks**, and each can go up or down. The sign says which: **"+30 defense stacks"**, **"-15 attack stacks"**.

- It is the owner's own wording ("50 defense stacks").
- Plus and minus cancel out, so they are one scale. With "+50" and "-20" a player can work out the 30 without learning a rule.
- "+" and "-" stand before every change in our texts already ("+5% attack speed").

The four sides have a name, for their explanation, their sign and for Cleanse: **Attack up, Attack down, Defense up, Defense down.**

**Weaken and Defense break go.** They are the same thing as Attack down and Defense down, and the same effect has the same words everywhere. "More damage" and "Less damage taken" go as explained words too, once no text uses them any more.

**Kept apart from burn and bleed:** every stack in a text has its kind before it: attack stack, defense stack, burn stack, bleed stack. "Stacks" never stands alone, except in an explanation or a help entry that is about one kind only. Attack and defense stacks always have a sign, burn and bleed stacks never do.

## How a skill text says it

| Case | Words |
|---|---|
| To the team | [on:All heroes:] +30 defense stacks for 8 s. |
| To herself | +20 attack stacks for 6 s. |
| To an enemy | [on:On hit:] -15 attack stacks on the enemy for 4 s. |
| Piling up | [on:On hit:] +4 attack stacks, up to 12 times. |
| Growing | up to +60 attack stacks |
| One | +1 attack stack |

Never "gain", "apply" or "give", and never a percent sign behind stacks. What one stack is worth stands in the explanation, not in the skill.

## For `Glossary.cs`

These four take the place of `weaken`, `rend`, `more` and `less`.

```
E("atkup", "Attack up", "power", Number, "Deal [n:@stackworth%] more damage with hits for each attack stack."),
E("atkdown", "Attack down", "snapped", Event, "Deal [n:@stackworth%] less damage with hits for each attack stack."),
E("defup", "Defense up", "guard", Event, "Take [n:@stackworth%] less damage from hits for each defense stack."),
E("defdown", "Defense down", "cracked", Event, "Take [n:@stackworth%] more damage from hits for each defense stack."),
```

The signs are the Interface lead's (`d3e89ccf` on `claude/interface-look`): a whole sword and a broken one, a whole shield and a broken one. Changed with them:

- `cleanse`: "Remove [burn:burn], [bleed:bleed], [stun:stun], [silence:silence], [atkdown:attack down] and [defdown:defense down]."
- `interrupt`: "Stop a [crush:crushing blow]. The enemy gets [stun:stun] and [defdown:defense down]."
- `stacks`: "Copies of one effect that add up." stays; only burn and bleed still use it.

New facts: `stackworth` (1), `atkmost` (100), `atkleast` (50), `defmost` (60), `defleast` (60).

## Skill texts

Only the lines that change. The facts keep their names; they already give a plain number.

| Skill | New line |
|---|---|
| Rising Flame | `[on:On hit:] [n:+@might] [atkup:attack stacks] and [n:+@haste%] [speed:attack speed], up to [n:@most] times.\nAll are lost after [n:@fresh s] without a hit.` |
| Last Ember | `[on:As her health drops:] up to [n:+@embermight] [atkup:attack stacks], [n:+@emberguard] [defup:defense stacks] and [n:+@leech%] [leech:life steal].` |
| Sanctuary | `[on:While covered:] [n:+@shelterguard] [defup:defense stacks]. [immune:Immune] to [push:push back] and [down:knockdown].` |
| Gentle Flame | `[on:On hit:] [n:-@weakencut] [atkdown:attack stacks] on the enemy for [n:@weakentime s].` |
| Broken Trust | `[n:-@breakcut] [defdown:defense stacks] on the enemy for [n:@breaklasts s].` |
| Dragon Wall (draft class) | `[on:All heroes:] [n:+@wallguard] [defup:defense stacks] for [n:@walltime s].` |
| Dragon Blessing (draft class) | `[on:All heroes:] [n:+@blesshaste%] [speed:attack speed] and [n:+@blessmight] [atkup:attack stacks] for [n:@blesstime s].` |
| Tipping Scale (Evamor, 1.27) | `[on:Eva has more health:] up to [n:+@...] [defup:defense stacks] for all heroes.` and the same for Mor with attack stacks |

Challenge (knight) stays in percent, as "Stops 20% of every hit.": it is the defense of the class, and the rule leaves base stats alone.

## For `help.txt`, group Status

One entry in place of Weaken. Silence follows it.

```
## Stacks | power
^ mark:AttackUp mark:AttackDown mark:DefenseUp mark:DefenseDown
+ Lasts: as long as the skill says
+ Again after: at once
+ From: skills
= 1 attack stack: [n:+@stackworth%] damage with hits.
= 1 defense stack: [n:-@stackworth%] damage taken from hits.
= With a minus, stacks do the opposite.
= Plus and minus cancel out. The sign shows what is left.
= Stacks of different skills add up.
= The same skill only renews its own stacks.
= Attack: [n:-@atkleast] to [n:+@atkmost]. Defense: [n:-@defleast] to [n:+@defmost].
- [cleanse:Cleanse] removes attack down and defense down.
! Burn and bleed have stacks of their own, see there.
```

The names behind `mark:` are the ones the fight lead gives the four states. Other entries that change with it:

| Entry | Now | Then |
|---|---|---|
| Attack | More damage raises it. / Weaken lowers it. | [atkup:Attack up] raises it. / [atkdown:Attack down] lowers it. |
| Defense | (new line) | = [defup:Defense up] and [defdown:defense down] count after it. |
| Burn, Bleed | Less damage taken does not lower it. | Defense stacks do not change it. |
| Shields | Less damage taken cuts part of every hit. | [defup:Defense up] cuts part of every hit. |
| Giant | [n:-@foedefense%] less damage taken, like a knight. | Stops [n:@foedefense%] of every hit, like a knight. |
| Crushing blow | It then gets stun and takes +50% damage for 6 s. | It then gets [stun:stun], and [n:-@crushmore] [defdown:defense stacks] for [n:@crushopen s]. |
| Cleanse | the old list | the list of the explanation above |

## Over the heads and in the playground

- **No words over the heads.** The sign with its number says it better, and the fight is getting fewer words. "Defense break" goes out of `Texts.cs`.
- Playground: "Holy shot | Shoot light from afar to lower the attack of the enemy it hits.", "Gentle Flame | Heal herself over time, and lower the attack of enemies she hits.", "Broken Trust | Use up all bleed for a critical hit that lowers defense.", and in place of Defense break: "Everyone | Attack down | Deal less damage for a while." and "Everyone | Defense down | Take more damage for a while."
- Lielle's name panel: "Slips behind an enemy, makes it bleed, then lowers its defense."
- Celestia's name panel: "Stays back to heal and protect her allies, lower the attack of enemies and revive the fallen."

## To settle with the fight lead

Point 1 is settled: burn, bleed and poison are no longer touched (`a556cd83`).

1. The rule says stacks do not touch burn, bleed and poison. Today they do: `Fighter.Wither` multiplies with `Dealt`, so Weaken makes burn weaker too. The texts say "with hits", as the rule does.
2. Last Ember changes with her health from moment to moment. If its number of stacks moves all the time, the sign will too; steps of 5 would be calmer to read.
3. With a limit of 60, defense stacks of two skills may be lost. The help says the limit; no skill text does.

Patch line for 1.26, under Fight: "Attack and defense bonuses are now stacks. Each stack is worth 1%, and plus and minus cancel out."
