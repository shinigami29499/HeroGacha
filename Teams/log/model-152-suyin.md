# Suyin, new model from the owner's sheet (1 January 2027)

Branch `claude/model-152-suyin`. Builder: `Tools/make_suyin.py` with `suyin_shape.py` (measures), `suyin_paint.py` (painted picture) and `suyin_parts.py` (all pieces). Own builds and pictures: `D:/AnimeArt/HeroGacha/work/model-152-suyin/`. The owner's pictures in `work/suyin-owner-2027-01-01/` are only read.

## What was decided before the first build

- All sizes are measured on the sheet: one pixel is .00235 m of the fight body, the floor is row 724. Depth 0 is column 481 of the left view and 690 of the right view.
- The head of the sheet is smaller than the common one and sits about 4 cm lower; the arms are 4 per cent longer.
- Her materials keep the word `Assassin`, because `Assets/Editor/Vrm.cs` knows her by it, and the sword keeps the bone name `Rapier`.
- The game cannot draw half transparent cloth (`Toon.shader` is opaque). The sheer sleeves are therefore light opaque cloth with the arm painted on them as a warm tone.
- Both panels are cloth of their own: seven chains of nine bones each (`Cloth_Apron`, `Cloth_Train`). Each sleeve has eight chains of six. Hat bands, side locks, cords, tassels and gourd have chains of their own.
- The sword is in her right hand; the empty scabbard lies across the back of her hips, as the card shows it.

## Redo log

- **Build a.** All pieces in place. The neck of the old body stood out of the collar, the face sat 2.5 cm too low and too far back, and the jaw was too wide. Cause: the common head was only made smaller, not moved.
- **Build b.** The face moved to its measured place with a jaw line of its own. The bandage lines broke up, because their painted field was too small; the field was made larger.
- **Build c.** She got her own neck, lace and straw. The panels came through the sash and left the hip open too far. They now lie close to the hip above and hang free below.
- **Build d.** Hat rim, instep of the boots and clasps corrected. In motion the front panel was pulled to three times its length and the sleeves stood up in the air.
- **Cloth in motion.** The long panels and the open sleeves have a rule of their own in `Cloth.cs` (`Hang`). Two causes were found. Each chain of a panel was pushed to its own side by a leg that stepped across, which tore the edges apart. The pieces were shortened from one end only, which gave the cloth energy and threw the sleeves up. Now both ends give way, a panel stays near its place sideways, and the front panel stays over her lap when she lies.
- **Cords and gourd.** `Dangle.cs` moves the two front cords, the rear cord and the gourd.
- **Build e.** The armhole no longer shows a bare patch from behind. Buns have clearer seams and the gold leaves are slimmer.
- **Build f, installed in `Assets/Suyin`.** The gold stopper of the gourd had been missing in the fight body, because the builder drops things smaller than 2.4 cm there. The bandages end cleanly at the wrist.

## Checks of build f

- 90,356 triangles in the full body, 48,432 in the fight body, no open edges, 483 bones.
- `compile.sh` passes, `attacks 4` has 0 WRONG, `gourd 4` is ok. Nothing was looked at in Unity.
- `coat who=suyin` still says WRONG for 4 of 12 runs. In all four a sleeve is up to about 6 cm in the trunk close to its seam, where the arm itself is pressed against her. In the two falls the rear panel is also up to 3.5 cm in a leg.
- `coat` now measures her panels against thigh and shin, as it does for a skirt, and her sleeves against the thighs as well.
- `coat` for Amarante, Nashira, Isveig, Lielle, Reinhart, the healer and Lin gives exactly the same lines as before the change. Drawings of Amarante, Isveig and Reinhart are the same to the last byte.
- `blade who=suyin` is new: 23 of 62 runs are WRONG. The grip never slips, but the blade goes up to 5.7 cm into her body, turns too fast and the empty hand leads. These are her poses, which were not changed here.
- The modes `falls`, `mane` and `panel` do not exist in this simulator.

## Open

- From the game camera the hat hides her face while she stands, runs and attacks. It is seen only when she is thrown or lies. The hat has its true size.
- Her raised left hand goes through the brim of the hat when she stands facing left. That is a matter of the pose.

## Round two (after the film of build f)

### The hat, for whoever poses her hand

