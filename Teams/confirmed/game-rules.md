# Game rules for the screens outside the fight

Confirmed by the owner, 28 December 2026: "Use your rules", answering the coordinator's suggestion below. The wording is the coordinator's.

- **Money:** coins, gems and recruit tickets, all earned in the game. No real money.
- **Where it comes from:** story stages, missions, mail and one free gift a day.
- **Heroes:** raised to level 30 with coins and training books. No player level at first. Stars came with recruiting on 29 December 2026, see the next line.
- **Recruiting** (new on 29 December 2026, owner: "Improve gâcha system, interface"): one ticket a draw, one free draw a day, up to ten at once. Great 5 %: a hero, or 40 of her shards; rare 35 %: 10 shards; common 60 %: 250 coins or 3 books. The 30th draw after the last great one is great. Half of all results about a hero are the one's the player looks for. Shards buy stars, five for each hero (20, 40, 60, 80, 100 shards), each +4 % attack and health. Measured in the simulator (AUTO, 48 fights each, give or take 14): five stars for the whole team raise chapter 5 from 73 to 88 % and chapter 8 from 60 to 73 %, about as much as seven levels do (94 and 75 %). Code: `ProgressDraws.cs`, amounts in `Amounts.cs`. No real money. Since 29 December 2026 everybody has every built hero without a draw (owner: "Unlock all hero"); switch `Amounts.Unlocked`.
- **Story:** the chapters are read, with today's fights between them. No energy limit.
- **Team:** a hero may stand in the team more than once until there are more heroes.
- **Home:** the player chooses which hero stands there.
- **Story mode is the only game mode** (owner, same day).

Not decided by this: the amounts (prices, rewards, what a level adds, what shards do), which missions there are, and what a new hero is. The leads choose plain starting amounts, keep them in one table that is easy to change, and list them to the owner.
