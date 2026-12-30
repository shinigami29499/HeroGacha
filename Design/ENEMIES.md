# New enemies: their roles in the fight

Fight lead, 29 December 2026. The soldiers are built (30 December); the beasts are on paper only. Names: Story lead (`Design/story/ENEMIES.md` on their branch). Sketches: Design lead. The soldier models are finished.

**The rule for all of them.** Heroes fight on their own, and the player has three answers: tap an enemy, use an ultimate at the right moment, set the columns before a fight. So each new enemy asks for exactly one of these. AUTO can beat each of them without it, only slower. Every strong move shows itself at least 1.5 s before it hits.

Health and damage are compared with a plain enemy (1 and 1). All numbers are starting values for the simulator.

## The Bright Guard of Argenmere

The silver soldiers (owner, 29 December 2026: "The silver soldiers: put in game plz"). Living people in bright plate, called the Old Watch in this file and in older notes until 30 December. Names and story: `Design/story/ENEMIES.md`. They are beaten, never killed: whoever has no health left lies for a second, gets up and runs off the court. The weapon falls from the hand and lies on the floor for about two seconds; the shield is strapped to the arm and stays.

| Who | Body and class in the code | Health, damage | What is special | What it asks of the player |
| --- | --- | --- | --- | --- |
| **Mirror Shield** | `soldier`, knight | 0.8, 0.6 | Two or more within 1.6 m of each other form a wall: 3 defense stacks each. Whoever is stunned or pushed away loses it; a daze or a blow that knocks him down also takes it from his neighbours for 2 s | Nothing alone: he buys time for the others |
| **Lake Spear** | `spearman`, warrior | 0.5, 1.3 | Stands 1.05 m behind a shield and strikes over him, 2.6 m far. Anyone who gets within 1.2 m of him takes only half the damage | Tap a spear, and the free heroes go around the wall |
| **Silver Captain** | `captain`, warrior | 1.1, 1.2 | While he stands, every soldier within 6 m has 3 attack stacks and 2 defense stacks. When he falls, those near him are stunned, and all of them have 3 attack and 3 defense stacks less until the end | Tap him, or keep an ultimate for him |

**Where:** in the endless fight a squad opens round 4 (4 shields, 3 spears, captain), then every fifth round (5, 4, captain). In the playground the button "Bright Guard" puts a line of eight there. In the story they belong to chapters 8 and 12 of the twelve, which the game does not have yet; `Trial.Rule.watch` names the round. Once the captain has fallen or one shield is left, each fights for himself. A hero whom the player sends to a soldier in the line goes there even if a shield holds them.

**In numbers** (simulator, 30 December 2026). Round 4 of the endless fight, 54 fights each way, all won: the squad takes about as long as the usual round and costs a little less health, and much less when the captain is tapped. A whole endless fight on AUTO ends after 9.1 rounds with squads and 9.6 without (32 fights each). With 4 attack stacks for the captain it was 8.7.

## The golden soldiers: the Vigil of Orisande

Owner, 30 December 2026: "i need golden kingdom soldier", "gold -> more discliper -> ready to die for faith". Sheet and parts: `Design/GOLDEN-SOLDIERS.md`. Names from the Story lead, final (`Design/story/ENEMIES.md`): the **Vigil**; **Oath Shield**, **Lamp Spear**, **Golden Captain**. They are Celestia's own people and fight the player only where their oath asks it, in none of the first twelve chapters. The spearman carries a small lamp with a warm light below the blade. Living people, beaten and never killed, like the Bright Guard.

They are the same squad of three ranks with the same line, wall and numbers (`FoeWatch.cs`), and three things are different, because they are more disciplined:

- **The volley.** The captain gives a sign every 2.7 seconds, and half a second later all spears strike together. A captain who is stunned or down gives no sign, and then no spear strikes.
- **The order.** Their wall gives 4 stacks of defense (silver 3) and their captain 3 (silver 2), and a torn wall closes after 1 second (silver 2).
- **The faith.** When their captain falls nobody is stunned and nobody loses heart: for the rest of the fight each has 4 stacks more attack and 3 less defense. So the silver captain is beaten first, the golden one last.

