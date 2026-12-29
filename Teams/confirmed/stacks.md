# Attack and defense in stacks

Owner, 29 December 2026, word for word:

> update core mechanic
> attack, reduce, increase defense now won't buff hold value but instead give a stack of x
> example: old -> buff resitance + 50% defense -> buff 50xdefense stack. each stack 1%

## The rule

- A skill no longer gives "+50 % defense". It gives 50 defense stacks, and each stack is worth 1 %.
- This holds for more attack, more defense and less defense.

## Filled in by the coordinator, open to the owner's change

1. **What one stack does.** Attack up: 1 % more damage dealt. Defense up: 1 % less damage taken. Defense down: 1 % more damage taken. It counts on the damage itself and not on the defense number of the class, because mage and healer have none and would get nothing from it. The defense of the class works as before and is counted first.
2. **Weaken is the fourth of the kind:** attack down, 1 % less damage dealt for each stack. Celestia's Gentle Flame gives 15.
3. **Up and down cancel out:** 50 defense up and 20 defense down are 30 up. The signs show what is left.
4. **Different skills add up. The same skill of the same hero renews its own stacks** and their time, it does not pile up. A skill that is meant to pile up says so (Rising Flame).
5. **Time:** each portion keeps its own time and leaves as a whole when it ends.
6. **Limits:** attack up 100, attack down 50, defense up 60, defense down 60. Nobody becomes invulnerable through stacks.
7. **Cleanse** removes all attack down and defense down. Nothing removes good stacks yet.
8. **What it does not touch:** burn, bleed, poison, barrier, evade, block, attack speed, critical hits, base stats.
9. **Sign:** one icon each with the number of stacks on it, as for burn.

## Today's skills in the new form (starting values, the simulator decides)

| Skill | Today | New |
|---|---|---|
| Lin, Rising Flame | +4 % damage for each of up to 12 hits | 4 attack stacks a hit, up to 48; attack speed as today |
| Celestia, Gentle Flame | -15 % damage dealt | 15 attack down |
| Lielle, defense break | half of the defense, nearly nothing on most enemies | 30 defense down |
| Interrupted heavy attack | takes 50 % more damage | 50 defense down |
| Evamor, skill together | 15 to 30 % for the team | 15 to 30 stacks of defense or attack |
| Every other bonus on damage dealt or taken | percent | the same number as stacks |

**When:** with Lielle in 1.26, on its own branch after `claude/next-125`. 1.24 and 1.25 stay as they are.
