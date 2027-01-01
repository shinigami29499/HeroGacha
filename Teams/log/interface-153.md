# Interface lead 153 (1 January 2027), branch `claude/interface-153-9e662a`

Owner, with a picture of the home menu (`D:/AnimeArt/HeroGacha/work/owner-feedback-2027-01-01/home-menu.webp`): "reduce + fontsize (optionlal) add rule for project global font. ui icon size, button size, blah blah blah. improve ui consistency".

- [x] One shared scale, `Assets/Game/HudScale.cs`, all screens moved (`76f68601` and the commit after it). Rule in `Design/UI.md`, "One interface scale"; guard `python -I Tools/ui_scale.py`.
- [x] Home menu smaller: rings 176/132 to 124/100, words 84/62 to 54/44, rows 184 to 150 apart, top signs 64 to 52 and 165 to 150 apart, face 150 to 120, chapter banner 760 to 600 wide. Touch: 48 dp (`TouchClose`), the home check in `BookCheck.cs` asks for that.
- White strip at the right edge of the owner's picture: outside the game window (its rounded corner ends left of it). Not a fault of ours.
- Holds `claude/release-151-9788ce` up to `df9099c8`. Compiles outside Unity.
- [ ] After `Teams/release.md` on `origin/main` says 1.51 is out: merge `origin/main`, before and after pictures at 2000x923 and 1920x1080, `pages` and the home check.

## 1 January, later: the owner's five new points (from the coordinator)

- Small heads: `Head()` now cuts from the fight sheet. The face cards of Tansy, Suyin and others are cut-outs with a small head, which sat small in the grey square.
- Heroes page: full width, tall cards, filter column, sorting and team button at the top. Filtering keeps the same cards.
- Team page (new page "team"): tap to put in or take out, sisters as two, built on Fight 154's `Progress.Join/Leave/Fits/Taken` and `Formation.Stand` (their commit 3b692223 is merged here; `FormationOld.cs` deleted).
- Hero page: the layout of the owner's third picture, with the card art (the battle model is small and chibi and looks worse at this size).
- For the UI writer: `team.hint`, `team.call`, `team.choose`, `team.full`, `team.wrong.*`, `team.gives.*`, `team.now`, `team.later`, `team.moved` are no longer used; the filter's "all" has a sign and no word; `help.txt` still speaks of changing columns.
- Checked: compiles, the scale guard passes. Not yet seen in Unity: waits for 1.51.

## 1 January, later: the Playground

The owner's three pictures of the Playground, through the coordinator (Design/UI.md, "The Playground as a list").

- Done: shorter panel; hero card and name at its head open the list of all heroes; two drop-down buttons for the dummies; a number on each skill row and its whole text on a tap; "Auto fight" and "Targeting" from a UI writer worker, which also named Eva in three lines of `playground.txt`.
- For the UI writer: Reinhart and Suyin have lines only for their four skills; `Design/PLAYGROUND_LINES.md` is behind `playground.txt`.
- Checked: compiles, the scale guard passes. The Playground checks of BookCheck.cs are rewritten for the drop-downs and the text on a tap. Not yet run in Unity.

## 1 January, after 1.51: seen in Unity

- Silent batch Unity in `E:/Project/HeroGacha-UI` with `D:/AnimeArt/HeroGacha/work/interface-153/turn.sh`, at 2000x923 and 1920x1080.
- The first run (`04ac6837`) found: home rows 118pt, the chapter title on the home banner, the class filter under the edge on notched glass, the team grid ring past the edge, Evamor's two stat tables, the number on a skill row, the sisters' face tile, the Mana help card, the mail's cross counted as a missing Back. All mended.
- Rerun on `1285be27`, 2000x923: no WRONG, 93 pages without faults, 332 pictures. 1.52 is built from this commit.
- Before pictures of 1.51 at 2000x923: `.../interface-153/before/phone`; pairs in `.../interface-153/compare`.
- The wait for the released main cost an hour of runs (about 31 minutes for each shape with "buttons and menus"); "pages" alone takes about 2 minutes.
- Not checked: a phone, the Windows build.
- For the Fight lead: the writer says the Evamor mana bonus in `Hero.cs` (line 471, looks for `Job.Supporter`) never applies; not verified by me.
- For the Story lead: `chapters.txt` 667, `scenes.txt` 1147 and 1165, `voices.txt` 15 and 113 still give the sisters their old weapons.
- For the UI writer: Nashira, Isveig and Severine have no playground lines; `Design/WORDS.md` still speaks of columns.

## 1 January: READY

- 1.52 is out with `1285be27`. Everything after it on this branch is this log.
- 2000x923: no WRONG. 1920x1080: five playground lines WRONG with exactly doubled blow counts, only when that size runs second in one Unity session; the same check alone at 1920x1080 on `1285be27` has no WRONG (`.../interface-153/wide-alone`). The check counts twice after a second play: for whoever owns `PlayCheck.cs`.
- Released 1.51 fails: the mail's missing Back (the check's fault, mended) and the help card "Columns" 35 too high (the card is gone).
- Before and after pairs at both sizes: `D:/AnimeArt/HeroGacha/work/interface-153/compare/`.
