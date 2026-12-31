# UI writer team

Held by: the Claude UI writer lead, a side session of the coordinator (`local_1269bfa5-8fc0-4a4b-aac2-a014d2d3417f`), since 30 December 2026, branch `claude/kind-kowalevski-0dda09`.

## Mail page and daily gift letter (sent to the Interface lead, 30 December)

For `claude/interface-menu-mail`; not built or seen in Unity. `shop.gift`, `shop.free` and `shop.taken` go; `shop.note`, `hint.mark` and the help book stay as they are. A patch line is owed for the version that brings it.

```
mail.gift.title = Daily gift
mail.gift.from = The Gloamfire team
mail.gift.text = Here is your gift for today. This letter is kept for 7 days.
mail.claimall = Claim all
mail.delete = Delete claimed
mail.count = Letters: {0}
mail.left.days = {0} d {1} h left
mail.left.hours = {0} h left
mail.left.soon = Under 1 h left
where.gift = Daily gift by mail
```

## Shade and outline setting, and draft patch lines (30 December)

Sent to the Interface lead; not built or seen in Unity.

```
set.ink = Shade and outline
set.ink.note = How strong they look on fighters
set.ink.0 = 100%
set.ink.1 = 75%
set.ink.2 = 50%
set.ink.3 = 25%
```

Patch lines, final, checked against `claude/interface-menu-mail` `034092e9` by reading the code, not in Unity. For the release that carries that branch:

## Screens
- The main menu has a new look.
- The daily gift now arrives as a letter in your mail, where it is kept for 7 days.
- Mail: you can now claim every letter at once, and delete the letters you have claimed.
- Settings: you can now choose how strong the shade and outline on fighters are.
- Windows: Settings now offers display mode, resolution and, on NVIDIA RTX graphics cards, DLSS.

## Patch lines of 1.36 (sent to the Release lead, 30 December)

## Heroes
- Lin now looks closer to her card, with her braid over her left shoulder and her side hair lying close.
- Every hero now has a firmer shade and outline.
## Fight
- Lin's brows no longer cover her eyes in a fight.
- Each hero now stands in her own way, and her basic attacks have their own wind-up and follow-through.

## Windows display settings (sent to the Interface lead, 30 December)

Proposed keys for `screens.txt`; not built or seen in Unity. Resolutions show as numbers, like `1920 x 1080`.

```
set.group.3 = PC
set.window = Display mode
set.window.0 = Window
set.window.1 = Borderless
set.window.2 = Full screen
set.resolution = Resolution
set.dlss = DLSS
set.dlss.0 = Off
set.dlss.1 = Quality
set.dlss.2 = Balanced
set.dlss.3 = Performance
set.dlss.4 = Ultra performance
set.dlss.line.0 = Drawn at full\nresolution
set.dlss.line.1 = Sharpest picture,\nsmall speed gain
set.dlss.line.2 = Even picture\nand speed
set.dlss.line.3 = Softer picture,\nfaster
set.dlss.line.4 = Softest picture,\nfastest
set.dlss.none = Needs an NVIDIA\nRTX graphics card
```

## Patch lines of 1.35 (sent to the Release lead, 30 December)

They replace the three lines under "Attack texts" below.

## Heroes
- Every hero's basic attack now has an effect of its own, told in the skill marked Attack.
- Lielle no longer speeds up after an evade, and Eva no longer gains a bonus after a dash.
- Lin has finer hair, face and clothes, and Mor's dark wolf is now bigger and heavier.
## Fight
- Swords and spears now hit with the blade, and heroes move with more life as they wait, strike and take hits.
- Lin has new poses, with a deeper wind-up before her blows and a longer swing after them.
- Story chapters have new strengths to match the new basic attacks.

## Attack texts (30 December), branch `claude/words-attack`

Built on the Fight lead's `claude/fight-attack-passive`; merge the two together. Every skill tagged Attack now tells what the basic attack does (`Design/ATTACKS.md`): `Kit.cs`, Third Light in `Celeste.cs`, four lines of `playground.txt`, the line about renewed stacks in `help.txt`, the sources in `Design/WORDS.md`. Lielle's evade chance stays on Like Water as its last line.

One change besides text: `Glossary.cs` now raises `wavedamage` with the hero's level, as `HeroAttack.cs` does with the damage.

Checked: `Tools/compile.sh`, `Tools/comments.py`, every number and mark of the skill texts exists, `run.sh attacks 4` 0 WRONG. **Not checked, needs Unity:** `WordCheck` and `touch` (whether the longer texts fit their cards, most of all Follow My Arrow, Rising Flame and Red Trail).

For the Fight lead: the playground button Like Water still shows only an evade, which is now the smallest part of the skill.

Patch lines, for the release that carries the fight branch, under `## Heroes`:

