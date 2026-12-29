# Nashira's new body (Model lead)

- **Held by:** the Model lead since 30 December 2026, 05:10, on branch `claude/nashira-face` (cut from `be2192e4` of `worktree-agent-a1986594e33fedbe9`; `claude/great-jepsen-5dbf3f` with Isveig and Severine is joined in, so the conflicts named below are settled there).
- **Design lead, 30 December 2026, on the first build:** not accepted, face 6.5/10, likeness 5.5/10. To mend: fringe long, soft, almost straight down to the brows with narrow slits; one smooth full lock at each side curving in to the chin; finer lid line, rounder and gentler eyes, readable brows; crown rose instead of violet, no seam over the fringe, waves behind; lilies cream with a small warm yellow heart, butterfly with readable wings. Clothes, horns and ribbons are good. Her silhouette, measures and bones stay.
- **Status, 30 December 2026, 05:20:** finished and in `Assets/Nashira` (run `D:/AnimeArt/HeroGacha/work/nashira-model/face4`). The Design lead's final grade: face 8/10, likeness 7/10, yes to the export. After the yes only the butterfly became a fifth smaller with a thinner edge and the lengths of the fringe locks vary a little more, both as the Design lead asked.
- **Not blocking, for a later turn:** fringe locks more even than on the sheet, waves flat from the side, back of the head more violet than the sheet's mauve; in the fight camera the fringe touches the upper lid of the near eye.
- **Next step:** the Motion lead checks skirt, cape, sleeves and hair with `Cloth.cs`; Fight and Motion give her a fighter; then a look in Unity. To build again: `PICTURES=D:/AnimeArt/HeroGacha/work/nashira-model/pictures2 sh Tools/drafts/build.sh <folder> nashira`.
- **Her face:** the owner rejected Severine's first face, which was made with the same settings: too wide a jaw, a big pale area under small eyes. Nashira takes the Model lead's new steps for Severine (`fine_face()` in `hero_face.py`) with softer numbers of her own. The Design lead has not judged it.
- **Isveig's body is not on this branch** (coordinator, 30 December 2026: the open shirt must not reach `main`). `Assets/Isveig` was removed here on purpose; the covered one comes from `claude/great-jepsen-5dbf3f`. **Trap, tried without changing anything:** when this branch and that one meet, in either order, Git reports seven of her thirteen files as conflicts and drops the other six without a word (`bones.txt`, `materials.txt`, `picture0`, `4`, `7` and `9.png`). In that merge take the folder whole: `git checkout claude/great-jepsen-5dbf3f -- Assets/Isveig`, and count thirteen files.
- **Other conflicts in that merge:** `Teams/model.md`, `make_severine.py`, `paint_eyes.py`, `paint_face.py`. For Severine and Isveig the Model lead's side is the newer one; from this branch keep the entries `nashira`. `ears_back()` and `thickness()` stand in `hero_face.py` here, so they are not needed in `make_severine.py` again. Into `main` (`7505085b`) this branch goes without a conflict and changes only `Assets/Nashira` under `Assets`.
- **Decided while building, different from the plan:** the bones `Cloth_Skirt` are one closed ring of ten chains as on Lielle, and both skirts hang on them, so the inner skirt cannot come through the outer one and the game treats her skirt like Lielle's, not like an open coat. The cape keeps its seven chains. `palette.png` is 2048 x 2048, because the sky needs the room. Capelet, inner skirt and boots share one colour; the shorts under the skirt, the blouse and the tights another.

## What is asked

Owner, 30 December: "Nashira's update as newest art style. model and put ingame. tks . chnge her art a bit like lielle . so they fit more of mentor and student type". Brief: end of `Teams/confirmed/mage.md` (commit `cbec175f`). Notes of the Design lead: top of `Design/cards/NASHIRA.md` (commit `01a88d26`). They count over everything older in that file.

- **Sheet:** `D:/AnimeArt/HeroGacha/mage/sheet-2026-12-30/body.png` (2720 x 1530; front, three-quarter, her right side, back, two heads). **Card:** `Assets/Art/nashira/card.png` on `claude/bold-bhaskara-504148`.
- An adult woman, fully covered, the older of the two. 1.48 m without the horns, no weapon, nothing glows.
- The Design lead accepts the face before the export. The owner judges in the game.

## Measures

The sheet is drawn at 2720 px, but these numbers are of the 2576 px view. The front figure stands with its middle at x 375 and its soles at y 1375; one pixel is 1.39 mm on the grown body (chin 1.44).

| Part | Height on the grown body, m |
|---|---|
| tips of the horns / their roots | 1.79 / 1.63 |
| collar, edge / foot; capelet, hem | 1.425 / 1.375; 1.32 |
| belt, top / bottom; buckle (a crescent, .065 high) | 1.115 / 1.005; middle 1.065 |
| inner skirt, scalloped hem | .66 |
| outer skirt: open in front, parts from the belt; hem at the side / frill behind | .62 / .50 |
| cape: hem behind / points at the front edges | .37 / .32 |
| boots, top; heel | .205; .035, a block |
| hair, tips behind | 1.02 |
| bell sleeve on the spread arm, x | .232 to .500, the same as Lielle's `SLEEVE` |

## Plan

