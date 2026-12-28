# Words for 1.25: the crushing blow, sound, one new rule per chapter

By the UI writer, 28 December 2026. Rules: `Design/REVIEW.md`, part 2, points 1, 2 and 4, with the coordinator's order. **The fight lead's final numbers count**, so every number here is a name for `Glossary.Fact`.

## The names

| What | Word | Why |
|---|---|---|
| The heavy attack | **Crushing blow** | "Heavy blow" is taken: the help uses it for every strong hit, and warriors block or fall to those all the time. This one needs a name of its own |
| Stopping it with an ultimate, and the word over the enemy | **Interrupt** | It is in the game already and means just that: somebody's move is cut off. "Break" is taken twice, by a dome that breaks and by Lielle's defense break |

The assassin's stopped dash says "Interrupt" today. It gives the word up, so that the word always means the player has done it; the help tells about the dash. (`Ranked.cs`, `Texts.Interrupted`; the constant itself stays.)

## For `Glossary.cs`

```
E("crush", "Crushing blow", "skull", Event, "A slow attack that ignores [block:block] and [evade:evade]. Any [ultimate:ultimate] that hits the enemy will [interrupt:interrupt] it."),
E("interrupt", "Interrupt", "hunt", Number, "Stop a [crush:crushing blow]. The enemy gets [stun:stun] and takes more damage."),
```

## For `help.txt`, group Actions, after Ultimate

```
## Crushing blow | skull
+ Use: giants and some warriors
+ Wait: [n:@crushevery s]
= A ring shows whom it will hit, for [n:@crushwind s].
= Takes [n:@crushpart%] of full health and [down:knock down].
= A giant's takes [n:@crushgiant%].
= [block:Block] and [evade:evade] do not help.
- Any [ultimate:ultimate] that hits the enemy.
- It then gets [stun:stun] and takes [n:+@crushmore%] damage for [n:@crushopen s].
! Keep an ultimate ready for it. AUTO does not wait for it.
```

If they are in the final rule, each gets its line: "= [barrier:Barriers] do not help either.", "= Sanctuary halves the damage." and in the block "- The hero who does it gets [n:@crushmana] [mana:mana]."

`Return to Light` hits no enemy, so it does not interrupt; "that hits the enemy" says it.

## The hint

`hint.crush = This enemy is about to strike a crushing blow. Tap {0} to interrupt it.` ({0} = name of an ultimate that is full and reaches the enemy)

- At the picture of that ultimate, the first time a crushing blow begins while such an ultimate is full. With none full it waits for the next blow.
- It takes the place of `hint.auto`: that hint led new players to stop playing just when the fight begins to need them. The word AUTO on the button is enough.
- If the first one stops the fight until the player has tapped (review, point 8), this hint stands there for as long.

## Sound, for the settings

In `screens.txt`:

| Key | Words | What it is |
|---|---|---|
| `set.sound.head` | Sound and vibration | Head of the group |
| `set.sound` | Sound | Switch, On or Off |
| `set.volume` | Volume | Slider, only while Sound is on |
| `set.vibration` | Vibration | Switch, On or Off |

No line under them: each word says all there is to say.

## One line for each chapter's new rule

Final, after the fight lead's rules (`Design/CHAPTERS.md`). On the chapter page beside the number of rounds, at most 45 letters. The "!" line of the story tells who the enemy is; this one tells what is new in the fight.

| Key | Words |
|---|---|
| `rule.1` | Only warriors, and one ultimate is full. |
| `rule.2` | New: a giant, and crushing blows. |
| `rule.3` | New: half of the enemies come from behind. |
| `rule.4` | New: the Eldest, with wider crushing blows. |
| `rule.5` | New: large waves of weaker enemies. |
| `rule.6` | New: if all your lights go out, you lose. |
| `rule.7` | New: every enemy goes for your healer. |
| `rule.7.other` | New: every enemy goes for the same hero. |
| `rule.8` | New: crushing blows feed the Lantern Eater. |

- `rule.7.other` is for a team without a healer, where they hunt the first hero who still stands, and for a team with Lielle, whom they hunt before the healer. The page chooses the line by itself (`0e443f67`), so nothing changes here on the day Lielle can be played.
- **The lights:** the ring of small flames behind the heroes (`Lanterns.cs`, chapters 6 and 8) and the golden points at the top of the screen are both called "lights" in every text, because flames are what the player sees.
- `rule.6` speaks of these lights (`HudBalance.cs`): one goes out for each enemy who walks past the heroes. They all burn again in the next round.
- `fight.passed` ("2 of 5 got past") stands under the lights and says why one goes out.
- `result.passed` ("All your lights went out.") belongs on the result page when chapter 6 was lost that way.
- `hint.pass` is a ninth hint, only for chapter 6: see `HINTS.md`.

## Built

The glossary, the help card and the playground lines stand in the game files (`claude/next-125`). The files count from now on, not the drafts above. "Interrupt" now only means the player's: the assassin's stopped dash says nothing.
