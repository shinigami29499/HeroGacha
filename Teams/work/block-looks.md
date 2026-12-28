# Block looks, proposal

- **Task:** design lead, 28 December 2026, for the owner: "block = just a block animation. some have shield some not. we need to decide the animation or how it work per char"
- **Held by:** local_d1e4cdf2-2159-413e-82bd-9a0b2da09115, since 28 December 2026
- **Status:** proposal written, sent to the design lead. Nothing built in the game. The owner has not seen it.
- **Next step:** the owner picks Lin's look and answers the knight questions.

## Who blocks

Block by class (`Design/STATS.md`): warrior 10 %, knight 25 %. So Lin (warrior) and the knight. Celestia and the other classes have no block.

## Lin

No shield: her design has none.

**Today:** she takes our own key pose `Cover` (both forearms up in front of the face, low and leaning in). After 0.15 s she punches. While the punch rests (1 s after the last one) she goes back to her stance instead. She cannot be hit during the 0.15 s.

**Proposal:** keep `Cover`, add a short jolt so the hit is felt. No new rule.

| Time | What is seen |
|---|---|
| 0 to 0.05 s | arms snap up into `Cover`, spark at the forearms |
| 0.05 to 0.15 s | jolt: hips and chest pushed back, front toes lift, arms pressed closer to the face |
| 0.15 s | can be hit again (as today); the punch starts from the guard |
| 0.15 to 0.30 s | only if no punch comes: back to the stance |

**Alternative:** the recorded `Center Block` (Mixamo, already in the game as the move `block`): a high guard, standing taller, no jolt of our own.

Picture: `D:\AnimeArt\HeroGacha\work\block-looks\stick-lin-block.png` (stance, today's `Cover`, jolt). No picture of the recording.

Jolt pose for the builder: `hip = H(-.24f, .70f), pelvis = 2, turn = 58, chest = 6, twist = 50, lead = P(.20f, .30f, .14f), rear = P(.32f, .24f, -.26f), leadFoot = P(.34f, 0), rearFoot = P(-.54f, 0, .08f), leadHeel = -12, rearHeel = 20`

## Knight

No design, so no proposal.

**What exists today, all placeholder:** same body as Lin. `Kit.cs`: "Stands in front and takes the hits"; attack "Guard Breaker" (hammer sign), passive "Challenge" (taunt, less damage), skill "Fire Dome" (the dome is the knight's only block in the code; no chance block), ultimate "Dragon Wall". Enters standing broad on both feet. No shield or weapon is decided in any document.

**The owner must say:**

1. Shield or not? If yes: size (small round, kite, tower) and which arm.
2. Weapon, one or two hands? (Decides what blocks when there is no shield.)
3. Build: how big and heavy the knight is.
4. On a block: stands like a wall, or is pushed back a little?
5. How long does the guard stay, and does a counter follow? (Lin: 0.15 s, then a punch.)
6. Are shots blocked too?
7. Does the block protect only the knight, or also who stands behind?
8. Does the knight keep Fire Dome beside the 25 % block?

## For the lead, not part of the looks

- Lin's block chance is 15 % in the code (`Hero.BlockChance`), the warrior's in `STATS.md` is 10 %.
- "A blocked hit does no damage" is still an open question in `STATS.md` (today it does none).
- Enemy warriors guard with the same `Cover` pose (`Foe.Parry`). A change of `Cover` itself would change them too; the jolt as a second pose would not.
