# Hero models: rules for building and checking

Owner, 1 January 2027, as typed: "added rule when creating model, checking model. model detail need to match 90% of character design. do not invent or create extra item, anament, clothing. For model with tight stock, do not create pant but instead change leg color to match stock color. For model without, stickly rule to not create any extra item. bone for hair and long dress is importance if specified as this place seems to get bad physic on recent output. plz track model re-do request so sequence skill or model is created better than prev one, no duplication of bad design exist. model bone is allow 400 -> up to 550. no less, can be more at around +15".

Read this and the redo log below before building or checking any hero model.

## Rules

1. **At least 90% match** with the owner's sheet. Compare front, both sides and back, piece by piece, and write the score and every difference in the report. Under 90% it does not ship.
2. **Nothing invented.** No extra item, ornament or clothing that the design does not show. A missing piece is a fault too.
3. **Stockings or tights:** do not model trousers. Colour the legs to match the stocking. A hero without stockings gets nothing added on the legs.
4. **Hair and long dresses** get enough bones to move well. Recent models had bad physics there, so film them moving (idle, run, turn, attack) and fix clipping, stiffness and jumping before shipping.
5. **Bones: 400 at least, up to 550.** Never under 400. About 15 over 550 is allowed (our reading of "+15").

6. **Real scale** (owner, 1 January 2027: "use real scale, size ratio body and weapon instead of invent or scale down, up"). Body proportions and the size of every weapon against the body come from the owner's sheet, measured, never guessed or scaled up or down. Holds when creating and when editing a model.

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