In the simulator (20 fights, round 4, eight soldiers): 20.3 s and 208 damage taken on AUTO, 18.1 s and 251 with the captain tapped first; the silver ones 18.5 s and about 215, and 18.2 s and about 175.

In the endless fight they take turns with the silver ones: every second squad is golden. In a story fight `Trial.Rule.watchGold` picks them. `Foe.Golds` is on since 30 December 2026, their bodies are built (`GOLD=0` before a simulator check brings only silver ones); the code already knows the kinds `goldguard`, `goldspear` and `goldcaptain`.

## Those who fight from afar

Owner, 30 December 2026: "add mage and range to silver and gold kingdom sol". Sheet and parts: `Design/KINGDOM-MAGE-RANGED.md`. The silver kingdom does not believe in magic, so its mage works by craft. Names from the Story lead, final (`Design/story/ENEMIES.md`, `be9afc14`). Rules: `FoeAfar.cs`.

| Who | Body in the code | What he does | What it asks of the player |
| --- | --- | --- | --- |
| **Moon Crossbow**, silver crossbowman | `crossbow` | Aims for 1.1 s along a line on the floor, then a bolt hits the first hero in it for 15 damage. Then he turns his back and reloads for 2.6 s behind his shield: 4 stacks of defense | Strike or stun him while he aims |
| **Proof Flask**, silver alchemist | `alchemist` | Every 5.5 s a flask to where most heroes stand: a circle of 1.25 m, 7 damage and one level of burn (1.6 damage/sec for 8 s) | Stun him before he throws |
| **Bell Bow**, golden archer | `goldbow` | On the captain's sign, with the spears, an arrow on the hero furthest back: a circle of 0.8 m, 7 damage. Without a captain every 3.4 s | Stun the captain |
| **Prayer Lantern**, golden mage | `goldmage` | Every 7 s, if somebody needs it, the lamp rises for 1.5 s, then all golden soldiers within 4.5 m get back 10 % of their health. In between a small bolt of light | Tap the mage first, stun when the lamp rises |
| Silver archer, no name yet | `silverbow` | Every 3.4 s an arrow on the hero furthest back: a circle of 0.8 m, 7 damage | Step out of the circle, raise the dome |
| Golden war mage, no name yet | `goldcaster` | Every 6 s a small sun on the spot where most heroes stand: a circle of 1 m, 9 damage | Stun him while he lifts the rod |

Since 30 December 2026 the last two rows are in the game (owner: "Silver -> add bow Gol-> add healer and mage"); the Prayer Lantern is the golden healer. In the simulator, round 9, silver: the squad on AUTO 60 s and 1001 damage taken, the usual round 61 s and 1082. The numbers below are those of the squads with two from afar.

All damage is that of round 1 and grows like every other. They stand by the captain, in squads of ten only: three shields, three spears, three who fight from afar, the captain. Without a line they keep away like any thrower. A shot can be evaded, blocked or stopped by the dome like the thrown star; whoever blocks the flask does not burn. If he is stunned before it leaves his hand, the shot and its marker are gone.

In the simulator (round 9, 12 fights a row, squad on AUTO): silver 41 to 48 s and 766 to 943 damage taken, without the two 42 to 46 s and 803 to 875; golden 47 s and 891, without 48 s and 859 to 881. With the captain tapped 590 to 750. The usual round 9 takes 50 to 55 s and about 1040.

`Foe.Fars` is true: every squad of ten has the pair. False: only the simulator brings them (`FAR=1`).

## The beasts

