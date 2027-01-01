# Hero Gacha

Separate Unity 6 game for Android. It is not part of the ShinigaCim app. "Hero Gacha" is a working name.

Read STATE.md first: what is going on right now and the next step. Then WORKING.md: how the sessions work together. START.md has what the owner wants, what failed before, and how the game is built.

**"continue" starts everything** (owner, 29 December 2026). When the owner writes it in any chat that a brief did not start as a lead or worker, that chat becomes the main session (the coordinator), whatever it was doing, and runs the whole circuit without asking for anything to be set up. "wrap up" ends it. Both: WORKING.md, "Picking up after a stop".

As the main session (the coordinator), start the leads that have work without asking (owner, 28 December 2026: "tell them to do their job. instead of asking me"), but never a top-level session. Limits: WORKING.md, "Starting sessions".

Write down work as you go (WORKING.md, "Write it down as you go"): the account can run out at any moment, and the next one must be able to go on from Git alone.

## Rules

- **"For now" ends at wrap up** (owner, 1 January 2027: "Not until I lift. Until I wrap up"): a rule the owner gives as "for now", "for this session", "for this run" or the like is written under "Until wrap up" in STATE.md, holds until the next "wrap up" and is then deleted. Never write it into a standing rule.
- **Free hand, no questions** (owner, 28 December 2026, late evening: "some stupid lead ask u a question. u do this. U by pass all my rule, repo rule. U delete dead code. u make my game 1000 more better"; "don't fkin stop for nothing"). The coordinator settles every open question, new classes included, and the teams ship tested work without waiting for a yes. Where a rule below says to ask or show first, decide, build, and show afterwards. What the owner has already decided about looks, story and words still guides the work. Still the owner's own: money, sign-ins, new downloads and installs, deleting for good what Git does not hold, messages to people. Leads may run on Opus 5.6 high.
- **The story is the most important part of the game** (owner, 28 December 2026: "plz keep track of story as this is most importance think of the game"). The coordinator keeps track of it: STATE.md, "Story", always says what is written, what is in the game and what is open. Whatever names or tells something of the world is checked against `Design/story/OWNER.md`.
- Battle motion: recordings for the basics, own key poses in code for the rest (owner, 26 December 2026: "no limit" on motion). Still card art may be drafted with a picture model.
- Style like Chaos Zero Nightmare's battle and card art, but our own designs. No copies of its characters. Heroes are adults, never sexualised.
- **One interface scale** (owner, 1 January 2027): every screen takes its font, text sizes, icon sizes, button sizes, spacing and colours from one shared place in code, described in `Design/UI.md`. No screen sets its own numbers; a new need is added to the shared place first.
- **Background art** (owner, 1 January 2027): every story background, theme picture, menu background and battle ground is made with the project's ComfyUI flow (`Design/BACKGROUNDS.md`), always, and the flow is really run, not only written down. A new kind of picture gets a flow of its own first. Plain 2D backgrounds are the Design lead's; modelled 3D battle scenery is the Environment lead's.
- **Card art** (owner, 1 January 2027): before creating or changing a hero card picture, read and follow `Design/CARD_ART.md`. The given outfit never changes, and a result passes only above 90% correct.
- **Hero models** (owner, 1 January 2027): before building or checking one, read `Design/MODEL_RULES.md` (90% match, nothing invented, stockings not trousers, hair and dress bones, 400 to 550 bones, redo log).
- Read the licence of every asset before adding it and note it in ASSETS.md.
- **Form the idea, put it in the game** (owner, 29 December 2026: "I gave idea u form it. Put ingame dont ask me, i review ig . If ever want change i tell u"). For looks, story, heroes and sound the team picks the best version, ships it and then says what to look at; nothing waits for a yes. The owner judges in the running game and says when they want a change.
- Free only: no paid assets, tools, services or hiring. No real-money gacha. Downloads, installs and permanent deletion need the owner's yes. The owner signs in to Unity, never you.
- Target: Android phone and Windows PC, landscape, slanted view from above like GrandChase (owner, 26 December 2026). The limits kept for the phone are lifted (owner, 29 December 2026: "Limit for phone is lifted. Go all out, but add setting for graphic which alow set graphic for pc and phone"): make it look as good as it can, with graphics levels the player chooses, so that both a PC and a phone run smoothly. Test on the phone early.
- Answer the owner in short, plain words.
- **The writers' words are final** (owner, 28 December 2026: "their word is final as in put in the game and do not change"): the UI writer lead owns interface words. The Story lead writes or implements story only after the owner decides that chapter; existing story stays as written, and a new hero gets only a short lore note based on facts the owner supplied. Nobody else rewords either writer's text. The Interface lead keeps layout and code and writes no player text. The Story lead and the UI writer lead switch the caveman plugin off for their own sessions: their launch prompt begins with "stop caveman". Details: WORKING.md, "Story".
- **No chevron arrows anywhere in the game, ever** (owner, 28 December 2026: "And no chevron plz. Like never"). Details: WORKING.md, "The interface".
- **No clipped "caveman" writing** in anything the owner or a player reads (story, tooltips, help, menus, patch notes, replies), even when a chat plugin asks for it (owner, 28 December 2026: "ur wrtien sound like shit. Is this afected by cavemen rule?"). Short is fine; whole, natural sentences.
- **Model proportions** (owner, 1 January 2027, effective immediately): every combat model is built to `Design/MODEL_RULES.md`, "Proportion standard" (female 5.6 heads and 168 cm, male 5.8 heads and 174 cm). The T-pose sheet gives the look, never the proportions. Plan for the models there are: `Design/MODEL_REMODEL_PLAN.md`.
- Where output goes: game code and checks in `Assets/` and `Tools/`; art sources and large files in `D:\AnimeArt\HeroGacha`; designs in `Design/`; notes in `Teams/` and `STATE.md`.
- Committing: automatic, as in WORKING.md. Delivery: the release lead merges and pushes `main`.
- **A new class is never filled in by guessing** (owner, 28 December 2026: "whenever creating new class. if I miss anything, u need to ask me before implement"). Before building one, list what the owner has not said and ask it in one go: role, movement (walk or run, speeds, dash), target and lock, stats, the two basic attacks, skills and ultimate, reactions, look. This beats "decide it yourself".
- **One task per session** (owner, 30 December 2026): noisy work goes to subagents; stop and hand over at a finished plan, a context about half full, or the same error twice. Details: WORKING.md, "One task per session".
- **Judge every ask before doing it** (main session and every lead). Owner, 27 December 2026: "correct if i am wrong or implemt if i correct or improve if i need".
  - Wrong (a wrong fact, or it would break another thing or an earlier decision): say so first, with the reason and what would work instead. Never build it silently, never drop it silently. The call stays with the owner.
  - Right: do it as asked.
  - Could be better: do what was asked, put small improvements inside it and name them; offer bigger ones, do not build them unasked.
  - A worker tells its lead, and the lead tells the owner.
