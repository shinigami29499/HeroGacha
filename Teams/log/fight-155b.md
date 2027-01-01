# Fight lead log, branch claude/fight-155b

- **Task:** brief `D:/AnimeArt/HeroGacha/work/briefs/fight-155b-2027-01-01.md` (Amarante kit and Severine swap, Solenne fire kit and Nashira swap, Steady Shield mechanics for the UI writer, sisters' mana bug, Celestia and Anselm kits).
- **Held by:** Claude Fight lead 155b, since 1 January 2027; started by coordinator chat 7e7eaa. Worktree `.claude/worktrees/fight-155b`, base `origin/main` + `origin/claude/model-152-two` (`9d6cc5bf`).
- **Found at the start:** the model branch already did the code swap for both (`swap_hero.py` ran: `Assets/Amarante`, `Assets/Solenne`, `AmaranteMoves.cs`, `SolenneMoves.cs`, Kit entries). Saves are keyed by class (`Progress.keys` = Job names), so a player's Severine (Job.Knight) and Nashira (Job.Mage) are already the new heroes: nothing to migrate. Kit of Amarante = Severine's rules with Amarante's names; Kit of Solenne is still Nashira's dark stars.
- **Plan:** [ ] compile + baseline checks  [ ] Solenne fire kit  [ ] sisters' mana  [ ] Steady Shield notes  [ ] Celestia/Anselm drafts  [ ] win rates before/after  [ ] READY
