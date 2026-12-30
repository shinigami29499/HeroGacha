# Words: how texts of skills and explanations are written

The UI writer lead writes all of them (owner, 28 December 2026: a writer of its own, apart from the story writer): `Kit.cs` and `Celeste.cs` (skills), `Glossary.cs` (explained words), `help.txt`, `notes.txt`, `screens.txt` (the screens behind the saved progress), `playground.txt` (one line for each playground move), and the words on the screens. The story and the hero stories are the Story lead's. The page draws them, `WordCheck.cs` checks what they say, `BookCheck.cs` whether they fit.

## Ground rules

Learned from Chaos Zero Nightmare (cards: the number first, one effect to a line, nothing else), Arknights (terms: "Unable to ...", plus and minus signs) and Epic Seven (states: "Unaffected by ..."). The owner chose these three on 27 December 2026; the owner's own words come before them.

### What the other games do (studied 28 December 2026)

| Game | How it words things | Read from |
| --- | --- | --- |
| Chaos Zero Nightmare | A card is its effects and nothing else, the number first: damage, then what else happens. A keyword is explained once, in one sentence | Fan sites found by search only; the official pages did not open from this PC |
| Epic Seven | Whole sentences. The order is effect, chance, length. Every named state has its own one-sentence explanation. An extra effect stands apart, with its cost | Hero pages of a database site |
| Arknights | A class line holds only what every member of the class has; a branch with nothing of its own says so. Limits are said outright: "cannot", "only" | Its wiki, class and operator pages |

We take how they order and word things, never their names, text or pictures.

**For every player text:**

1. Check it against the code before writing it. What the game does not do is not written, not even as "not yet".
2. Say what a player needs to decide something: what happens, to whom, when, and what stops it. A rule that changes a fight is never left out to keep a line short.
3. A class text holds only what every hero of the class has. What one skill does stands in that skill's text.
4. **A tip is something the player can do:** tap a skill or an ultimate, AUTO, the speed, the columns under Team positions, restart the round, the weather, the camera. Heroes move and choose targets by themselves, so "step out of the circle" or "keep attacking one enemy" is no tip. With no real tip, write "Nothing special".

| Bad | Good |
| --- | --- |
| Step out of the red circle with a dash. (the player cannot move a hero) | Pick another weather in the pause menu to stop it. |
| A barrier lasts until it is used up. (it also ends with time) | A barrier lasts until used up, or until its time ends. |
| Assassins can evade. (no enemy assassin does) | (not written) |
| After that: heal. (it also comes when the dome did not break) | When the dome ends: heal. |

**Explanation** (opens on press and hold): what a word means in the whole game.

1. Only the effect, 2 to 8 words: "Unable to act." Only a word with rules of its own, like burn, gets more, four short sentences at most.
2. Never what one sees anyway: no stars, no bars, no colours.
3. Never how long, how much or how likely. Never a hero or a skill. (A rule of the word itself may hold a number: 5 stacks become 1 level.)
4. Do not explain the word with itself, and give no examples. Another explained word inside it gets its mark, so that it has its colour: "Hits here are always [crit:critical]."
5. A new word only if at least two skills could use it.

**Skill text**: what is special here.

1. One effect, one line, in the order in which it happens.
2. The number first, then what it is, then who gets it: "34 damage to enemies around the impact", "1 burn stack". No "deals", no "applies".
3. The trigger stands before it, in colour, with a colon, always in one form: "On hit:", "After a block:", "On landing:", "On break:", "Below 30% health:".
4. What goes up or down gets a sign: "+5% attack speed", "-40% damage taken".
5. Every action word has one form, the plain one, everywhere (skills, explanations, help, playground, menus, words over the heads): push back, knock down, stun, drag, launch, heal, cleanse, block, evade, deflect, burn, return, leap. Never "pushes", "pushed", "pushing" (owner, 28 December 2026). A state is that word with its time: "stun for 2.4 s". The hero is always the one who acts; where that is unclear, name who gets it: "Heal the ally in most danger". The names of things are the same plain words; Knockdown is the name, "knock down" the action. A whole sentence in the help may stay normal English, but a marked word keeps its plain form.
6. Over time, always the same way: "2 damage/sec for 6 s", "heal 5 health/sec for 4 s". Never a sum the player has to divide.
7. A chance is a number and a word: "40% evade chance".
8. Same effect, same words, in every skill, and the same as over the heads (`Texts.cs`).
9. How it looks does not belong here. If nobody misses a word, it goes.
10. Nothing false. If a rule and a text disagree, the rule counts.

