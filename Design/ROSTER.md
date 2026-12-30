# Twenty new heroes

Hero roster lead, 30 December 2026. The owner: "i need tank and range and mage. build me around 20 more hero". Everything on this page is our own idea and can change when the owner has seen it. No code, art or models yet.

Names, titles and stories are the Story lead's: `HEROES-NEW.md` in `Design/story/` (commit `acab30d2`). A name is spelled in code as here. The codes (T for tank, R for ranged, M for mage, H for healer, S for supporter) are only for this page. Skill names are working names until the UI writer's.

## Rules that hold for all twenty

- **No new class.** Tank is **Knight**, ranged is **Ranger**, plus Mage, one Healer and one Supporter. Health, defense, attack, reach, threat, targets, speed and class passive are the class's (`STATS.md`, `TARGETS.md`, `MOVEMENT.md`; `Kit.cs` is the newest word on numbers and class passives).
- **Movement** is the common walk, run and dash of the class. A hero has an own movement only where her entry names one.
- **Kit:** two basic attacks, passive 1, one skill on a cooldown, passive 2, one ultimate. Numbers are the Fight lead's. Stacks are worth 10 % each, at most 10.
- **Adults, never sexualised.** Every hero is 20 or older. The in-game body has a large head and reads young, so every top is closed down to the belt, and legs are in trousers, or shorts with opaque leggings. No cut-away sides, no bare middle.
- **Cloth that can move:** nothing below the knee at the front, no long gowns. Long tails only at the back.
- **No chevrons** and no rank badges of that shape, anywhere. No cross as a crest.
- **Argenmere has no magic.** Its heroes work with craft: steel, springs, fire oil, medicine. No glow, no spell circle, no element.
- **Element:** one of the game's six (`ELEMENTS.md`, Fight lead): fire beats ice, ice beats water, water beats fire; light beats dark, dark beats spirit, spirit beats light. For Argenmere it decides damage only: no glow, no magic.
- **Card:** 5:7, drawn like Lielle's card, a simple ground in the hero's theme colour.

## Homelands

The six kingdoms are the Story lead's (`WORLDBOOK.md`, commit `1351aaee`). Orisande and Argenmere come from the owner; the other four are our idea.

| Homeland | What it is | Heroes |
|---|---|---|
| Orisande | Golden. Discipline, faith, a post that is never left | Aldith, Oriel, Liesel |
| Argenmere | Silver. Craft, cunning, no magic | Tilde, Vesna, Ottilie, Agathe |
| Skarne, the White North | Storm. Hunting clans | Odo, Hedda, Tova, Gunnar |
| Vellamar, the Tide Isles | Sea. Traders, divers, magic in bottles | Nixie, Bram, Mio, Anka |
| Cindral, the Ember Reach | Red desert. Smiths and demon bargains | Marzan, Sefu, Rhessa |
| Thornwild, the Deep Wood | Forest. Beasts and people keep an old pact | Wenna |
| The spirit realm | Outside every kingdom | Sella |

## Tanks (Knight)

All six: high health and defense, low attack, the highest threat, walk slowly into the front, never back away. Class passive: Steady Shield (after a block, defense stacks).

### T1, Aldith, The Standing Door (Orisande)

- **Element:** light.
- **Weapon:** a tower shield made like a temple door with a small lamp set in it, and a short flanged mace.
- **Movement:** common. Heavy, never leaps.
- **Attacks:** 1: mace from the side, mace from above. 2: shield edge forward, then mace.
- **Passive 1, Held Ground:** while she has not moved for 2 s, she cannot be pushed or knocked down.
- **Skill, Plant the Door:** she sets the shield down and it stands as a wall for 5 s. Shots stop on it, and allies behind it get defense stacks. She fights on with the mace.
- **Passive 2, Lamp Behind:** each ally standing behind her adds one defense stack to her.
- **Ultimate, No One Passes:** golden light runs out to both sides into a long wall across the field for 6 s. Enemies cannot walk through it; allies and allied shots can.
- **Look:** 27, tall and square. Short ash-blond hair under an open half helm with a plain round crest. White and gold padded coat cut above the knee, plate on shoulders and shins. The door shield is as tall as she is. Theme colour: warm gold.

