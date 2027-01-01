# Fight: formation, max-range camera and enemy approach

## Owner request, 2 January 2027

> Battle start with default zoom level = max range.
> Each range move further back where max range unit stay far b2. Range need to be recalculate to make up for this
> Enemy now start running into battle instead of spawning
> Hero placement more scatter so it does not feel stacked
> Now have 4 col. Add hero will auto move to that col
> Mage and healer is at last row
> Range and support is at 4rd row. Ranger now will now will have less range than mage but more capavle in mele combat unless specified otherwise
> Range and support can run at slow speed
> 3rd col is assassin
> 2nd row is warrior
> 1 row is knight

## Task

Inspect the existing formation, camera zoom, attack ranges, enemy entry and movement. Implement this request in the Fight team's area. Use four columns and role-based placement. Resolve the row and column wording into one consistent formation, and record the chosen mapping in the task log; do not ask the owner.

Keep the initial camera far enough out for the greatest attack range. Move ranged attacks farther back while recalculating effective range so maximum-range attacks still reach from their new positions. Have enemies run from outside the battle area instead of appearing in place. Scatter hero start positions so they do not overlap or read as a stack.

Place knights in row 1, warriors in row 2, and range/support in row 4. Keep mages and healers in the last row. Prefer column 3 for assassins. Auto-place an added hero in an appropriate open slot. Rangers should have less range than mages and better melee capability, except where a hero's defined kit says otherwise. Ranged and support roles may use a slower run.

## Bounds and checks

- Read the current Fight note and relevant owner-confirmed class and battle rules first.
- Keep changes in the Fight team's files. If movement work belongs to Motion, coordinate before editing its files.
- Add or update only focused simulator checks for the interacting range, movement and placement behavior. Run the required compile and affected simulator checks; report what was not checked.
- Do not add a class, asset, paid tool or service. Do not install or release anything.
- Make a worker log before assigning a worker. Commit WIP after each standalone step. Send READY with exact results and remaining gaps.