Damage is the usual number, before stacks and other bonuses. Percent of health is always a part of the full health.

**Natural English** (owner, 28 December 2026): short is not clipped. A line in the help or an explanation is a sentence a person would say, with its articles and verbs. Not "Full picture: ready.", but "A bright square is ready to use." Skill texts keep their form (number, what, who), joined with "and" where two things happen. A terse working style of the one who writes, or of a tool they use, never shapes what a player reads.

## Notation

- `[stun:Stun]`: the word in its colour, with its explanation.
- `[near m=@vowwide:Enemies nearby]`: the same, and the explanation tells how far this skill reaches. Only metres, and only for `area` and `near`, because the skill text does not say them.
- `[on:After evade:]` when; `[n:12]` a number; `[dim:...]` a quiet addition. No mark inside a mark.
- `@domestun`: a number out of the rules, listed in `Glossary.Fact`. Never type a number of the rules. A new rule gets a named constant, then a line in `Fact`.
- Only in explanations: `{within $m m of|close to}`. The first part if the skill gives `m`, else the second. Without `|` it is left out. The sentence must be right both ways.

## The words

| Mark | Name | | Mark | Name |
|---|---|---|---|---|
| `stun` | Stun: unable to act | | `counter` | Counter |
| `mini` | Mini stun | | `crit` | Critical hit |
| `chill` | Chill: slower, in chill stacks | | `speed` | Attack speed |
| `burn` | Burn | | `stacks` | Stacks |
| `freeze` | Freeze: a stun in ice | | `area` | Around the impact (m) |
| `block` | Block | | `near` | Nearby, around a hero (m) |
| `evade` | Evade | | `range` | Range |
| `deflect` | Deflect: a shot goes back to its thrower | | `cc` | Crowd control: push back, knockdown, drag, launch, stun, mini stun |
| `safe` | Invulnerable: cannot be damaged | | `mana` | Mana |
| `immune` | Immune: not affected by something the skill names | | `wait` | Waiting time |
| `defup`, `defdown` | Defense up, Defense down: defense stacks | | `ultimate` | Ultimate |
| `heal` | Heal | | `passive` | Passive |
| `leech` | Life steal | | `weak` | Lowest health |
| `revive` | Revive | | `pull` | Drag, to one point |
| `atkup`, `atkdown` | Attack up, Attack down: attack stacks | | `regen` | Healing, bit by bit |
| `push` | Push back, on the feet | | `point` | Weak point: always critical |
| `barrier` | Barrier: absorbs damage | | `down` | Knockdown, to the ground |
| `nightstar` | Night star: 1 defense stack less | | `cleanse` | Removes bad states |

A skill that pushes back and knocks down says both, with their two marks (owner, 28 December 2026: not "knock away").

Immune and invulnerable are two things. Always say to what somebody is immune: "immune to stuns".

Not used: resistance (say less damage taken), dodge (evade), cannot be hurt (invulnerable), knocked out (stunned).

## Words of the screens

| Thing | Word |
|---|---|
| What the player owns | Coins, Gems, Recruit tickets, Training books, shards of a hero |
| Taking a reward or a gift | Claim, then Claimed |
| Making a hero stronger | Level up; written "Level 12", never "Lv." |
| Getting a hero with a ticket | Recruit (the page), Draw (the button) |
| Story mode | Story is the chapters; The world is the page with the story of the world. Not "Records": in a game that means best scores |
| Touching the screen | Tap; keep the finger on it: Hold; two fingers: Pinch. Never "touch" |
| The six elements | Fire, Ice, Water, Light, Dark, Spirit |
| One element against another | Strong, Weak; "Strong against ...", "Weak against ..." |
| Elements of the enemies before a fight | Enemy elements |
| Where a hero stands | Column 1, 2, 3; the page is Team positions, its button Team |
| When a change counts | "takes effect in the next round", "in the next fight" |

A button says what it does in one or two words. A line about a problem says what happened to the save and, where the player can do something, what to do.

## Attack stacks and defense stacks (from 1.26)

Owner, 29 December 2026: a skill gives stacks, each worth 10% with at most 10 of a kind, and no longer a percentage. All texts: `STACKS_WORDS.md`. Texts of 1.24 and 1.25 stay in percent.