### T2, Oriel, The Willing Scar (Orisande)

- **Element:** dark.
- **Weapon:** a broad plate shield on each forearm, no blade.
- **Movement:** common walk, and her own short leap to an ally.
- **Attacks:** 1: left shield punch, right shield punch. 2: both shields up and clapped on the target.
- **Passive 1, Mine to Take:** a third of the damage to the ally with the least health goes to her instead, after her defense.
- **Skill, Step Between:** she leaps to the ally in most danger, knocks back whoever is striking them, and both get a barrier.
- **Passive 2, Scar for Scar:** every blow taken for someone else gives one attack stack, at most 5.
- **Ultimate, All of It:** for 5 s all damage to the team goes to her, much reduced, and she cannot fall below 1 health. Afterwards she heals a share of what she carried.
- **Look:** 31, sturdy, broad shoulders. Dark skin, cropped white-streaked hair, one old scar across the nose. Short golden surcoat over mail, trousers, heavy boots. The two shields close into one round shape when her arms cross. Theme colour: deep amber.

### T3, Odo, The Deep Toll (Skarne)

- **Element:** ice.
- **Weapon:** a bronze bell carried on the left arm like a shield, and a wooden beam mallet.
- **Movement:** common, slow.
- **Attacks:** 1: mallet swing, mallet swing. 2: the bell rim driven forward, then the mallet on the bell (a small ring around him).
- **Passive 1, It Remembers:** damage he blocks or takes is stored in the bell, shown as a gauge.
- **Skill, Toll:** he strikes the bell. The stored damage goes out as a ring: damage around him, and a stun if the gauge was full.
- **Passive 2, Low Hum:** while the gauge is over half, enemies near him have attack stacks taken away.
- **Ultimate, The Great Peal:** a huge ghostly bell drops over him and rings three times. Each ring interrupts, pushes back and strikes harder than the last. He cannot be hurt until it ends.
- **Look:** 44, a big round-bellied man with a braided grey beard and a bald head. Leather foundry apron over a fur-lined quilted coat, forearm wraps, wooden-soled boots. Green-tinged bronze. Theme colour: verdigris.

### T4, Marzan, The Iron Clasp (Cindral)

- **Element:** fire.
- **Weapon:** two heavy iron gauntlets with clasps that lock shut.
- **Movement:** common, with her own lunge of two steps to seize.
- **Attacks:** 1: straight palm, hammer fist. 2: grab and knee.
- **Passive 1, Weigh Them:** she always goes for the enemy with the most attack that she can reach, and hits it harder.
- **Skill, Caught:** she seizes one enemy. It cannot act or be moved for 3 s and she cannot act either. It loses defense stacks, so the team hits it harder, and she takes less damage. Giants are only held back.
- **Passive 2, Leverage:** after a block by hand she throws the attacker over her shoulder into whoever stands behind.
- **Ultimate, Whirl:** she seizes the nearest enemy by the legs, swings it round as a weapon that strikes everyone close, and hurls it into the thickest group. A giant is slammed where it stands.
- **Look:** 29, the tallest and most muscular woman of the roster. Black hair in one thick braid, a red headband. Sleeveless closed wrestling jacket, wide cloth belt, loose trousers tied at the shin. The gauntlets reach the elbow and are bigger than her head. Theme colour: brick red.
- **Note:** holding and throwing are two-body moves. They are the most costly motion work on this page.

### T5, Wenna, The Old Root (Thornwild)

