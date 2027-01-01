# Bugs found after a release

One line for each, written in the turn it is heard of. "Caught by" names the step that would have stopped it, or "nothing".

| Heard | Version | Bug | Found by | Caught by | Fixed in |
| --- | --- | --- | --- | --- | --- |
| 30 Dec 2026 | 1.36 | Lin looks bald at the front and her braid does not move with her | owner | a look at the fight camera beside the owner's sheet, and the braid watched in motion | fixed on `claude/model-lin-hair`, not released |
| 30 Dec 2026 | 1.35 | Skill pages' home button is 1 under the tap size; three page fades jump | release lead | known at release and shipped | open |
| 31 Dec 2026 | 1.37 | Run posture check reads WRONG for the new runs: pelvis against back 10.2 (limit 10), chest past Lin's limit | release lead | `touch run` before the runs were handed over; known at release and shipped (Motion) | open |
| 31 Dec 2026 | 1.37 | The fade from the menu to the patch notes jumps 8.3 where 8 is allowed | release lead | known at release and shipped (Interface) | open |
| 31 Dec 2026 | 1.38 | `evamor` check reads one WRONG with the smaller areas (Made of Smoke, the enemy is not thrown down) | Fight lead | known at release and shipped (Fight) | the check, not the game: mended on `claude/fight-lead-20261231` |
| 31 Dec 2026 | 1.38 | Chapters 8, 12, 15, 62 and 64 lost the lower start strength of the mini bosses when the one-of-each retune was joined; win shares not checked, they may be hard | release lead | a simulator run of the joined chapters; not run by the owner's order (no retune) | starts set again on `claude/fight-lead-20261231` (simulator only) |
| 31 Dec 2026 | 1.38 | Standing still, a fighter keeps punching at nothing | owner | watching a hero stand in the fight for ten seconds | open |
| 31 Dec 2026 | 1.38 | Walk and run look wrong, arms held straight | owner | a film of walk and run from the fight camera before release | open |
| 31 Dec 2026 | 1.38 | Lielle attacks and casts with empty-hand gestures, not with her rapier | owner | a film of each hero's attacks and skills with the weapon in view | mended in 1.39 (`6c8588cf`) |
| 31 Dec 2026 | 1.38 | Lielle's normal attack splashes and leaves a crater | owner | checking a hero's effects against her weapon | open |
| 31 Dec 2026 | 1.39 | Lielle's three face pictures on her hero page (and her story faces) are all the same picture | release lead | a look at her hero page before release | open (Design: her new art has one expression only) |
| 31 Dec 2026 | 1.39 | The skill squares of Tansy, Reinhart and Suyin are cut-outs of their card drawings (bodies, belts), not painted icons | release lead | a look at the hero page | open (Design) |
| 31 Dec 2026 | 1.39 | Suyin running: her long robe bunches into a round lump and hides her legs, so she looks crouched | release lead | a film of her run from the fight camera | open (Model, Motion) |
| 31 Dec 2026 | 1.39 | Tansy walking: the skirt stands like a stiff bell and hides her legs, so she seems to glide | release lead | a film of her walk from the fight camera | open (Model) |
| 31 Dec 2026 | 1.39 | Lielle attacking: thin locks of hair fly out from her head like ropes at fight size | release lead | a film of her attack from the fight camera | open (Model) |
| 31 Dec 2026 | 1.41 | Tansy's feet are still mostly hidden, so her walk still reads as a glide; needs a bob or a longer stride (Motion). Suyin's robe and Lielle's locks from 1.39 are mended in 1.41 | release lead | a film of her walk from the fight camera | better in 1.42 (longer steps), not gone |
| 31 Dec 2026 | 1.43 (not compared with before) | Defeat screen on a nearly square window (1438 x 1177): the Heroes button lies over "Level up · Lin" and cuts its first letter | release lead, demo end picture | a look at the end screen on a narrow window | open (Interface) |
| 31 Dec 2026 | 1.48 | Lielle running: dark patches on the back of her skirt | model lead | a film of her run from behind | open (Model) |
| 1 Jan 2027 | 1.51 | The simulator check `attacks` counts 0 for "Nashira: a star on full night stars weakens" | Model lead 152 | nothing; `attacks` was not run after the small packs came in | the check, not the rule: every star that falls on an enemy with three night stars still weakens it (1.51: 161 of 161, `stars 10`). But it happens much less: a small pack enemy has 45 % of the health and mostly dies first, so over 20 fights only 2 star hits found a full one, before the packs (`8b49a460`) 39. `stars` now judges the rule exactly, `attacks` only tells the number. Open as balance: whether her weakening should come sooner against small ones (Fight) |
