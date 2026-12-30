# Whom to fight: threat, search range, target rules

Owner: fight team lead. Keep the owner's words below unchanged. Write how the game does it under them. Speeds, locks and combat state: `MOVEMENT.md`.

## The owner's words (28 December 2026)

> Add
>  ranger wil target assasin first then weakest in range
> Mage will target warrior first then closist in raneg
> In troduce search range. Which bigger than hero range they use to find target
>
> In addrion to above, add threat system . Higher threat = more likely to being targeted set threat score by 1000 2000 or by 100 200 so if a char raise threat they get prio more than same in class
>
> Knight should have highest threat. Also knight by pass any personal target rule
>
> Assassin chóoing target will not affexted by knight threat
>
> Uwhen in locked combat, the highest thret will be focused

> That some base. Uhm u work on that and implement so it fill any gap

Second part:

> Knight threat set to 8k
> Assassin only bypass knight threat when choosing target. Assasin search range = infinite.
>
> 1 csn only search target from out of combat stat
> 1 will dash to chosen target when in that go from out of combat -> in combat locking only for warrior and assassin
>
> Warrior can break combat lock when an assasin is dashing in their search range

Third part:

> If knight in search range they get prio dash by warrior

## How the game does it

Code: `Assets/Game/Targets.cs`, the one place that chooses, for heroes and enemies. `Hero.Pick` and `Foe.Pick` only call it. Dashes: `Ranked.cs`, `Locks.cs`.

### Threat and search range (two columns of `Stats` in `Kit.cs`)

| class | threat | search range |
|---|---|---|
| knight | 8000 | 6 m |
| warrior | 4000 | 6 m |
| assassin | 3000 | no limit |
| ranger | 2000 | 8 m |
| supporter | 2000 | 8 m |
| mage | 1000 | 11 m |
| healer | 1000 | 11 m |

- Giants and plain enemies count by their class.
- **Raised threat:** `Raise(amount, seconds)`. Several add up, together at most 900. Each ends by itself; death and the end of the round end all. No skill raises threat yet; the playground move `Threaten` shows it.
- Raised threat puts a fighter before others of the same class, never before a higher class.

### When a fighter searches

Only out of combat. A dash that has begun keeps its target until it ends.

In combat:
- **Locked:** the highest threat in the group (then the nearest, the present one is kept if the other is not .8 m nearer). Nothing from outside the group, also no knight.
- **Ranged or support, not locked, an enemy in attack range:** keeps its target, as long as that is inside the search range and can be fought.

A target that dies, with nobody else in the group, ends the combat: the fighter searches in the same picture.

### Whom a searching fighter takes: the first line that fits

1. The opponent of a duel (4 s after a stopped dash).
2. A knight inside the search range. It comes before every rule of a class. Not for the assassin.
3. The rule of the class:

| class | rule |
|---|---|
| warrior | whoever is on a ranged ally; then the nearest, where an assassin within 4.5 m counts as 3 m nearer than it is |
| knight, healer, supporter | the nearest |
| ranger | assassins first, then the least health |
| mage | warriors first, then the nearest |
| assassin | long range first, then med range, then hand to hand; among them the least health. A knight only when nobody else is left |

One exception, for enemies only in effect: while both sisters of Evamor stand, whoever strikes from afar, and every assassin, takes Mor first (`Line` in `Targets.cs`). It is meant to let Mor fall first more often, so that the player sees the angel; how much it helps stands in `Design/EVAMOR.md`, "Measured".

4. Nobody inside the search range: the nearest enemy.

- Equal: higher threat, then the nearest. The present target is kept unless another one is clearly better: .8 m nearer, or 15 health weaker.
- Of equal ones, a team spreads out: somebody who is after this fighter seems a little nearer, somebody already taken a little farther.
- **Room:** two who fight hand to hand stand at a target, besides the one it fights. A third one takes the next target of the same order; only when there is none it waits.
- Just driven off from somebody (3 s): not that one again, while others are there.
- Left out: whoever is outside of the court on the way in, and Lin in the leap of Dragon Flame.
- A choice is made every half second or so. At once: the target dies or leaves the search range, a knight comes into it, a lock begins.
- Orders of the player and of the playground go before everything.

A knight goes to whomever it has chosen, however far back that one stands. Until 30 December 2026 it did not follow further than 2.3 m beyond the middle and walked up and down its own front instead, so it often stood there without attacking anybody (owner: "Fix tank movement leav them not targeting enemy"). Among enemies who are equally near, it still prefers one near the front.

### Dashes into a lock

Warrior and assassin only. Each time they go from out of combat into the lock, with no waiting time. A lock that breaks and is back within 1 s is the same fight: no new dash.

- Closer than 2.4 m: no dash.
- **Warrior:** once the target is inside 6 m. Lin flies her knee up to 4.2 m; from farther she runs in low first and takes off for the knee 3 m away. Enemies: only warriors with the class sign.
- **Assassin:** whatever the distance.
- While somebody dashes, its target is the goal of the dash, also in the dash it opens a fight with.

### A warrior against a dash

An assassin dashes inside a warrior's search range and he can be in its way in time: he leaves his lock, his duel or his blow (not a counter or an ultimate), stops it, and both are locked with each other. Of several warriors only the one who is there first goes; equal: one who is not locked. If he fails, nobody replaces him in that dash. It is a reaction, not a choice of target.

### Checks

- `bash Tools/sim/run.sh aims check`: set scenes, each class, free and locked, with and without a knight (`AimCheck.cs`).
- `locks` in the simulator and `touch` in Unity: lines that begin with "aims:" and "locks:" (`LockCheck.cs`).
- Those lines leave out the moments in which another check has its hands on the fight: the demo playground, and 2 s after a check has put somebody somewhere or set somebody's health. A dash of an assassin counts as right when it was right at any moment of the last 0.7 s, for the choice is made every half second. A WRONG line says who it was, how it stood and whom it had before.
- `bash Tools/sim/run.sh aims 8 300 mixed`: target changes a minute, dashes a minute, critical first hits.