- **Element:** spirit.
- **Weapon:** a club grown from one root, and a shield of living bark on the other arm.
- **Movement:** common walk; her feet leave a few leaves.
- **Attacks:** 1: club from below, club from above. 2: a root jabs up under the target, then the club.
- **Passive 1, Thorns:** whoever strikes her by hand takes damage back.
- **Skill, Deep Roots:** she sinks roots for 4 s: she heals, cannot be moved, and nearby enemies are slowed and lose defense stacks.
- **Passive 2, Ring on Ring:** the more enemies stand around her, the more defense stacks she has.
- **Ultimate, The Old Wood:** bark closes over her and she stands twice as broad for 8 s. Roots hold every enemy close by and her thorns are three times as sharp.
- **Look:** 25 by her face, older than the trees by her eyes. Moss-green short hair with small antler-like twigs, freckles like bark. Closed tunic of woven bast and leather, bare arms only, leggings, root-wrapped boots. Theme colour: forest green.

### T6, Tilde, The Lent Plate (Argenmere)

- **Element:** water.
- **Weapon:** a long steel wrench-hammer, and a harness of folding plates on her back.
- **Movement:** common. She gets quicker with each plate she has given away.
- **Attacks:** 1: hammer from the side, back swing. 2: overhead blow, then a jab with the haft.
- **Passive 1, Spare Parts:** she carries three plates. Each plate on her is a defense stack; each one gone is an attack stack and more speed.
- **Skill, Fit a Plate:** she throws a plate that clamps on to an ally as a barrier and stays until it breaks.
- **Passive 2, Recovery:** a broken plate flies back to her after 8 s.
- **Ultimate, Lock the Line:** all plates, spare ones too, unfold on the whole team as barriers, and each breaking barrier bursts into splinters that hurt whoever stands close.
- **Look:** 26, compact and wiry. Silver-grey bob, round work goggles pushed up, a smear of oil on one cheek. Blue canvas overall with a steel breastplate, thick gloves, buckled boots. The plates on her back look like folded mirrors. Theme colour: steel blue.

## Ranged (Ranger)

All six: medium health, low defense, high attack, reach 5 m, run, keep their distance, no dodge. Class passive: Long Aim (more damage from far).

### R1, Vesna, The Held Breath (Argenmere)

- **Element:** light.
- **Weapon:** a heavy windlass crossbow as long as her arm and a half.
- **Movement:** common run. She kneels to shoot the big bolt.
- **Attacks:** 1: a quick bolt from the hip. 2: a shouldered bolt, slower and stronger.
- **Passive 1, Clean Line:** every bolt passes through the first enemy and hits one behind for half.
- **Skill, Full Draw:** she kneels, winds for 1.2 s and looses a bolt through a whole line. It throws back what it hits and ignores much of their defense. A blow that stuns her cancels it.
- **Passive 2, Patience:** each second without moving adds an attack stack, at most 3.
- **Ultimate, Pinned:** she picks the strongest enemy and puts three great bolts into it. The last nails it to the ground: stunned, and it takes more damage from everyone.
- **Look:** 28, lean, calm. Long black hair tied low, one lock over the left eye. High-collared dark blue coat to the knee with the front open over trousers, a silver half breastplate, a quiver of thick bolts at the hip. Theme colour: midnight blue.

### R2, Nixie, The Long Way Home (Vellamar)

- **Element:** water.
- **Weapon:** ring blades: one large in the hand, small ones stacked on her forearm.
- **Movement:** common run; she turns on one foot as she throws.
- **Attacks:** 1: a flat throw of one small ring. 2: two rings crossed.
- **Passive 1, Skipping Stone:** a ring jumps on to a second enemy, weaker.
- **Skill, The Long Way Round:** the great ring flies a wide curve through the back of the enemy and returns, striking on both ways.
- **Passive 2, Sure Catch:** every catch of the great ring cuts the skill's waiting time and adds an attack speed step.
- **Ultimate, Whirlpool:** she throws every ring she has. They circle one group for 4 s, cutting again and again and adding bleed.
- **Look:** 23, light and quick. Sun-browned, teal hair in two short tails. Closed wrap jacket, knee trousers over leggings, straw sandals laced high, a flat straw hat on her back. Theme colour: teal.

### R3, Bram, The Wide Cast (Vellamar)

