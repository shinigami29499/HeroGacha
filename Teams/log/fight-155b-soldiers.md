# Fight 155b: the golden soldiers of Spear in the Ground (worker log)

Branch `claude/fight-155b-soldiers`, made from `claude/fight-155b` (567e5662). Built by a worker for the Fight lead. The bodies of the golden soldiers are now in the game (so far only seen in the simulator): Anselm's ultimate calls them onto the court, they fight for the heroes, enemies can hurt them and bring them down, and the next use of the ultimate raises them again.

## What was built

**`Assets/Game/Follower.cs` (new): `class Follower : Ranked`, the allied unit.**
- It stands on the heroes' flank (`Flank` -1), so the existing target rules (`Targets.cs`) already work for it: it chooses among the enemies like a hero does, and no hero ever chooses it as an enemy. It is not a `Hero`, not in `Hero.Team`: no HUD block, no place, no save, no limit of seven. It is in `Fighter.All`, so bodies keep apart, and shots and blows can meet it.
- Its body is the golden enemy's body of the same rank (owner: "Golden soldier can take golden armies bodies for now"): sword goldguard, spear goldspear, mage goldmage, captain goldcaptain. `Arena.Guise(post)` hands out the prefab (same fallbacks as for an enemy: the silver body, then the dark one). `Follower.Call` instantiates that prefab, takes its `MoveSet`, destroys the `Foe` component (so nothing of the enemy's mind or counters runs) and adds `Follower` to the same object; it is set up while the object is still switched off, then switched on. Because nothing else of the prefab is used, no Editor code or new prefab is needed.
- Class for the rules: sword Knight (like the shield soldier enemies, so enemies go for the swords first), spear and captain Warrior, mage Ranger (far, shoots). Blows: the same four blows as the plain enemy row, with our own damage. The spear strikes from farther (2.7 m, a sword 2.2 m). The mage keeps away to 5.5 m like an enemy who throws (`Retreat`), shoots a bolt (1.6 to 7 m) and strikes weakly by hand when somebody holds him in close combat. Plain walk, attack, hit and fall poses come from the recorded `MoveSet`, as for the enemy soldiers.
- Health = the soldier's share (`Hero.Soldier_`) of a knight's 215 times the captain's `Grown`. One blow = `Stats.MiddleBlow` times the knight's `Kit.blow` times the soldier's attack share times `Grown`; a pause between blows is the knight's interval, plus or minus a fifth. Outside the fight and with nobody to fight he goes to his place in front of the captain (five to a rank, ranks one behind the other, the captain of the company behind the captain of the heroes). He appears in half a second, with a `Help` ring on the floor as the call-in sign (no new art).
- He falls with the recorded fall, lies 2.6 s, then the body is gone. When the fight is decided (`Arena.Over` not 0, a win or a loss) the soldiers stand 2.2 s with the winners, then they are gone. A scene restart removes them like everything else. A new fight begins with an empty company, because the heroes are new objects (`Hero.Company`, `planted`).

**`Hero` (HeroCaptain.cs).** `SoldierBodies` is now true. `Plants_Spear` puts a body on the court for each soldier the use adds (first use 3, second 5, third 10, the same bands as before); the use after the third raises up to three fallen soldiers, highest rank first, each in a new body with full health. `Company[i].alive` follows the body: a soldier who falls in the fight calls `Fell_(slot, body)`; `Fall_(i)` (for the checks) brings the body down too, so both ways keep the company in step. New list `Troop` (the bodies, by the same number as `Company`). The buff of the ultimate (defense and attack stacks) also goes to every standing soldier. The captain's barrier (`Cover_`) does not. The texts are untouched.

**Enemies can hurt soldiers.** Nothing changes for an enemy as long as no soldier stands on the court (all checks below are identical).
- Melee: `Fighter.Land` and `Nearest` used `GetType() == GetType()` to skip the own side; now `Mates_()` (same type or same flank). So a hero's blow never hurts a soldier, and an enemy's arc hits a soldier like a hero. Bodies keep apart as friends (`Apart`), domes of a hero do not push soldiers (`Ousted`, `Outside`, `WayOut`).
- Choosing: `Ranked.Picks_(r)` (new, default true; used in `Targets.cs` `Open_`) lets an enemy leave soldiers out of its choice. `Foe` says yes for plain enemies only. A plain enemy that chooses a soldier fights him in `Foe.Assail_` (walk up, the next blow of its row); `Foe.pal` holds the soldier, `prey` is then null, `Against` is the soldier. `Swing` takes a `Fighter` now.
- Shots and areas: the thrown star (`Foe.Fly`) hits a soldier who stands in its way; the flask, arrow and sun of the golden and silver archers and mages (`FoeAfar.Falls`) hurt the soldiers in the area; the mini bosses' sweep, plain blow and charge (`FoeMini`) hurt the soldiers in the area (`Meet` takes a `Fighter`).
- Hero side: `Hud.Bars` paints a soldier's bar green (it shows only when he is hurt). `Cues.Of` gives a soldier's blow the steel sound. `Autopilot` and `LockCheck` skip soldiers (they cast every non-hero to a foe).

