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

## In the code

Her five texts stand in `Kit.cs` and the three words in `Glossary.cs`, written against the fight lead's rules (`HeroLielle.cs`, `Wounds.cs`, `a7e5c309`). Change them there from now on.

**Only once a player can play her:** the lines below for the help and the playground, and the longer explanations of Cleanse, Critical hit and Less damage taken. Until then no player can meet bleed, silence or defense break, and what the game does not have is not written.

## New explained words, for `Glossary.cs`

The marks are `bleed`, `silence` and `rend` (defense break).

- `cleanse` becomes: "Remove [burn:burn], [bleed:bleed], [stun:stun], [silence:silence], [weaken:weaken] and [rend:defense break]."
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
= Each stack: [n:@bleedhurts damage/sec].
= At most [n:@bleedmost] stacks.
= A new stack restarts the time of all.
= Defense and [less:less damage taken] do not lower it.
- [cleanse:Cleanse].
! Nothing special

## Silence | taunt
^ mark:Silence
+ Lasts: [n:@silencelasts s]
+ Again after: at once
+ From: skills
= Unable to use the skill or the [ultimate:ultimate].
= Basic attacks and movement go on.
= Melee enemies also cannot throw.
- [cleanse:Cleanse].
! Nothing special

## Defense break | guard
^ mark:Break
+ Lasts: [n:@breaklasts s]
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
Lielle | Broken Trust | Use up all bleed for a critical hit that breaks defense.
Lielle | Parting Smile | Appear behind the weakest enemy and make it bleed.
Lielle | Gathering Tide | Each hit that is not critical makes the next one stronger.
Lielle | Attack 1 | Thrust twice with her rapier.
Lielle | Attack 2 | Slash, then thrust with her rapier.
Everyone | Bleed | Take bleed damage every second.
Everyone | Silence | Stand unable to use the skill or the ultimate.
Everyone | Defense break | Lose half of the defense for a while.
```

Name panel: "Slips behind an enemy, makes it bleed, then breaks its defense." Class line under her name: Water assassin.

## How the code decided the open points

1. Every second basic hit adds a bleed.
2. Any hit of hers on 3 or more stacks uses up all of them, the skill and the ultimate too. The text says "on a hit".
3. In the dash of the skill she is invulnerable; that is no evade and does not start Like Water. The text says "invulnerable".
4. Cleanse also takes off bleed, silence and defense break.
5. Her skill reaches 6 m, her ultimate the whole field.
6. Silence also stops the stars that melee enemies throw; throwers go on. The explanation says so.
