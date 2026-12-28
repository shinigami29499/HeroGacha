# Lielle: names and texts

By the UI writer, 28 December 2026. Rules: `Teams/confirmed/lielle.md`. The words go into the game as they stand here; a rule that changes sends the text back to its writer.

## Names

Agreed by the story lead, 28 December 2026.

| What | Name | Why it is hers |
|---|---|---|
| First passive | **Like Water** | Blows pass through her as through water. Evade is what this passive is about |
| Skill | **Silent Current** | She flows past the target, and behind it there is silence |
| Second passive | **Broken Trust** | Her own wound, the betrayal. It is also what happens to the enemy: the defense they trusted breaks |
| Ultimate | **Parting Smile** | She leaves the one she fights and comes to the weakest. The smile that never fades is the last they see |
| Passive of the class | **Gathering Tide** | Every hit that is not critical lets it rise, and the critical hit is the wave that breaks |

## For `Kit.cs`

`about`: "Slips behind her target and strikes where it is weak."

```
S("Like Water", "Passive", …, "[n:@evade%] [evade:evade] chance.\n[on:After an evade:] [n:+@waterhaste%] [speed:attack speed] and [n:+@waterpace%] movement speed for [n:@watertime s].\n[on:Every @bleedevery basic hits:] add [n:@hitbleed] [bleed:bleed stack]."),
S("Silent Current", "Skill", …, "Dash through the target and hit a [point:weak point] from behind: [n:@current damage].\n[silence:Silence] for [n:@silencetime s] and add [n:@currentbleed] [bleed:bleed stack].\n[on:During the dash:] [evade:evade] every hit."),
S("Broken Trust", "Passive", …, "[on:Basic hit on an enemy with @trustneeds bleed stacks:] use up the stacks for a [crit:critical hit] of [n:@trust damage].\n[break:Break defense] for [n:@breaktime s]: [n:-@breakcut%] defense."),
S("Parting Smile", "Ultimate", …, "Leave the current fight and appear beside the enemy with the [weak:lowest health].\n[n:@smile damage] and [n:@smilebleed] [bleed:bleed stack].\n[on:Against a ranged enemy:] always a [crit:critical hit]."),
Own = S("Gathering Tide", "Assassin passive", …, "[n:@often%] chance of a [crit:critical hit].\n[on:On a hit that is not critical:] [n:+@tide%] critical damage for the next hits.\n[on:On a critical hit:] lose this bonus.")
```

`…` is the picture, the design lead's.

## Numbers for `Glossary.Fact`

| Name | What | Value to begin with |
|---|---|---|
| `evade` | is there; the class's 25 plus hers | 50 |
| `often` | is there; 15 plus the passive's 10 | 25 |
| `waterhaste`, `waterpace`, `watertime` | after an evade | 20, 20, 4 |
| `bleedevery`, `hitbleed` | every second basic hit, one stack | 2, 1 |
| `current`, `silencetime`, `currentbleed` | the skill; `current` with the critical in it, as `point` has it | …, 2, 1 |
| `trustneeds`, `trust`, `breakcut`, `breaktime` | passive 2; `trust` is her strongest basic hit with the critical in it | 3, …, 50, 4 |
| `smile`, `smilebleed` | the ultimate; `smile` without a critical | …, 1 |
| `tide` | critical damage for each hit that is not critical | 2.5 |
| `bleed`, `bleedlasts`, `bleedmost` | one stack each second, how long, how many | 2, 5, 5 |

## New explained words, for `Glossary.cs`

```
E("bleed", "Bleed", "fangs", Texts.Red, "Take damage every second for each bleed stack. A new stack restarts the time of all."),
E("silence", "Silence", "taunt", Event, "Unable to use the skill or the ultimate."),
E("break", "Defense break", "guard", Event, "Have less defense, so hits deal more damage."),
```

Bleed stands after `poison`, silence after `mini`, defense break after `weaken`. The signs are stand-ins out of the sheet that is there; the design lead may draw better ones.

- `cleanse` becomes: "Remove [burn:burn], [bleed:bleed], [stun:stun], [silence:silence], [weaken:weaken] and [break:defense break]."
- `crit` becomes: "A hit with extra damage. [burn:Burn] and [bleed:bleed] are never critical."
- `less` becomes: "Take less damage from hits. [burn:Burn] and [bleed:bleed] stay the same."

Words over the heads (`Texts.cs`): `Silence = "Silence"`, `Break = "Defense break"`. Bleed is a number in red like burn, and needs no word.

## For `help.txt`, group Status (Bleed after Burn, the other two after Weaken)

```
## Bleed | fangs
^ mark:Bleed
+ Lasts: [n:@bleedlasts s]
+ Again after: at once
+ From: skills
= Each stack: [n:@bleed damage/sec].
= At most [n:@bleedmost] stacks.
= A new stack restarts the time of all.
= Defense and [less:less damage taken] do not lower it.
- [cleanse:Cleanse].
! Nothing special

## Silence | taunt
^ mark:Silence
+ Lasts: [n:@silencetime s]
+ Again after: at once
+ From: skills
= Unable to use the skill or the [ultimate:ultimate].
= Basic attacks and movement go on.
- [cleanse:Cleanse].
! Nothing special

## Defense break | guard
^ mark:Break
+ Lasts: [n:@breaktime s]
+ Again after: at once
+ From: skills
= [n:-@breakcut%] defense, so hits deal more damage.
= A new one restarts the time and does not add up.
- [cleanse:Cleanse].
! Nothing special
```

The entry Cleanse there takes the same list as the explanation above. A line in Assassin, special case for a hero, is not needed: her page tells what she does.

## Playground lines, for `playground.txt`

```
Lielle | Like Water | Evade a hit, then attack and move faster for a while.
Lielle | Silent Current | Dash behind the target, hit a weak point and silence it.
Lielle | Broken Trust | Use up three bleed stacks for a hit that breaks defense.
Lielle | Parting Smile | Appear beside the weakest enemy and make it bleed.
Lielle | Gathering Tide | Each hit that is not critical makes the next one stronger.
Lielle | Attack 1 | Thrust twice with her rapier.
Lielle | Attack 2 | Slash, then thrust with her rapier.
Everyone | Bleed | Take bleed damage every second.
Everyone | Silence | Stand unable to use the skill or the ultimate.
Everyone | Defense break | Lose half of the defense for a while.
```

Name panel: "Slips behind an enemy, makes it bleed, then breaks its defense." Class line under her name: Water assassin.

## What the rules leave open, and how the texts read it

The texts above say the left side. If the code does the other thing, tell the UI writer.

1. **"Every second attack" is every second basic hit,** the way Lin's burn counts, not every second pair of hits.
2. **Passive 2 answers a basic hit only,** not the skill or the ultimate: the rules speak of "her attack range".
3. **The dash of the skill is an evade,** so Like Water starts when a hit was evaded in it. The owner's word is "evade all attack when dash".
4. **Cleanse also takes off the defense break.** It takes off every other bad state, and an exception would need a sentence of its own.
5. **"At most 5" is hardly ever seen:** her own basic hit uses the stacks up at 3. So no skill text names the 5, only the help.
