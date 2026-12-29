# Soldiers

## Now

- **Task:** silver and golden soldiers go into the game (owner, 30 December 2026: "The silver soldiers: put in game plz", "i need golden kingdom soldier. design it."). Briefs: `Teams/confirmed/enemies.md` and below.
- **Held by:** Claude Soldiers lead, `local_f514b5ab-0744-42a6-b42c-d8c5ff2f59a8`, since 30 December 2026
- **Status:** READY, both. `claude/golden-guard` holds everything (silver, golden, `main` with 1.31): one join is enough. `claude/bright-guard` (`4a37cdba`) is the silver ones alone, if the golden ones are to wait.
- **Seen in Unity:** silver in rounds 4 and 9, golden in round 9: the line, spears striking together, the captain, trails, dropped weapons, lying, getting up, leaving, both playground buttons. Films without sound in `D:/AnimeArt/HeroGacha/work/soldiers/`: `golden-round9.mp4`, `silver-round4.mp4`, `silver-round9.mp4`, and `silver-round4-darker.mp4` with the armour as it is on the golden branch.
- **Cost, settled:** `perf crowd squad10` against the usual enemies of the same round: main thread 15.91 and 15.81 ms, graphics card 3.66 and 3.65 ms, draw calls 470 and 463. Eight silver ones: 15.69 and 15.62 ms. The squad stays at ten.
- **Repaired on the way:** Unity refused the weapon's own bone (`Setup.Held_` works on the finished fighter now); a playground button grows with its word; whole helmets glowed (both armours a little darker, `Vrm.cs`); a spear's trail is only its blade and has no teeth (`Steel.cs`).
- **Not done:** nobody has listened to the steel sounds in the game. The words "goldguard,Stand" film Lin, not the soldier. In the simulator a run of only two to four golden fights can fail "side by side" and "begins its thrust" by chance (1.2 m is the limit); twelve fights from seeds 0 and 20 are ok.
- **Next step:** the mage and the ranged soldier of each kingdom, once the Model lead's bodies are there (`claude/mage-ranged-model`); see the last part but one.
- **For ASSETS.md:** the steel sounds (`Steel*.wav`) are made from recordings of the Sonniss GDC 2024 bundle; besides those listed there "Mechanical Wave - Torturing Metal ... Drop Fall Metal Rattle Scrap Debris_06" and "Pole Position - The Metal Hit Sweeteners Library/Toolbox - DROP".

## Details

