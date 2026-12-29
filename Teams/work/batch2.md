# Screens batch 2: element screens joined with the new menus

- **Task:** Join the element screens (`eba3b5fa`), the Fight team's later head (`9ea088eb`) and the new name Gloamfire (`df566f89`) with the first batch of new menus (`346fedf2`), and check them in Unity without a window.
- **Held by:** A worker of the Interface lead, branch `claude/interface-batch2`, project copy `E:/Project/HeroGacha-UI`, since 30 December 2026.
- **Status:** Ready, since 30 December 2026. The pictures are in `D:/AnimeArt/HeroGacha/work/ui/screens-batch2-2026-12-30/`, with `overview.jpg`.

## Steps

- The merge of `eba3b5fa` had no conflicts. The merge of `9ea088eb` conflicted only in four `.meta` files (`Boons`, `HudBoons`, `HudTeams`, `ProgressTeams`); the ids of the Interface branch were kept, and no scene or prefab refers to either id. The merge of `df566f89` had no conflicts.
- Outside Unity, the simulator builds, `compile.sh` compiles, `comments.py` reports nothing, and `progress` and `elements` are all ok.
- In Unity, `build` passed, `touch pages` found 0 faults in 75 pages at both shapes, `touch teams` was ok, and one demo fight ran without an exception. A `film blessings,chapter 6` shows that the grey line of the blessing screen now reads well.
- `touch buttons and menus` (BookCheck) ran on the first merge, before `9ea088eb` and `df566f89` were joined. The help entry "Element" fits. Five `soft` lines are `WRONG` (the change between two pictures of a fade is 10.0 to 12.7): pause to heroes by evening and by night, menu to the notes, menu to the help book, and help book to menu.
- Three layout faults were mended: the lines on the blessing plates ran under the timer bar at 16:9, the grey line under "Choose a blessing" let the fight show through, and Evamor's form tabs stood too close at 16:9 (they now use the short names "Spear" and "Bow" there).
- The hit mark lasts 0.3 s, so its picture was taken with a longer time set only for that run. The change was not committed.

## Open

- The Heroes screen lists only heroes whose `Kit.art` is set, so Isveig, Severine and Nashira are missing from it, and the filter has no chip for Ice or Dark. No art was invented.
