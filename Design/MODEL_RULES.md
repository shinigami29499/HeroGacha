# Hero models: rules for building and checking

Owner, 1 January 2027, as typed: "added rule when creating model, checking model. model detail need to match 90% of character design. do not invent or create extra item, anament, clothing. For model with tight stock, do not create pant but instead change leg color to match stock color. For model without, stickly rule to not create any extra item. bone for hair and long dress is importance if specified as this place seems to get bad physic on recent output. plz track model re-do request so sequence skill or model is created better than prev one, no duplication of bad design exist. model bone is allow 400 -> up to 550. no less, can be more at around +15".

Read this, the proportion standard and the redo log below before building or checking any combat model.

## Proportion standard (owner, 1 January 2027, effective immediately)

The owner on 1 January 2027: "some of my instruction was ai generated. So u should only focus on those that specify model body feature". So this standard holds **body features only**. Collision sizes, capsule radii, camera angle and tool steps in the text as first sent are dropped: the game's own stay as they are.

Reference picture, for the look of the body only: [models/proportion-reference-2027-01-01](models/proportion-reference-2027-01-01.png). One unit is one centimetre in Blender (our reading). The owner's 4-view T-pose sheet gives **features, outfit, hair and face only**; never its proportions or picture scale.

Head `H` = **30 units ± 1**, chin to crown, without hair or accessories, the same on every model.

| | Male | Female |
| --- | --- | --- |
| Heads tall | 5.8 ± 0.1 | 5.6 ± 0.1 |
| Total height | 174 ± 3 (171 to 177) | 168 ± 3 (165 to 171) |
| Torso | 52 ± 2 | 49 ± 2 |
| Neck | 8 | 8 |
| Legs | 84 ± 3 (2.8 H) | 81 ± 3 (2.7 H) |
| Shape | see "Faces" below | clear curve on chest and hips, inside the same height |

- **Limbs:** decent, readable thickness of forearms, hands, calves and boots on every model, for the fight camera overhead. Male and female share the same limb language: men neither spindly nor bulky beside the women. Silhouettes stay clear when foreshortened.
- **Redesign:** every existing and new model is rebuilt or adjusted to this standard.
- **Consistency first:** the whole roster reads as one set, standing front and 3/4 and from the overhead camera.
- **Check before export:** height in range; head chin to crown 29 to 31; feet at `Z = 0` ± 0.5.
- Project rule, unchanged: heroes are adults and read as adults, never sexualised.

### Faces

The owner on 1 January 2027: "For faces u need to define so that male face and female should look with same size, problem no diff or minor diff in chin".

- **One head and face for both.** The male base takes the female base's head and face as they are: chin to crown 30, the same face width, the same eye height and the same space between the eyes.
- **Only the jaw and chin may differ**, and only a little: a man's jaw line may be slightly sharper, by 1 unit at most anywhere. The head height, the face width at eye level and everything from the mouth up stay the same.
- A man does not get a longer, wider or smaller face to look older or stronger. His character comes from eyes, brows, hair and paint, as his sheet shows them.
- The same holds for human-like enemies with a bare face.

### Settled points (1 January 2027)

The owner: "U decide what best", and "We rebuild all human like model include hero and enemy".

1. **Neck 8** for both, the torso takes the rest: female 49, male 52 (sent as 42 and 48, which left a neck of 15 and 12).
2. **Who is rebuilt** (the owner): every human-like model, heroes and enemies. Our reading: person-shaped bodies, also the angel, the soldiers of every kingdom and the plain playground body; each takes the male or female column by the body it shows, and a scale-up in the game stays on top. Not human-like, so left: the wolves, Mor's wolf form, the stone giants (giant, Eldest, Lantern Eater) and the Kiln Brute.

## Rules

1. **At least 90% match** with the owner's sheet. Compare front, both sides and back, piece by piece (proportions excepted: they follow the standard above), and write the score and every difference in the report. Under 90% it does not ship.
2. **Nothing invented.** No extra item, ornament or clothing that the design does not show. A missing piece is a fault too.
3. **Stockings or tights:** do not model trousers. Colour the legs to match the stocking. A hero without stockings gets nothing added on the legs.
4. **Hair and long dresses** get enough bones to move well. Recent models had bad physics there, so film them moving (idle, run, turn, attack) and fix clipping, stiffness and jumping before shipping.
5. **Bones: 400 at least, up to 550.** Never under 400. About 15 over 550 is allowed (our reading of "+15").

6. **Real scale** (owner, 1 January 2027: "use real scale, size ratio body and weapon instead of invent or scale down, up"). The size of every weapon against the body's height comes from the owner's sheet, measured, never guessed. Body proportions come from the proportion standard above, which replaces the sheet's (same day, later). Holds when creating and when editing a model.

## Redo log

Add a line every time the owner asks for a model or skill to be redone: hero, what was wrong, what to do from then on. Check a new model against every line.

| Hero | What the owner asked to redo | Never again |
|---|---|---|
| Lin | hair needed fixing; head size to match the combat model; shade and outline | check hair, head size and outline against the card look |
| Lielle | skirt longer at the back; she slashed in combat | follow skirt lengths from the sheet; a rapier fences (thrusts, parries), no slashes |
| Lielle | idle looked like punching; walk and run with stiff straight arms; hand spells with a rapier in hand | natural arm swing; attacks use the weapon she carries |
| Suyin | trousers where she wears tight stockings; stiff skirt | colour the legs, no trousers; more skirt bones |
| Suyin | attacks did not feel like a Chinese assassin sword style | motion follows the hero's weapon and school; pierce and slash |
| Reinhart | sword and shield not used; sword too small, shield too big; dash was not a shield bash | use the weapons in every fight move; take sizes from the design |
| Reinhart, 1 January 2027 | "fix weird hand and sword carrying. fix poor out": the sword crossed the shield and hid his hand, the fist came through the shield, steel and coat were the same white in the game | look at the stance from the game camera, both ways: hands seen, weapons not crossed; read the colours off a picture of the game, not off the build picture (the light there makes pale colours white); give the simulator a new weapon first, or it tests plain poses |
| Tansy | "2 floating ribbon b2 her still stiff" (1 January 2027): the two teal halves of her torn cloak hung at her back like a crumpled box in 1.50 | loose cloth moves when she stands too, not only when she runs; look at every hanging piece in idle and in a run before shipping |
