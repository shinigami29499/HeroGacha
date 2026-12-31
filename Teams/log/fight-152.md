# Fight lead log (after 1.50), branch claude/fight-152-8e7f94

- **Task:** Tansy's two new skills: "focus on life per sec regeneration and damage reduction buff" (owner, 1 January 2027).
- **Held by:** Claude Fight lead 152, since 1 January 2027; coordinator `local_6e43f630-bc7d-41a1-acfa-fea484de1c7a`.
- **Status:** ready, since 1 January 2027.
- **Plan:** [x] rules and effect  [x] checks  [x] balance beside the old kit  [x] look at the effect  [x] READY
- **Result:** Third Remedy heals by the second, Herb Screen lowers damage for all heroes. Details, numbers and drafts: `Teams/fight.md`, "Now (1 January 2027)".
- **Checked:** `compile.sh`, `comments.py`; simulator `holy` on 120 seeds (new check `HolyCheck.Herbs`: 1 seed not judged, 1 wrong when the beam went to another ally), `attacks`, `vow`, `play` (all of her buttons), `blow` ok. `holy` and `stacks` keep wrong lines the version before has as often.
- **Not checked:** nothing seen in Unity; `WordCheck` and `AreaCheck` only compile.
- **Next step:** nothing for Fight. Release lead merges; UI writer replaces the drafts.