- **Two branches:** `claude/bright-guard` is the one to deliver: `main`, the soldiers, nothing of other teams. `claude/jolly-cray-ff390a` is the same work joined with the Fight lead's `aaa52861`; it holds the old body of Isveig, which must not reach `main` (coordinator, 30 December 2026; hers comes from `claude/great-jepsen-5dbf3f`). **Never deliver it.** Its commit `977b60fd` shows how the two sides fit together (six files: `Fighter.cs`, `FilmCheck.cs`, `Poses.cs`, `Stacks.cs`, `Tools/sim/Main.cs`, `sim.csproj`; both sides are kept).
- **Names** (Story lead, final, `Design/story/ENEMIES.md` on `claude/cranky-gould-fc1df7`): the Bright Guard of Argenmere; Mirror Shield, Lake Spear, Silver Captain. They are beaten, never killed.
- **Chapters:** the story wants them only in chapters 8 and 12 of the new twelve, in none of the eight old ones. The fight code for twelve chapters does not exist yet. For then: `Trial.Rule.watch` names the round, `watchMany` how many; a chapter of soldiers alone, or one won by lasting, still needs a rule of its own.
- **Simulator, long spear:** `run.sh squad <fights> <first seed>`: 7 from 6, 13 from 6, 6 from 0 and 6 from 19 all ok. Side by side 80 to 88 % of the time, wall 36 to 40 %. The round takes 18.4 to 18.6 s on AUTO and costs 203 to 230 damage, as usual 18.9 to 19.7 s and 253 to 260; with the captain tapped 17.9 to 18.3 s and 153 to 180. One fight alone (seed 6) may fall below the limit for the wall; the limit is meant for several.
- **Also run, 0 WRONG:** `play 0 1`, `play 1 2`, `progress`, `linc 0 2 mixed`, `blow 2`, `places 2`. **WRONG here and in the older build as well:** `locks 2 60 mixed` (1, "aims back again within 2 s"), `cues 2` (2, sounds of Evamor never asked for). **Not run:** `crowd`, `fights`, `daze`.
- **Unity turn:** scripts in `Logs/turn` of this worktree (after the Motion lead's), `Library` and the borrowed folders are copied in, all ignored by Git. `turn.sh begin` in the background, `live.sh unquiet` (the log must say "Held: ... ok" three times), `live.sh build`, `glass wide`, `turn.sh film <name> "squad,squad 9"`. A close look at one body: `film soldier,Stand` (also `spearman`, `captain`). Afterwards put back the scene and project settings Unity rewrote, keep the new `.meta` files.
- **After READY** (coordinator, 30 December 2026): the golden soldiers, once the Design lead has sent the sheet. The twelve story chapters belong to Story lead 2, not to us. For them: `Foe.Flee_` (`Soldiers.cs`) is how a beaten soldier runs off the court; `Trial.Rule.watch` names the round of the squad and `watchMany` its size; a chapter of soldiers alone, or one won by lasting or getting through, still needs a rule.

## The golden soldiers

- **Task:** the owner: "i need golden kingdom soldier. design it."; the Soldiers lead puts them in the game. Branch `claude/golden-guard`, on top of `claude/bright-guard`, so that the silver ones can be delivered first and alone.
- **Done:** rules, playground button and simulator check (`GOLD=1 bash Tools/sim/run.sh squad 5 0`; all in `Design/ENEMIES.md`, "The golden soldiers"). `GOLD=1 ... play 0 1 all`: 0 WRONG. Parts of five fights from seeds 5, 10 and 15 all ok; from seed 0 "side by side" 71 % where the limit is 75 %, over all twenty 81 %.
- **Bodies:** `a578a38e` (Model lead, `claude/golden-soldiers-model`), joined; `Foe.Golds = true`. The lamp of the spear is field 9 of the palette; fields 6 and 10 to 15 stay empty.
- **Names, side, places** (Story lead 2, final, `de2350ec` on `claude/upbeat-tereshkova-a85563`): the Vigil; Oath Shield, Lamp Spear, Golden Captain; "The Vigil of Orisande. No one here will take one step back." They fight beside and against the player (World 3); endless fight and playground as built.

## The mage and the ranged soldier of each kingdom

- **Task:** the owner: "add mage and range to silver and gold kingdom sol". Same branch, `claude/golden-guard`. Sheet: `Design/KINGDOM-MAGE-RANGED.md`.
- **Done:** rules, places in squads of ten, playground, what flies (`Fx.Missile`), names (final, `be9afc14`: Moon Crossbow, Proof Flask, Bell Bow, Prayer Lantern). Rules: `Design/ENEMIES.md`, "The two who fight from afar".
- **Bodies:** `7f5b2c3b` (Model lead, `claude/mage-ranged-model`), joined. How they stand, shoot, throw, reload and lift the lamp: `SoldiersAfar.cs`; the string and the arrow on it: `BowString.cs`. For these four everything on the hand alone is the weapon (`Setup.Held_`); the archer holds his bow in the right hand.
- **Size:** the import makes every body 14 % smaller (`Chibi.SizesForBorrowed`). Lengths of weapons are given as modelled, `PoleHand.Made` makes them smaller too.
- **Simulator:** `FAR=1 ... squad 6 0` with the pair (`GOLD=0`: silver), `BIG=1` the same round without them. Pictures of a shot without Unity: `run.sh soldier <body.bin> <folder> kind=goldbow do=arrow` (also `bolt`, `flask`, `lamp`, `spark`); the string is a blue line.
- **Films in Unity:** `squad 9` is the golden ten, `squad 14` the silver ten.

## For whoever builds the story chapters (a worker of the coordinator, settled 30 December 2026; not us)

- **World 1,** chapters 1 to 12: `claude/twelve-chapters` (`10211b8c`: Fight lead's branch, `claude/bright-guard` and the story texts, no chapter code). Soldiers in 8 and 12 (the Bright Guard, silver); 12 is won by lasting or breaking through. Plan: `Design/story/STORYMODE.md`.
- **World 2,** chapters 13 to 21: `66f645f2` on `claude/upbeat-tereshkova-a85563`, `Design/story/worlds/2-chapters.txt` and `2-scenes.txt`, with two new marks, `@ ` for the name of a world and `~> ` for its one line. The Bright Guard in 14, 15 (with the captain) and 16. Plan: `Design/story/WORLDS.md`.
- **What a squad needs:** it fights as one only with a captain and at least two shields (`Foe.March_`). Soldiers without a captain, as chapters 14 and 16 may mean it, fight one by one; if they are to hold the line without him, that is a new rule. `Trial.Rule.watch` names one round with a squad; a chapter with soldiers in every round needs more than that.
- **World 3,** chapters 22 to 30: `0db261ef`, `Design/story/worlds/3-chapters.txt` and `3-scenes.txt`. Chapter 22 is the story fight of the Vigil with its captain (`watch`, `watchGold = true`; on `claude/golden-guard`; needs the golden bodies).
- **Meets us in the same files:** the Gameplay lead's `claude/musing-lalande-272e06` puts `Source.Blessing` at the end of the enum in `Stacks.cs`, where our `Captain` and `ShieldWall` stand: keep all, the order means nothing. In `Arena.cs` it multiplies the enemies' strength and waits after a story round.
- **Texts of all three worlds:** from `b5d1f81a` or later on `claude/upbeat-tereshkova-a85563` (chapters 2, 4, 5, 15, 20, 24, 29 and 30 changed with the owner's new canon). `Design/story/BESTIARY.md` (`1351aaee`) says how each creature fights; for later, nothing to build unless asked.
