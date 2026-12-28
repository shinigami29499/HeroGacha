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

- Base look: the design lead's `Design/fire/FIRE.md` (commit `c2808d36`), with two additions of mine from the owner's words: the fist itself glows as fire (Toon.shader), and flat dark smoke puffs behind the flames.
- Asked the design lead and the fight lead for hand-over (28 December).
- Not yet run in Unity.