**Not widened (enemies that stay hero-only).** Giants, the mini bosses' own choosing (their area blows hurt soldiers, but they do not walk after them), throwers (`Thrower`, they do not choose a soldier, but their stars hit one in the line), every soldier in the squads of the Bright Guard and the golden guard (`post` not None: their line, wall, volley and captain's sign work only against the heroes; a spear strike in the arc does hit a soldier), dummies of the playground, and the crushing blow (`Crush.cs`, `Crushed_` is a hero rule). Assassins do choose soldiers (they dash by the same rules), but a dash toward a soldier has no hero-only extras.

## Numbers that are ours
Class of each rank (above), reach 2.2 / 2.7 m, mage reach 5.5 m and shooting range 1.6 to 7 m, pause = knight interval, damage as above, 2.6 s lying, 2.2 s with the winners, place in front of the captain, the buff reaching the soldiers, the soldiers counted as `Defence.Foe` (the mage `FoeAfar`) for stun and flinch. The health shares and attack shares are the ones already decided (`Hero.Soldier_`).

## Files
New: `Assets/Game/Follower.cs`. Changed: `Hero` (`HeroCaptain.cs`), `Fighter.cs` (`Mates_`, five `GetType` checks), `Ranked.cs` (`Camp`, `Picks_`), `Targets.cs`, `Foe.cs`, `FoeAfar.cs`, `FoeMini.cs`, `Arena.cs` (`Guise`), `Cues.cs`, `Hud.cs`, `Autopilot.cs`, `LockCheck.cs`. Simulator: `Tools/sim/Captain.cs` (new rules), `Unity.cs` (`DestroyImmediate`), `sim.csproj` (`Follower.cs`), `Main.cs` (`SOLDIERS=0` puts back the counted company without bodies), `Crush.cs` (`fights` prints a line about Anselm's soldiers when he planted the spear).

## Checks
Before = the branch as given (567e5662), after = this branch; same simulator, same seeds.

| check | before | after |
|---|---|---|
| `compile.sh` | compiles | compiles, editor code compiles |
| `captain 4` | ok | ok, plus the new lines below |
| `parry 4` | ok | identical output |
| `progress` | all ok | all ok (only the random gacha draws differ) |
| `places 4` | ok | identical output |
| `priest 1` | ok | identical output |
| `cues` | all ok | identical output |
| `stars 6` | 1 WRONG (dark star) | identical, 1 WRONG |
| `oath` | 1 WRONG (Reinhart's counter) | identical, 1 WRONG |
| `locks 6 150 mixed` | 1 WRONG line | identical output |
| `attacks 4` | 0 WRONG | 0 WRONG |
| `attacks 16` | (0 WRONG on the lead's run) | 0 WRONG |

New lines of `captain` (all ok): the first use puts three bodies on the court (team still 3), the second five, the third ten with one captain and the rank of every body as in the company; health is the share of a knight's (sword 64.5, spear 47.3, mage 34.4, captain 129.0 at level 1); in a 40 s fight the soldiers hit enemies by hand and the mages from afar (125 hits, 74 blows, 43 shots); enemies hit soldiers and ten fell (53 hits); no hero blow on a soldier and no soldier blow on a hero; `Company` is in step with the bodies; the fourth use brings back exactly three, the highest rank first, with full health. The old lines of `captain` are unchanged.

A whole fight batch, AUTO, team Captain, Warrior, Healer, Mage, Assassin, endless, level 5, 16 fights: with bodies round 9.2 (6 to 11), without (`SOLDIERS=0`) round 9.4 (7 to 11): no clear change, as expected. With bodies: 36 spears planted, 104 soldiers called, 12 raised again, 424 blows, 187 shots, 116 fell.

## Known gaps
- Nothing here has been seen in Unity. The one step that only Unity can show: `Follower.Call` swaps the component of the golden enemy prefab (`Instantiate`, `DestroyImmediate(Foe)`, `AddComponent<Follower>()`, `SetActive(true)`). If the prefab carries something else that needs `Foe`, the soldier stays out (null body) and the counted company still works as before.
- Poses: the golden line's own shield stance, spear thrust and sword cuts live in `Soldiers.cs` and the `Foe` partials and are not shared; a soldier of the captain uses the recorded moves and the guard stance, only the weapon hold (`poser.Hold`) is copied. If the owner wants the line's poses, the look code of `Foe` has to move into a base class.
- The call-in is a ring on the floor and a half second of taking shape; fading out uses the plain `gone` dissolve, without the teal embers of the enemies (`Fx.Fade` is not called).
- Soldiers are not in the team: Celestia and Tansy do not heal or buff them, the captain's barrier does not cover them, they have no block in the HUD.
- Enemies fight them without the ring and spread of play that they use against heroes (`Assail_` is plain), so a crowd of enemies may stack up on one soldier.
- The "not widened" list above.
