# Evamor: poses for sword, shield and bow

- **Task:** main session, 29 December 2026: "Eva, with sword and shield, and Mor, with a bow: standing guard, one basic attack each, and the calls of the skills. Bones: Sword and Ring for Eva, Bow for Mor." The owner: "I gave idea u form it. Put ingame dont ask me, i review ig". Build on Mor's draft body, do not wait. Afterwards: Celestia's stance (it looks seated).
- **Held by:** Motion lead, orca_session_id:0a415650-2394-4574-b617-1dee4d9b199c, since 29 December 2026, 12:30. Branch `claude/evamor-moves`, folder `.claude/worktrees/evamor-moves`, on top of `claude/evamor-join` `e2c5cb58` (Fight lead).
- **Status:** done and seen in Unity, given to the release lead.
- **Plan:**
  1. [x] `SpiritHand.cs`: sword, ring and bow in the hands
  2. [x] `EvamorMoves.cs`: guard, attack, walk, run, skill calls, ultimate, victory of both
  3. [x] `TwinFighter.cs` and small hooks in `Fighter.cs`, `Poses.cs`, `HeroTwins.cs`; `RapierHand.Find` without "Sword" again
  4. [x] Simulator: check `spirit`, pictures with both models
  5. [x] Commit to the Fight lead, Unity turn, READY to release lead and main session
- **Decided:** the weapons are light and smoke, so they change hands when she turns: shield and bow are always in the hand nearer to the enemy, and each pose exists once. They come apart while she lies or has fallen, and in victory. When blows count, reach and numbers stay the Fight lead's.
- **Also decided:** her calls (skills that are no blow) are shown over whatever she does, .62 s; her next blow waits up to .42 s for it, because otherwise nobody sees the call. Measured with armed bodies, 18 fights of 200 s each: rounds 6.8, 6.8, 7.2 with the wait and 6.5, 7.0, 7.2 without, so it costs nothing. Eva and Mor have their own run-up instead of the common slide, and their feet go back to their own stance: Mor stands narrow.
- **For the film in Unity:** `FilmCheck` knows the words `evamor` (both sisters, `mor`: around Mor), the scenes `figures` (standing figures of the menu), `Thrown`, `Slammed`, `Launched`, and `field` with `evamor` in the team.
- **Checked (simulator, both sides):** `spirit` 88 runs, 0 wrong; `evamor 3` with and without weapons, `lielle 2`, `blade`, `guard`, `cape`, `staff`, `straight 0 1 mixed 40`, `play 0 2`: ok. Pictures of every move, call, throw and fall looked at.
- **Open:** nothing has run in Unity yet. In the simulator the thighs push through the skirt when she lies, sits up or runs up (nothing under the skirt shows); there the skirt is not the real cloth, so look at it in Unity first. Mor's new body: the bones `Bow` and the hands must keep their names, then the poses fit without a change.
- **Joined:** the Fight lead has joined the poses with the card, the columns and her board in the playground: `claude/evamor-join` `c9991be6`. That commit is also in `claude/celestia-stance`.
- **Light of the weapons:** the VFX lead's `claude/vfx-evamor-weapons` `71574012` (sword, ring, bow and arrows of light and smoke, evade trails) is joined into `claude/celestia-stance`. Whoever changes `SpiritHand.cs` starts from there. `spirit`, `evamor 2 1 armed`, `places`, `staff`, `lielle 1` and `play 0 1` are right on it. The weapons' light has not run in Unity.
- **Seen in Unity (29 December 2026, 14:03 to 14:25; films in `D:/AnimeArt/HeroGacha/work/motion/unity-evamor`):** the game started without an exception. Both sisters stand, walk, run, strike, shoot, call, are thrown, sit up, fall and come back, on the field and in the row; the standing figures of the menu hold their weapons and make their gesture. Nothing under the skirt shows in the pictures looked at. The part `columns` of the play check is right.
- **Mended during the turn (`c2c1fd5f`), and filmed again:**
  - Eva and Mor had Lin's red and her fire on every blow, shot and run-up, because a hero without a colour of their own got Lin's. Now Eva has clear water-light and Mor smoke (`Hero.Tone`, `SlashDraw.Bare`), and the rings of their skills are water.
  - The recorded fall threw their legs into the air and a knee went through the dress. Now the legs come down with the body (`Fighter.Skirted`).
- **Open:** the effects of four skills are still Lin's fire: Come and Try (her Fire Dome), Sheltering Night (a burst of fire and a crater), Numbered Days and Last Snow (an orange ring); asked of the VFX lead. While she sits up, one knee pushes through the cloth for a moment. Eva strikes only when an enemy is near Mor, so in the first round of the film she only stood on guard; the Fight lead has been told.
- **Next step:** the release lead takes the branch. Then Mor's new body, when the Model lead has it.
