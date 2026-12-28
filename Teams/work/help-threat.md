# Help for threat and targets, and a playground button

Brief: `D:/AnimeArt/HeroGacha/work/briefs/help-threat.md`. Branch `claude/help-status`, with `claude/interface-lead` and `f2c39df` merged. 28 December 2026. Pictures: `D:/AnimeArt/HeroGacha/work/help-threat/`.

## Done
- Help, States: new entries Threat and Search range, numbers out of the rules (`threat`, `search`, `mostraised`, `guards`, `nearer` in `Glossary.Fact`).
- Target keeps only what holds for everyone and points to Classes. "Whom they attack" stands under each class; the knight-first rule stands once, in Target.
- Locked says the highest threat is the target.
- Playground: "Threat" at the end of Poses, for Lin only; one line in the help entry. `PlayCheck` judges it: she turns to a dummy with raised threat.

## Differs between Design/TARGETS.md and the code
The warrior's "an assassin within 4.5 m" is not a line of its own: in `Targets.cs` (`Measure`) such an assassin only counts 3 m nearer, so somebody much closer still comes first. The help says it as the code does.

## Checked
`Tools/compile.sh`, `Tools/comments.py`, drawn outside Unity: 13 chapters, no text cut, 810 taps, none small or over another. Unity was not started: `BookCheck`, `WordCheck` and `PlayCheck` have not run, and the Threat button has not been pressed.
