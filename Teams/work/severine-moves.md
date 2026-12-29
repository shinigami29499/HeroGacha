# Severine's moves

- **Task:** all moves of Severine, the tank with the katana: stance, walk, attacks, parry, skills, reactions, fall, victory. Coordinator, 30 December 2026: "After Isveig, Severine's moves are yours too: body at b5c9331c, brief `Teams/confirmed/katana-tank.md`; agree her setup line with the Fight lead." Owner's words: "cook a hero . tank. block convert to parried."
- **Held by:** Claude Motion lead, session of worktree `vigilant-pascal-ef5c18`, since 30 December 2026
- **Status:** steps 1 to 5 done and checked outside Unity; the film in Unity is queued (30 December, 05:40)
- **Plan:** below
- **Result:** commits `cf0c69f2`, `c872e803` and the ones after it on `claude/vigilant-pascal-ef5c18`
- **Next step:** step 6: `python -I .claude/scripts/heavy.py "motion lead: Severine" --need 8 -- bash Logs/turn/whole-sev.sh` (copy in `D:/AnimeArt/HeroGacha/work/motion`), then judge `Logs/turn/films/s1`, `s2`, `s3`

## What is there

- **Body:** `b5c9331c` on `claude/great-jepsen-5dbf3f`, `Assets/Severine`, no `.meta` files yet. Never the withdrawn export of `fc7eacc1`. Read without Unity from `D:/AnimeArt/HeroGacha/work/katana-tank/build13/severine/out` (same file, real pictures): `python Tools/sim/mesh.py <out>/Hero.fbx <out>/materials.txt Logs/bodies/severine.bin`.
- **Rules:** on the Fight branch `claude/lucid-chatelet-20cec9`: `Design/SEVERINE.md` (table "For Motion and VFX: the moments"), `HeroBlade.cs`, `Cuts1`/`Cuts2` in `Hero.cs`, check `parry`. The numbers there still move (balance); beats and names are what counts here.
- **Setup line:** on the same branch and ready: `Setup.Knight()`, live command `severine`, film word `severine`, `Arena.Of` and the switch `Hero.KnightBody` (false).

Measured on the body as it stands (metres, her right hand at x +0.58, she looks along +z):

| Part | Measure |
| --- | --- |
| `Katana` (bone under the right hand) | blade 0.86 ahead of the grip, 0.145 of grip behind it: room for a second fist |
| `Charm_0..3` (under `Katana`) | chain and cross, 0.29 long, hangs from the end of the grip |
| `Scabbard` (under the hips, rigid) | mouth at (-0.18, 0.99, 0.05), end at about (-0.33, 0.70, -0.66): left hip, slanting back and down |
| `Cloth_Skirt_0..3_0..3` | hanging cloth, only at her left side, down to 0.10 above the floor |
| `Thigh_ribbon_0..2` | strap at the right thigh, 0.32 long |
| Boots | platform with high heels: look at the soles in low poses |

## How she moves

Upright, sparing, no hurry: Isveig's opposite. She never winds up wide; the blade takes the shortest way and stops dead. Every move begins and ends in the same guard. The slanted view shows her cap from above, so the face is lifted a little in every held pose.

