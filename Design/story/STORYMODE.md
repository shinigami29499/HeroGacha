# Story mode: the chapters and their order

A plan for us. The game reads none of this file. The words the player reads stand in `Assets/Game/Resources/chapters.txt` (the pages) and `scenes.txt` (what is said).

**Newest, 29 December 2026** (owner): story mode follows the order of time. It begins 100 years ago, when the first human awakens; **the owner drafts that part, and nothing of it is written before the draft is here.** The night of Lin's village, 50 years ago, is a chapter in the middle. The creation of the world is no longer the beginning. It stands on the world page, and Celestia tells it on the road.

## What is planned

| Read as | Fight | Part | Chapter | When |
| --- | --- | --- | --- | --- |
| 1, 2, 3 | none | A Hundred Years Ago | Not Yet Told, three places | 100 years ago; the owner's draft |
| 4 | 1 | Fifty Years Ago | The Night of the Ember | one evening, one night, one morning |
| 5 | 2 | The Old Road | The First Lantern | today |
| 6 | 3 | The Old Road | The Lost Traveller | today |
| 7 | 4 | The Old Road | The Eldest | today |
| 8 | 5 | The Old Road | A World in Chaos | today |
| 9 | 6 | The Way Home | The Warm Sun (Lin) | today, in Lin's village |
| 10 | 7 | The Way Home | Still Water (Lielle) | today |
| 11 | 8 | The Way Home | The Golden Child (Celestia) | today, in Celestia's temple |

- **The waiting places hold nothing back.** They have a number, a title and a line, but no page, no scene and no fight. A new player begins with chapter 4. In `chapters.txt` they carry the mark `~ pending`.
- **Three is only a place holder.** If the owner's draft needs more or fewer, the places change and the numbers move along. The fights and everything a player has won count by the fight's own number, so nothing is lost.
- **When the draft is here,** read these again, because they already speak of that time: the last two paragraphs of "The world", the first paragraph of "Orisande", and the title of the part.
- What we filled in ourselves: [OURS.md](OURS.md). What does not hold yet: [HOLES.md](HOLES.md).
- **Not told yet:** what happens after chapter 11. That belongs to the owner.

## How a chapter runs

The player reads the chapter, the heroes speak, and one line says who the enemy is. Then comes the fight, and after a win they speak again and one last line leads on. Whoever stands in the player's team, the scenes stay the same. Only in the first fight there is no team: Lin stands alone.

### How a scene plays

The heroes stand in the place of the chapter as large figures, and **only those who speak in this chapter are there**. So in the night of the ember Lin stands alone. On the old road Lin always stands at the left and Celestia always at the right, turned towards each other, and in the first scene with the lantern (fight 2) Lin only comes in with her first words. Lielle stands at the right too, a step behind Celestia, until the chapter Still Water (fight 7), where she steps in front of her on "Stay behind me" and remains there. Whoever speaks is bright and the others are dimmed; her name and her line stand at the bottom, one line at a time. A tap anywhere shows the next line, and nothing moves on by itself. A tap while a line is still appearing shows the whole of it first. "Skip" is there from the first line to the last and ends only this scene: it goes on to the fight, or to the result. The lines with "!" and ">" are said by nobody, and the line stands alone. Between two spoken lines the heroes stay where they are and only their light goes out; before the first and after the last spoken line nobody is there. In the night of the ember there are several of them between the spoken lines. The last one of a scene leads into the fight or to the next chapter. After a lost fight nobody speaks, and a chapter that was won lets the player see its scenes again.

### The faces

Owner, 29 December 2026: "I think ingamr dialog. Throw in the face card better, u csn create diff emotion if needd". Whoever speaks is shown by her face card, and the face follows the line. In `scenes.txt` the mood stands behind the name: `Lin (sad): ...`. A line without a mood has the calm face, and so has every mood that is not drawn yet.

How many lines use each face:

| Mood | Lin | Celestia | Lielle |
| --- | --- | --- | --- |
| **calm** | 7 | 3 | - |
| **glad** | - | 14 | 3 |
| **soft** | 7 | 9 | 5 |
| **worried** | - | 7 | - |
| **sad** | 9 | - | 4 |
| **angry** | 8 | - | 1 |
| **surprised** | 3 | - | 4 |
| **sly** | - | - | 7 |

What a mood means for each of them:

- **Lin** never laughs. Sad: her eyes go down and she closes her mouth over it. Angry: she is about to fight, teeth or none. Soft: the smallest smile there is. Surprised: her brows go up and her guard is gone for a moment. Calm: grave.
- **Celestia** shows everything at once. Glad: she beams. Soft: tender and quite sure of the other one, which is another face than glad. Worried: her brows are drawn together, for somebody else more often than for herself.
- **Lielle** hides. **Glad is her false smile,** too sweet and too perfect. Sly: she enjoys herself, eyes half closed. The other four are the moments in which the mask slips, and they have no smile at all, or a different one. Surprised: at herself. Sad: serious, tired, for once telling the truth. Soft: a small real smile that she would deny. Angry: one line only, "Stay behind me", and the most important face she has.

### The chapters

The arena is a temple court with lanterns. No scene on the road names an hour or a weather, because the player chooses those. The night of the ember is the exception: it is a village street at night, with a fire, and it needs its own place behind Lin.

| Fight | What happens | What the player learns | The enemy, and why they fight |
| --- | --- | --- | --- |
| 1 | An ember gives Lin its whole blessing at once. Her teacher is dead, the house is gone, and she stands alone between the Unquiet and the last houses. In the morning the village is broken, and those she saved turn their backs | Where Lin comes from, and what she believes she has done. A small girl waves, and Lin does not see it | The Unquiet, who have seen the light. Her ultimate is full from the start, which is the ember's gift. **Lin fights alone here** (Fight lead, `claude/lin-alone`) |
| 2 | Fifty years later. Lin stops Celestia from lighting a lantern with a nest in it, and goes along "to the next one" | Lin does not grow older. The world was once bright. Lin fears her own fire, and Celestia feels only that it is warm | They know what the priestess came to light, and bring their first giant |
| 3 | Lielle joins, "lost", with clean shoes | The gods fell, and it was quiet, but this silence is another one. Lielle was paid, and the name is Celestia | They were waiting, as if someone had shown them the way |
| 4 | At a gate that no light has ever passed, Lielle saves Celestia, and is not pleased with herself | Whoever goes first goes alone, unless all go first | **The Eldest,** the oldest of them |
| 5 | They hold a gate so that hundreds of frightened people can flee | What the chaos looks like, and that Lielle stays although she could leave | They hunt the newly awakened |
| 6 | Lin comes back to the village and protects it, with Celestia at her side | The girl who waved is an old woman now, and has lit a lamp every night. She saw that the Unquiet broke the village, and she lives because Lin stood there alone | They want the old fire in the ashes of her house |
| 7 | Lielle tells Celestia that she was paid for her life, and protects her "today" | Celestia knew, and trusts her. Lielle herself does not know what she will do | They take Lielle for one of their own |
| 8 | The six lanterns have gone dark. Celestia doubts herself, Lin gives her own fire and tells her to look up, and all seven burn | What Celestia's hope costs her. The colours of the old world begin to return | **The Lantern Eater,** which has swallowed the six lights and wants the last |

The rules of the eight fights are the ones the game already has, in the same order (`Design/CHAPTERS.md`); the story was written to them. The Lantern Eater swallows at most six lights there, and six are gone here.

Lielle's betrayal is left as a choice. She comes close to it in the fights 3, 6 and 7 and has neither done it nor given it up at the end, so the owner can still take her either way.