| Who | Health, damage | What is special | What it asks of the player |
| --- | --- | --- | --- |
| **Hushhound,** three at a time | 0.5, 0.8 | All three choose the same hero: the one with no other hero within 3 m, otherwise the weakest. They circle for 1.5 s, then leap one after the other. If one is struck during its leap, the pack scatters for 3 s | Tap one of them, and the free heroes come to help |
| **Snufflings,** nine as one swarm | 0.9 for all nine, 0.1 each | A normal blow puts out one, a blow over an area everyone in it. They crawl together at one hero for 2 s before they all jump up | An ultimate while they are in a heap |
| **Shutterwing** | 0.7, no plain blow | In the air only heroes who fight from afar can hit it. It dives at the hero with the most mana, closes its wings around them and drains 10 % of the full mana each second, at most 3 s. While it sits there everybody can hit it, and 0.3 of damage drives it off | Use the full ultimate before it lands, or tap it while it sits |
| **Cobbleback** | 2.5, 1.5 | From the front and from above only 20 % of a hit comes through. It digs in, a ring shows for 1.5 s where it will come up, then it stands with its belly open for 3 s and takes 50 % more | Keep the ultimate until it stands up. An ultimate then throws it over: 5 s instead of 3 |

Without a hero who fights from afar the Shutterwing still comes down every 8 s, so no team is helpless against it.

## The boss: the Tolling Hill

- **Size and place:** it stands at the right edge of the field and does not walk. That keeps it in the picture and the fight readable. Health 14, no push, no stun.
- **Weak point:** its two front legs can be struck at any time. When a leg has lost 2.5 of its health, the hill goes down on that knee for 6 s. Then the light in the chapel window is within reach, and hits on it do double damage. Heroes go for it by themselves.
- **The bell:** it swings three times, one second apart, each time higher. On the third swing the hill stamps: 5 m around the leg, as hard as a crushing blow. An ultimate that hits it during the three swings silences the bell and brings it to its knee at once.
- **Below half health** Snufflings climb down from the chapel every 12 s, one swarm at a time.
- It uses the rules of the crushing blow that exist today; the bell takes the place of the cracks on the floor. Since the sound is off, the bell must be seen.

## What ten on the screen cost the phone

**Nobody has ever measured the game on a phone.** So this only compares with today.

| | Today: 8 enemies | A squad of 10 | 8 enemies and a swarm |
| --- | --- | --- | --- |
| Triangles of the bodies, before Unity makes them lighter | about 59,000 | about 48,000 | about 59,000 and 5,000 |
| Draw calls for the bodies (3 each: depth, colour, outline; shadows not counted) | 24 | 30 | 24 and 3 |
| Bodies with bones to move | 8 | 10 | 8 |

- **The squad is not a question of triangles but of moving bodies:** two more skeletons with 65 bones, two more fighters who choose targets, two more health bars. In a fight of about 490 draw calls that is little.
- **Three rules keep it that way:** a soldier has no light source and no smoke of his own; the ten share one picture and one material; the stacks of the captain are shown once, on him, not over ten heads.
- **The swarm must not be nine fighters.** It is one fighter who draws nine small bodies without bones that hop by calculation, at most 600 triangles each.
- **Before the squad goes into a version** I run `perf crowd` with 8 and with 10. If ten cost more than 1 ms on the PC, I make it 4 guards, 3 spears and a captain. A measurement on a real phone would be better, and it is still missing.

## Order I would build them in

1. **The Bright Guard.** Built.
2. **Snufflings.** No skeleton, small work, and they give area ultimates a reason.
3. **Cobbleback,** then **Hushhound.** Both need a skeleton of their own. The hound on four legs is the most work for the motion lead.
4. **Shutterwing.** Flying is new for targeting: every rule asks today only how far away somebody is, never how high.
5. **The Tolling Hill,** as the end of a chapter after chapter 8.

Until then they appear in the endless fight first. The eight chapters stay as they are, because their balance has just been settled.

## Where a sentence of the Story lead does not match yet

- **Hushhound:** "put your heroes close together under Team positions" helps only in the first seconds, because the heroes spread out on their own afterwards. What works all the time is tapping a hound.
- **Shutterwing:** most fields have no lamps, so it goes for the hero whose mana shines brightest. "It flies to every lamp" stays true as a story.
- **Cobbleback:** correct as written. **The Bright Guard and the Hill:** correct as written.
