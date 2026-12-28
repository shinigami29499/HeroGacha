# VFX team

Lead: "Hero Gacha · VFX lead · Claude", `local_f29e9944-edd0-4c55-aae5-778284a10a73`, since 28 December 2026. Branch `claude/priceless-euclid-1872bc` (worktree `.claude/worktrees/priceless-euclid-1872bc`).

- **Area:** how every effect looks and is built (fire, smoke, light, beam, crater, ground marks, hit marks), its code, shaders and checks. Not: rules and damage, bodies and motion (fight lead), screens (interface lead), cards and characters (design lead). Looks are agreed with the design lead.
- **Owner's words:** "this kind of ing fire is out of placed.." (burn on an enemy, Lin's hand fire; pictures in `D:\AnimeArt\HeroGacha\work\fire-owner-2026-12-28`); "fire should wrap around hand both"; "like the fire cover the hand . like firestorm in fantasic 4 sth like that" (only the way of burning: the fist itself alight and glowing); "fire spell should have some form of smoke" (`smoke-reference.png`, look only); "From now the dragon is a perfect design", soft and powerful. The dragon stays.

- **28 December, later:** `fire-learn-from.webp` "our fire can learn from this" (look only, nothing from it goes in, nothing is bought): white-hot core, orange to deep red edges, soft glow round hard flames, curling puffs, rings with thin streaks, sparks, comet tails; check on our light floor, cheap on the phone. "even our beam can like learnsome think from it": **the heal beam does not ship as it is**; holy gold, white-hot core in clear steps, soft glow round a drawn edge, a swirling ring where it lands, rising sparks, with the detail sheet's note (gold edge, two hard steps of light, a few petals); show it before it goes out.
- "lin design. fire first should span more, have lil fire squirl around her arm up to near elbow" (card: design lead, keep the two alike).
- Celestia, after the fire: "her self buff aoe still kind big. put it same size with lin dom. also add pulsing effect with push enemy back . for 33 66 spell . on trigger, trigger 3 more push after  celestia teleport to safe range". Sanctuary's petals to 0.95 m, fewer marks, one gold edge; Unbroken Vow: three outward pulses after the teleport (`Holy.Pulse(Fighter who, int number, float wide)`, called by the fight lead; no chevrons) and something that shows the teleport. The fight lead does the ground mark and the push.
- Unity: never quit or restart the owner's editor; start it only if it is not running.

## Order of work

1. New fire: burn, hand fire, feet and steps, dome, dragon strike, ultimate. Done when close pictures and a short film from the game are with the coordinator, for the owner to judge. Nothing ships before.
2. Crater sharper and outlined, ground marks without chevrons. The fight lead has them in its running Unity turn (`claude/owner-fixes`): wait, then look.
3. Heal beam releasable alone on `main`, without Celestia's body; READY to the release lead.
4. The rest of the design lead's sheet (`Design/detail/detail-sheet.jpg`, branch `claude/design-lead-3-396d51`), one at a time.

## Celestia's barrier (pick open)

- Owner, 28 December: "the close flower effect look bad. find another way" (read by the coordinator as the closed bud of petals, `HolyArt.Barrier`). Drawn over a game frame: `Design/barrier/options.jpg` (`Design/barrier/draw.py`), each full and half used up. After the design lead's view (C reshaped, drop B): **A** a halo behind the head in six parts, **C** four arcs of her halo at shoulder height (their pick). Sketches only; **nothing is built until the owner picks**.

## Now (step 1)

- Base: the design lead's `Design/fire` layout (their words: a first try, not the target). Added: white-hot core and thin edge, fists alight themselves (Toon.shader `_Fist0/1`), thin swirls round the forearms, soft glows, sparks, curling fire puffs in bursts (explosions, the dome breaking), flat smoke.
- Built, compiles outside Unity, **not yet seen in Unity** (shaders are only compiled there): `Pyre.cs`, `Resources/Cels.shader`, `Resources/Wisp.shader`, `Resources/Drawn.png` (drawn by `Tools/fire_atlas.py`), `Alight.cs`, `Footfire.cs`, `Flames.Hands` and `Swirls`, `Fx.Puffs`, `Fx.Boom`, the dome.
- Not changed: the shapes of the dragon's slam, the dome's edge and the arcs of her blows (they get the new smoke only).
- Next: the Unity turn (asked from the release lead, `Tools/turn.sh`): import, shader errors, `film Burning 1,Burning 3,Burning 6,stacks 1,stacks 8,stacks 12,Attack 1,Dome breaks,Dragon Flame`, tune, then pictures and a film to the design lead (who judges the look) and the coordinator.
- Fight lead's handover: `vfx-handover.md` in the coordinator's shared notes folder. Crater and chevron-free marks are done on `claude/owner-fixes`; still open there: the crater's middle fire (drawn edge, three flat steps) and chipped stones (`Design/crater`).

## Step 3, heal beam

- Branch `claude/vfx-heal-beam` (pushed): `main`, the two beam commits of the fight lead (`9faa7257`, `13879057`), then `e28984a8`: the look from the owner's picture (white-hot heart in three clear steps, drawn gold edge, soft glow, swirling ring, rising sparks). No flower and no petals (the petals of the first draft are out again, design lead and owner). Nothing of Celestia's body.
- Seen only in the preview without Unity (`bash Tools/look/run.sh beam`, page `Logs/look/page.html`); largest step of brightness between two pictures there 7.7% (limit 8%). Compiles.
- Next: in the Unity turn `live.sh holy`, look at "third", send it to the design lead and the coordinator for the owner; only after that READY to the release lead.