1. Two kinds, each with a sign: "+30 defense stacks", "-15 attack stacks". No percent sign behind them, and no "gain", "apply" or "give". One of them: "+1 attack stack".
2. Who gets them stands before, or behind for an enemy: "All heroes: +30 defense stacks for 8 s", "-15 attack stacks on the enemy for 4 s".
3. The four sides have names for explanations, signs and Cleanse: Attack up, Attack down, Defense up, Defense down. They replace Weaken, Defense break, More damage and Less damage taken.
4. Every stack has its kind before it: attack, defense, burn or bleed stack. Burn and bleed stacks never have a sign. "Stacks" alone only stands in an explanation or a help entry about one kind.
5. What one stack is worth stands in the explanation, never in a skill text.
6. Percent stays for everything else: attack speed, evade, block, life steal, critical hits, health, and the defense of a class.

## Names and titles of the heroes

By the story lead, 29 December 2026 (`Design/story/WORLD.md`, "Heroes, the title", `b9254c19`). The title stands under or behind the name. In a sentence a comma stands between them: "Lin, The Lone Ember".

| Hero | Title |
| --- | --- |
| Lin | The Lone Ember |
| Celestia | The Unfading Light |
| Lielle | The Smiling Tide |
| Evamor | The Unbroken Circle |
| Eva, alone | The First Breath |
| Mor, alone | The Last Breath |

## States, for the icons

Each icon shows the name and the explanation of its word (`Glossary.Of`). How strong and how long stands in the skill text.

| State | Mark | From today |
|---|---|---|
| Bad: Stun | `stun` | dome, slam, fist, Celestia's skills, lightning |
| Bad: Burn, with its level | `burn` | Rising Flame, Ember Step, Dragon Flame, fireballs |
| Bad: Attack down, with its stacks | `atkdown` | Gentle Flame, Follow My Arrow, Guarding Light, Star Rain |
| Bad: Defense down, with its stacks | `defdown` | an interrupted crushing blow, Broken Trust, Unseen Step |
| Good: Attack up, with its stacks | `atkup` | Rising Flame, Last Ember, Dragon Blessing |
| Good: Attack speed | `speed` | Rising Flame, War Song, Dragon Blessing |
| Good: Defense up, with its stacks | `defup` | Last Ember, Dragon Wall, Sanctuary |
| Good: Life steal | `leech` | Last Ember |
| Good: Barrier, with its strength | `barrier` | Fire Dome of Lin, Return to Light, Third Light, Third Lesson |
| Good: Block | `block` | Fire Dome of knight and mage |
| Good: Invulnerable | `safe` | Unbroken Vow |
| Good: Immune | `immune` | Fire Dome and Sanctuary, to push back and knockdown; the dome also to stun; the dome of Lin to all crowd control |
| Good: Healing | `regen` | Fire Dome, Return to Light |

No icon: mini stun, push back, knockdown and drag are over at once; Gentle Flame is always on.

## Good and bad

