# Fight lead log (after 1.50), branch claude/fight-152-8e7f94

- **Task:** Tansy's two new skills: "focus on life per sec regeneration and damage reduction buff" (owner, 1 January 2027).
- **Held by:** Claude Fight lead 152, since 1 January 2027; coordinator `local_6e43f630-bc7d-41a1-acfa-fea484de1c7a`.
- **Status:** working, since 1 January 2027.
- **Plan:** [x] rules and effect  [x] checks (`HolyCheck.Herbs`, sim `holy`)  [ ] balance beside the old kit  [ ] look at the effect  [ ] READY
- **Result:** Third Remedy heals by the second, Herb Screen gives all heroes defense stacks. Numbers: top of `Celeste.cs`. Neither draws a ground marker.
- **Kept for Celestia:** Third Light and Sanctuary stay in the code behind `Kit.Second.Sanctuary`; no hero has that now. `HolyCheck` and `AreaCheck` switch it on for their own part.
- **Next step:** compare balance: `python -I Tools/sim/many.py <store> <jobs> 5`, chapters 10, 20, 36, 66, 96 with 64 fights; old kit: 89 % in chapter 10, 56 % in 66, 59 % in 96.