- The hat has a bone of its own now: **`Hat`**, a child of `J_Bip_C_Head`. The straw hat, the knot of hair on top, the pin and both rings turn with it, and the blue bands (`Ribbon_hatL`, `Ribbon_hatR`) hang from it. At rest it sits as on the sheet, leaning back by 11 degrees.
- The bone stands at the rear edge of the opening through which the knot comes: 6.2 cm behind the joint of the head and 16.3 cm above it. Tipped about the middle of the opening the hat cut into the crown from 13 degrees on; tipped about its rear edge it is still clear at 30.
- **It is tipped back by 25 degrees in the fight.** The number is `Dangle.HatTip` in `Assets/Game/Dangle.cs`. By calculation the brim leaves both eyes free from 17 degrees on while she stands half turned to us, and from 25 on while she runs. In the drawings of the simulator the nearer eye is clear from 20 degrees on while she stands and from 25 on while she runs. The further eye is not seen at any tip, because her own nose and cheek are before it: the camera looks down by 44 degrees and the pose turns her head to the enemy. Only a pose that turns her face more to the camera can show both.
- **Where the rim is with that tip**, measured from the joint of her head (`J_Bip_C_Head`) along the axes of the head, in centimetres of the fight body (to her left, ahead, up):
  - a little left of the front (45 degrees round the brim): 16, 17, 23
  - front left (60 degrees), where the hand lies on the card: **20, 13, 20**
  - 75 degrees: 23, 9, 17
  - straight to her left: 23, 4, 13
  - the ring of the left band, behind her ear (117 degrees): 21, -5, 7
- The rim is a round roll 1.4 cm thick. At the right side the same numbers hold with the other sign.
- Any bone placed at `Hat` with the offsets at rest goes along when the number changes: from the bone to the front left rim at rest it is 20 to her left, 19 ahead and 5 down.

### Redo log

- **Build g.** The hat got its bone. The opening on her chest became a gourd with a slim gold edge, the clasps and the piping became slim, her hair got strands and a shine, the bands grew to her hips. Seen in the pictures: one looked through a slit between the knot and the hat, the sleeves were as pink as skin, and the locks at ear and nape were too many and too heavy.
- **Build h, installed in `Assets/Suyin`.** Hair fills the opening under the knot. The sleeves are white with the tone of the arm shining through above, and white again at the hem. Two locks that the sheet does not show are gone, the others are finer. The iris is a neutral grey, the lids are red at the outer corners, and the angry and the calm face no longer pull the brows down.
- **Her white cloth** has two materials of its own, `N00_Assassin_WHITE_CLOTH` and `N00_Assassin_VEIL_CLOTH`, with a lighter and neutral shade in `Vrm.cs`. True transparency was not used: the shader of the heroes draws solid, and the outline needs the depth of the cloth.
- **The long panels in the run.** `Cloth.cs` now works out where a panel wants to hang (`Drop`): straight down from the belt, over a raised thigh, and from the knee straight down again. The panel follows that with a little delay, and its hem is never more than 13 cm away from it. This holds only while she is up; in a fall the old rule stays.

### Checks of build h

- 91,414 triangles in the full body, 48,974 in the fight body, no open edges, 492 bones.
- `compile.sh` passes for game and editor code, `comments.py` finds nothing, `attacks 4` has 0 WRONG, `gourd 4` is ok.
- `coat who=suyin` says WRONG for the same 4 of 12 runs as with build f: a sleeve is up to 6.2 cm in the trunk close to its seam, and when she is knocked down the rear panel is up to 3.5 cm and the front panel up to 1.9 cm in a leg.
- `blade who=suyin` says WRONG for 23 of 62 runs, as many as before. These are her poses.
- Other heroes, against the state before round two (`fb8cc470`): `coat` gives the same lines for Amarante, Solenne, Isveig, Lielle and Lin. Drawings of Amarante, Solenne, Isveig, Lielle, Reinhart, Lin, Evamor, Mor, the healer and Tansy are the same to the last byte. No other hero has a bone called `Hat`.
- Not checked: Unity itself, the real light and shadows of the game, the menus, and the speed on a phone.

### Still different from the sheet

- The opening of the collar is pointed; on the sheet it is round.
- The lock at the nape ends blunt, and her fringe has broader points than on the sheet.
- The sleeves are painted, so the gourd does not shimmer through the hanging cloth, and a fine edge stays at the elbow.
- The waves on the sash are more regular than on the sheet, and the lace is fainter.
- The sole of the boots is thicker at the toe and has no step before the heel.
- While she lies, a part of the brim is under the floor.
