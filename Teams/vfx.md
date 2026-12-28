# VFX team

Lead: "Hero Gacha · VFX lead · Claude", `local_f29e9944-edd0-4c55-aae5-778284a10a73`, since 28 December 2026. Branch `claude/priceless-euclid-1872bc` (worktree `.claude/worktrees/priceless-euclid-1872bc`).

- **Area:** how every effect looks and is built (fire, smoke, light, beam, crater, ground marks, hit marks), its code, shaders and checks. Not: rules and damage, bodies and motion (fight lead), screens (interface lead), cards and characters (design lead). Looks are agreed with the design lead.
- **Owner's words:** "this kind of ing fire is out of placed.." (burn on an enemy, Lin's hand fire; pictures in `D:\AnimeArt\HeroGacha\work\fire-owner-2026-12-28`); "fire should wrap around hand both"; "like the fire cover the hand . like firestorm in fantasic 4 sth like that" (only the way of burning: the fist itself alight and glowing); "fire spell should have some form of smoke" (`smoke-reference.png`, look only); "From now the dragon is a perfect design", soft and powerful. The dragon stays.

## Order of work

1. New fire: burn, hand fire, feet and steps, dome, dragon strike, ultimate. Done when close pictures and a short film from the game are with the coordinator, for the owner to judge. Nothing ships before.
2. Crater sharper and outlined, ground marks without chevrons. The fight lead has them in its running Unity turn (`claude/owner-fixes`): wait, then look.
3. Heal beam releasable alone on `main`, without Celestia's body; READY to the release lead.
4. The rest of the design lead's sheet (`Design/detail/detail-sheet.jpg`, branch `claude/design-lead-3-396d51`), one at a time.

## Now (step 1)

- Base look: the design lead's `Design/fire/FIRE.md` (commit `c2808d36`), with two additions of mine from the owner's words: the fist itself is alight (Toon.shader, `_Fist0/1`), and flat dark smoke puffs.
- Built, compiles outside Unity, **not yet seen in Unity** (shaders are only compiled there): `Pyre.cs` (all drawn flames and smoke), `Resources/Cels.shader`, `Resources/Wisp.shader`, `Resources/Drawn.png` (drawn by `Tools/fire_atlas.py`), `Alight.cs`, `Footfire.cs`, `Flames.Hands`, `Fx.Puffs` and the standing dome.
- Not changed yet: the fire shapes of the dragon's slam, explosions, the dome's edge and the arcs of her blows (they get the new smoke only). The owner has not turned these down.
- Next: the Unity turn (asked from the release lead): import, shader errors, `film Burning 1,Burning 3,Burning 6,stacks 1,stacks 8,stacks 12,Attack 1,Dome breaks`, then tune, then send pictures and a film to the design lead and the coordinator.
- Asked the design lead and the fight lead for hand-over (28 December); no answer yet.

## Step 3, heal beam

- Branch `claude/vfx-heal-beam` (pushed): `main` plus the two beam commits of the fight lead (`9faa7257`, `13879057`), nothing of Celestia's body. Compiles. To do in the Unity turn: `holy`, look at "third". Then READY to the release lead.
