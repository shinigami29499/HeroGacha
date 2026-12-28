# Outside review of Afterquiet, 28 December 2026

**In one sentence:** the fight plays itself, does not need the player, makes no sound, and shows five heroes against enemies made from the same body; fix those four things before adding anything.

## What this rests on

- Code: `E:/Project/HeroGacha/.claude/worktrees/cranky-bhaskara-a5406e` (1.23, last looked at in `22554029`). Line numbers are from there unless a branch is named. Paths without a folder are in `Assets/Game`.
- The waiting branch `claude/next-join` (`8cc897ee`), read but not run.
- Pictures in `E:/Project/HeroGacha/Logs/demo`. They are of mixed age (title and home 23:05, most fight frames 21:24 to 21:47), so a few details may already be changed.
- The real fight code in a scratch copy of the simulator, 10 to 16 fights per line. It shows balance, not feel. "Best" and "smart" are my own simple play rules, not the best possible play.
- I did not play the game on a phone and heard and saw no moving picture. Judgements about motion come from still frames and code.

---

## 1. What the player does, minute by minute

### The complete list of inputs in a fight

| Input | Where | What it decides |
|---|---|---|
| Tap an ultimate | `HudRow.cs:88` | Only when. Dragon Flame picks its landing place itself (`Hero.Pays`, `Hero.cs:322`) |
| Tap Sanctuary | `HudRow.cs:88` | Only when |
| Tap a portrait | `HudRow.cs` | Camera and leader. It also secretly pulls the team's targets towards her (`Targets.cs:100`), which the game never says |
| Auto, speed, pause, camera | HUD | Nothing in the fight |

Fire Dome starts by itself. Before the fight the player chooses columns. That is everything.

### Minute by minute, four Lins and Celestia

| Time | What happens | What the player decides |
|---|---|---|
| 0:00 to 0:20 | Rounds 1 and 2, 8 s and 10 s long | Nothing. Lin's first ultimate is often not needed |
| 0:20 to 2:00 | Rounds 3 to 6, 16 to 27 s each | Taps ultimates when READY appears, with no visible difference between a good and a bad moment |
| 2:00 to 4:00 | Rounds 7 to 10. The first heroes fall | An ultimate every 4 to 5 s. It becomes clearing notifications |
| 4:00 to 9:00 | Rounds 11 to 14 take 50 to 135 s each | Waits for the unavoidable defeat |
| End | "Defeated", one button "Fight again" (`HudPages.cs:126`) | Nothing. Back is switched off (`Hud.cs:64`) |

### The numbers that matter most

| How the fight is played | Falls in round (average) |
|---|---|
| The screen is never touched | 12.2 |
| Auto on | 13.9 |
| Ultimates held for three or more enemies, or the giant | 13.6 |
| Lins one column further back (2, 2, 2, 2, 3) | 13.8 |
| Spread over columns (1, 2, 1, 2, 3) | 13.6 |
| All five in the middle (2, 2, 2, 2, 2) | 14.0 |
| Five Lins, no healer | 14.2 |

- **Playing with thought is worth nothing.** It scores no better than Auto, and never touching the phone costs under two rounds.
- **The columns are not a decision.** Four different line-ups stay within 0.4 rounds, which is chance.
- **The healer is not a decision.** A team without her does as well.
- **There is no danger for about two minutes.** Untouched, the team ends rounds 1 to 6 with 99 to 100 % health.
- **The giant is not a boss.** It causes 4 % of all damage taken. Common warriors cause 50 %.
- 74 % of the damage dealt is Lin's basic attacks, which the player does not influence.

### Where it is unclear

- Why a hero lives or dies. Evade (40 %), block (15 %) and Fire Dome are dice and timers (`Hero.Rolled`, `Kit.cs`), so neither luck nor skill can be read.
- Enemy blows have a 0.5 to 0.6 s wind-up (`Foe.cs:12-15`) and a small spark. The player has no answer to them anyway, so the warning is decoration.
- Who is who. See part 3.
- What the fight is for. In 1.23 the chapter's "Fight" button only resumes the one endless fight (`HudChapters.cs:83`) and the banner says "Endless fight" (`Hud.cs:106`).

---

## 2. The ten changes, ranked by effect against effort

### 1. One dangerous attack that the player breaks

**Problem.** Nothing in the fight asks for the player. Raising numbers does not fix it: with enemy damage at three times today's, rounds 1 to 4 still ended at 92 to 100 % health, because evade, block, dome and healing swallow ordinary blows.

