# Screen checks

Every new or changed screen is checked against this list before it is called ready. The project's own rules come first (no chevrons anywhere, small type and controls sized element by element, player words from the UI writer lead).

Picked for the owner ("chery pick ui ux skill", 30 December 2026) from [Claude-Code-Game-Studios](https://github.com/Donchitos/Claude-Code-Game-Studios) (`team-ui`, `ux-review`, the UX spec template and its UX and accessibility agents; MIT licence, copyright (c) 2026 Donchitos). Rewritten in our own words; its approvals and hand-offs are left out.

## Touch and mouse

1. A control can be hit: at least 44 x 44 on the phone, 32 x 32 with a mouse. The hit area may be larger than what is drawn, so this does not ask for bigger art.
2. Every press answers at once, seen and, where it matters, heard.
3. With a mouse, everything that can be clicked changes on hover.
4. Swipes and long presses do not clash with Android's back gesture.

## Getting in and out

5. Every way into a screen has a way back. Back and Escape do the same thing on every screen and never close the game.
6. A dialog says how it closes. Keys and focus do not reach the screen behind it.
7. Anything that spends, removes or cannot be undone asks first.
8. Long animations (draw, result, level up) can be skipped.

## What the player sees

9. Each screen has one thing to see first and one main action. The rest is smaller or behind a tab.
10. Every list and value has a look for empty, locked, selected and not enough (of what it costs). Nothing shows blank or a raw number where there is none.
11. Colour is never the only sign of a state: add a shape, an icon or a word.
12. Text reads against its ground (about 4.5 to 1; large shapes and icons 3 to 1), also over pictures.
13. Text fits its box at the longest value it can have.

## Shapes of screen

14. Looked at in Unity at the phone shape, a 16:9 window and the owner's window shape; nothing important sits under a notch or in a rounded corner.
15. A screen only shows the game's state and sends the player's choice back; it does not keep or change saved values itself.
