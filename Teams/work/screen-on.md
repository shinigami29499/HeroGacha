# screen-on (worker of the interface team)

Branch `claude/help-status`, `claude/interface-lead` merged first.

Switch "Keep screen on" on the Settings page under its own heading "Screen", default on, saved as `keep on` in `Saved.cs`; `Saved.Wake` sets `Screen.sleepTimeout` at start (`TouchPad.Awake`) and at once on a touch. Help entry and `BookCheck` `Options` know it. Drawn outside Unity: `D:/AnimeArt/HeroGacha/work/settings/settings-four.png`. Not run in Unity or on a phone.
