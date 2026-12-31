# The owner's preferences, for any tool

Claude kept these in its own memory, which no other tool can read. Every coordinator and lead reads this file, whichever tool it runs in. A new preference is added here. The newest word of the owner wins over anything below; the confirmed notes beside this file and `STATE.md` hold the words themselves. Last brought up to date: 29 December 2026.

## A ground marker of its own for every hero skill (owner, 31 December)

Owner: "add rule for unique ground marker per hero skill".

- Every skill and ultimate of every hero that draws a ground marker has its own: a player can tell from the shape alone whose it is and which skill. A marker in the hero's colours that two skills share does not count.
- A new hero or a new skill is not finished until its marker is made.

## How to work

- Decide, build, test, ship, then show. Do not ask the obvious. Still the owner's own: money, sign-ins, downloads and installs, deleting for good what Git does not hold, messages to people.
- After every finished, tested piece of work: push, and ship an APK with its version, the update notice and the link. Before a push, check that nothing borrowed (`Assets/Guest`, `Assets/Moves`, `.vrm`, `.vroid`, `.pmx`) and no secret goes along.
- Improve what is already shipped as well, without waiting to be told which.
- Answer in short, plain, whole sentences, never clipped. Show results with pictures where that helps.

## Interface

- No big interface and no big fonts, but never one shrink factor for everything: size element by element (some larger, some the same, some smaller), then lay the screen out again and look at it in the phone's shape (2000 x 923).
- **Least size of buttons and letters** (owner, 29 December 2026, 21:14, with a picture of Chaos Zero Nightmare's season page, `D:\AnimeArt\HeroGacha\work\ui\size-owner-2026-12-29\czn-home.png`: "i want ui to have at least this size of button and text"). This is a floor, not a scale for everything; it beats "no big fonts" above where they meet. Measured on that picture (711 high) and given in points of 1080, as `HudSize.cs` counts: the smallest text (counts, times, levels) 24; menu and row text 32; headings 40; big titles 46; round icon buttons 90 across; the Back button 64 high; a pill button 66 high and about 360 wide.
- **Fill the screen** (owner, 29 December 2026, 21:16, with Chaos Zero Nightmare's Build Preset page, `czn-build-preset.png` in the same folder: "ui screen is filled. our look spacious, empty. and boring"). Large framed panels, big cards close together, dense side panels with stat grids and full-width rows, tabs down the edge, small decoration (thin borders, corner marks). No large empty ground. Our own look; nothing copied.
- **Screen samples** (owner, 29 December 2026, with pictures in `D:\AnimeArt\HeroGacha\work\ui\size-owner-2026-12-29\`): `czn-details.png` "hero detail", `czn-banners.png` "banner", `czn-pregame.png` "pre game". The look wanted for those screens, in our own design.
- **No orange gradient pill** (owner, 29 December 2026, 21:25: "the orange gradient pill button look terrbile"). The main button is flat: no capsule, no gradient, no blurred shadow; small cut or slightly rounded corners, a thin inner line, one strong accent colour and an icon.
- Chaos Zero Nightmare is the base for composition and look; our own identity grows from it, and nothing of that game is used. No chevron arrows.
- One Back place on every page, nothing close to the edge.

## Art

- **Only fantasy weapons, no guns, no technology** (owner, 30 December 2026: "Only fantasy weapon is allow, no gun, no tech"). Crossbows are fine. Holds for heroes, soldiers, monsters, art and effects.
- **The owner makes the big hero art card** (owner, 30 December 2026: "Okay art card is my job. The big one, others than that it is urs"). All other art is the team's: skill art (locally in ComfyUI with Animagine XL, may be refined in Google Flow), faces, portraits, places and the rest. Earlier the same day the owner also named the T-pose sheets as theirs; unless they say they meant only the card, do not start T-pose sheets.
- **The owner also makes the T-pose sheets** (owner, 30 December 2026, "is the ground rule . for card art and t pose is created by me set?"). Both the big hero card and the T-pose (four-view) sheet of a hero are the owner's: no team draws, repaints or generates them. A hero that lacks one, or whose card falls short, is reported to the owner and waits.
- Cards are 5:7, drawn like Lielle's card: the same line and shading, proportions and level of detail, the head on exactly the same mark, a simple ground in the hero's theme colour.
- Draw with the local model first and refine with Nano Banana (3 where it can, else 2.1). Use it whenever possible.
- Skill icons are painted like the cards: never like a child's drawing, no bodies, no feet, no big faces; a hand is fine.
- Hero art only has to fit the frame it is shown in. No whole standing figures beyond that.
- Evamor: see `twins.md` for the newest clothes and weapons; a short, loose skirt, never a long gown. Think of how cloth moves before making it longer.
- Effects take the dragon as the reference: its line, softness and weight, in the hero's colour.
- Art lives in `D:\AnimeArt\HeroGacha` and is copied to the Drive with `robocopy "D:\AnimeArt\HeroGacha" "I:\My Drive\HeroGacha\Art storage" /E /XF .git` (never `/MIR`, which deletes). Downloads must not ask the owner where to save.
- **Model faces** (owner, 30 December 2026, in the Model lead's chat, about Lin: "when u build model. for faces. can u cross check with design lead. have him decide the accepted face by banana. This face look bad"): for every hero the Design lead decides the accepted face with Nano Banana, the Model lead builds to it, and the Design lead checks the render before export.
- **Google Flow for art** (owner, 30 December 2026, while the Nano Banana tool had no key: "use google flow built in or cic"): make pictures in Google Flow, in the built-in browser or Claude in Chrome. Projects and credit limits: `Teams/design.md`, "Google Flow".

## Storage

- **Keep the Drive small** (owner, 29 December 2026: "clean up my drive. we pushin 70gb of art on it. only keep important stuff. trash plz remove, also remove after done using for future work"). Keep: finished art, its sources, the owner's own pictures, the newest APK. Test films and pictures, downloaded sound and instrument packs and other working files are not copied to the Drive, and are removed when the work that used them is done. This replaces copying all of `D:\AnimeArt\HeroGacha` with `robocopy /E`: until the list is settled, copy only the folders that hold finished art.

## Motion

- **Motion is the team's to decide** (owner, 29 December 2026: "i think ur model and motion of the unquiet is very good. So i will let u decide the motion from now on. after model confirm please redesign current motion (all) as u see fit. no limit"). Once the new models are confirmed by the owner, the Motion lead redesigns every current motion, with the Unquiet as the mark of quality.

## Delivery

- **Fewer, fuller releases, each with a fresh Release lead** (owner, 29 December 2026, "okay do that", to the coordinator's advice on saving tokens): gather the ready work of several teams into one release, and start a new Release lead for it from the release notes in place of one with a long history.

- **Push `main` without asking** (owner, 29 December 2026, after being told the 1.29 push needed a yes: "do not ask for my yes next time"). The Release lead pushes tested releases to `main` and does not ask first. A block by the app's auto mode is not got round: it is reported in one line.

## Hero and monster models

- **400 to 500 bones for every model, the standard** (owner, 30 December 2026: "increase bone -> 400-500 per model . standard"). Every hero is brought up to it at its next rebuild; new models start there. Measure the frame cost on the phone.
- **The team builds every 3D model, without asking** (owner, 31 December 2026: "from now u alway build 3d. dont ask me"). This replaces "future model will sent by me" of 30 December. Heroes are built to the owner's card and sheet; monsters are the team's own. A model the owner sends anyway is used as they say.

## After every release

- **House chore, then archive, without asking** (owner, 30 December 2026: "plz add rule to run house chore on every release done. when a release is done all lead of that phase then archived. don't ask"; "all plan for next release will put into other lead of new release"). Steps: `WORKING.md`, "After a release".

## Balance

- **No elements.** The elemental system is removed (owner, 31 December 2026: "remove elemental system").
- **No retuning of chapter strengths** unless the owner asks (owner, 31 December 2026: "do not retune").
- **Upgrading heroes is free** for now (owner, 31 December 2026: "unlock upgrade hero for free"), as one switch in the code.

## Unity

- **Test runs make no sound** (owner, 1 January 2027: "if can and should. plz run test unity editor without sound"). Every Unity run a team starts, in the editor or a test build, is muted. An editor or game the owner opened keeps its sound.
- **Up to three heavy jobs at once, within 15 GB** (owner, 30 December 2026: "allow up to 3 . count same with heavy job", "I will allow upt o 15gb"). Unity editors, Blender, renders and builds count together; the slots are in `WORKING.md`, "The computer". Each editor runs without a window on its own project folder. Start a job only with about 5 GB of memory free for it; drive `E:` had 26 GB free, so check the space before making another copy. This stands over the older rule of one editor and one turn at a time.

- **No live work is needed** (owner, 29 December 2026, late: "okay note no mre live work needed", after being told Unity can run without a window). Teams run Unity from the command line (batch mode, with the graphics card for pictures and films), one run at a time on a project folder. No turn waits for, or opens, an editor window. Check scripts that expect a window are changed to run without one. The owner closes their own editor; the teams do not quit it.
- **Close the editor after the job** (owner, 30 December 2026: "Yes, close them"): a team closes the Unity editor it started when its job is done. An editor the owner opened is left alone. This replaces "Unity stays open" of 28 December wherever it still stands.

## Sessions

- **New leads start and finished ones are archived without asking** (owner, 30 December 2026: "set rule for new lead to auto pop and old lead archived without asking me"). When there is a job, the coordinator starts its lead. When a lead has reported its batch done, and its work is committed and pushed and nothing of its own is still running, the coordinator archives it. Where the app itself shows a card in place of starting (a turn begun by another session's message), that card is all the owner is asked.

- **How the coordinator runs the work** (owner, 29 December 2026, "yes" to the coordinator's four changes; they stand over WORKING.md where the two differ):
  1. See work before starting more: finished work is tested and released before new wishes go to the leads.
  2. Fewer leads: Fight, Motion with Model, Design and Release stand; VFX, Sound, Interface, UI writer and Story are started only when there is a job.
  3. Short-lived leads: each starts from its team note, does one batch and ends.
  4. Wishes go out in batches: one list per round to each lead, not one message per wish. The owner is asked to send them that way when they can.

- **Harder leads run higher** (owner, 29 December 2026: "it is okay for some hard core lead to use higher model and effort", then chose the coordinator's pick): Fight, Motion and Model leads on Opus 5.6, high; the other leads on Sonnet 5.6, medium. This stands over the table in WORKING.md, "Agent budget".

- **Idle leads are ended** (owner, 29 December 2026: "yeah end lead when they idle for a long time. no need to ask. bring them up wheneded"). The coordinator ends the process of a lead idle about 20 minutes, with its work saved and no job running, and wakes it with a message when there is work.

## Heroes

- Lin is always serious, a lone warrior who loves small things: no grins or winks, a slightly muscular build, fire that is powerful but gentle.
- Celestia is naive, soft and full of hope: she looks up, carries her staff, and her flower is a spell of white light.

## Words

- **Story text does not say the obvious** (owner, 1 January 2027: "story writing update. do not write obvious setences. it is better to let ppl guess or interpret than straight up yapping about it"). Show a thing, a gesture, a line left unfinished; never explain a feeling, a motive or what a moment means. Better too little than too much. This is about story text; skill texts and help stay plain and exact.
- Story text is flowing prose and holds only what the owner said; our own ideas are listed apart. Tooltips follow `Design/WORDS.md`: only the effect, rates as "2 damage/sec for 6 s".

## The theme of the game (owner, 30 December 2026)

"game theme is plot twist. betray lie, broken , beauti. 1 or 10 never in middle". Plot twists, betrayal, lies, broken people, beauty. Everything is turned right down or right up, never in between: a moment is either very quiet and tender or shattering. It holds for story first, and for art, sound and fights too.