- Every hero's basic attack now has an effect of its own, told in the skill marked Attack.
- Lielle, Like Water: no more speed after an evade; the end of her attack now hits the enemies nearby.
- Evamor, Unseen Step: no more bonus after a dash; Eva's hits now lower defense.

## Patch lines of 1.34 (sent to the Release lead, 30 December)

Line 2 stands alone so that it can be dropped if the angel and the wolf do not pass in Unity.

## Heroes
- Lielle has a new body, and Lin's braid and coat now move with their own weight.
- Evamor: her angel and dark wolf forms now have bodies of their own.
## Fight
- Story fights are plain now: no blessings, lantern lights or attacks from behind, only the warning before a boss's blow.
- Enemy soldiers are rebuilt in the same style as the heroes, now with a silver archer and a golden war mage.
- Tanks no longer pace back and forth in one place, and now go straight to their target.
## Screens
- Severine, Nashira, Isveig and the class passive have painted skill pictures, and class buttons fit their words.

## Team screen before a fight and summon screen (30 December)

For a release after 1.30; the screens are on the Interface lead's `claude/admiring-cannon-b15af6` (`fcd4d49e`). Two keys in `screens.txt`:

- `ready.foes` = Enemies (the heading over the enemy pictures; their code already shows it once the key exists).
- `recruit.hero` = View hero (a button on the summon screen that opens the chosen hero's page). Not wired: the Interface lead adds the button, and Back on the hero page must then return to Recruit.

The other words on the two screens were read against `Design/WORDS.md`; none changed. Not seen in Unity.

## Where it stands: wrap-up of 29 December, read this first

The Orca lead stopped on the owner's word ("time to swap to claude. wrap ur work all now"). Go on from here. Branch `claude/ui-writer-lead-4` holds this note and is pushed; the last commit before the note was `0a2aa9c6`. No worker, no background job, no lock held. Nothing is half written.

**Done and in `main` (`f203a165`):** every `claude/words-*` branch below except the two for the new Evamor.

**Pushed, not in `main`:**
- `claude/words-evamor2-play` `37b28007`: playground lines, role line, Twinsoul help card, three help lines. It is already joined into `claude/evamor-2` (`cfd1e494` when checked), where the class also reads Twinsoul. Not seen in the running game by the writer.
- `claude/words-evamor2` `9b1f6f41`: the design of names and texts, `Design/EVAMOR2_WORDS.md`. It is on no other branch. The code has its texts; where the two differ, the code is newer (Guarding Light says mini stun there).

**Next steps:**
1. Patch lines for the new Evamor when `claude/evamor-2` ships (none are written; the 1.27 lines stay as history). Check her texts against the final code first: the numbers and AUTO changed after the words went in.
2. A patch line for the graphics row, once a released version shows it (`HudSettings.cs`, `if (Levels)`), if no line has named it.
3. Check the new words by eye in the game; the team has not seen them there.

**Worth knowing:**
- The text check (`WordCheck.cs`) refuses forms such as "stunned" or "pushes" in skill texts. One such word left the panel beside In Her Shadow empty in 1.27.
- Patch lines: `## Heroes`, `## Fight`, `## Screens`, six lines at most, 120 letters each; the first two show in the update notice.
- Text files may be CRLF or carry a BOM; keep their bytes as they are.
- Limits on wording (Evamor's light and Mor's name, the first lie kept apart from the tale of the gods) are in this note below and in `Design/WORDS.md`.
- Evamor's light: never "dawn", "morning" or sunrise gold, and no word of where it comes from or which god sent it ("Heaven" is the owner's word and fine for ultimates). Mor never lies. The Story lead's limits on "hunt", "prey" and a girl beside a wolf were withdrawn after the owner's answer.

## Patch lines of 1.26.4, the whole version (sent to the Release lead, 29 December)

Columns (`claude/words-columns` `2e092cbe`) and the Interface work (`claude/interface-realms` `21540d3b`). Six lines, the release tool's limit. They replace the five column lines further down.

## Fight (heading in the notes)
- Columns now give bonuses: 40 shared defense stacks in 1, 30 attack stacks each in 2, 25% faster mana in 3.
- Columns 2 and 3 need a living hero in front. A column now holds three at most, and extra heroes move over.
- Story: chapters 3 to 8 are now stronger.

## Screens (heading in the notes)
- Sound: the places and the weather can now be heard, with their own volume, and fight sounds are clearer.
- The world: it now has seven pages, with the realms of Argenmere and Orisande.
- The hero stories and the text of chapter 7 are new.

## Evamor's playground board (sent to the Fight lead, 29 December)

