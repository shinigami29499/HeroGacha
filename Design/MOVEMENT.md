# Movement and locking: the role rules

Owner: fight team lead (from 27 December 2026; first written by the main session). Keep the owner's words below unchanged. Write how the game does it under them.

## The owner's words (27 December 2026)

> role movement update (hidden logic)
> overall:
> mele when fighting will put enemy in locked stated. 1 hero can be locked by many
> range when when in mele -> counted as in locked stated
>
> combat state is when targeting some some
> locked state can be  set on group of hero but target will only pick 1 prioritiez target in that group
>
> out of combat meaning not enemy in attack range
> for range should be enemy in attack range
> for mele should be no one in locked state with
>
> speed
> walk low
> walk med
> walk fast
> run low
> run med
> run fast
>
> dash (fast movement)
> teleport every where, close to instantl
>
>
> should have writen logic some where suitale
>
> support
> out of combat -> can walk fast
> in combat -> can walk med
>
> warrior
> out of combat -> can run med
> in combat -> can run low
> special: added low dash range. when locking a target -> dash to the enemy
> if assassin in range -> priority canceling dash . mini stun and knock back target. lock them in combat
>
>
> assassin:
> if no locked -> always priority weakes range hero first
> out of combat -> run fast
> on locking target -> dash until incombat
> on in contact with range hero. mini stun the target then qioclly move b2 and critical on first hit
>
> for now just do that

## How the main session reads it

"Hidden logic": nothing new on the screen; it is how fighters behave.

- **Lock:** a melee fighter who is fighting a target puts it in "locked". Many can lock one. A ranged fighter who is drawn into melee counts as locked. A lock can lie on a group, but each fighter picks one target of highest priority in it.
- **In combat:** the fighter is targeting someone. **Out of combat:** for a ranged fighter, no enemy in attack range; for a melee fighter, nobody is in a lock with them.
- **Speeds:** six steps (walk low, medium, fast; run low, medium, fast), then dash (a very fast movement) and teleport (anywhere, almost instantly).
- **Support:** walks fast out of combat, medium in combat. Never runs.
- **Warrior:** runs medium out of combat, low in combat. New: a short dash to a target when locking it. An assassin in range: the warrior puts cancelling its dash first, stuns it for a moment, knocks it back and locks it.
- **Assassin:** with no lock, goes for the weakest ranged enemy first. Runs fast out of combat. On locking a target, dashes until in combat. On reaching a ranged enemy: a short stun, then moves quickly behind them ("b2" read as "behind"), and the first hit is a critical.

"For now just do that": only the three roles named. The other roles stay as they are.

## How the game does it

(The fight team lead writes this: the numbers for each speed, the reach and priority rules, and the checks.)
