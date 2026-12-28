# Work note: Celestia's staff, no jump at turns, not through her body

Held by: worker of the Design team lead (orca_session_id:048a749e-9539-4ffd-b560-b759a7e164bd), since 28 December 2026. Branch `claude/staff-swing`, base `becfdfa`. Brief: `D:\AnimeArt\HeroGacha\work\briefs\staff-swing.md`. Work files: `D:\AnimeArt\HeroGacha\work\celeste-staff\swing\`.

## Task
Owner: "Fix staff first. The staff no longer crosses the face; then you see a new film".
1. No staff jump at turns (film dd5a374 frames 244-245, 340-341): travels in 0.25-0.5 s, face never covered.
2. Ranged attack (frames 362-366, 387-391): staff not through sleeve and chest; reads as attack on the enemy, same hit times. Walk to the enemy (3 of 20 stuck, was 0) and hit out of a walk (2 of 81, was 0).
3. Only if cheap: dark spot on robe flap, frames 363 and 388.

Done: 0 crossing moments of 4746 (16 views); no staff jump over 25 cm in 1/30 s (now 49); second-hand gap not larger than becfdfa; stuck under 142 of 1582, no move worse; new film, looked at.

## Log
- 28 Dec: taken over; read brief and `Teams/work/celeste-staff.md`; next: measure jumps without Blender.
- 28 Dec 13:10: solver done in `play_moves.py` (swing under the chin `over_to`/`swing`, speed limit `ease`, ranged `couch`, `off_legs`; a rounding drift in `put` fixed). Blender-free tools in the work folder `swing\` (`run.py`, `find.py`, `rep.py`); they repeat Blender's stuck count. Next: check numbers, C# port, then Blender: 16-view check and film.
- 28 Dec 14:20: tuned and committed (adc635d), C# the same, compiles. Blender-free, one view: 0 fist jumps over 25 cm, 0 covered, stuck 108 of 1582. Running: 16-view face check (`swing\check16.sh`, no Blender). Next: Blender film under the lock (`swing\film.sh`), look at it, final numbers, READY.