**Change.**
- One enemy at a time may start a **heavy attack**: the giant 5 s into its round and then every 9 s; from round 1 of the second story fight also one marked warrior (first after 3 s, then every 9 s). Never two at once.
- Wind-up 2.6 s. The enemy stands still, raises the weapon, a ring of 3 m fills from the middle to the edge, and a bar over its head runs down. One colour is reserved for this and used for nothing else.
- If it goes off: every hero inside the ring loses 45 % of maximum health (70 % for the giant) and is knocked down. It ignores evade, block and barrier. It cannot take a hero below 1 health in the first two chapters.
- **Broken** by any ultimate that hits the enemy during the wind-up. Reward: 1.5 s stun (the owner's stun length), 25 % of its maximum health as extra damage, and 30 mana to the hero who broke it.
- **Softened** by Sanctuary: heroes inside lose half as much. This finally gives the healer a job.
- **Auto never breaks on purpose.** It keeps using ultimates as today and only breaks by accident.
- Lin's own stun and stagger on basic attacks must not break it, or it breaks itself.

**Evidence.** I put a prototype into the simulator (3 m, 70 % for every heavy attack, 25 % extra damage, never deadly by itself, no mana reward, enemies starting at the strength of round 9, five-round fight):

| | Fights won of 16 | Heavy attacks broken |
|---|---|---|
| Never touching | 1 | 0 of 138 |
| Auto | 13 | 41 of 214 |
| Breaking on purpose | 15 | 198 of 265 |

At the strength of round 5 all three win (15, 16 and 16 of 16), but the lowest moment of any hero in round 5 is 0 %, 4 % and 35 %. **Be careful with one thing:** playing well beat Auto by only 0.1 to 0.9 rounds. The attack makes the player necessary, but the reward for breaking has to be tuned upwards, starting with the 30 mana. The mana, the milder 45 % and the softening by Sanctuary are my proposals and not tested.

**Who.** Fight (rule), VFX (ring and break), interface (bar), UI writer (one word for the break).
**It worked when** in the simulator, at the strength of the last chapter, never touching wins under 10 %, Auto 50 to 70 %, breaking on purpose over 90 %.

### 2. Story fights that differ and can be lost

**Problem.** `claude/next-join` already has winnable fights of 3 and 5 rounds, rewards and a result screen (`StoryRun.cs`, `HudResult.cs`). That is right and should ship first. But every chapter begins again at round 1 with the same enemies: `Foe.Hard` and `Foe.Fury` depend only on the round (`Arena.cs:76` there), never on the chapter. So all eight chapters are the same easy fight. In my runs of 1.23, which has the same formula, a team that was never touched got through the first five rounds 16 times out of 16.

**Change.** Add a start strength per chapter to the exponent: `1.12^(Round - 1 + start)`.

| Chapter | 1 | 2 | 3 | 4 | 5 | 6 | 7 | 8 |
|---|---|---|---|---|---|---|---|---|
| Start | 0 | 2 | 3 | 4 | 5 | 6 | 7 | 8 |

- Levels add 3 % each, so raise these once the team's usual level per chapter is known.
- One new thing per chapter, all from parts that exist: 1 warriors only; 2 the first giant and the heavy attack; 3 throwers behind the front; 4 the named giant (The Eldest); 5 more enemies at once, a gate to hold; 6 assassins who go for the healer; 7 knights in front of throwers; 8 the Lantern Eater, with two heavy attacks per round.
- Shorten the long fights: enemy health x 0.7. Tested together with enemy damage x 2.2 to 3, the middle time from an enemy's first wound to death fell from 7.8 s to 3.0 to 3.8 s. Alone it is untested, and the start strengths above were tested without it, so run the simulator again after both.
- Target 15 to 30 s per round. A designer of Teamfight Tactics names about [15 to 25 seconds](https://www.pcgamesn.com/teamfight-tactics/set-16-paris-open-interview) for a fight.

**Who.** Fight; story lead only for the names already written.
**It worked when** no chapter can be won untouched from chapter 5 on, and each chapter can be described in one sentence that fits no other chapter.

### 3. Fewer ultimates, and the player aims them

**Problem.** Four Lins fill about one ultimate every 4 to 5 s in late rounds (13 in a 57 s round). Each is a full-screen event, so none is. The game also chooses the spot, which is the interesting half of the decision.

**Change.**
- Tap: as today, the game picks the spot, but a heavy attack in reach always comes first.
- Hold for 0.2 s and drag: time runs at 0.25, the landing circle (its true damage radius) follows the finger from the hero, enemies inside light up with a thin edge. Let go to cast, drag back onto the picture to cancel. At most 3 s of slow time.
- Mana from ordinary hits x 0.6, damage of Dragon Flame x 1.5 (50 and 28 become 75 and 42).
- [AFK Journey](https://www.pocketgamer.com/afk-journey/combat-guide/) slows the battle for an ultimate cast by hand for the same reason: it turns a button into a choice.

**Who.** Fight, interface. **It worked when** there are 3 to 5 ultimates in a 25 s round and an aimed one hits at least one enemy more than an automatic one on average.

### 4. Sound and vibration

**Problem.** There is not one sound or vibration in the game: a search for AudioSource, AudioClip and vibration in `Assets/Game` finds nothing, on the newer branches as well. A study of impact feel names hit stop, [sound and camera](https://arxiv.org/pdf/2011.09201) as the main factors. One of the three is missing entirely, and more effects cannot replace it.

**Change.** `STATE.md:76` waits because downloads need the owner's yes. Sounds calculated in code need no download and no licence.
- Twelve sounds: light hit, heavy hit, critical hit, block, evade, enemy falls, heavy attack begins (a rising tone as long as the wind-up), heavy attack broken, ultimate, heal, round won, button.
- At most 8 at once; the same sound not again within 60 ms; pitch varies by 6 %; other heroes at 40 % of the leader's volume.
- Vibration only for four things: heavy attack begins, broken, a hero falls, own ultimate lands (20 to 40 ms).
- Two switches in the settings, sound and vibration.

The owner has asked for a sound setting but has not decided on sound itself, so ship it with the switch and say so.
**Who.** Fight; interface for the switches; UI writer for the words. **It worked when** somebody with closed eyes can tell a break, a fall and a won round apart.

### 5. Enemies that are not Lin

**Problem.** Enemies are Lin's body in dark navy: same braid, same bun, same fire on the limbs (`row.png`, `f300.png`, `status1.png`). They are dark on a dark grey-green floor. The story calls them the Unquiet; the picture says "bad Lin".

**Change.** The cheapest version first:
- No braid and no hair fire: a smooth hood or mask as the head shape, no fire on arms and legs.
- One body colour far from every hero, clearly lighter or darker than the floor, with a cold thin rim light. Test it in grey: enemy, hero and floor must be three different greys.
- One outline per role that can be read at 60 pixels: warrior broad shoulders, knight a shield as large as the body, assassin low and thin, thrower a tall staff or ring, giant with glowing cracks.
- It stays one model with exchangeable parts, so the phone draws nothing more.

**Who.** Design (shapes), fight (parts on the skeleton), VFX (no hero colours on enemies). **It worked when** in a grey picture of 400 pixels width somebody points out all enemies in two seconds.

### 6. A limit for clutter

**Problem.** In `f300.png` two heroes stand under "Evade", a critical 88, several bars, and "Burn" over "Stun". The round banner lies over the fighters (`row.png`, `status1.png`). One Dragon Flame hides everybody (`slam2.png`, `slam4.png`), while an ordinary hit can hardly be seen. The game allows 24 floating texts, 10 of them words (`Texts.cs:19`).

**Change.**
- Words over heads: only Stun, the break, Revive and Invulnerable. Evade, Block, Burn become a sign or motion. At most 3 words at once.
- Numbers: at most 8. Hits on the same enemy within 0.3 s add up. Damage of heroes who are not the leader is 70 % as large.
- Bars: full enemies show none; heroes only when below 100 %.
- Effects of heroes who are not the leader at half size and half brightness.
- Dragon Flame: nothing may cover a body 0.6 s after the impact; afterwards only marks on the ground.
- The round banner in the upper quarter, 1.2 s, never over fighters.
- The [League of Legends effects guide](https://nexus.leagueoflegends.com/en-us/2017/10/dev-leagues-vfx-style-guide/) puts clarity of play before beauty for this reason.

**Who.** VFX, interface. **It worked when** in ten random pictures of round 8 every living fighter's head and chest can be seen.

### 7. Heroes that need each other

**Problem.** Four copies of Lin and a healer who changes nothing (13.9 with her, 14.2 without). Lin evades, blocks, shields, heals herself and is the whole damage. One hero is the entire game.

**Change.**
- Join Lielle (`claude/lielle`) before any other content. New standard team: Lin, Lielle, Celestia, plus two more only until there are more heroes.
- Each hero once per team as soon as five exist. Until then at most two of one kind.
- Take Lin's self-protection down: evade 40 to 25 %, Fire Dome rest 7 to 10 s. She should need the healer.
- Columns must do something: front column takes 20 % less damage from the front and is chosen first by warriors; back column gains 20 % more mana but is the target of assassins.

**Who.** Fight. These touch the owner's numbers for Lin, so name them in the update note. **It worked when** the simulator loses at least 1.5 rounds without Celestia and at least 1 round with a foolish line-up.

### 8. The first three minutes

**Problem.** Title, a home page of white tiles, then a long help book of nine chapters with threat numbers and search ranges. The first two minutes of fighting contain nothing to do.

**Change.** The UI writer's eight hints (`Design/HINTS.md` on `claude/ui-writer-2-3c9048`) are good. Put them in and add the order of events:
- First start: title, chapter 1 (skippable), scene, fight. The home page appears only after the first win.
- Round 1: Lin begins with a full ultimate, hint "tap it".
- Round 2: the giant is not here yet, but one warrior begins a slow heavy attack (4 s) and the fight pauses once until the player has broken it.
- Round 3: free play. Then the reward and the home page.
- Advice from [Unity](https://unity.com/how-to/10-first-time-user-experience-tips-games) and [Apple](https://developer.apple.com/app-store/onboarding-for-games/) agrees: act early, one new thing at a time.

**Who.** Interface, fight, UI writer (one more hint). **It worked when** a new player has cast an ultimate within 60 s of the first start and broken an attack within 2 minutes, without having opened the help.

### 9. One art style, and a home page that shows the world

**Problem.** See part 3. The cards look like three artists, and the pages around them like an office program: grey gauges on the title (`title.png`), three nearly empty white tiles on the home page (`home.png`).

**Change.**
- Bring Lin's card to Lielle's standard: thinner lines, two shades per surface, a plain ground in one theme colour, no paper texture.
- Title and home: the temple court from the game itself as the background (a still picture, so it costs no battery), the hero large before it, buttons on dark translucent plates like in the fight.
- A lettered title instead of plain Roboto.
- Remove the three empty hero places and "Records", which repeats chapters 1 to 5.

**Who.** Design (cards, title), interface (pages). **It worked when** title, home, card and fight side by side look like one game.

### 10. Measure it on a phone

**Problem.** `START.md:289` says it was still not tried on a phone. Every effect so far was judged on a PC at about 7 ms a picture. Performance is guesswork.

**Change.** A hidden switch in the settings writes the average and worst frame time, triangles and battery per ten minutes into a file. Limits: round 10 with 8 enemies at 60 frames, worst one per cent under 25 ms, no throttling in 15 minutes. If it fails, first cut transparent layers, then the afterimages. **Who.** Release and VFX. **It worked when** the update note of each version carries this number.

### Order of work

1. Join `claude/next-join` with chapter strengths (2) and the hints (8).
2. The heavy attack (1) with its sound (4).
3. Clutter (6) and the enemies (5).
4. Aiming (3), Lielle and the healer (7).
5. Art and pages (9). Measuring (10) runs alongside from the first day.

---

## 3. The worst inconsistencies

| # | What | Where |
|---|---|---|
| 1 | Enemies and heroes are the same model, down to the hair and the fire | `row.png`, `f300.png`, `status1.png` |
| 2 | Three card styles: Lin with heavy black lines, a busy fire background and canvas texture; Celestia with thin soft lines on flat gold; Lielle flat blue with hardly any lines | `three-new.jpg`, `lin-now-new-lielle.jpg` in the design lead's `Design/cards/waiting` |
| 3 | The image generator's star mark is visible at the lower right of the hero cards. Choose a picture or a crop for the frame without it, within the tool's terms | `title.png`, `home.png`, `hero-Warrior.png`, `hero-Healer.png`, `heroes.png` |
| 4 | Celestia's light has two looks: pale white-gold petals for Sanctuary, neon green with crosses for healing | `celeste2.png`, `heal.png` |
| 5 | Dragon Flame is fine-lined and richly detailed, an ordinary hit is hardly there, enemy stars are teal scribbles | `slam2.png`, `hit2.png` |
| 6 | The ultimate banner shows an older Lin with another face than the portraits and the card | `ultimate.png` |
| 7 | White office-like pages against dark, painted cards and a dark fight HUD | `home.png`, `chapters.png`, `team0.png` |
| 8 | A healer of white light has a passive called "Gentle Flame", while fire is Lin's theme | `Celeste.cs:112` |
| 9 | Skill pages: about eleven lines of small text in many colours for Sanctuary | `hero-Healer.png` |
| 10 | The hero is Celestia for the player and Celeste in the code and in object names | `Celeste.cs`, `Arena.cs` |

## 4. Bugs and rules that contradict each other

1. **Every story chapter is equally strong** (`claude/next-join`, `Arena.cs:76`). The most important one; see change 2.
2. **Defeat is a dead end in 1.23.** One button, and Back does nothing (`HudPages.cs:126`, `Hud.cs:64`). The result screen on `claude/next-join` seems to solve it for story fights; check the endless fight as well.
3. **Arrow marks the owner forbade are still drawn.** `Resources/Area.shader:5` and `:113` put arrows of two hooks around Dragon Flame's landing circle (seen in `f760.png`). `STATE.md:63` lists it as open, and the notes of 1.21 say they are gone.
4. **"Your best so far" also appears for a round that only equals the old best.** `Best` is already set when the round begins (`Arena.cs:61`) and the page asks for "at least as high" (`Hud.cs:111`).
5. **The help gives advice that does not pay.** `help.txt:86` and `:178` tell the player to save ultimates for the giant or a crowd. In the simulator that is no better than Auto (13.6 against 13.9). Change 1 makes the advice true.
6. **A leader rule nobody is told.** Tapping a portrait changes the team's targets (`Targets.cs:100`). Either say it or replace it: tap an enemy and the team prefers it for 6 s. I would replace it.
7. **Sanctuary and Vow of Light:** `STATE.md:51` has the owner's newer wish (0.95 m, teleport and three pulses), while `Design/FIGHT.md:73` and `Celeste.cs:253` still have 1.9 m.
8. **Auto has two defaults:** on in `Hero.cs:92`, off in the saved settings. The saved one wins, but a check without it tests another game.
9. **Recruiting gives nothing.** The player owns both heroes that can be drawn, so every draw is shards, and shards have no use (`Amounts.cs` on `claude/next-join`; the UI writer found the same). Hide it until Lielle can be drawn.
10. **Skill texts show level 1 damage at every level,** and the hero page shows walking speeds the fight does not use (found by the UI writer, `Teams/words.md`).

## 5. What to stop doing

- **Stop tuning rules nobody can see:** threat values, search range, locks. Four line-ups end within half a round of each other, and so do Auto and careful play.
- **Stop raising enemy numbers to make it exciting.** Without an attack the player can answer it only makes defeat come sooner (tested).
- **Stop explaining.** A rule that needs a help page and gives the player nothing to do should leave the help.
- **Stop polishing Dragon Flame.** It is already the loudest thing on the screen. The ordinary hit, seen a hundred times more often, needs the work.
- **Stop keeping systems without a user:** poison and the five draft kits are in the code and in no fight.
- **Stop fielding four Lins** and calling it a team.
- **Stop building shop, missions and draws** until a fight can be lost by playing badly and won by playing well. Rewards for a fight nobody has to play make it duller.
- **Stop judging effects on the PC in single pictures.** Judge them in round 8, on a phone, with sound.

---

## Sources

[AFK Journey combat guide](https://www.pocketgamer.com/afk-journey/combat-guide/), [League of Legends effects guide](https://nexus.leagueoflegends.com/en-us/2017/10/dev-leagues-vfx-style-guide/), [effects tips](https://www.vfxapprentice.com/blog/10-league-of-legends-vfx-design-tips), [impact feel study](https://arxiv.org/pdf/2011.09201), [Unity on the first minutes](https://unity.com/how-to/10-first-time-user-experience-tips-games), [Apple on onboarding](https://developer.apple.com/app-store/onboarding-for-games/), [Teamfight Tactics interview](https://www.pcgamesn.com/teamfight-tactics/set-16-paris-open-interview), [Riot on player influence](https://riotgames.com/en/news/dev-teamfight-tactics-reckoning-learnings), [warning before enemy attacks](https://gamedeveloper.com/design/enemy-attacks-and-telegraphing), [Chaos Zero Nightmare combat](https://www.prydwen.gg/chaos-zero-nightmare/guides/combat-explained). I read these as search summaries, not as full pages.

The simulator runs are in `C:/Users/hangu/AppData/Local/Temp/claude/s/022844040246/scratchpad/copy` (`f_*`, `d_*`, `g_*`, `r_*`, `t_*`; the prototype of the heavy attack is in `Tools/sim/Review.cs` there). No repository was changed.
