# Elements in the interface

- **Task:** The Fight lead's request for the owner's "add counter element pro and cons": the interface shows the six elements and who beats whom.
- **Held by:** a worker of the Interface lead, branch `worktree-agent-aae42e578218370fe`, since 30 December 2026.
- **Status:** ready, since 30 December 2026.
- **Plan:**
  1. [x] Merge the Interface branch and the Fight lead's element rule.
  2. [x] Draw the signs for ice and dark (`Tools/ui.py`, `menu-signs.png`).
  3. [x] The element of a hero from `Kit.element`; the Heroes screen with six elements.
  4. [x] The enemy's sign beside its health bar and a mark at a strong or weak hit.
  5. [x] The page before a fight.
  6. [x] The hero page.
- **Result:** all six are built, most of it in `Assets/Game/HudElements.cs`; it compiles and the comment check passes. Overlaps were checked by calculation only. Nothing was seen in Unity.
- **Next step:** the Interface lead looks at the four places in Unity and joins the branch.

## Steps

- Merged both branches (commit dbce7ba3); one conflict in `HudBook.cs`, the Interface screen kept. It compiles.
- Signs drawn and looked at in a picture; the older signs on the sheet are unchanged.
- Built the hero element, the filter, the enemy sign with its mark, the page before a fight and the hero page. It compiles.
- Joined the Interface branch with 1.31 and the ready element rule (b633d7f0), used the writer's words, and made the class filter one chip per class. The simulator builds, the game compiles and the comment check passes.
