# Start here (26 December 2026)

## What the owner wants
- A gacha hero game, playable offline: collect heroes by drawing them, build a team, fight.
- Battle and card art in the style of Chaos Zero Nightmare: flat anime art that moves, 2.5D look, one side view.
- Heroes about 3.6 heads tall, up to 7 on the field: melee, ranged, spells. They must stay small enough on screen.
- Real action animation: fast, heavy hits, human poses, no stiff or odd limbs.
- Earlier they said of the last game "this is not a card game"; now they ask for "some card art". Ask whether cards are only the hero pictures or also the way to fight.

## What failed before
"Path to Origin" (web game in ShinigaCim) was cancelled today. Drawn frames, own 3D models, posed dolls and picture models never gave good action. Art was the blocker, not the engine. So action animation is bought or hired.

## Plan agreed in outline
1. One battle with a free or cheap ready-made 2D hero as a stand-in.
2. If the fight feels good, the owner pays for ONE hero: idle, light attack, heavy attack, skill, hurt. We write the brief.
3. More heroes only if they love that one.

Prices found (seller pages, not checked with a quote): Fiverr $15 to $50 for one animation; $650 for one hero with 5 animations; studios $300 to $1,200 for the bones plus $250 to $800 per attack. Ask if the painted art is included.

## State of this project and PC
- Made from Unity's own 2D (URP) template with editor 6000.6.7f1. NEVER opened yet: Unity stopped with "No valid Unity Editor license found". The owner must sign in to Unity Hub and activate the free Personal licence.
- Android Build Support is NOT installed for this editor. Add it in Unity Hub (Installs, the editor, Add modules), with its SDK, NDK and JDK. Add it to 6000.6.7f1, not to a newer editor.
- Unity's own bone animation (2D Animation, PSD Importer) is in the project and free. Good enough for the stand-in.
- Spine is NOT added. A released game needs a paid Spine licence (about $69 basic, $370 full), and its download page lists Unity only up to 6000.4 for version 4.3. Check that before hiring a Spine animator, or ask the animator to work in Unity's own 2D bones.
- RTX 3070 8 GB, 32 GB RAM. Other Claude sessions use the same PC. Ask before long heavy work.
- Picture model for still card drafts: ComfyUI in D:\AnimeArt\comfy, runner D:\AnimeArt\origin\video\make.py. It takes 2 to 3 minutes a picture.

## Timing of a hit (from a sheet the owner likes)
- Hold the chamber pose, then almost no in-betweens to the hit. Never ease into the hit.
- Overshoot for 2 ticks (60 a second), then ease back to the main pose.
- Freeze attacker and target on contact: light 8, medium 12, heavy 16 ticks. The target moves after the freeze.
- Fast limb leaves a smear and a wind trail in its own colours.
