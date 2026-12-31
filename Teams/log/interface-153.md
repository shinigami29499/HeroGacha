# Interface lead 153 (1 January 2027), branch `claude/interface-153-9e662a`

Owner, with a picture of the home menu (`D:/AnimeArt/HeroGacha/work/owner-feedback-2027-01-01/home-menu.webp`): "reduce + fontsize (optionlal) add rule for project global font. ui icon size, button size, blah blah blah. improve ui consistency".

- [x] One shared scale, `Assets/Game/HudScale.cs`, all screens moved (`76f68601` and the commit after it). Rule in `Design/UI.md`, "One interface scale"; guard `python -I Tools/ui_scale.py`.
- [x] Home menu smaller: rings 176/132 to 124/100, words 84/62 to 54/44, rows 184 to 150 apart, top signs 64 to 52 and 165 to 150 apart, face 150 to 120, chapter banner 760 to 600 wide. Touch: 48 dp (`TouchClose`), the home check in `BookCheck.cs` asks for that.
- White strip at the right edge of the owner's picture: outside the game window (its rounded corner ends left of it). Not a fault of ours.
- Holds `claude/release-151-9788ce` up to `df9099c8`. Compiles outside Unity.
- [ ] After `Teams/release.md` on `origin/main` says 1.51 is out: merge `origin/main`, before and after pictures at 2000x923 and 1920x1080, `pages` and the home check.
