# pages-battery (worker of the interface team)

Branch `claude/help-status`, `claude/interface-lead` and `a020c31` merged first.

**Built.** `HudRest.cs`: while a page covers the fight and nothing comes or goes, the main camera draws nothing (culling mask empty, post and anti-aliasing off) and has all back in `Show`, before the first picture of the way back. `Hud.Snap` gives it back for its one picture (weather changed behind the pause page). A still page is drawn every `target / 30` pictures (2 at 60, 3 at 90, 4 at 120, 1 at 30), full again while a finger is down and 1 s after. Letters of the round and waiting numbers are made only for another number. Help line "Stance" of the Block entry (checked against `Stance.cs`).

| Page | Camera | Stays still (then about 30 a second) | Moves (full rate) |
| --- | --- | --- | --- |
| pause | nothing | the panel, after a weather change has faded in | pages coming and going, weather fading behind it, the notification coming in |
| settings, help, news, end | nothing | the whole page | the above, help entry or news pane fading in, a list that glides |
| team | nothing | the cards in their places | a card held or gliding to its place |
| heroes, hero | nothing | the page, only if no card moves (battery saver, or no moving card) | the moving cards, the explanation coming and going |
| fight, playground | as before | never | always |

With moving cards on, the hero pages stay at the full rate: the cards are drawn 30 times a second by their own clock and I could not make sure that every second picture keeps them even.

A new movement on a page has to be added to `Moving()` in `HudRest.cs`.

**Check.** `BookCheck.cs`, `Resting` (every page: mask and interval; both back in the fight) and one line in `Yard` (playground untouched). While the checks hold 60 frames no picture is left out, so their pictures are as before.

**Not run:** Unity, so neither the check nor the look of it, and nothing on a phone: no battery figure.