| Bad | Good |
|---|---|
| Stands dizzy and cannot act. Stars and a white bar show it. | Unable to act. |
| Not affected by what the skill names, for example a stun. | Unaffected by the named effect. |
| Unable to act for 1.6 s. (in an explanation) | Unable to act. |
| Stacks: every hit adds one, up to 5. (one skill of Lin's) | The same effect, added up. |
| Burns for 6 s, 2 health a second. | 1 burn level: 2 damage/sec for 6 s. |
| Heals 20 health in 4 s. | Heals 5 health/sec for 4 s. |
| Enemies around the impact take 34 damage. They are stunned for 2.4 s. | 34 damage to enemies around the impact. Stuns for 2.4 s. |
| 30% less damage taken | -30% damage taken |

## A new hero

1. Name every number of the rules as a constant and add it to `Fact`.
2. Write the texts. A new word only if at least two skills could use it; otherwise a sentence in the skill.
3. Add an example with its rule to `WordCheck.examples` for its numbers.
4. Run `touch`: every text must fit its card at 20 or larger, every explanation its panel.

## Patch notes

`Assets/Game/Resources/notes.txt`, for players. Shown on the page What's new; the first two lines of a version also stand in the update notice.

**Keep apart** (from the Story lead, 29 December 2026): no patch note, news or other interface text brings the first lie (Nashira) and the tale of the gods together, or players could guess a secret of the owner's.

1. What is new and what it means in the fight. What no player notices is left out.
2. One change to a line, one to six lines, at most 120 letters.
3. The name of the hero or skill first: "Lin, Fire Dome: ...".
4. Every line works alone. No "it" or "then" that needs the line before.
5. The same words as in the skill texts: barrier, burn stack, stun, evade.
6. No words of ours (build, prefab, rework, refactor), no praise ("amazing", "epic"), nothing that is not in the version.
7. Groups, each a line of its own: `## Heroes`, `## Fight`, `## Screens`. The two most important changes come first.

| Bad | Good |
|---|---|
| If its time runs out, it spins and Lin strikes back with one strong punch | Lin, Fire Dome: a barrier that holds ends in a punch, harder the more it absorbed |

## Help book

`Assets/Game/Resources/help.txt`, for players. Format at the top of `Assets/Game/HudHelp.cs`. One page: the categories at the left, the open one with its entries; the chosen entry as a card; every explained word of the card beside it. Special cases stand below the card as small cards, and a tapped one takes its place (owner, 28 December 2026).

**Order:** how a fight goes on (Rounds), who fights (Classes, Hero numbers), what they do (Actions), how to stop a hit (Defense), how they get there (Movement), what stays on them (Status), what a hit does (Reactions), what they are doing (States). Inside a category the common and the most often met stand first. Where the playground has the thing too, the book uses its name.

**The help card** (owner, 28 December 2026: "Help ui and desc need to go learn from pro. Arknight or chaoszero nightmare or epicsevn 7", then "A" for the drawing `interface/pictures/help-from-pros.png`). We take their way of laying out and wording, never their names, pictures or text.

1. An entry reads in this order: name and sign, chips, effect, one headed block, tip.
2. Chips hold what is about use: how long, how often, how fast, who, from what. A label and a value, up to three. No such number inside a sentence, except a rate ("2 damage/sec for 6 s"). (Arknights, Epic Seven)
3. Effect: one effect to a line, the number first. No "it is" sentences, no line that only introduces another. A number comes from the code (`@name`) wherever a constant has it. (Chaos Zero Nightmare)
4. A state is a row of verbs: "Unable to move, attack, block or evade." (Arknights)
5. A word with its own meaning is coloured and underlined, and explained in one sentence beside the card. A tap on the explanation opens that entry. (all three)
6. What stops, removes or changes it stands in the headed block, not in the middle of an effect line. (Epic Seven)
7. At most eight lines on a card; one to three are usual. More is a special case on its own small card. (all three)
8. The tip is something the player does. The rules above stay: only the effect, no looks except in Poses and on the Fight screen, no card for one hero.

Every entry of a category has the same chips and the same block, in the same order; one with nothing to say reads "Nothing special". The help check fails on a missing field.

| Category | Chips | Headed block |
|---|---|---|
| Rounds | Starts, Ends | After it |
| Classes | Range, Hits first, Moves | Has |
| Hero numbers | Used for | Changed by |
| Actions | Use, Wait | Stopped by |
| Defense | Who, Chance, Side | Fails when |
| Movement | Who, Starts, Speed | Stopped by |
| Status | Lasts, Again after, From | Removed by |
| Reactions | From, How far | Stopped by |
| States | Starts, Ends | Changes |

No entries for what a player sees anyway: menus, the fight screen, poses, how a first fight goes (owner, 28 December 2026). One exception, because nothing on the screen shows them: the camera gestures, under Actions.

**Everything has help** (owner, 28 December 2026). A line `^ keys` in an entry names what it explains: `mark:Burn`, `reaction:Push`, `word:Block`, `number:Heal`, `area:Danger`, `job:Knight`, `weather:Rain`, `play:Poses`, `place:pause` (a button). `Hud.HelpGaps` lists what no entry names and `BookCheck` fails on it, so a new sign, class or button needs its line.

**Common to special:** what holds for everyone stands once, on the entry. A special case names only the difference; its chips, block and tip come from the entry where it says nothing.

**Reaction names,** the same in the book, the skill texts and on the playground: Push back, Knockdown, Drag, Launch, Mini stun, Stun; both at once: push back and knockdown. The code and `REACTIONS.md` call them Push, Slam, Pull and (for both) Throw. Drag and Launch are in the playground only.

**Rules:** the words of the skill texts, the same marks and rates. The book shows no skill texts: they stand on the hero page. What the game does not have is left out, or says "Not in the game yet". What a class without a design does is not guessed. Left out as well: formulas, how a fighter weighs targets, check limits, frame timing.
