# Interface team

Lead: session "Interface team lead". Worker "Words and patch notes" is closed; start a new one only when there is work. Branch `claude/interface-e197ac`, not yet in `main`.

## The owner's choices (27 December 2026)

- Heroes page: "I want better card . scale down height show can see full view. UI need redeisng with better ui placement". Then layout C (cards in a row, team dock below), "but need placeholder for un filled slot".
- What's new: "this ui not match outr project ui", "patch note is writen in horrible writing", "I want a checkde for update function", "a notification whenever there is new update". Chosen: layout A (installed version and button at the left, version list below, all changes of one version at the right, in groups).
- Corners: "re - design all current UI with sharp border in stead of round" (like the back button), "but also need to make sure they all not look too boring".
- Round again: the long buttons ("this button look actualy good", with ring sign and three dots), "What's new", the switches ("same go for toggle"). "keep those alike button rounded".
- Everything else stays cut straight: panels, cards, tiles, signs, back button, weather tiles.
- Earlier: fight tile without the READY text; keep the light card style; no glow, no blinking.

In code: `Slab.Round` cuts the corner, `Slab.Capsule` keeps it round. A new long button uses `Capsule`.

## Done (last READY: `6e51fab`)

- The above, built. `HudFade` NullReference cured (`7e4ae76`). Weaken, Barrier and `less` signs explain themselves.
- Lin's four square skill pictures (`f915680`).
- Words and apk branches joined (`c78d3bf`, `2e34f1a`).
- Compiles outside Unity. Screens drawn outside Unity only. The main session is testing `6e51fab` in Unity now.

## Next

1. Cure what the main session reports from the Unity test.
2. Show the owner the running pages and take their wishes.

## Open

- Not played on a phone. "Check for updates" never tried against a real server.
- Google's star shows on Lin's Dome, Ember and Dragon skill pictures (designer's source; do not paint out).
- Lin's card picture ends above the knees; Celeste's halo tip, hem and staff end are cut off (design team).
- `Hud.Stick()` line for the camera is put in by the Fight team lead.

## Pictures and drawing screens without Unity

`D:\AnimeArt\HeroGacha\interface\pictures\` and `...\interface\mock\` (stand-in `Mock.cs`, `draw.py`, `run.sh`, compile lists `a.rsp`, `r.rsp`). The scripts name paths of the first session's temporary folder: change them before use.
