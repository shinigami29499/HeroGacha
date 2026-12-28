# settings-page (worker of the interface team)

Branch `claude/help-status`, `claude/interface-lead` merged first.

**Built.** Page Settings (`HudSettings.cs`) out of the pause menu: a tile for each frame rate the screen offers (30, 60 always; 90, 120 where a screen rate divides by them), default 60, and the three switches, which left the pause menu. `Saved.cs`: the settings are read and written only there, old keys kept, new key `fps`; `Frames` applies the rate (`TouchPad.Awake`). Checks hold 60 while they run (`Frames.Held`) and do not change the saved choice. Help entry "Settings" rewritten. Menu: Settings at the upper right with a 144 high place to touch, Weather below it, its tiles now 144 high.

**Android 90 and 120.** The Unity 6 page of `Application.targetFrameRate` says a rate that does not divide the screen's current rate is rounded down, so 90 on a 120 Hz screen would be 60. The game therefore asks the window for the screen rate it needs (`preferredRefreshRate`). `ProjectSettings` needs no change that I found (Optimized Frame Pacing is already on). Not tried on a phone.

**Frame counted.** Fight code: nothing to change for me to report (the stun shake in `Fighter.cs` is mended on `claude/fight-lead`, not touched here). Pages and HUD: nothing found.

**Simulator, 16 fights of 400 s, 30 / 60 / 120 frames a second** (its rates a minute corrected for the frame rate):

| | 30 | 60 | 120 |
| --- | --- | --- | --- |
| rounds, five Lins | 12.00 | 12.00 | 12.00 |
| rounds, mixed team | 11.00 | 10.63 | 10.75 |
| attacks a minute, heroes (Lins / mixed) | 45.2 / 44.0 | 45.3 / 44.0 | 45.8 / 44.4 |
| attacks a minute, foes (Lins / mixed) | 14.9 / 15.1 | 15.1 / 15.2 | 15.2 / 15.2 |
| mean gap of ranged heroes, m (Lins / mixed) | 6.21 / 6.04 | 6.23 / 5.81 | 6.13 / 5.85 |
| switches to and from close combat a minute, heroes (Lins / mixed) | 4.0 / 4.4 | 5.6 / 4.8 | 4.8 / 5.0 |

`Tools/sim/Game.cs` has a small twin of `Saved`.

**Not run in Unity:** `BookCheck` (`Options`), the changed lines of `Autopilot.cs`, the page itself, the Android calls.
