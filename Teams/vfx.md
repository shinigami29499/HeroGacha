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

## Standing order, 28 December 2026, late (owner away, coordinator)

- Owner: "make my game 1000 more better ... better vfx"; open questions are decided by this lead. Tested and good on film: READY to the release lead without waiting for a yes.
- The language of all effects and the ranking from worst to best: `Design/EFFECTS.md`.
- Barrier: A, the halo behind the head in six parts (`HolyArt.Barrier`, `Sixths` in `Holy.shader`). The bud is gone.
- Redone, seen only in the preview outside Unity: Sanctuary (seven low petals, tips at 0.95 m, one gold edge, one ring to 1.4 m), Unbroken Vow (halo and one ring), her shot and its hit (star with a tail), `Holy.Pulse` and `Holy.Blink` (same names as the stubs on `claude/celestia-next`: this branch's version wins). Hit marks (a star of light at contact, light blows a little larger) are seen in the preview, not in Unity yet.
- Preview: `bash Tools/look/run.sh halo|sanct|vow|shot|pulse|hits|burn|steps|kick`; the last three run the real `Pyre.cs` and `Blaze.shader`.
- Outside review (`Design/REVIEW.md` on `claude/elastic-antonelli-8d5ed8`), passed on by the coordinator. Done, not in Unity yet: arrow marks off the circle of Dragon Flame (same lines as on `claude/owner-fixes`); at most 3 words and 8 numbers (`Texts.cs`); blows of heroes who do not lead 20 % smaller (their fire was already at 45 %); after the slam of the dragon only the dragon itself still stands before the bodies from 0.6 s on. The neon green healing was not Celestia's: it is Lin's own, after her dome (`Fx.Cure`), and is now warm fire without crosses.
- **Heavy attack for 1.25** (rule: fight lead), drawn and seen in the preview, not in Unity yet: a solid magenta rim round a cracked plate; the cracks light up from the middle to the edge over 2.6 s. Magenta is used for nothing else in the game. Calls: `int id = Areas.Show(Areas.Kind.Break, Areas.Sign.None, at, 3, 2.6f)`; broken in time: `Areas.Shatter(id)` and `Fx.Broken(at, 3)`; not broken: `Fx.Heavy(at, 3)`; enemy gone: `Areas.Drop(id)`. Film scenes: "light break", "light heavy".
- **Open:** one Unity turn (film, `perf` before and after), then READY. After that the fire in the middle of the crater, once `claude/owner-fixes` is on `main`; blue shots of enemies and Lin's dome close up.

## Now (step 1): Lin burns

- Owner, 28 December: "bad fire . i want sth more of a burning . some of the original design is good, but idk u keep them . for this plz like cook sth u think is best". Free hand for VFX; show a film with idle, running and a punch before it goes in.
- Flames are no longer sprites: `Resources/Blaze.shader` fills one square per flame with moving noise (flames, forearm swirls, trail, light, floor light, smoke, embers: one mesh, one draw, `Pyre.cs`). `Flames.Hands` places them; `Alight.cs` (enemy burn) and `Footfire.cs` use the same flames. The fists glow in `Toon.shader`. Only the puffs of a burst are still sprites (`Cels.shader`, `Drawn.png`; the other cells of `fire_atlas.py` are unused and can go once the owner has said yes).
- `Tools/flame_look.py` shows the same sums outside Unity; change shader and script together. Preview: `D:/AnimeArt/HeroGacha/work/vfx-fire-burning`.
- **Not released.** To do: film in Unity, design lead's view, owner's yes, cost on the phone, brightness step, dragon slam and ultimate, dome break.
- Before this: the sprite fire (up to `6293c888`), seen in Unity and turned down by the owner as flat stickers.
- `live.sh holy` finds no team since 1.22 starts on the home screen (needs a fix in `HolyShow.cs`); the beam was filmed with a temporary scene in `FilmCheck.cs`, not committed.
- `Holy.Pulse` and `Holy.Blink` (stubs on `claude/celestia-next`, 46af6149): details in the fight lead's messages: pulse reaches `wide` (2.4 m), must read within 0.45 s. Ground rays: taper both ends if touched (design lead's wish).
- Fight lead's handover: `vfx-handover.md` in the coordinator's shared notes folder. Crater and chevron-free marks are done on `claude/owner-fixes`; still open there: the crater's middle fire (drawn edge, three flat steps) and chipped stones (`Design/crater`).

## Step 3, heal beam

- Branch `claude/vfx-heal-beam` (pushed): `main`, the two beam commits of the fight lead (`9faa7257`, `13879057`), then `e28984a8`: the look from the owner's picture (white-hot heart in three clear steps, drawn gold edge, soft glow, swirling ring, rising sparks). No flower and no petals (the petals of the first draft are out again, design lead and owner). Nothing of Celestia's body.
- Seen in Unity on Lin in the playground (`beam.mp4` in the folder above); largest step of brightness in the preview without Unity 7.7% (limit 8%). Next: design lead and owner; only then READY to the release lead.
