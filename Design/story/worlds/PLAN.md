# Worlds 4 to 9: the spine and the rules

30 December 2026, after "30 chapter? that too lilter. do more. i want more". Ours throughout. Worlds 1 to 3 are chapters 1 to 30 (`../WORLDS.md`).

## Where the story stands after chapter 30

Lin, Celestia and Lielle climbed out of the Lampless. Lin gave the Lady Underneath a coal of her ember, which does not go cold, so the Lady sits still and the grey has stopped rising. Far off, the man who took down the gods felt his pain ease for the first time. Lin knows now that she is the goddess reborn and that the man she calls Teacher once loved that goddess. She says, "I'm Lin." Celestia was right all along. Lielle was called back by her name. They are looking for him: "where there's salt" (he takes two spoons).

## The six worlds

| World | Chapters | Name | Land | Boss | The turn |
| --- | --- | --- | --- | --- | --- |
| 4 | 31 to 40 | The White North | Skarne: long halls, the Gale Pass, the Valley of Sleepers | The Last Gale | With the Lady quiet, magic runs freely and the ice melts: all of Isveig's horned people begin to wake, and the clans are afraid of them. The endless gale is what is left of the storm god once the dark was drawn out of him: he has been trying for thousands of years to say he is sorry to the goddess. Lin does not pretend to be her; she listens, and the wind drops |
| 5 | 41 to 50 | The Tide Isles | Vellamar: the harbour, the bottle market, the isles, the drowned throne | Hazard, god of chaos | The bottles hum because they hold the sea god's dreams and want to go home. Hazard runs a great game on the harbour and offers Lin the man's name. She will not hear it: it is his to take back. Hazard had bet that she would, and pays up by saying where the man went: Cindral. Lielle beats him at cards by telling the plain truth, which he never expected |
| 6 | 51 to 61 (eleven) | The Kiln | Cindral: red desert, forge valley, ledger hall, the Kiln and the city of the first drafts below | The Foreman, a huge first draft who crowned himself | The Kiln door is held by a promise the man made to the demons: they stay until the world is safe, and then walk out. They say the day is due. They ask Lin whether they were made wrong. She says they are here, and that is not wrong, and keeps his promise for him |
| 7 | 62 to 71 | The Old Pact | Thornwild: pact stones, hanging villages, the Heart Oak | War | Woken beasts want the pact read again while gold and silver both want the wood's timber; War grows taller with every quarrel. He cannot be beaten by fighting him. Lin stops it by sitting down and making everybody else sit. What is left of the harvest god in the trees remembers the man, and gives Lin a seed he kept for him |
| 8 | 72 to 81 | The Spirit Realm | The pale reflection of the world: the waiting road, the ferry, the house of sleepers, Time's workshop | Dream, wearing the goddess | The goddess's memories are waiting there and would make Lin her again, with the man's family alive inside the dream. Lin chooses to stay Lin and keeps one thing only: the memory of how he laughed. Lielle sees some of the earlier lives of kindness. Death (Mor) and Time are there |
| 9 | 82 to 93 (twelve) | The Man's Road | His past, walked with Time: the first day, the loss, sea, storm, harvest, forge, stars, the coin, the casting out; then the present | What He Carries: the dark of five gods breaking out of him | Lin finds him. He cannot hold it any longer. She will not let him give it to her alone: everybody they have helped takes a little, small enough to bear. He sleeps one whole night. The day on which he ends the world or saves it has not come yet; say so. His name is never told. The chapters of the past are told as what Lin watches, gently, with no death shown |

## Heroes of each land (from `../HEROES-NEW.md`; they speak in "!" lines and in the chapter text)

4: Isveig, Hedda, Odo, Gunnar, Tova. 5: Nixie, Bram, Mio, Anka. 6: Marzan, Sefu, Rhessa and her demon Mister Halloway. 7: Wenna (and Tilde and Severine may pass through). 8: Sella, Eva and Mor. 9: anyone already met.

## Rules that may not be broken

- Lin never kills. A beaten foe flees, yields, sinks or goes to sleep. No gore, no death shown.
- **Nothing romantic between the man and Lin, ever.** He raised her as a daughter; she is a new person. His love was for the goddess, long ago.
- His name is never told, invented or hinted by letters.
- Celestia never learns that she is the first dawn. Lielle's mission is never stated. Mor never lies.
- Every hero is an adult. Nobody is sexualised. No chevron arrows anywhere.
- Our own inventions only: no names, places or characters of other works.
- How they speak: Lin is short and grave and never laughs; Celestia is bright, earnest and kind; Lielle is sweet, sly and hides her softness.
- Flowing, whole sentences in plain, beautiful words. Never clipped.

## The form (see `2-chapters.txt` and `2-scenes.txt` as the pattern)

- Chapter file: two comment lines, `@ World name`, `~> its one line` (at most 80 letters), three `# Part` headings, and for each chapter `## Title` (at most 22 letters), `= Lin|Celestia|Lielle`, `> one line` (at most 80), then three to five paragraphs, one a line, 600 to 900 letters in all.
- Scene file: `## N` (the chapter number), `[before]`, four to six lines, `[after]`, three to five lines. Spoken lines `Lin (soft): ...` for Lin, Celestia and Lielle only (moods: glad, soft, worried, sad, angry, surprised, sly; none is calm). Everybody else speaks in a `! ...` line. The last `!` line of `[before]` says who the enemy is and why they fight. `[after]` ends with one `> ...` line that leads on. No line over 72 letters.
- Check: `python -I Design/story/check_story.py --one <chapters> <scenes> <first number>` from the lead's worktree; it must end with "bad 0".
