# Recruiting: the page and the draw

Owner, 29 December 2026: "Improve gâcha system, interface". The Interface lead leads the wish and builds the screens. The Fight lead builds the rules (`D:/AnimeArt/HeroGacha/work/briefs/gacha-rules.md`). No real money, ever. The owner does not approve drafts: build, check, ship, and say what to look at.

Status: plan. Nothing of it is built.

## What we take from others

Studied from guides, not by playing: Chaos Zero Nightmare (a guaranteed result after a fixed number of draws, carried on from one banner to the next), Arknights (light shows how good the result is before it is shown), Epic Seven (a count to the guaranteed hero). We take the ideas, not their pictures, sounds or scenes.

## Our own scene: a light in the quiet

The world has gone quiet, and now and then somebody awakens. A draw shows exactly that.

1. **Waiting.** The page darkens. One small light floats in the middle.
2. **Anticipation, about 1.2 s.** The light gathers. Its colour tells the rank before the result is seen: pale blue for a common one, violet for a rare one, gold for a great one. With gold the place holds its breath for a moment first.
3. **Reveal.** The light opens, and the card stands in it, large. Under it: name and title, and what was won.
4. **Ten at once.** One light with the colour of the best result, then ten small cards in two rows of five, turned one after the other. A great one stops the row and gets its own reveal.
5. **Skip** is a plain word at the upper right, always there. It goes straight to the results.

The result is drawn and saved before the scene begins, so closing the game in the middle loses nothing.

## The page

- The card of the hero who is featured large at the left, fading into the page, as on the hero page. The other heroes are small faces.
- At the right, small: the count to the guaranteed result as a thin line with a number, what a draw costs, and the buttons "one" and "ten". A free draw replaces the button "one" while it is ready.
- Three quiet words below: chances, history, shop. Each opens a panel over the page.
- Chances: every result with its rank and its exact chance, read from the rules, never typed in by hand.
- History: the last 50 draws, newest first.
- Small letters, no chevrons, finger places as in `HudSize.cs`.

## Data the screens need from the rules (proposal to the Fight lead)

```
struct Drawn { Job? hero; Reward? gives; int rank; bool fresh; int shards; bool sure; }   // rank 1 common, 2 rare, 3 great; sure: the guaranteed one
Progress.Recruit(int count, bool free) -> List<Drawn>, null when it cannot be paid or saved; saved before it returns
Progress.FreeDraw          bool, once a day
Progress.UntilSure         draws until the guaranteed result; Amounts.SureAfter: the whole count
Progress.Drawings          the last 50 with their time, newest first
Amounts.Chances            every result with its rank and its share; the shares add up to 1
Amounts.DrawCost(count)    tickets
Progress.Stars(job), StarCost(job), RaiseStar(job)     if shards raise stars
```

With all heroes unlocked no draw brings a new hero, so shards and goods have to be worth wanting.

## Who brings what

| Team | What |
|---|---|
| Fight | rules, saving, `Drawn` and the figures above, a check of the chances |
| VFX | the light: waiting, gathering, opening, in three colours; works on a page of the interface, over a picture |
| Sound | waiting, gathering, three openings by rank, turning a small card |
| Design | the place behind the draw, dark and quiet, 2048 x 944 as the other places; later small pictures of the goods |
| UI writer | every word |
