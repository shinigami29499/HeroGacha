# Fight team

Written by the Fight team lead only (rules: "Teams" and "Write it down as you go" in WORKING.md). Branch `claude/rules-30db51`, session local_7b4b30c7-db77-4216-b75e-dca98d03b760. Last change: 27 December 2026.

## Next step

1. The main session tests this branch live. What to look at stands below.
2. Fire Dome rule (below): not begun. A worker is proposed to the owner as a card (the app starts none from a message of another session).

## Open: Fire Dome

The owner, 27 December 2026: "lin fire dom now no longer aaply damage when time run out".

- Time over: no punch, no damage, no burn, no push, no stun. The dome closes with a short soft fade of its plates, no strike pose, and Lin fights on at once.
- Broken by hits: stays, a blast of fire with 2 burn stacks on all near.
- Unchanged: barrier, stun of whoever strikes the dome, pushing enemies out at the start, returned shots, healing, no passive counter from blows it caught.
- Where: `HeroCounter.cs`: `Falls` sets `due`, `Repays` answers in the next picture (`Answer()` with `repay`); `Bursts` is the blast and stays. Then unused: `DomeLeast`, `DomeMost`, `repay`, the last argument of `Fx.Fan`. `Punch`, `Crescent`, `Blast` stay, the counter after a block uses them. `BarrierSpent` stays, `Fx.cs` draws the plates with it. `Falls` also sets `Safe` until the next picture: when the time is over nothing may leave her untouchable or in the guard pose. `Fx.cs` line 835: `Spin` announces the punch in the last moments and has to go. `Glossary.cs` reads `DomeLeast` and `DomeMost` by name ("domeleast", "domemost"), `Celeste.cs`/`Kit.cs` texts and `WordCheck.cs` name them: agree with the Interface team lead (local_1f35bd18-1559-4f19-982d-59e2e6f09ce3), who owns the texts.
- Checks: `LinCheck.cs` "barrier of the dome, nothing caught" and "half caught" expect 0 punches, 0 hits, 0 damage; "broken" as before. Also look at `DomeCheck.cs`, `RowCheck.cs` and `Autopilot.cs` ("marks").
- Rounds before (this branch, `run.sh lin 8 400` and `run.sh mixed 8 400`, key-pose run): five Lins 13.00, mixed team 10.63. Measure after. Change no other number to make up for it.

## Done, waiting for the test in Unity

Joined here: Lin's run and rules, Celeste's rules (`fdd5741`), texts and patch notes (`c78d3bf`), ground markers (`34e3757`), free camera (`2aef9f7`), `main` with the interface. The game code compiles outside Unity.

To look at in the running game:
- Build log: `run: ok, from the recording`. Lin runs like the recording, head upright, feet do not slide.
- A far blow: crouch, low run, braking step, hit. No jump from one place to another.
- Dragon Flame: enemies are lifted, whirl and fall; the marker on the ground covers pull and slam.
- Drag the screen beside the stick: the view moves and comes back 2.5 s after letting go. The stick's area is smaller now (26 % by 55 % of the screen).
- Celeste: petals of light as barrier, Weaken on enemies her bolts hit, Sanctuary soon after an enemy is near.
- `touch` has a new part, "camera drag". The simulator cannot run it.

## Open questions

- `touch` on `26fde05`: a Knight stood with his feet 40.8 cm off, not found in the simulator (0.0 cm in 7 runs). The check now takes a warrior and writes down name and pose.
- The same log: an enemy's foot slid 3.9 cm. The simulator shows at most 2.5 cm before and 1.6 cm with the new run (limit 3).
- `Celeste.Staff` is off. Switch it on only with her new model and the owner's yes. Balance with it is not measured.
- When Lin evades on her way to a blow, the way takes about 0.95 s instead of 0.55 s. Left like that.
- Two Sanctuary lines of `holy` are WRONG now and then in the simulator, also without the joined work.

## Tried and failed

- The editor keeps static values between plays. After the hung test `Arena.Mixed` stayed true, and most of the 14 WRONG came from the mixed team. `Autopilot.cs` and `Ghosts.cs` now clear theirs; others may remain, so compile or restart after a hung test.
- Many game files hold several statements in one line: a `//` in the middle switches off the rest. It happened four times and nothing warns of it. Run `Tools/comments.py` before every commit. In `1216751` it had taken the height from all leaps (Flying Knee, Dragon Flame); cured afterwards.

## Tools

`Tools/sim` (the fight without Unity, see its README), `Tools/compile.sh`. No program is running.
