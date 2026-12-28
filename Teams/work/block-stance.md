# Block stance and block angle

- **Task:** "Mele char that csn block should have block stance ... A hit to the back bypass default block ... default block angle 180 for knigh 150 for warrior" (owner, 28 December 2026; `D:/AnimeArt/HeroGacha/work/briefs/block-stance.md`).
- **Held by:** worker of the Fight team, orca session bf7d8e45, since 28 December 2026.
- **Status:** READY for the Fight lead.
- **Plan:**
  1. [x] Enemies block by the class table; measure alone.
  2. [x] Block angle.
  3. [x] Block stance.
  4. [x] Checks, film scenes, READY, hand over to the interface lead.
- **Next step:** the Fight lead reviews and joins `claude/block-stance`. Not yet seen in Unity.

## Steps

- Read brief and order; branch from `claude/boxing-wire`; log made.
- Enemy parry by the class table (warrior 10 %, knight 25 %, no rest, light blows only as before, nobody else; giants not): `lin 8 400` 12.00, `mixed 8 400` 10.88, unchanged.
- Angle: column `angle` in `Stats` (knight 180, warrior 150), `Fighter.Inside`, asked once before the roll (hero) and first in `Foe.Parry`; `Strike.way` for thrown stars. `lin 8 400` 12.00, `mixed 8 400` 10.75.
- Stance: `Stance.cs` (up in melee combat or when a shot is aimed at them, held 0.5 s after), poses over idle and run, check `Hero.Angles` and a stance watch in `locks`. `lin 8 400` 12.00, `mixed 8 400` 10.88. From outside the angle comes 23 to 29 % of the damage on warriors and knights (`aims behind`), assassins included.
- `locks` speed check no longer counts a fighter a dome is putting out (`Fighter.Expelled`): it read 5.49 m/s as running.
- Dome from behind still stops a blow (in `Hero.Angles`). Film scenes "Block stance" and "Hit from behind" (only by name). `lin 8 400` 12.00, `mixed 8 400` 10.88.
- `linc 1 60` has single failing seeds, also before this work (36d8e91: 3 lines in `lin`). After the enemy parry change one `mixed` seed judges no chain: only enemy warriors are left, all freshly hit.
