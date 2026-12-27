- **Task:** "each model should have . 2 basic attack animation. which both should share same keyfram timmer (like lin for now) each other skill should have 1 animation" (owner, 27 December 2026)
- **Status:** ready (research only), since 27 December 2026
- **Plan:**
  1. [x] Read the attack and skill code
  2. [x] Table and suggested order
- **Result:** this file. Read from the committed code of `claude/rules-30db51` (`270af2d`). Nothing run or played. The fight team's uncommitted edits there do not change the attack chains.
- **Next step:** design lead picks what to do first.

# Movement: one common set for all heroes

> "movement animation shared same for all all character . animation fall into defined type I mention some special charac with diff animation will be defined as we developing the game, if not mention then use common" (owner, 27 December 2026)

Types and speeds: `Design/MOVEMENT.md`, `Pace` (metres a second). Enemies and heroes use the same move list. Own animations only where the owner names them: **Lin's flying knee as her dash, Lin's head-down run.**

| Type | Speed | Who uses it now | Common animation today | Missing |
| --- | --- | --- | --- | --- |
| Walk low | 1.1 | nobody | one walk made in code (`Runner.cs`), steps follow the speed | nothing to animate; not seen at this speed |
| Walk medium | 1.7 | support in combat | same walk | nothing, if one walk for the three speeds is enough |
| Walk fast | 2.2 | support out of combat | same walk | same |
| Run low | 3.6 | warrior in combat | one run from the recording (`Lin Fast Run`), adjusted in code, steps follow the speed | nothing, if one run for the three speeds is enough |
| Run medium | 5 | warrior out of combat, assassin in combat | same run | same |
| Run fast | 6.6 | assassin out of combat | same run | same |
| Dash | 10 | warrior, assassin | **two different things:** the warrior's dash to a blow has own key poses (crouch, low run, brake; `HeroRush.cs`); the assassin's dash and the way behind a target only play the run | one common dash for all, from the `HeroRush.cs` poses (key poses in code) |
| Dash, Lin's own | | Lin | flying knee `hit7`, today only after a long run (also blow 3 of her punch chain) | use it as her dash (wish B, fight lead) |
| Teleport | 40 | nobody by this name; the assassin's ultimate jumps at once with an effect | **none** | one common vanish and arrive (key poses in code plus effect) |

- Own run of Lin: the head-down posture (commit `2c5c9ea`), on the common run. Not seen in Unity.
- Not a type in `MOVEMENT.md`, already common: feet that step in the stance (`Footwork.cs`).
- None of the missing ones needs a new recording.

# Attacks and skills of every hero

## How an animation is made today

- Every blow is our own key poses: `Blow` (coil, way, hit) in `Assets/Game/Poses.cs`. Its times are `windup`, `hold`, `recover` of a `Strike` in `Hero.cs`, `HolyHero.cs`, `HeroCounter.cs`. Hit = end of `windup`.
- A recording only lends the blow its name (`hit1`..`hit9`) and its place in the move list. A new animation needs no recording: a new pose in `Poses.cs`, named with `pose = "..."` on the `Strike`, like `slam` and `cast`.
- Still recordings: falling down, resting, Leap Back (`dodge`). Run of fighters: recording adjusted in code.
- **So every missing move below can be made with own key poses in code. None needs a new recording.**

Only Lin and Celestia are designed. Knight, Assassin, Mage, Ranger and Supporter are drafts (`Kit.cs`), "not in the game" until the owner designs them; they use Lin's body and moves.

## Basic attacks

Times in seconds: windup / hold / recover, at normal attack speed.

### Lin (also Knight and Assassin): two chains exist, not yet equal

| Blow | Punch chain (`Combo`) | times | dmg | Kick chain (`Kicks`) | times | dmg |
| --- | --- | --- | --- | --- | --- | --- |
| 1 | `hit1` lead straight | .16 / .06 / .24 | 7 | same | same | 7 |
| 2 | `hit9` step hook | .25 / .07 / .28 | 8 | same | same | 8 |
| 3 | `hit7` knee | .27 / .08 / .28 | 10 | `hit6` roundhouse | .24 / .10 / .36 | 11 |
| 4 | `hit8` uppercut | .27 / .08 / .30 | 10 | `hit4` side kick | .28 / .14 / .40 | 13 |
| 5 | `hit5` high kick | .32 / .20 / .46 | 20 | same | same | 20 |
| Sum | | 3.32 | 55 | | 3.56 | 59 |

- Missing: the same times and damage in blows 3 and 4, chain picked at random (today every second chain has kicks). Numbers only, no new pose. Already ordered from the fight lead (wish B in `Teams/fight.md`).
- "Same keyframes" also means the same `push`, `freeze`, `step`, `hop`, if interrupts must not change balance: they differ in blows 3 and 4 (`hit7` has a hop).
- The punch chain holds a knee and the high kick. If "punch chain" should be punches only, blows 3 and 5 need new punch poses.

