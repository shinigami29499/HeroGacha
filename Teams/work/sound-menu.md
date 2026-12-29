# Sound: menu sounds, game start and fight pace

Holder: sound worker under the Sound lead, 30 December 2026. Branch `worktree-agent-ae79eeeaf4c777cc0`, begun from `claude/zealous-gagarin-4da7b3`.

## Task

The owner: "cherry pick sfx. tell re-design" and "combat, menu, game start, game pace, background... sfx". Here: redesign the menu sounds (with victory and defeat), add the sounds of the game start and of the pace of a fight, and wire them. Combat hits and music or surroundings belong to others. Points: `Design/sound/PICKED.md` 7, 11, 12, 13, 14, 16.

## Status

Done and committed, not pushed. Nothing was run in Unity and nobody has heard the files.

## Plan

1. `Tools/menu_sounds.py` makes the menu sounds and the new pace sounds; their lines left `Design/sounds.txt`, and `Tools/sounds.py cut` no longer reports them as missing. Done.
2. New cues at the end of `Cue`: Opening, Embark, Wave, Boss, Danger, LastFoe, RoundWon. Done.
3. `Cues.Pace` decides, `Sound.Update` calls it; `Cues.Climb` for Tick and Reward. Done.
4. Checks. Done.

## Result

- `bash Tools/sim/run.sh cues 6`: "cues: all ok" (pace from made-up states, three real fights with 29 rounds, the climb of the pitch).
- `bash Tools/compile.sh`: game and editor code compile. `python Tools/comments.py`: nothing found.
- `Tools/hear.py effects`: no click at any start or end among these files. By its own measure on a phone speaker some lie 2 to 3.5 dB under the median of all files (Boss, Danger, Defeat, Victory, Embark, Press, HeroLift-1, HeroSet).
- `Tools/hear.py mask` with the fight and giant music at -11 dB: the pace cues, victory and defeat stand 8.6 dB or more above it in one band.

## Next step

The Sound lead merges the branch. Unity imports the new files (their `.meta` files are written by the script, copied from `Press-1.wav.meta` with new ids). Then the owner listens in the game.

## Not checked

The sound itself and the game in Unity or on a phone: when the title sound comes against the home theme, whether the pace cues come at the right moment on the screen, and `MusicCheck`'s "every sound once".