1. **Set up.** `make_nashira.py` after the pattern of `make_severine.py`: `FORM = 2`, `exec` of base and face, `skeleton(grow)`, `parts`, `cut(kept)`, `fight_build()`, `both()`, `smaller_head()`, `round_chin()`, `soft_profile()`, `save(iris)`, `own_face()`. Take the calls and their order from there, not from the old file. `show_form.py` hands the old builder an extra "-"; keep that or take her name out of its list. Copy `Tools/drafts/severine.py` to `nashira.py`, so that shapes can be looked at without Blender.
2. **Colours** (at most 16; plain values, shade and light as on Severine): skin `fbe6da`, hair `6b5c92`, deep (inside of the hair) `574a7c`, rose `d77a9f`, tips `c0607f` through `TIPS`, dress `45426a`, sleeve `5a517c`, capelet `35344f`, blouse and tights `54434a`, inner skirt `3a364d`, lining `5b6aa8`, ribbon `7a62b4`, silver `b9bdcb`, belt `6b463c`, sash `3a5078`, boot `403d54`; lily `f4f2e4` and butterfly `f0a0bf` need a field each. That is 18: paint the boot with the capelet's field and the blouse with the tights' (they are the same already), and let the inner side of the hair be hair through `TONE`. The night sky keeps its painted field in the top row (`PAINTED`), new with two star figures, one large four-pointed star low at her left and a few small ones. The old field `panel` goes.
3. **Trunk.** Dark blouse to the wrists, over it the sleeveless bodice with silver seam lines, a curl under each side of the capelet and four small stars above the belt; high collar with a scalloped edge; round capelet with bows cut into its hem and a silver edge (`cape_` in `lielle_parts.py`); a violet ribbon with a bow and two tails at the throat. Broad belt: brown above and below, a blue sash between, a silver crescent as buckle.
4. **Skirt.** Inner skirt: short, dark, silver scallops, closed all round. Outer skirt: open in front, gathered up at both hips in three or four folds, blue lining seen at the front edges, silver edge with curls and stars, a lighter frill under its hem behind. Take `skirt()`, `layer()` and `on_skirt()` of Lielle as the base.
5. **Cape.** Hangs from under the capelet, behind the arms, plain outside, night sky inside, two long points in front. Take `cloak()` and `cloth()` of the present Nashira; hood, clasps and the silver edge go.
6. **Arms and legs.** Bell sleeves of Lielle in Nashira's colours: scalloped top, ribbon with a bow on the outside, wide scalloped hem with a star; the tight dark cuff shows below. Opaque dark tights, ankle boots with a low block heel, soft creases, one seam in front.
7. **Hair and head.** Full rose fringe to the brows, longer at the temples, a strand before each ear; night-violet hair behind, open, waved, to the waist, its last third rose, tips curled outwards. Two slim silver horns above the ears that rise outwards and bend in at the tip, equal in size. Butterfly on the left one: four rose wings with dark edges and two tails. Two white lilies, one large and one small, with a violet bow and tails over her right ear (`flower()`, `lily()` of Lielle).
8. **Face.** `paint_eyes.py` and `paint_face.py` have an entry `nashira`: violet iris `5d4a8f`, lids a little lowered, a small closed smile, thin rose-brown brows. The mouth is warm, the eyes are not. Round smooth jaw, no point, neck visible between chin and collar.
9. **Build** with `PICTURES=... sh Tools/drafts/build.sh D:/AnimeArt/HeroGacha/work/nashira-model/new1 nashira`. Lay front, side and back beside the sheet, mend, then send the face to the Design lead.
10. **After the yes:** read the file back (bones, weights, triangles), copy to `Assets/Nashira` and keep every `.meta`, bring `ASSETS.md`, `Design/cards/NASHIRA.md` (only if asked) and `Teams/model.md` up to date, commit, tell the Motion lead, report READY.

## Bones

Keep these names (`Cloth.cs` reads `Skirt` and `Cloak`, `Sway.cs` the hair): `Cloth_Skirt_<column>_<row>` for the outer skirt, `Cloth_Cloak_<column>_<row>` for the cape, `Hair_tail_0`, `Hair_tail_L/M/R_*`, `Hair_lock_front*`, `Hair_lock_longL/R_*`. New, as on Lielle: `Cloth_SleeveL/R_*`, `Ribbon_neckL/R_*`, `Ribbon_armL/R_*`, `Ribbon_lily_*`. Before building, ask the Motion lead whether the cape may keep its seven columns and whether the open front of the skirt passes the coat check, and send the list.

`save()` writes `build 2` into `bones.txt` for FORM 2. Her moves were made for the old proportions, so Motion has to look at her before she goes to `main`.

## Traps already paid for

- In the fight body `tube()` drops everything thinner than 2.9 mm. Everything must be closed ("open edges 0").
- From the camera of the fight the far eye is seen past the middle of the fringe: ends between -45 and 45 degrees below about 1.61 cover it. The Design lead has accepted a partly covered far eye on Severine, but ask again for her.
- Neighbouring strands of a fringe need at least 6 mm between them, or they cut through each other in steps.
- The ear lobes made a step in the outline of the cheeks on Severine; `ears_back()` in `make_severine.py` lays them back, but a small step is left. On Nashira hair covers the ears.
- **No code knows Nashira yet** (checked on `main` and the 25 newest local branches, 30 December 2026): her files lie in `Assets/Nashira`, but `Setup.cs` has no line like `Heroine("Assets/Nashira", ...)` and there is no fighter for her. That is work for Fight and Motion, not for the Model lead. `Cloth.cs` does know the words `Skirt` and `Cloak`.
