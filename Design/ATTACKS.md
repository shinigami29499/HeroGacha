# Basic attacks and their own effect (facts for the UI writer)

Owner, 30 December 2026: "Rewrk 1 passive of all hero. Make it a normal attack desc which add some effect".

In every kit one skill is now tagged **Attack**. Its text says what the basic attack does, the effect included. It keeps its old name (the writer may give a new one; the painted squares of Evamor are found by the name, `HudSkill.Squares`, so a new name needs that line changed too). The other skills are unchanged. The texts in `Kit.cs` and `Celeste.cs` still tell the old rules. Those of Like Water and Unseen Step name numbers that no longer exist, so these texts must be rewritten before a release.

Names after `@` are in `Glossary.Fact` already.

## Per hero

| Hero | Skill now "Attack" | Stays from the old text | Goes | New | Numbers |
| --- | --- | --- | --- | --- | --- |
| Lin | Rising Flame | faster with every hit (`@haste`, `@most`, `@fresh`); 1 burn stack every `@burnevery` basic hits (`@hitburn`) | nothing | the last blow of her chain burns every enemy around the one it lands on | `@blazestacks` = 2 burn stacks, `@blazewide` = 2 m |
| Tansy | Third Remedy (`Celeste.Texts`) | every third attack heals the ally with the lowest health by the second (`@remedy`, `@remedytime`); herself only when nobody else is hurt | nothing | another one on the same ally starts the time anew and never heals faster | `Celeste.Remedy`, `Celeste.RemedyTime` |
| Lielle | Like Water | 1 bleed stack every `@bleedevery` basic hits (`@bleedhit`); `@evade` evade chance | after an evade no more attack speed or movement speed (`fleet*` facts are gone) | her second blow hits the one it lands on once more; no splash, no crater (owner, 31 December) | `@wavedamage` damage (6 before her class factor) |
| Nashira | Star Rain (was "Attack" already) | all of it | nothing | a star on an enemy that carries the most night stars (`@nighthit`, `@nightmost`) also lowers its attack | `@blindstacks` = -2 attack stacks, `@blindtime` = 3 s |
| Severine | Third Lesson | after every `@resolvemost` parries the next basic attack is the drawn cut (`@drawndamage`, `@drawnfar`, knock down) | nothing | the last blow of her chain (the drawn cut too) gives her a barrier | `@guardshell` = 5% of her full health, `@guardshelltime` = 3 s |
| Isveig | Frostbite | chill stack on every basic hit (`@frosthit`, `@chilllasts`), freeze at `@chillmost` stacks | nothing | the last blow of her chain chills every enemy around the one it lands on | `@frostspread` = 1 chill stack more, `@frostwide` = 1.8 m |
| Evamor: Eva as a sister | Unseen Step | while dashing: hidden and invulnerable | after a dash no more attack stacks and attack speed (`stepstacks`, `stephaste`, `steptime` are gone) | every basic hit lowers the enemy's defense | -1 defense stack a hit, up to `@openmost` = 3, `@opentime` = 4 s (each hit renews all) |
| Evamor: Mor as a sister | Follow My Arrow | every `@markevery` shots mark (`@markstacks`, `@marktime`); Eva breaks free and dashes to the marked one | nothing | every arrow lowers the enemy's attack | -1 attack stack a hit, up to `@quellmost` = 3, `@quelltime` = 4 s |
| Evamor: Mor, the wolf | Red Trail | bleed stack on hit (`@trailbleed`), life steal against a bleeding enemy (`@trailleech`) | nothing | the third bite gives more bleed | `@maulbleed` = 2 bleed stacks more |
| Evamor: Eva with the spear | Guarding Light | block chance (`@guardblock`), the dash in behind the shield with mini stun and taunt, the wide blow after every `@guardevery` hits | nothing | the wide blow lowers the attack of everybody it hits | `@sweepstacks` = -2 attack stacks, `@sweeptime` = 4 s |
| Evamor: Eva with the bow | Far Light | attack stacks always (`@farstacks`), every `@farevery` hits an arrow of light through a line, no target while another hero stands | nothing | the arrow of light mini stuns everybody it goes through | mini stun |

## Where the evade of Lielle stands

It was the first line of Like Water, which is now her Attack. Either keep it there as a last line (`[dim:...]`) or move it to Broken Trust. It is her own and not the class's (Mor's wolf has Black Fang with the same words as Gathering Tide).

## Not touched

The ranger (not in the game). Class passives (Last Ember, Steady Shield, Deep Study, Gathering Tide, Gentle Flame, Shared Breath, Black Fang, Long Aim).