### Those who fight from afar: one animation each

| Hero | Exists | times | Missing |
| --- | --- | --- | --- |
| Celestia, staff off (today) | shot `Shoot_` = `hit1`; in close combat `Hand` = `hit3` | .24 / .08 / .26 | a second shot pose with the same times |
| Celestia, staff on (`Celeste.Staff`) | `StaffShot` = `hit1`; `StaffPush` = `hit3` | .38 / .10 / .37 | a second shot pose with the same times |
| Mage (draft) | `Shoot_` | .24 / .08 / .26 | second shot pose |
| Ranger (draft) | `Shoot_` | .24 / .08 / .26 | second shot pose |
| Supporter (draft) | `Shoot_` | .24 / .08 / .26 | second shot pose |

`Hand` / `StaffPush` are not taken as the second basic attack: they are a weak blow used only when held in close combat, with other times.

Her staff poses for the fight body are on the design side (`claude/celeste-model-9471d5`); not read for this table.

## Skills

"Own" = an animation no other move uses.

### Lin

| Skill | Today | times | Missing |
| --- | --- | --- | --- |
| Rising Flame (passive) | the two basic chains | above | nothing |
| Fire Dome | held pose `Poses.Dome`, own | up to 1.5 s | nothing |
| Dome breaks: blast | effect only (`Bursts`) | instant | own burst pose, if it counts |
| Ember Step: evade | own keys in `HeroDodge.cs` | by the way taken | nothing |
| Ember Step: block | held pose `Poses.Cover`, own | short | nothing |
| Ember Step: punch after block | `hit2` | .26 / .12 / .22 | own pose, if "1 animation" means not reused |
| Ember Step: blow after evade | `hit1` (same as chain blow 1) | .20 / .16 / .24 | own pose |
| Dragon Flame | `slam` pose, leap in `Hero.cs` | 1.22 / .62 / .50 | own: today also Knight's Dragon Wall |
| Dash (not a skill) | flying knee `hit7`; short run to a blow, own keys in `HeroRush.cs` | .36 / .20 / .34 | knee is also chain blow 3; wish B makes it the dash |
| Last Ember (passive) | none | | nothing |

### Celestia

| Skill | Today | times | Missing |
| --- | --- | --- | --- |
| Third Light (passive) | the basic attack, with a beam | | nothing |
| Sanctuary | `cast` pose (`Lift`, staff: `StaffLift`) | .20 / .16 / .22 (staff .45 / .30 / .75) | own: shares `cast` with her ultimate |
| Unbroken Vow (passive trigger) | effect only | | own pose, if it counts (wish D: about 0.75 s for defensive triggers) |
| Return to Light | `cast` pose (`Raise_`) | .55 / .45 / .40 | own; wish D asks for 1 s longer channel |
| Gentle Flame (class passive) | none | | nothing |

### Drafts (later, after the owner's design)

| Hero | Skill | Today | Missing |
| --- | --- | --- | --- |
| Knight | Fire Dome | Lin's | nothing, if sharing is allowed |
| Knight | Dragon Wall | `slam`, .85 windup | own pose |
| Knight, Assassin, Mage, Ranger, Supporter | counter, giant fist (`FistBlow`) | `hit2` | own pose |
| Assassin | Vanish | Lin's evade | own, or keep |
| Assassin | Burning Hunt | chain blows, shortened | own pose |
| Mage | Fire Dome | Lin's | nothing, if sharing is allowed |
| Mage, Ranger, Supporter | ultimate | `cast` | own pose each |
| Ranger | Leap Back | recorded `dodge` | own keys possible |
| Supporter | War Song | **no animation at all** | new pose |

## Open points (my reading, not the owner's words)

1. "Each model": read as every hero. Today only two models exist.
2. Passives without an action need no animation.
3. "1 animation" per skill read as its own, not borrowed from a basic chain or another skill.

## Suggested order

1. Fight team: Lin's two chains equal in times, damage, push; flying knee as dash (wish B, ordered).
2. Celestia: second shot pose with equal times (staff version, since her model brings the staff).
3. Celestia: own poses for Sanctuary and Return to Light, together with wish D (timing).
4. Lin: own poses for the two counters and Dragon Flame.
5. Triggers without a pose (Unbroken Vow, dome burst), if the owner counts them.
6. Drafts: when the owner designs them.
7. Movement: common dash, then teleport when something uses it (fight team files).

Files: `Poses.cs`, `Hero.cs`, `HolyHero.cs`, `HeroCounter.cs` belong to the fight team.