| Move | Picture |
| --- | --- |
| Stance | both hands on the grip, blade ahead and low, point towards the enemy's knee; feet narrow |
| Walk, run | right hand only, blade low behind her; the left hand rests on the scabbard |
| Leap into a new target | low, blade back beside the scabbard, cut in passing |
| Attack 1 | cut from the right, cut from the left, cut from above with both hands (`hit9`, `hit2`, `hit8`) |
| Attack 2 | cut from the left, cut from above, thrust (`hit2`, `hit9`, `hit1`): the same strike name is another cut here, so the pose must know which attack it is |
| Drawn cut (Third Lesson) | also named `hit9`: told apart by `Strike.far == DrawnFar`. From the hip, one long flat cut |
| `parry` 0.12 s | blade upright across her, one step back at most, eyes on the enemy; from any pose |
| `riposte` 0.08 s | short cut out of the parry, down and across |
| `stance` 0.35 s, then `Stancing` | she sets the point down before her, then holds the blade level at shoulder height as long as `Stancing` lasts |
| `sheathe` 0.60 s | the left hand takes the mouth of the scabbard, the blade goes in; she sinks, all still |
| `sever` 0.10 s, then 0.45 s | drawn through the whole line, arm stretched, back straight; then up into the guard |
| Reactions | stagger, blow into the belly, stun (leans on the blade), shield, falls: she keeps the katana when knocked down, lets go of it when beaten |
| Victory | the blade slides into the scabbard, the left hand stays on it, one look to us |

## Steps

1. [x] Join `claude/lucid-chatelet-20cec9` (steps in `Teams/motion.md`), then her body. `Hero.KnightBody = true`; Isveig's switch becomes `Hero.FrostBody`, the same kind. `Amounts.Severine` stays false: that is Fight's.
2. [x] The hand: `RapierHand.cs` takes `Katana` as well (`Find` looks for `Rapier` only). `Hero.Fences` today means "has a blade", so it must ask for the rapier, and a new `Hero.Cuts_` for the katana. New in the hand: the left fist on the grip by a weight in the pose (`both`), and the blade held in the scabbard by a weight (`sheathed`), hand on the grip.
3. [x] `SeverineMoves.cs` (poses) and `BladeFighter.cs` (where they come into the fight), after the pattern of `IsveigMoves.cs` and `FrostFighter.cs`; she stays right-handed whichever way she faces, like Lielle (`At(Right)`).
4. [x] Charm and thigh ribbon in `Dangle.cs`, which already hangs Isveig's short chains; the cloth at her left hip through `Cloth.cs`, the legs of its check with her leggings and boots.
5. [x] Check `katana` in `Tools/sim` after the pattern of `axes`: blade out of her body and off the floor, wrist within limits, left fist on the grip when it should be, blade inside the scabbard while sheathed, feet on the floor. Then `coat` with `who=severine`, and the other heroes against the state before, Lielle first: she shares the hand.
6. [ ] Unity through `heavy.py --need 8`: `build`, commit the new `.meta` files once, film both ways, judge, film for the owner in `D:/AnimeArt/HeroGacha/work/motion/severine-<date>/`.
7. [ ] `Teams/motion.md`, READY; this log is removed.

## Checked outside Unity (30 December, build 2)

- `katana` (48 runs, both ways): 44 clean, critical blows 6 of 6. The four WRONG are single pictures in the middle of quick moves: thrown up (blade 8.6 cm in her body for three pictures), thrown forward and the turn into the run (the blade turns 74 and 51 degrees in one picture), and the draw of Clean Cut to the left (fist 6.8 cm off the grip in one picture).
- `coat ... who=severine`: 26 of 26, the hip cloth never gets into a leg.
- `parry`, `frost`, `stars`, old saves: clean. `blade` 4, `spirit` 4 and `lielle` 1 WRONG, all of the other heroes; `blade` and `lielle` had them before her moves.
- The arm held in front (the shield of the knights) covered her own guard in Answer in Kind: `Guarded` is 0 for her now (`TwinFighter.cs`), she raises the blade instead.

**Files it owns:** `SeverineMoves.cs`, `BladeFighter.cs`, `RapierHand.cs`, `Dangle.cs`, the check. **Fight's, only the lines above:** `HeroBlade.cs` (the switch), `Arena.cs`, `Hero.cs` (nothing but reading). **Not hers to change:** moments, reach, numbers.

**Traps:** her blows carry Lin's fire until the VFX lead has been there. After `git checkout` of the scene Unity needs `build` before any film, or no hero stands in it. `aim` 0 lets the blade follow the forearm. Two editors besides ours leave too little memory.
