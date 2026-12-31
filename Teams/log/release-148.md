# Release 1.48 step log

Worktree `.claude/worktrees/release-lead-144`, branch `claude/release-147b`, pushed as `claude/release-148`.

## 1. Joined (weekly 94%)
- Done: main + `e2f48ee0`, `202c6325`, `3a6b58eb`. Lin's and Lielle's story faces cut again from their new cards (`Tools/face_cut.py`, commit `44f7c596`).
- Next: compile, old saves, batch Unity.
- How: `bash Tools/compile.sh`; `bash Tools/sim/run.sh progress`.

## 2. Compile and old saves pass; batch Unity running (weekly 95%)
- Done: both compile, `progress and fights: all ok`.
- Next: read `D:/AnimeArt/HeroGacha/work/release-148/run.txt` (Lielle films, demo fight, `touch buttons and menus`), then publish with `release-148/ship.py`, push `HEAD:main`, update `STATE.md` and `Teams/release.md`.
- How: rerun checks with `python -I .claude/scripts/heavy.py "release 1.48" -- bash D:/AnimeArt/HeroGacha/work/release-148/turn.sh`. `ship.py` is `release-147/ship.py` with new patch lines.

## 3. 1.48 published (weekly 96%)
- Done: phone and Windows out, `main` pushed, `STATE.md`, `Teams/release.md`, `Teams/bugs.md` written.
- Next: nothing.
- How: notes are in `Teams/release.md`.

## 4. 1.49 checks (weekly 96%)
- Done: `model-150` joined and filmed (Reinhart looks right), passive tooltip stand-in, menu check ok: commit `d29b0db7` (this is 1.49 without Suyin). Suyin trial is the next commit, `claude/release-148` still at `d29b0db7`.
- Next: look at `release-149s/suyin` films; publish with `release-149/ship.py` from `d29b0db7` or the trial commit.
- How: branch `claude/release-149-reinhart` = 1.49 without Suyin.

## 5. 1.49 published (weekly 96%)
- Done: phone and Windows out, `main` pushed, notes written.
- Next: nothing.
- How: `Teams/release.md`.
