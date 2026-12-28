# Story mode: the chapters and their order

A plan for us. The game reads none of this file. The titles and lines the player reads are in [Teams/story.md](../../Teams/story.md), "Story mode: what the screen shows".

Owner, 28 December 2026, ordering the whole interface: "add all ui like that, except game mode current have story mode". Read as: **Story is the only game mode.**

## What is planned

Eight chapters, in this order. Every one of them already has its full text in [WORLD.md](WORLD.md), so nothing new has to be written for a chapter to be read.

| Order | Part | Chapter | From the owner's words | Its full text in `WORLD.md` |
| --- | --- | --- | --- | --- |
| 1 | The Legend | When the World Was New | "gods create the world. It was peace and beutiful" | "The world", paragraph 1 |
| 2 | The Legend | The Fall of the Gods | "a human, corupted by darkness challenge gods of creation" | paragraph 2 |
| 3 | The Legend | The Long Quiet | "the wwolrd gona quiet ever since" | paragraph 3 |
| 4 | The Awakening | The First Awakening | "first human ever awoken magic after milinet", the prophecy | paragraph 4 |
| 5 | The Awakening | A World in Chaos | "more and more ppl get power. The world fall into chaos" | paragraph 5 |
| 6 | Heroes | Lin | the owner's lines on Lin | "Heroes, the long version", Lin |
| 7 | Heroes | Lielle | the owner's lines on Lielle | Lielle |
| 8 | Heroes | Celestia | the owner's lines on Celestia | Celestia |

- The order of chapters 1 to 5 is the order the owner told them in. The break between the two parts is the owner's "Time skip".
- The heroes stand in the order the owner told them: Lin, Lielle, Celestia.
- What we filled in ourselves, each point with what changes if the owner says no: [OURS.md](OURS.md).
- **Not told yet:** what happens after chapter 8. That belongs to the owner.

## How a chapter runs

The player reads the chapter, the heroes speak, and one line says who the enemy is. Then comes the fight, and after a win they speak again and one last line leads on. The spoken words are in `Assets/Game/Resources/scenes.txt`. The three heroes speak in every scene they belong to, whoever stands in the player's team.

### How a scene plays

The heroes stand before the temple court as large figures. Lin always stands at the left and Celestia always at the right, turned towards each other. Lielle stands at the right too, a step behind Celestia, until chapter 7, where she steps in front of her on "Stay behind me" and remains there. Whoever speaks is bright and the others are dimmed; her name and her line stand at the bottom, one line at a time. A tap anywhere shows the next line, and nothing moves on by itself. A tap while a line is still appearing shows the whole of it first. "Skip" is there from the first line to the last and ends only this scene: it goes on to the fight, or to the result. The "!" line stands alone before the fight, and the ">" line alone at the end. After a lost fight nobody speaks, and a chapter that was won lets the player see its scenes again.

### The chapters

The legend is the tale Celestia tells at each court of the old road, so the page the player reads and the scene that follows belong together. The arena is always a temple court with lanterns, which is why every chapter takes place in one. No scene names an hour or a weather, because the player chooses those.

| | What happens | What the player learns | The enemy, and why they fight |
| --- | --- | --- | --- |
| 1 | Lin stops Celestia from lighting a lantern with a nest in it, and goes along "to the next one" | The world was once bright, and Celestia wants to light its way back | The Unquiet, who want to put out the light of magic |
| 2 | Celestia asks why Lin fights so far from her | The gods fell. Lin fears her own fire | They followed the first lantern, led by their first giant |
| 3 | Lielle joins, "lost", with clean shoes | The quiet was gentle, but this silence is not. Lielle was paid, and the name is Celestia | They were waiting, as if someone had shown them the way |
| 4 | At the court of the first awakening Lielle saves Celestia, and is not pleased with herself | Whoever awakens is alone. Lin was, and Celestia means to change that | **The Eldest,** the first of them, still standing where it woke. One light got away from it, and it lets no other go |
| 5 | They hold a gate so that hundreds of frightened people can flee | What the chaos looks like, and that Lielle stays although she could leave | They hunt the newly awakened |
| 6 | Lin protects the village that sent her away, with Celestia at her side | What Lin's fire did, and that she can let someone stand close | They want the old fire in the ashes of her house |
| 7 | Lielle tells Celestia that she was paid for her life, and protects her "today" | Celestia knew, and trusts her. Lielle herself does not know what she will do | They take Lielle for one of their own |
| 8 | The seven lanterns have gone dark. Celestia doubts herself, Lin gives her own fire and tells her to look up, and all eight burn | What Celestia's hope costs her. The colours of the old world begin to return | **The Lantern Eater,** which has swallowed the seven lights. They glow inside it, and it wants the last |

The Eldest and the Lantern Eater need no new rule: each is the giant that already comes in the fifth and last round. The glowing cracks in its dark body are the swallowed lights in chapter 8. A name over its health bar would be enough to make it more than one of a crowd.

Lielle's betrayal is left as a choice. She comes close to it in chapters 3, 6 and 7 and has neither done it nor given it up at the end of chapter 8, so the owner can still take her either way.
