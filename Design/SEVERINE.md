# Severine, the tank with the katana: her kit

Fight lead, 30 December 2026. The brief is `Teams/confirmed/katana-tank.md`. The owner's words are "cook a hero . tank. block convert to parried. remove uniqe tag on twin parri"; everything else on this page is our own idea and can change when the owner has seen it. Rules: `Assets/Game/HeroBlade.cs`. Her name is Story's and stands in the code exactly as **Severine**. **The names of the skills are working names**: the UI writer names them and writes the texts. The texts in `Kit.cs` are drafts.

She is the first **knight**: 190 health, high defense, low attack, the slow walk and the targets of the class. **She answers**: she turns blows aside and cuts back, and what she has turned aside becomes one great cut. By her story she never strikes first, but in a fight she attacks on her own like everybody, so no text may say that she only attacks after a parry.

She is not offered to the player yet (`Amounts.Severine` is false). It becomes true when her body is in the game. The old draft of the knight (Guard Breaker, Fire Dome, Challenge, Dragon Wall), which no player ever saw, is gone; it is in Git.

## The parry

- Where the class blocks, she parries: the same chance (25 %), only from the front, no damage, against shots too.
- **After a parry of a blow by hand** she cuts back at once: 12 damage to everybody within 2.2 m in front of her and 1 defense stack less for 4 s. The one who struck also gets a mini stun. A parried shot has no cut back.
- The class passive counts after a parry: 2 defense stacks for 4 s.
- Eva keeps her own parry (Turned Blade) as it is; parry is no longer something only she has.

## The two basic attacks

Three cuts each, one of the two by chance, with the beats of the warriors at the slower pace and the lower attack of the knight.

| | 1 | 2 | 3, the heavy one |
|---|---|---|---|
| Attack 1 | cut from the right | cut from the left | cut from above |
| Attack 2 | cut from the left | cut from above | thrust |

The dash into a new target and the end of a longer run are a leap with the blade.

## Passives, skill and ultimate

| Working name | What it does |
|---|---|
| Answer in Kind, passive 1 | The parry and the cut back, as above. |
| Come Closer, skill, every 10 s | Enemies within 4.5 m fight only her for 4 s, and in this time she has 45 % more chance to parry. It comes by itself when two enemies, or all that are left, are that near. She cannot be hurt while she takes the stance (0.35 s). |
| Third Lesson, passive 2 | After every 3 parries her next basic attack is a drawn cut: 55 damage, lowered by the low attack of the class, to everybody up to 3.2 m in front of her, and they are knocked down. |
| Clean Cut, ultimate, 50 s | She sheathes the blade and draws it once through a line 8 m long and 2.6 m wide: 55 damage and a stun of 1.5 s. Every hero gets a barrier of 25 % of their own full health for 5 s. She cannot be hurt until the end (about 1.2 s). It breaks off a crushing blow, as every ultimate. |
| Class passive | Steady Shield, the same as of Eva's true form with the spear: 3 defense stacks for 4 s after a block or parry. |

## For Motion and VFX: the moments

What is no blow is told by `Hero.Acts(name, seconds)`: `Act`, `ActFor` (seconds until it happens), `ActAt` (the place), `ActOn` (the enemy).

| Name | When | Seconds |
|---|---|---|
| `parry` | she turns a blow or a shot aside | 0.12 until the cut back |
| `riposte` | the cut back | 0.08 |
| `stance` | she takes the stance and calls them | 0.35; then `Hero.Stancing` is true for 4 s |
| `sheathe` | the blade goes into the scabbard, everything holds its breath | 0.60 |
| `sever` | the cut through the line, to `ActAt` | 0.10, then 0.45 to stand up |

- `Hero.Resolve` counts the gathered parries, 0 to 3. At 3 the blade could show it.
- The basic cuts stand in `Hero.cs` (`Cuts1`, `Cuts2`), the drawn cut in `HeroBlade.cs` (`Drawn_Cut`). They carry recorded moves of the common body until Motion gives them poses of her own (`Strike.pose`).

## For the interface

- `Job.Knight` is she. Signs beside her: `Hero.Resolve` (0 to 3) and `Hero.StanceLeft` (seconds of the skill that are left).

## Checked

`bash Tools/sim/run.sh parry 3`: every rule above in three fights. Fights without a knight are the same, blow for blow, as before her. Her strength: see `Teams/fight.md`.
