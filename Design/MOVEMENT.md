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

Code: `Assets/Game/Locks.cs` (speeds, lock, combat state, targets, both dashes), asked by `Hero.cs` and `Foe.cs`. The same rules for heroes and enemies. All numbers below are first choices of the fight team and may be tuned.

### Speeds (`Pace`), metres a second

| step | speed | who uses it now |
|---|---|---|
| walk low | 1.1 | nobody yet |
| walk medium | 1.7 | support in combat |
| walk fast | 2.2 | support out of combat |
| run low | 3.6 | warrior in combat |
| run medium | 5 | warrior out of combat; assassin in combat (our choice, the words do not say) |
| run fast | 6.6 | assassin out of combat |
| dash | 10 | warrior, assassin |
| teleport | 40 | nobody yet |

Up to 2.2 it is a real walk (new in `Runner.cs`): one foot is always on the floor. Until now support had only a soft run. A push of a neighbour does not make a walk faster.

### Lock

- A melee fighter **locks** its opponent when it is within 2.4 m of it, and holds the lock until the opponent is dead, it takes another one, or the way between them is over 3.2 m. A short or a real stun does not end a lock.
- Many can lock one. Everybody who locks a fighter, and the one it locks itself, is its **group**.
- A ranged or support fighter forced into melee (the old rule `Close`) counts as locked.
- A dash is no lock; the lock begins where it ends.

### Combat state

- Melee: in combat while it locks somebody or is locked. Otherwise out of combat.
- Ranged and support: in combat while an enemy stands within their attack range, or while locked.

### Whom to fight: one target

The first line that fits counts.

- **Warrior:** 1. the opponent of a duel. 2. whoever is on a ranged ally (only out of a duel). 3. locked: one of its group, assassins first, then the nearest, the present one is kept if the difference is small. 4. free: the nearest as before; an assassin within 4.5 m counts as 3 m nearer.
- **Assassin:** 1. the opponent of a duel (a warrior who stopped it). 2. locked: one of its group, ranged first, then the weakest. 3. free: the ranged or support enemy with the least health. 4. none of them left: as before.
- **Support:** as before.

### Dashes

- **Warrior, to a new target:** out of combat, target 2.4 to 4.2 m away, not again for 4 s. Heroes: Lin's flying knee (owner, 27 December 2026). Enemies: only real warriors (with the class sign), not the plain ones, or every enemy would dash.
- **Warrior, against an assassin's dash:** a dash that comes within 4.5 m is always answered, also out of a duel, a fight or the wind-up of a basic blow, if he can get in the way in time; only a counter and an ultimate are not left for it. The assassin gets a short stun (0.35 s), is pushed back 0.8 to 1.1 m, and both must fight each other for 4 s. Farther off (up to 6.5 m) a free warrior sees 65 % of the dashes, as before.
- **Assassin:** free, out of combat and target farther than 2.4 m: it dashes to it, at the start of a round at once, later not again for 5 s; in between it runs fast. Nothing hits it on the way, only a warrior stops it.
- **Assassin at a ranged or support enemy:** short stun (0.35 s), then round the target to its back, then a blow at once; the first hit within 2 s is critical.

### Where this meets older rules

| older rule | now |
|---|---|
| assassins dash to the last column, only once a round | to the ranged enemy with the least health, whatever the column, again after 5 s |
| a stopped dash stuns for 1.5 s ("every stun lasts 1.5 s") | short stun and push back |
| a far blow is a run first | stays; for a new target within 4.2 m a flying knee is the dash |
| support ran softly, the healer hurried when hunted | support only walks, slower in combat than out of it |
| warrior leaves a duel for nothing | an assassin's dash within 4.5 m comes first |
| a counter to a shot needs reach; nobody slides when pushed | unchanged, no conflict |

### Checks

`LockCheck.cs`: beside all other checks of `touch` (lines that begin with "locks:") and `bash Tools/sim/run.sh locks 4 120 mixed`. It watches the whole fight and measures: speed of each of the three roles in and out of combat; whom a free assassin chooses; how dashes end; short stun, way to the back and critical hit; what a stopped dash does; that a locked fighter fights somebody of its group.

## One set of movement animations for everybody

The owner's words (27 December 2026):

> movement animation shared same for all all character . animation fall into defined type I mention some special charac with diff animation will be defined as we developing the game, if not mention then use common

One animation for each movement type, used by heroes and enemies alike. A hero gets an own one only where the owner names it.

| type | common animation | own ones |
|---|---|---|
| walk (low, medium, fast) | one walk made in code (`Runner.cs`), steps follow the speed | none |
| run (low, medium, fast) | one run from the recording, adjusted in code, steps follow the speed | Lin: head down |
| dash | one low run in key poses (`Low_` in `Ranked.cs`); on the way round to a back the feet run | Lin: flying knee (to a new target) and, to a blow out of reach, crouch, low run and braking step (`HeroRush.cs`) |
| teleport | none yet: nobody has this speed | none |

Lin's way to a blow uses the same low run as the common dash. The common dash is not yet seen in the running game.