`claude/words-evamor-play` `c9991be6`, from `claude/evamor-join` `d2cdb550`: sixteen lines in `playground.txt` and `role.Evamor` in `screens.txt`. Still to write for Evamor: patch lines. Her story tab and spoken line are the Story lead's.

## Recruiting, stars and the hero page (sent to the Interface lead, 29 December)

`claude/words-recruit` `7969e6e4`, from `claude/interface-recruit` `8c7b182f`: the words in `screens.txt`, "Each star adds" in the help book, and the fact `stargain` in `Glossary.cs`. Not compiled. Patch lines of this release are still to write. With heroes locked again (`Amounts.Unlocked` off), `recruit.shards` and `recruit.sure` still hold.

## Heroes page and team page (sent to the Interface lead, 29 December)

For `claude/interface-alive`; team.full goes with `claude/balance-126` (three heroes to a column).

- `heroes.none` = No hero matches your filters.
- `team.full` = A column holds {0} heroes at most.
- `team.wrong.far` = Ranged and support heroes cannot stand in front.
- `team.wrong.near` = Melee heroes cannot stand in the back.
- `team.hint` = Drag heroes to move or swap them, from the list to add them, or off the field to remove them.

## The columns (sent to the Fight and Interface leads, 29 December)

`claude/words-columns` `2e092cbe`, from `claude/balance-126` `c9f0fb33`: a help entry "Columns" (States), a line on the Mana card, `team.full`, four `team.gives.*` keys for the team page (not wired yet), and the fact `colmost`. Not compiled. Merge it with `balance-126` when that ships.

Patch lines of that release, to send to the Release lead when asked:

## Fight (heading in the notes)
- Columns: column 1 now gives 40 defense stacks, shared by the heroes who stand in it.
- Columns: each hero in column 2 gets 30 attack stacks while a hero lives in column 1.
- Columns: in column 3, mana fills 25% faster while a hero lives in column 1 or 2.
- A column now takes three heroes at most. A saved team with four in front has its fourth moved to column 2.
- Story: chapters 3 to 8 are now stronger.

## Patch line of 1.26.3, sent to the Release lead (29 December)

Checked against `claude/vfx-lead-4` `734479d6` (the code, not the film). "Quick moves", since Celestia has no evade.

## Heroes (heading in the notes)
- Lin, Lielle and Celestia: each now leaves her own trail on quick moves: embers, water drops, or light and petals.

Second line, for `claude/unlock-all` `a38d46b6` (everybody has every built hero):

- Every player now has Lin, Celestia and Lielle. Add them to your team with Choose heroes on the Team page.

With it go three texts in `screens.txt` on this branch: `recruit.title`, `recruit.rule` and `item.tickets.text`. They say that a draw gives shards. **When the new recruiting comes, or `Amounts.Unlocked` is turned off, write them again.**

## Evamor's element (sent to the Interface lead, 29 December)

The word on the hero page is **Spirit**, from the owner's "world spirit, life and death" (`Teams/confirmed/twins.md`).

## Patch lines of 1.26.2, sent to the Release lead (29 December)

Checked against `claude/interface-lead-4` `68556c7f` and the pictures in `D:\AnimeArt\HeroGacha\interface\small\after`; not seen on a phone.

## Screens (heading in the notes)
- Text, buttons and bars are now smaller, in menus and in fights, so you see more of the picture.
- Story: the talks now take place in a temple court with lanterns, and the text box is gone.
- Hero page: every hero now stands in the same place, and you see her whole card picture.
- Victory and defeat: the white board is gone, and your hero now stands in the temple court.
- Title screen: the painted view from the home screen now lies behind the heroes.

## Volume labels (sent to the Interface lead, 29 December)

For `claude/sound-surroundings`, which is not in 1.26.2: `set.surround` = Background sounds, `set.volume` = Main volume. For `claude/interface-music-row`: `set.music` = Music. The release that ships it needs a patch line for the new sounds.

## Patch lines of 1.26.1, sent to the Release lead (29 December)

The six lines of 1.26 are in `notes.txt` on `main` word for word (checked).

Certain (the first line has no heading and stands on top):

- Sound: you now also hear rewards, level ups, a new hero, a lost fight, a falling giant and Lielle's attacks.

## Heroes (heading in the notes)
- Lielle: her skirt no longer collapses, and now hangs as it should.

Only if they get in, also under Heroes:

- Celestia: her four skills have new pictures.
- Lin and Celestia: their card pictures are now sharper.

