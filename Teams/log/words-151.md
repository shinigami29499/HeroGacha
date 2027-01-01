# UI writer log, release 1.51 (1 January 2027)

- **Task:** help and patch notes for teams of seven, packs of three and Tansy. No story text, Nashira's lines untouched.
- **Help (`help.txt`):** Round card, one new line for the packs. Columns card, one new line for the fourth hero in a column (`Formation.Shift`). Giant card: "6 times the health" was measured against a plain enemy, which now comes small, so it reads "far more health than most enemies".
- **Already final** (`words-152.md`): Tansy's texts, playground lines and Herb Screen help line.
- **Open for Interface:** `screens.txt`, `team.full` says a column holds 3 at most. That is right when the player places a hero, but not for the column that takes a fourth by itself. Not changed.
- **Checked:** lines against the code, patch line lengths. **Not checked:** nothing run in Unity, so `WordCheck` and `BookCheck` and the card fit are unseen.

## Patch lines for 1.51

## Fight
A team can now have up to 7 heroes.
Small monsters now come in packs of three, each smaller and weaker than before.
There is no longer a limit on monsters, and a whole round comes in without waiting.
## Heroes
Tansy, Third Remedy: now heals the weakest ally over 4 s, and gives no barrier.
Tansy, Herb Screen: now a cleanse and +3 defense stacks for all heroes for 5 s, with no push back or stun.
Tansy, Herb Screen: a crushing blow under it now does 30% less damage, no longer half.
