# Story team

## Now (1 January 2027): Amarante for Severine, and told more quietly (`claude/story-154-4a4490`)

All of it: `Teams/log/story-154.md`. The last story commit, `eaf7b4de` (Severine out), is merged only with Amarante in the game. Holds all of `claude/story-153-97d253`.

## Now (1 January 2027): three kingdoms, Anselm, Celestia back (`claude/story-153-97d253`)

- **Done:** hero and world text only, no chapters. Solenne is of the red kingdom, **Garance**, with a new world page; the new knight is **Anselm**, The White Rampart; Reinhart keeps Garance's gate; Celestia has her hero page, lines and title again; Tansy is a common healer from a hidden village, which by the owner's later words has excellent swordsmen (Tansy's and Suyin's home). The double `Reinhart` blocks in `story.txt` and `voices.txt` are one. Holds all of `claude/happy-shannon-cfe49e`. `check_story.py`: bad 0. Not seen in Unity.
- **Then, owner: "Give it back":** Celestia has her old part in all 102 chapters and their scenes again, and "The first dawn" is back. Tansy is in no chapter. The design notes that say Celestia are right once more.
- **Waits for Celestia in code:** `chapters.txt`, `scenes.txt` (and `check_story.py`), with a `Celestia` entry in `HudScene.cs` `Cast` and in the line beside it that places Tansy on the left.
- **Merge together with Solenne's code** (no hero `Nashira` left), as before. The code keys for the others are `Anselm`, `Celestia`, `Reinhart`, `Tansy`.
- **Left to others:** `role.Anselm` and `role.Celestia` (UI writer), Celestia and Anselm in code with their portraits (Model and Fight leads).

## Now (1 January 2027): Solenne in, Nashira out (`claude/happy-shannon-cfe49e`)

- **Done:** story text only, as in `Design/story/OWNER.md`, last part. `check_story.py`: bad 0. Not seen in Unity.
- **Merge together with Model lead 151's branch:** the hero page, title, spoken line and voices are keyed `Solenne`, so the code must have that hero and no `Nashira`.
- **Left to others:** `role.Nashira` in `screens.txt` and the `Nashira` playground and patch lines (UI writer); code, model, card, `Trial.cs` comment (Model lead). Story work is otherwise on hold.

## Now (31 December 2026): Tansy, Reinhart and Suyin (`claude/story-tansy`, on `main`)

- **Done:** Tansy holds Celestia's part in chapters, scenes, hero page, voices, world pages and titles, with a story of her own (not holy). Reinhart and Suyin have Past, Path, Heart, title, spoken line and voices. `check_story.py`: bad 0. Not seen in Unity.
- **Join with the Fight branch that adds Tansy:** the story files now key on `Tansy`, `Reinhart`, `Suyin`. `HudScene.cs` `Cast` still maps only `Celestia` to a face, so Tansy needs an entry (glad, calm, worried) or her scenes have no portrait.
- **Left to others:** `role.` lines, patch notes and playground lines (UI writer); Celestia in code (Fight); Reinhart's drafts on `claude/fight-reinhart` are replaced by this branch.
- **Stale:** design notes under `Design/story/` other than `WORLD.md`, `NAMES.md`, `OURS.md` and the OWNER notes still say Celestia; read it as Tansy, without the holy part.

## Before that (30 December 2026)

**Held by:** the Story lead session of worktree `admiring-cannon-b15af6`, branch `claude/story-words`, on top of the built chapters (`121be522`; `main` 1.31 is not in it). Nothing pushed, nothing seen in the game. No program or worker is running.

**Done**
- 102 chapters, all in `Assets/Game/Resources/chapters.txt` and `scenes.txt`; change words there only. Worlds and bosses: `Design/story/WORLDS.md`; the facts that bind later texts: the last section of `WORLDBOOK.md`.
- The twists are planted in worlds 1 to 3: the gold thread (chapters 1, 25), a finger short (3), the promise he would not make (2), the man who asked not to be found (5), the pale hood who knows her name (7), the burnt letter (11), one house and the song (13), the flower in the coat (24). Change one only together with the chapter that pays it off.
- Twenty new heroes (`HEROES-NEW.md`), side stories (`SIDE-STORIES.md`), foes and soldiers (`ENEMIES.md`, `BESTIARY.md`), the elements of all 102 fights (`FIGHT-ELEMENTS.md`, for the Fight lead).

**Check:** `python -I Design/story/check_story.py` must end "bad 0". `world.txt` is made from `WORLD.md`; if one changes, change both and `D:/AnimeArt/HeroGacha/work/story/world.txt`.

**Open**
- The chapters are built, not seen in Unity (release lead).
- Boss names are in `screens.txt` (`giant.20`, 30, 39, 50, 59, 69, 79, 90, 96, 99); they show once `Trial.cs` gives those chapters `named`.
- No page in the game yet for side stories, the four new kingdoms or a world's title (Interface).
- When a new hero is built: move its texts from `HEROES-NEW.md` into the game files (keyed by the exact hero name). Voice lines exist for Vesna, Aldith and Tova only.
- UI writer: `rule.N` lines for the new chapters; `role.` lines and skill names for Severine and Isveig.
- Owner may change: the story says Lin has searched a hundred years; an earlier draft of theirs said fifty (`HOLES.md`, 49).

## Canon that is easy to get wrong

- The owner's words: `Design/story/OWNER.md` and the newer `OWNER-2026-12-30.md`, which wins. Our own inventions are listed in `OURS.md`, plot holes in `HOLES.md`, names in `NAMES.md`.
- Theme: twist, betrayal, lies, broken people, beauty. A scene is very quiet and tender or shattering, never lukewarm.
- Lin never kills. Nothing romantic between the man and Lin, ever. His name is never told or hinted.
- Tansy is not holy: no holy light, blessing or dawn in anything about her. Lielle's mission is never stated. Mor never lies; "Mor" never stands where "more" would make sense.
- No world page tells what a later chapter overturns: the pages keep the legends.

## How this team writes

- Do not say the obvious (owner, 1 January 2027): show a thing, a gesture, a line left unfinished, and let the reader guess. Never explain a feeling, a motive or what a moment means.
- Whole, natural, flowing sentences, never clipped chat style. The caveman plugin is off for this team.
- The Story lead's text is final, goes into the game without asking, and nobody else rewords it.
- The owner reviews in the game ("Put ingame dont ask me, i review ig").
- On the web the team only looks, at classic fiction, fantasy and myths: our own words, no characters or settings of modern works (`SOURCES.md`).
- Whenever the owner adds to the story, check it against the legend and the backgrounds and say honestly what does not hold.
- Writers for large batches: one subagent per world, writing outside the repository with `worlds/PLAN.md` as brief; the lead reads everything before it goes in.

## Lengths

Parts of a hero page 160 letters, one-line texts 84, the spoken line on the hero page two rows of 38, call-outs in a fight 34 for each half, lines in a scene 72, a world page about 1,660. A chapter title 22, its one line 80, its page 19.4 rows.

## The owner's words on this work

- "Ah i think we need a story team lead, create 1, go read story, fantasy, ancenit myth, stuff"
- World: fantasy, with angels, a goddess, monsters and knights. Lin is always a serious lone warrior who loves small things. Celestia (now Tansy) is naive, soft and hopeful.
- "For story i want beatiful word".
- "their word is final as in put in the game and do not change"
- "A story teller should correct me for plot hole yeah. We gonna cook sth"
