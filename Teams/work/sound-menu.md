# Sound: menu sounds, game start and fight pace

Holder: sound worker under the Sound lead, 30 December 2026. Branch `worktree-agent-ae79eeeaf4c777cc0`, begun from `claude/zealous-gagarin-4da7b3`.

## Task

The owner: "cherry pick sfx. tell re-design" and "combat, menu, game start, game pace, background... sfx". Here: redesign the menu sounds (with victory and defeat), add the sounds of the game start and of the pace of a fight, and wire them. Combat hits and music or surroundings belong to others. Points: `Design/sound/PICKED.md` 7, 11, 12, 13, 14, 16.

## Status

Started. Nothing changed yet but this log.

## Plan

1. `Tools/menu_sounds.py` (new) makes the menu sounds and the new pace sounds; their lines leave `Design/sounds.txt`, and `Tools/sounds.py cut` no longer reports them as missing.
2. New cues at the end of `Cue`: Opening, Embark, Wave, Boss, Danger, LastFoe, RoundWon; rows in `Cues.All` and `Design/sound.md`.
3. The deciding logic in `Cues.cs`, called from `Sound.Update`; Tick and Reward climb a pentatonic step.
4. Checks in `Tools/sim/Cues.cs`; `run.sh cues 6`, `compile.sh`, `comments.py`; measure the files.

## Result

None yet.

## Next step

Write `Tools/menu_sounds.py`.