The game is now named **Afterquiet** (the coordinator's pick; the owner asked for a new name). Player texts use that name. The package id, folders and file names keep the old one.

## The owner's words (28 December 2026)

- "I need đeicated ui wrtier that learrn and write ui with cavemen lifted. Diff from story teller. This guide go read chaos zero night mare, epic seven then do job. Interface now apply csvemnen rule"
- "Help ui and desc need to go learn from pro. Arknight or chaoszero nightmare or epicsevn 7"
- "Help and tool need rewriten as cavemen is lifted. Alsso help remove redundsnt like menu fight. Also ur tabe on class is wrong as not all char have those u defined"
- "ur wrtien sound like shit"
- "their word is final as in put in the game and do not change"
- "Desc need more detailed exaplination"
- "Each help category should define in same format. Csn put n/a or nothing special on detail dont have"
- "No need hero specific like this"
- "Change the write so all wording is in 1 format. Should write pushed or pushes. Just push is better"
- "Instead of knock away. Say pushed back and knockdown is better"
- Tooltips say only the effect, no looks and no durations. A rate reads "2 damage/sec for 6 s".
- No chevrons anywhere in the game.
- When wrapping up: "start wraping up for claude session. delete all un use claude session"

**Area:** every word a player reads in the interface (skill texts, explanations, help book, labels, words over the heads, messages, patch notes) and `Design/WORDS.md`. Not the story, not layout or screen code (Interface lead), not rules or numbers (Fight lead). First brief: `D:\AnimeArt\HeroGacha\work\briefs\ui-writer-1.md`.

## What is rewritten

- [x] Study, written in `Design/WORDS.md`, "What the other games do". The official Chaos Zero Nightmare and Epic Seven pages did not open: the company web proxy on this PC blocks the "Games" category in the browser. It was not worked around.
- [x] Texts taken over from the Interface lead (`claude/interface-lead-2`, `6abb4a97`).
- [x] Help entry for the camera, `08ac8127`.
- [x] Second pass, `1b24ad9e`: the help book (`help.txt`, 9 categories, checked against the code), the explanations (`Glossary.cs`), Lin's and Celestia's skill texts (`Kit.cs`, `Celeste.cs`), older patch notes (`notes.txt`) and one pause button, "Restart from round 1" (`HudPages.cs`).
- [x] Main 1.20 merged, `f88690de` (Third Light: "In place of every third attack"). Do not take `7b3a1505` alone: it lacks two of Celestia's skill texts.

## What has shipped

All of the above, in 1.21 (build 21), with its two patch note lines.

## Words for the playground and the pause menu (sent to the Interface lead, 28 December)

In the branches, not yet in `main` or seen in Unity (Interface lead, 28 December): the menu lines in `claude/interface-pause-menu` (`109b4c88`); Everyone, the board title, Repeat and the counter notes in `claude/interface-lead-3-dd015b`; Reactions, All in front and Weak point sent to the Fight lead for `Playground.cs`. All fit unshortened.

| Where | Stand-in | Final |
| --- | --- | --- |
| Tile with the person sign | Common | Everyone ("Common" reads as a card rarity in a gacha game) |
| Title of that board | Common | Everyone  ·  Shared moves |
| Heads | Counter, Her own way, Fall | unchanged |
| Head | Take a hit | Reactions (the help book's name) |
| Counter buttons | Block and counter, Evade and counter | All in front, with the note "after a block"; Weak point, with the note "after an evade". With no room for a note: "After a block", "After an evade" |
| Loop key | Over and over | Repeat |
| Pause menu, under Heroes | empty | the count: "2 heroes", "1 hero" |
| Pause menu, under Playground | empty | Try a hero |
| Restart tile | Restart, from round 1 | unchanged |

## Words for the title and home screens (sent to the Interface lead, 28 December)

Branch `claude/interface-home`, `HudHome.cs`; drawings in `D:\AnimeArt\HeroGacha\interface\pictures\ui2`.

| Where | Word |
| --- | --- |
| Title screen, under Afterquiet | Tap to start |
| Home, big button (opens the chapter list) | Story |
| Chapter list, heading | Story |
| Chapter page, orange button into the fight | Fight |
| Home and pause menu, tile for the world's story, and that page's title | Records |
| Home, tile for What's new | News |
| Under the hero's name | Fire warrior, Light healer |

All of these are in `claude/interface-home` (`370eb3db`). The hero page's tab stays Story: it is that hero's own story. The later screens come screen by screen; check each word against what the screen does today.

## Words for the screens behind the saved progress (sent to the Interface lead)

`Assets/Game/Resources/screens.txt`, written for `claude/interface-screens` (`1aef2fd6`); the finished file went to the Interface lead through the session notes. Checked against the code:

- Missions count story fights only, so both fight missions say so. A giant comes in round 5, so the first chapter's fight (3 rounds) has none.
- Shards have no use yet, so no line promises or mentions one.
- "Level up" everywhere instead of "Raise", and "Level 12" instead of "Lv. 12".

## What is left

- [x] Game name in the update line (`Updates.cs`, "Allow installs for Afterquiet"). `productName` in ProjectSettings still says Hero Gacha; it has to change in the same release, or Android's settings show the old name (STATE.md).
- [ ] See the words in Unity once the Interface lead has put them in; shorten what does not fit.
- [ ] The second-pass texts are out in 1.21, and the Interface note reports 0 failed checks. Nobody has reported looking at them by eye: look at the help cards, both hero pages (the skill cards must fit at size 20: Rising Flame, Fire Dome, Third Light and Unbroken Vow are the ones to watch), the Burn and Warrior help cards and the pause menu.

## Patch note lines for 1.23 (sent to the Release lead)

1.23 holds the two new cards, the screens fitted to the 5:7 shape and the one size for the orange buttons. The Windows version gets no line: the notes are read on the phone, and it changes nothing there.

`## Heroes`
- Lin: a new card picture. It is a still picture now, and the moving card is gone.
- Celestia: a new card picture.

`## Screens`
- Hero cards have a new shape, and the screens that show them are fitted to it.
- The main orange button is now the same size on every page, so Story and Resume are smaller.

## Patch note lines for 1.24

Checked against `claude/interface-124` (`ccc496be`); not seen in Unity or on a phone by the writer. Draws and the gem shop are hidden in 1.24 until Lielle can be drawn; missions, mail and the daily gift are in (coordinator). Scenes, hints and the new hero page are not in that branch. The first three lines have no heading.

- Your progress is now saved, and story fights give coins and training books to level up your heroes.
- Missions, mail and a daily gift are new, and give you more coins and training books.
- Story: each chapter now opens when you win the fight before it.

`## Heroes`
- Celestia, Unbroken Vow: after it she now moves to a safe place and pushes back enemies three times.
- Celestia, Sanctuary: it is now smaller, the size of Lin's dome, so it reaches fewer enemies.

`## Screens`
- Skills: tap one on a hero's page to read it large, with each marked word explained, and to try it.

If the VFX branch (`f2e1a6ad`) is in too, this line comes last under Heroes, and the Skills line goes out: "Lin: her fire is new, with moving flames, smoke and embers."

## Patch note lines waiting for the version after that

- Crushing blow: a slow, heavy attack of your enemies. Any ultimate that hits the enemy interrupts it.
- Story: each chapter now has its own rule, shown on its page before the fight.
- Tap an enemy to send your free heroes to it.
- Damage numbers have new colours: critical hits are orange and larger, damage to your heroes is red.
- Playground: moves are now in a list with tabs, each with a short line and a play button. (in 1.24 already, there was no room for a seventh line)
- Story: the heroes now talk before and after each fight.
- Hero page: a new look, with the hero large beside the numbers and skills.
- Short hints now help new players through their first fights.
- Barrier: it now shows as a halo of six parts behind the head, and each part is a sixth of it.
- Fewer words and numbers now appear over the fighters at the same time.

## Playground lines and the skill page

The lines stand in `Assets/Game/Resources/playground.txt` on `claude/interface-buttons-join` (`fe82b38b`), the same as `Design/PLAYGROUND_LINES.md`; change them in the game file. The skill page's button is "Try it" (the code still says "Playground" until the Interface lead changes it).

## Unbroken Vow's skill text

The line for the move to safety and the three pushes, and the `vowpulses` number, are in `claude/next-join`. Still to see in Unity: the card was already one of the longest.

## Name panel of the hero page (sent to the Interface lead)

One sentence on what the hero does in a fight, at most 100 letters. The hero's spoken line on the same page is the Story lead's.

- Lin: Fights up close, grows stronger with every hit and strikes back after a block or an evade.
- Celestia: Stays back to heal and protect her allies, weaken enemies and revive the fallen.

## Waiting for the owner

Nothing about these texts.

## Known small points

- The Duel entry says "after a short while": the 4 s is a private constant (`Ranked.Together`, fight lead). Make it public to name it.
- The classes that are not in the game as heroes (knight, assassin, mage, ranger, supporter) still have their draft skill texts; nobody reads them.

## The read-through as a new player (28 December 2026, night; the lead now runs on Opus 5.6)

Order of the coordinator: Lielle's texts, every word in the order a player meets it, hints for the first minutes.

- **Lielle:** names, skill texts, glossary words, help and playground lines in `Design/LIELLE_TEXTS.md`. The story lead has agreed to all five names; the fight lead builds from it.
- **Hints and screen words:** `Design/HINTS.md`, words in `screens.txt`. The interface lead places them.
- **Changed in the game files:** `help.txt` (Round and Giant fit the story fights, a round skill medal that no longer exists, levels, flying knee, "m/sec" as on the hero page), `Celeste.cs` (Third Light: "heal the ally with the lowest health by ...%"), `Glossary.cs` (facts `giantevery`, `roundcoins`, `gain`), `Design/WORDS.md`.
- The code compiles with `Tools/compile.sh`. Not seen in Unity: the card "Round" of the help is the fullest one and has to be looked at.

### Where text and code did not match

| What a player read | Whose | State, 23:40 |
|---|---|---|
| "Endless fight", "Best" and five dots in a story fight | Interface | Gone (`a7840eda`) |
| The AUTO button had only a sign | Interface | Gone (`a7840eda`) |
| "Records" | Interface | Now "The world"; the page itself goes out with the review's point 9 |
| Hero page, Movement speed 5.6 and 5.0 m/sec | Interface | Gone: `Travels` in `HudBook.cs` takes the speeds of the fight |
| Skill texts show the damage of level 1 at every level | Fight | Decided by the coordinator: a fault of the game, the fight lead makes the text show the real number. Not built yet. `Hero.Boost` holds `Grown` (3% a level), `Glossary.Fact` does not |
| "Recruit: get a hero", while a new player owns both | Coordinator | Settled: draws are hidden in 1.24 |
| Shards are counted and shown, and nothing uses them | Coordinator | Settled with the draws |
| "Level up your heroes, then try again", while books run out | Interface | Gone in `claude/interface-124` (`245253e7`): a giant gives 1 book on every win and 3 on the first. Before that: with shop, daily gift and missions hidden, a player gets 12 training books in all (5 at the start, 1 for the first giant of chapters 2 to 8), enough for 12 level ups |

### Later that night

- 1.23, last under Screens, sent to the release lead: "Fight: each hero's face is now shown closer and at the same size, and the skill pictures are sharper."
- The enemies of Story mode are called **the Unquiet**, the same word for one or many (story lead's name, open to the owner's change). The help and the skill texts keep "enemies", the word of the rules.
- **Lielle:** her texts stand in `Kit.cs` and `Glossary.cs` on this branch, in the fight lead's own names for the numbers. What waits until she can be played: `Design/LIELLE_TEXTS.md`.
- **For 1.25:** `Design/HEAVY_ATTACK_WORDS.md` holds the crushing blow, the interrupt, sound and vibration, and one line for each chapter's rule. The chapter lines are final since 29 December (`claude/next-125`, `0720d3f6`). The sound words are in `screens.txt`.

### Words for `claude/interface-124`, sent to the Interface lead, who puts them into `screens.txt`

| Key | Words |
|---|---|
| `settings.frames` | Last fight's frame times |
| `settings.frames.middle` | Half under {0} ms |
| `settings.frames.slow` | 95% under {0} ms |
| `settings.frames.none` | Play a fight first |
| `item.coins.text` | Used with training books to level up a hero. |

**Story is the only game mode** (owner, 28 December 2026, `Teams/confirmed/game-rules.md`). No text for players names an endless fight or a best round.

## Evamor, the hero of two bodies (1.27)

Rules: `Teams/confirmed/twins.md` (`4060e85f`). Skill names by the story lead, agreed to on 29 December 2026. The hero's names are final, by the owner's word of the same day (earlier drafts: Evyn & Nyve, Evan):

- **Evamor:** the whole hero while both stand.
- **Eva:** the black one, life; a knight when alone. The big sister: she, her.
- **Mor:** the white one, death; a ranger when alone. The little sister: she, her. Her name sounds like "more", so no text puts it where "more" would make sense too: "Mor marks three enemies", never "Mor damage" or "heal Mor".

When one falls, the name on the health bar becomes Eva or Mor.

| Form | Skill | Ultimate | Passives |
|---|---|---|---|
| Together, supporter | Tipping Scale | Full Circle | In Her Shadow; The Other Half |
| Mor alone, ranger | Numbered Days | Last Snow | |
| Eva alone, knight | Come and Try | Sheltering Night | |

**The eight texts are in `Kit.cs`** (`claude/words-127`, on `claude/evamor` `fcd0fc7a`), their numbers in `Glossary.Fact`, and the word check reads them; not seen in Unity. Still without words: the class passives of supporter, ranger and knight (the rules give them none), and `role.Evamor` and her spoken line for the hero page, needed once a player can choose her. What the rules call a shield is a "barrier" in the texts, the word the game explains already.

## Attack and defense stacks (1.26)

Everything is in `Design/STACKS_WORDS.md`, the rule for texts in `Design/WORDS.md`. "+30 defense stacks", "-15 attack stacks"; Weaken and Defense break go. The texts are in the game files, joined with the signs on `claude/interface-126` (`e1668172`); `claude/words-126` goes on from there. Lielle's (`Design/LIELLE_TEXTS.md`) follow when she can be played. Never into 1.24 or 1.25. Not seen in Unity yet.

## Patch lines of 1.25, final, with the release lead

(no heading)
- Story: your heroes now talk before and after the fight of each chapter.

## Fight (heading in the notes)
- Crushing blow: a new slow attack that block and evade cannot stop. Any ultimate that hits will interrupt it.
- Chapters: each one now brings something new to its fight, from a first giant to lights you must protect.
- Tap an enemy to send your free heroes to it.
- AUTO: your heroes now wait for a good moment to use their ultimates.
- Enemies: the Unquiet now have bodies of their own, in a cold blue-green light.

Sound is off in 1.25 and no text for players names it. The heading "Sound and vibration" needs no new word: the settings leave it out without sound (`5169036b`), and "Vibration" stands as one more line.

## Patch lines of 1.25.1, sent to the release lead, cut to what is in at 05:15

## Heroes (heading in the notes)
- Celestia: she now fights in a body of her own, with her staff in her hand.
- Lin, Rising Flame: round balls of fire now close around her fists and feet, and leave a trail.
- Lin: she now stands in a new boxing guard.
- Lin: a new card picture, with her dragon as a ring around her.
- Lin: when she leads the team, her steps now burn from her first hit on.
- Lin, Fire Dome: a ring of fire and smoke now burns at its foot, and the ground stays scorched for a moment.

Spare: "Celestia: her card picture now moves." The new shell of the Fire Dome is switched off and gets no line.

Two more for 1.25.1, sent the same night:
- Fight: "Heavy blows: broken ground, with its craters, slabs and cracks, now shows on phones too."
- Screens: "Home: the first screen is now one painted view, with the menu at its right edge."

Six lines at most: drop Lin's burning steps first, then the Fire Dome ring, then Celestia's moving card. If the home screen is in, its line stands first, without a heading.

**1.25.1, final at 04:50** (replaces the two lists above): Heroes: "Lin, Rising Flame: fire now closes around her fists and feet, and flows out behind her blows." / "Lin, Fire Dome: it is now a ball of fire that climbs from the ground, and you still see who is inside." / "Lin: she now stands in a new boxing guard." / "Lin: a new card picture, with her dragon as a ring around her." / "Lin: when she leads the team, her steps now leave low flames from her first hit on." Fight: "Heavy blows: broken ground, with its craters, slabs and cracks, now shows on phones too." Only if they get in: Celestia's body (first under Heroes, steps line out), the home screen (top, no heading, guard line out).

## Patch lines of 1.26, six (with Lielle and sound, final 29 December, morning)

(no heading)
- Lielle: a new assassin you can draw with recruit tickets. Recruiting and the gem shop are now open.
- Sound: fights and buttons can now be heard. Switch it off or turn it down in Settings.

## Heroes (heading in the notes)
- Lin: her chance to evade is now 25% instead of 40%.
- Lin, Fire Dome: she can use it again after 10 seconds instead of 7.

## Fight (heading in the notes)
- Attack and defense bonuses are now stacks. Each stack is worth 1%, and plus and minus cancel out.
- Ultimates: slide from the picture onto the field to choose where yours goes.

Left out for the limit of six: the moving cards of Celestia and Lielle (looks only).

The sound line is for a build with `Cues.TenNew = false` (`c89938c1`). If the ten are switched on before delivery, it says "fights, buttons and rewards".

## Story in the order of time (29 December, with `claude/words-story` 51870e54)

Interface words are on that branch, on top of `claude/interface-team` f60c80c1. Patch lines for the version that brings it, no heading, on top:
- Story mode now begins fifty years ago, on the night Lin's village fell.
- Story: Lin, Celestia and Lielle now travel the old road, past seven lanterns.
- Story: the chapters before the night Lin's village fell are still to come. What you have won stays.

The third line's last sentence holds only if progress is still counted by the fight's own number, as STORYMODE.md says.

## 1.27, Evamor (29 December)

Skill wording on `claude/words-evamor` ea3260af, on top of `claude/celestia-stance` 5b4b61db; sent to the Release lead with these patch lines:

(no heading)
- Evamor, the twin sisters Eva and Mor, is a new hero. Every player has her now.

## Heroes (heading in the notes)
- Evamor takes one place in your team. Add her with Choose heroes on the Team page.
- Evamor: a support hero. Eva fights up close and Mor shoots from afar, and together they strengthen the team.
- Evamor: when one sister falls, the other fights on alone, with skills of her own.
- Celestia: she now has her own body, with staff and robe. She stands straighter and never runs.

**Lin alone** (`claude/lin-alone` cfe8f3cf ships in the same version): `rule.1` is changed on `claude/words-story`. One more patch line for that version:

## Fight (heading in the notes)
- Story: Lin fights the first battle alone, with a full ultimate. Your team is back after it.

**Sixth line of 1.27** (design lead's new hero pictures, 9f556660), under Heroes:
- Lin, Celestia and Lielle have new pictures. The cards of Celestia and Lielle no longer move.

**1.27.1** (29 December), under Heroes. `claude/words-shadow` 58c60d22 is in it.
- Evamor, In Her Shadow: the skill now shows an explanation of stun beside it.
- Evamor, Last Snow: the ring on the ground is now smoke instead of orange fire, with small round embers.

**Graphics row** (29 December): `set.graphics*` words are on `claude/words-graphics` aae98e85, sent to the Interface lead. Not built. The battery notes assume a richer level uses more battery; check when the VFX lead has filled the levels. A patch line is owed for the version that brings the row. The Interface lead will send what the merged Heroes and Team screen needs.

**Heroes and Team are one screen** (29 December): words on `claude/words-heroes-team` 08af89ab, sent to the Interface lead. Not built. A patch line is owed for the version that brings it.

**Small updates** (29 December, sent to the Release lead): the line beside the update button while the phone builds the new version is "Preparing update". Patch line, no heading: "After this version, an update downloads only what changed, usually a few MB instead of about 100."

**Evamor, second design** (29 December, evening): class Twinsoul, element Spirit; names and skill texts in `Design/EVAMOR2_WORDS.md` on `claude/words-evamor2` 152b7402, sent to the Fight lead. Still to write: the Twinsoul help cards, `hidden` and `parry` in `Glossary.cs`, playground lines, hero page lines, patch notes for each step.

Evamor's texts are now at `claude/words-evamor2` 93a4008d: they follow `Design/EVAMOR.md` on `claude/evamor-2`, with Howl of Grief, Falling Star, Steady Shield and Long Aim. Waiting for the Fight lead: the names after `@` in the code, and the first running version.

**1.28** (29 December, sent to the Release lead; the first three lines have no heading):

Story mode now begins fifty years ago, on the night Lin's village fell, and she fights it alone. Your wins stay.
The menus are redrawn to fit your phone, and Heroes and Team are now one screen.
After this version, an update downloads only what changed, usually a few MB instead of about 100.
## Heroes
Recruiting: choose the hero you are looking for, draw ten at once, and get a free draw every day.
Shards now add stars to a hero, and each star raises attack and health.
## Screens
There is music now, with its own volume, and new sounds. Hero pictures are twice as sharp.

**Evamor 2 in the game** (29 December): playground lines, role line, Twinsoul help card and three help fixes on `claude/words-evamor2-play` 37b28007, on top of `claude/evamor-2` 44fe59b9. Tab names sent: Eva, Mor, Wolf, Angel. Owed: patch lines when the new Evamor ships (the 1.27 lines stay as history), and a check that the class shows as Twinsoul.

## 1.38 (31 December, `claude/words-138`)

Free upgrades texts (`item.coins.text`, `item.books.text`, `item.shards.text`, `hint.level`) and the 1.38 patch notes. They are true only with `claude/fight-free-upgrades`, and go back if `Amounts.FreeUpgrades` is switched off. Skill texts need no change for the smaller areas: their metres come from the rules. The 1.37 notes are left as they were.

## 1.39 (31 December, `claude/jolly-germain-9fc367`)

Final skill names and texts for Reinhart, Suyin and Tansy, their role lines and playground skill lines, Lielle's Like Water, the 1.39 patch notes, and the element words out of `Design/WORDS.md`. The branch holds `claude/fight-tansy` and `claude/fight-lielle-single`. Deep Study already read "+5% damage.", so its text stays. Four older Fight drafts in `screens.txt` (spoken and title lines of Reinhart and Suyin) overrode the Story lead's words and are removed.

The patch notes assume that the release holds Lin's and Lielle's new pictures, the walk, run and idle fixes (`9bd27289`) and Lielle's rapier change (`6c8588cf`). Drop a line if its part is left out.

## Improvement round (31 December, `claude/ui-writer-lead-20261231`)

- Coins and training books are hidden while levelling is free (`Idle` in `HudDesk.cs`), so the coins item text, the welcome letter and the help book's round entry no longer promise them. If `Amounts.FreeUpgrades` is switched off, those three go back (this commit and `claude/words-138`).
- The examples in `WordCheck.cs` name Tansy's skills now. Third Remedy's action word and Herb Screen's "On opening" are fixed; the help book names Herb Screen instead of Sanctuary.
- Open: the Unity word check has not run on this branch (the Release lead held Unity). Code compiles, and the example values were checked by reading the texts against `Glossary.Fact`.
- Fight `ab4970ee` gives tickets and gems while upgrades are free. No screen text named the old rewards; the giant's help line now says gems (it needs the books line back if `FreeUpgrades` is switched off).