- **Element:** water.
- **Weapon:** weighted casting nets and a belt of spring traps, a short gaff hook.
- **Movement:** common run.
- **Attacks:** 1: throws a lead weight on a line. 2: jabs with the gaff from a long arm's reach, then a weight.
- **Passive 1, Laid Ahead:** every 6 s he sets a trap on the path of the nearest enemy: damage and held in place.
- **Skill, Cast:** a net over a group. They cannot walk or dash for 2.5 s but can still strike.
- **Passive 2, Easy Catch:** held, netted or stunned enemies take more damage from him.
- **Ultimate, The Haul:** one great net over half the field. He drags everyone in it into one heap and knocks them down.
- **Look:** 38, weathered man, stubble, cropped dark hair under a knitted cap. Oilskin vest over a rolled-sleeve shirt, waders folded at the knee, coils of line across the chest. Theme colour: reed olive.

### R4, Hedda, The Far Eye (Skarne)

- **Element:** ice.
- **Weapon:** a hunting eagle, a thick glove, a bone whistle.
- **Movement:** common run.
- **Attacks:** 1: she points and the bird rakes once. 2: two quick passes.
- **Passive 1, Over Their Heads:** the bird flies over the front line. She may hunt the enemy's back row from where she stands.
- **Skill, Snatch:** the eagle dives on an enemy, interrupts it and leaves it a step farther from its friends.
- **Passive 2, Seen:** whatever the bird struck last is marked: allies deal more damage to it.
- **Ultimate, The Whole Sky:** a flight of eagles sweeps the field twice. Enemies hit are knocked down on the second pass.
- **Look:** 33, upright, sharp-eyed. White hair cut short with a feather braided in, ruddy cheeks. Fur-collared riding coat to the thigh, trousers, tall boots, leather gauntlet to the shoulder on the left arm. The eagle is brown with a pale head. Theme colour: sky grey with rust.
- **Note:** the bird is a second small body to model and animate.

### R5, Sefu, The Returning Spear (Cindral)

- **Element:** fire.
- **Weapon:** javelins in a back quiver and a throwing lever.
- **Movement:** common run; a short run-up before the big throw.
- **Attacks:** 1: javelin overarm. 2: two light darts from the hand.
- **Passive 1, Left Standing:** javelins that miss or pass through stick in the ground, at most 5.
- **Skill, Call Them Home:** every planted javelin flies back to him and strikes all in its path.
- **Passive 2, Markers:** an enemy that stands near a planted javelin has one defense stack less.
- **Ultimate, Fence of Spears:** a rain of javelins lands as a half circle. They stay for 6 s and hurt anyone who crosses.
- **Look:** 35, a lean man, dark, with a short beard and a sand-coloured head wrap. Closed layered travel coat to the thigh, wide trousers, sandals with shin guards. Theme colour: ochre.

### R6, Mio, The Quiet Reed (Vellamar)

- **Element:** dark.
- **Weapon:** a long blowpipe of black reed and a bandolier of darts.
- **Movement:** common run.
- **Attacks:** 1: one dart. 2: three darts in one breath.
- **Passive 1, Slow Venom:** hits add poison stacks. Poison ignores defense.
- **Skill, Numb:** a dart that silences and slows one enemy.
- **Passive 2, Deep Dose:** at full stacks the enemy also loses attack stacks.
- **Ultimate, Marsh Breath:** a green cloud over a wide area. It doubles the poison on everyone inside and hides allies in it from shots.
- **Look:** 24, small, quiet. Black hair in a low knot with reed pins, dark green face cloth over mouth and nose. Closed sleeveless vest over long sleeves, short trousers over leggings, soft shoes. Theme colour: moss.

## Mages (Mage)

All six: low health, no defense, very high attack, reach 8 m, warriors first, back away. Class passive: Deep Study (the Fight lead's, `Kit.cs`).

### M1, Tova, The Quick Sky (Skarne)

- **Element:** light.
- **Magic:** lightning.
- **Weapon:** a copper rod with a forked tip.
- **Movement:** common.
- **Attacks:** 1: a bolt from the rod. 2: the rod raised, a strike from above.
- **Passive 1, Charged:** her hits leave a charge on an enemy for 4 s.
- **Skill, Arc:** lightning jumps from enemy to enemy, up to 5, harder on charged ones.
- **Passive 2, Earthed:** a third hit on a charged enemy stuns it for a moment and uses the charge up.
- **Ultimate, Thunderhead:** a cloud covers the field for 5 s and strikes every charged enemy each second, and one uncharged enemy besides.
- **Look:** 22, eager, windburnt. Spiky yellow-white hair that stands up, round dark glasses. Short oilcloth cape, closed jacket, trousers, rubber-soled boots, copper wire wound round one arm. Theme colour: electric yellow.

### M2, Gunnar, The Old Quarry (Skarne)

- **Element:** ice.
- **Magic:** stone.
- **Weapon:** a long chisel as a staff and a mallet at the belt.
- **Movement:** common.
- **Attacks:** 1: a thrown boulder. 2: a tap on the ground, spikes under the target.
- **Passive 1, Rubble:** where his stones land, the ground slows enemies for 3 s.
- **Skill, Raise:** two stone pillars rise. They block the way and stop shots for 5 s.
- **Passive 2, Break:** when a pillar falls, or he strikes it, it bursts on whoever stands near.
- **Ultimate, Quarry:** a ring of stone rises round a group and shuts them in, then caves in on them.
- **Look:** 52, short, very broad man, grey walrus moustache, leather cap. Stone-dusted smock with a sheepskin collar, padded knees, iron-capped boots, a roll of tools on his back. Theme colour: slate with chalk white.

### M3, Anka, The Tail Wind (Vellamar)

- **Element:** spirit.
- **Magic:** wind.
- **Weapon:** a kite on a reel of cord.
- **Movement:** common run, a light hop when she backs away.
- **Attacks:** 1: the kite dips and a gust cuts. 2: two short gusts.
- **Passive 1, Tailwind:** allies near her move faster.
- **Skill, Updraft:** enemies in an area are lifted for 1.5 s: they cannot act, and land apart.
- **Passive 2, Headwind:** an enemy that comes close to her is blown back, once every 8 s.
- **Ultimate, Great Wind:** a gale crosses the field and carries every enemy to the far side, knocked down.
- **Look:** 20, cheerful. Mint-green hair in a high ponytail with long ribbons. Short closed jacket with wide sleeves, puffed knee trousers over leggings, cloth shoes. A diamond kite painted with a fish. Theme colour: mint.

### M4, Ottilie, The Careful Flame (Argenmere)

- **Element:** fire.
- **No magic:** flasks, oil and fire.
- **Weapon:** a satchel of glass flasks and a hand sling.
- **Movement:** common.
- **Attacks:** 1: a fire flask, small burst. 2: an acid flask, one defense stack less.
- **Passive 1, Slick:** every third flask is oil and leaves a pool that slows.
- **Skill, Strike a Light:** she lights every pool on the field: each flares and adds burn.
- **Passive 2, Reaction:** an enemy with both acid and burn takes a burst of damage.
- **Ultimate, The Whole Shelf:** she empties the satchel over a wide area: oil, then acid, then one spark.
- **Look:** 41, a thin, precise woman. Auburn hair pinned up, half-moon spectacles, stained fingers. Long dark leather apron split for walking over a closed silver-grey dress coat to the knee and trousers; glass flasks with coloured liquid across the chest. Theme colour: acid green on silver.

### M5, Sella, The Roaming Tune (spirit realm)

- **Element:** spirit.
- **Magic:** spirit. A lost child of the road, grown, who plays for the other lost ones.
- **Weapon:** a long bone-white flute.
- **Movement:** own: she glides a finger above the ground.
- **Attacks:** 1: a note flies as a small wisp. 2: a trill, three wisps.
- **Passive 1, Followers:** every few seconds a lost spirit drifts to her side as a wisp, at most 4. She begins a fight with one.
- **Skill, Call:** her wisps take the shape of two small spirit hounds that hold enemies for 6 s.
- **Passive 2, Lullaby:** wisps that wait beside her now and then put a nearby enemy to sleep until it is hit.
- **Ultimate, Procession:** a line of spirits walks across the field. Enemies they pass through are frightened and run for a moment.
- **Look:** 21, pale, barefoot look but in wrapped cloth shoes. Silver-lavender hair to the waist, eyes half closed. Closed tunic with a ragged hood and short layered cloth at the back, leggings. Theme colour: pale lavender.
- **Note:** the hounds are a second body.

### M6, Rhessa, The Fine Print (Cindral)

- **Element:** dark.
- **Magic:** infernal. She holds a contract with a demon and reads the small print.
- **Weapon:** a chained book, and the demon's arm as a shadow beside her own.
- **Movement:** common.
- **Attacks:** 1: a black flame flicked from the fingers. 2: the shadow arm claws from the ground under the target.
- **Passive 1, The Price:** her spells cost a little of her health and hit much harder. They never take her below 1.
- **Skill, Down Payment:** she pays a fifth of her health; the demon's hand crushes one enemy and takes attack stacks from it.
- **Passive 2, Collect:** the less health she has, the more she heals from what she deals.
- **Ultimate, Paid in Full:** the demon rises behind her and sweeps the field with one arm. The damage grows with all the health she has paid in this fight.
- **Look:** 30, composed, dry. Deep red hair in a sharp bob, thin horn-rimmed glasses, a red seal ribbon wound round the right arm to the fingers. Closed black waistcoat and high-collared shirt, short split coat, trousers, heeled boots. Theme colour: crimson on black.

## Healer and Supporter

### H1, Agathe, The Steady Hand (Argenmere, Healer)

- **Element:** water.
- **No magic:** medicine and thread.
- **Weapon:** a compressed-air dart gun loaded with vials.
- **Movement:** common.
- **Attacks:** 1: a healing vial to the most hurt ally. 2: a sting dart at an enemy when nobody is hurt.
- **Passive 1, Triage:** heals on an ally under a third of health are much stronger.
- **Skill, Clean the Wound:** removes bleed, poison, burn and silence from one ally and heals over 4 s.
- **Passive 2, Tonic:** whoever she heals gets an attack stack.
- **Ultimate, Not Today:** a mist over the team heals strongly, and for 6 s the first ally who would fall stays standing with a quarter of their health.
- **Look:** 36, brisk. Chestnut hair in a tight bun, white sleeve covers, rolled cuffs. Closed white and grey coat to the thigh, a blue sash, trousers, a leather doctor's case on the hip. Theme colour: white and lake blue.

### S1, Liesel, The Marching Heart (Orisande, Supporter)

- **Element:** fire.
- **Weapon:** a march drum at the hip and two weighted sticks.
- **Movement:** common walk in step.
- **Attacks:** 1: a beat that sends a ring of sound at the target. 2: a roll, three small rings.
- **Passive 1, Four Beats:** every fourth attack changes the march in turn: attack stacks, defense stacks, then speed for allies near her.
- **Skill, Halt:** one great stroke interrupts and pushes back everyone near her.
- **Passive 2, In Step:** two allies close together share the march's gift with each other.
- **Ultimate, Advance:** for 8 s all three marches run at once for the whole team, and no ally can be slowed or knocked down.
- **Look:** 20, straight-backed, serious beyond her years. Strawberry hair in a short crop, a small gold cap with a plume. Buttoned white drummer's jacket with gold cords (straight bars, never chevrons), dark trousers, gaiters. Theme colour: banner red with gold.

## Do any two play alike?

One line for each, with the heroes already made or in work, so that a clash shows.

| Hero | The one thing only they do |
|---|---|
| Severine (tank) | turns blows aside and cuts back |
| Aldith (T1) | puts a wall on the field |
| Oriel (T2) | takes the damage meant for others |
| Odo (T3) | stores damage and gives it back |
| Marzan (T4) | takes one enemy out of the fight and throws it |
| Wenna (T5) | grows stronger the more surround her |
| Tilde (T6) | gives her armour away |
| Vesna (R1) | stands still and shoots through lines |
| Nixie (R2) | rings that jump and come back |
| Bram (R3) | traps and nets, stops walking and dashing |
| Hedda (R4) | reaches the back row from the back row |
| Sefu (R5) | leaves javelins on the field and calls them back |
| Mio (R6) | poison and silence against one tough enemy |
| Nashira (mage) | stars on groups that weaken their defense |
| Tova (M1) | damage that jumps between enemies |
| Gunnar (M2) | changes where one can walk and shoot |
| Anka (M3) | moves enemies about |
| Ottilie (M4) | pools and two-part reactions |
| Sella (M5) | brings helpers and sleep |
| Rhessa (M6) | pays health for damage |
| Celestia (healer) | barrier, sanctuary, light |
| Agathe (H1) | cleans off harm and saves one from falling |
| Evamor (supporter) | two bodies, two health bars |
| Liesel (S1) | a march that changes by the beat |

The pairs that come closest, and what keeps them apart:

- **Aldith and Gunnar** both block shots. Aldith's wall stands where she stands and protects; Gunnar's pillars go where the enemy is and burst.
- **Bram and Wenna** both hold enemies in place. Bram does it from afar to a group; Wenna only to those around her own body.
- **Marzan and Vesna's ultimate** both pin one strong enemy. Marzan gives up her own actions for it; Vesna does not.

## What is new for the game

Most of this page uses what is there: stun, knockdown, push, taunt, barrier, stacks, burn, bleed, silence, areas, shots. New, and for the Fight lead to judge: walls that stop walking (T1, M2), taking damage for others (T2), stored damage (T3), seize and throw (T4), reflected damage (T5), nets and traps (R3), objects that stay on the field (R5, M4), poison, which the stack rules name but the game does not have yet (R6), summoned helpers and sleep (M5), health as a price (M6). The game still has one hero a class in places; that is being opened for Isveig and Severine, and every hero here needs it.

Four heroes are men (Odo, Bram, Sefu, Gunnar). Their bodies cannot come from the body the models are built on now, so they cost more.

## Elements

| Element | Tank | By hand | From afar | Support |
|---|---|---|---|---|
| Fire | Marzan | Lin | Sefu, Ottilie | Liesel |
| Water | Tilde | Lielle | Nixie, Bram | Agathe |
| Ice | Odo | Isveig | Hedda, Gunnar | |
| Light | Aldith, Severine | | Vesna, Tova | Celestia |
| Dark | Oriel | | Mio, Rhessa, Nashira | |
| Spirit | Wenna | Evamor | Anka, Sella | Evamor |

Fire and water are full. Still open for a later batch: a support for ice and dark, and a fighter by hand for light and dark.

## Which three first

One tank, one ranged hero and one mage, as asked. Chosen by four things: the team's gap, how much is already in the game, a body that can be built from the present base, and the tie to the story as it is being told.

1. **Vesna (R1).** There is no ranged hero at all, apart from half of Evamor. Her shots, piercing line and Long Aim use what the Ranger draft has, her weapon is one solid piece, and she is Argenmere's face in World 2.
2. **Aldith (T1).** Severine is the duelling tank; a team with a mage and an archer behind also wants a tank that shields them. Orisande's golden soldiers are being designed now, so art and armour can share their look. Deflecting shots is already in the game; only the wall that stops walking is new.
3. **Tova (M1).** Her damage jumps between enemies, which is as far from Nashira's falling areas as a mage can be. It needs no new rule of movement, only a charge sign and a jumping bolt, and her rod and cape are easy to move.

Then, as teams free up: Agathe, Nixie and Anka (all light to build); Liesel, Oriel and Mio; Odo, Ottilie and Hedda; Tilde, Sefu and Rhessa; Gunnar, Wenna and Bram; last Marzan and Sella, who need the most new motion.
