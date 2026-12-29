# The elements of the story fights, chapters 1 to 102

30 December 2026, for the table `Fights` in `Assets/Game/Elements.cs` (Fight lead's rule, `Design/ELEMENTS.md`). The order is the chapters'; chapter 1 is the first line. In a fight most enemies and the giant have the first element, every third enemy the second. **Each of the six is the first element of 17 fights.** The choice is ours and follows the foes: the Gloam take whatever the place gives them, gold is light, the silver guard is water and ice, the Kiln is fire, Skarne is ice, the sea is water, the spirit realm is spirit. Severine's light and Isveig's ice agree with the story; keep both.

```csharp
        (Element.Ice, Element.Ice),                  // 1 Gloam
        (Element.Dark, Element.Ice),                 // 2 great Gloam
        (Element.Water, Element.Dark),               // 3 Gloam at the ford
        (Element.Ice, Element.Dark),                 // 4 the Eldest
        (Element.Dark, Element.Spirit),              // 5 Gloam at the farm
        (Element.Spirit, Element.Dark),              // 6 Gloam over the town
        (Element.Light, Element.Dark),               // 7 pale robes
        (Element.Water, Element.Ice),                // 8 Bright Guard
        (Element.Fire, Element.Dark),                // 9 Gloam on the road
        (Element.Water, Element.Dark),               // 10 Gloam after the newcomer
        (Element.Spirit, Element.Ice),               // 11 Gloam under the village
        (Element.Ice, Element.Water),                // 12 Bright Guard
        (Element.Ice, Element.Dark),                 // 13 Gloam on the trail
        (Element.Water, Element.Ice),                // 14 Bright Guard
        (Element.Ice, Element.Water),                // 15 Bright Guard captain
        (Element.Ice, Element.Dark),                 // 16 palace guard
        (Element.Water, Element.Dark),               // 17 Gloam in the palace
        (Element.Water, Element.Dark),               // 18 Gloam from the lake
        (Element.Dark, Element.Spirit),              // 19 the stair
        (Element.Light, Element.Fire),               // 20 Nashira's lies
        (Element.Ice, Element.Spirit),               // 21 Gloam on the stair
        (Element.Light, Element.Fire),               // 22 the Vigil
        (Element.Water, Element.Light),              // 23 things in the black mere
        (Element.Dark, Element.Spirit),              // 24 Wickmen
        (Element.Spirit, Element.Dark),              // 25 keepers of the orchard
        (Element.Dark, Element.Ice),                 // 26 Wickmen
        (Element.Dark, Element.Light),               // 27 the dark come for Lielle
        (Element.Ice, Element.Dark),                 // 28 the Eldest
        (Element.Spirit, Element.Dark),              // 29 the hill of lamps
        (Element.Dark, Element.Spirit),              // 30 the Lady's hosts
        (Element.Light, Element.Fire),               // 31 gilt lions
        (Element.Light, Element.Dark),               // 32 pale robes
        (Element.Light, Element.Fire),               // 33 the Vigil
        (Element.Water, Element.Light),              // 34 Gloam from the well
        (Element.Light, Element.Spirit),             // 35 the Vigil
        (Element.Spirit, Element.Light),             // 36 pale robes in the vault
        (Element.Light, Element.Dark),               // 37 the Council's servants
        (Element.Light, Element.Fire),               // 38 the Vigil
        (Element.Light, Element.Dark),               // 39 the Gilded Mother
        (Element.Light, Element.Water),              // 40 the last rank
        (Element.Ice, Element.Ice),                  // 41 rime stags
        (Element.Dark, Element.Ice),                 // 42 Gloam among the sleepers
        (Element.Ice, Element.Fire),                 // 43 young hunters
        (Element.Ice, Element.Spirit),               // 44 the guard asleep
        (Element.Water, Element.Ice),                // 45 stone pilgrim of the storm
        (Element.Dark, Element.Spirit),              // 46 Wickmen
        (Element.Ice, Element.Light),                // 47 the eldest of the guard
        (Element.Dark, Element.Ice),                 // 48 great Gloam
        (Element.Ice, Element.Fire),                 // 49 the roused guard
        (Element.Water, Element.Spirit),             // 50 the Last Gale
        (Element.Water, Element.Light),              // 51 tide serpents
        (Element.Fire, Element.Water),               // 52 bottle runners
        (Element.Water, Element.Spirit),             // 53 Drowned Watch
        (Element.Water, Element.Ice),                // 54 tide serpents
        (Element.Fire, Element.Water),               // 55 captains' crews
        (Element.Spirit, Element.Fire),              // 56 Patchwork
        (Element.Water, Element.Spirit),             // 57 Drowned Watch
        (Element.Water, Element.Fire),               // 58 harbour folk
        (Element.Spirit, Element.Fire),              // 59 Hazard
        (Element.Fire, Element.Ice),                 // 60 the losers with iron
        (Element.Fire, Element.Fire),                // 61 ember foxes
        (Element.Fire, Element.Dark),                // 62 Kiln Brutes
        (Element.Dark, Element.Fire),                // 63 Bargainers
        (Element.Fire, Element.Spirit),              // 64 Cinderlings
        (Element.Dark, Element.Fire),                // 65 the collectors
        (Element.Fire, Element.Dark),                // 66 great Brute
        (Element.Spirit, Element.Fire),              // 67 Patchwork
        (Element.Fire, Element.Ice),                 // 68 the Foreman's Brutes
        (Element.Fire, Element.Dark),                // 69 the Foreman
        (Element.Fire, Element.Light),               // 70 the last Brutes
        (Element.Spirit, Element.Water),             // 71 thorn boars
        (Element.Light, Element.Ice),                // 72 guards of both kingdoms
        (Element.Spirit, Element.Fire),              // 73 woken beasts
        (Element.Fire, Element.Light),               // 74 War's quarrel
        (Element.Fire, Element.Dark),                // 75 War's soldiers
        (Element.Spirit, Element.Fire),              // 76 soldiers of no colour
        (Element.Fire, Element.Spirit),              // 77 War's men
        (Element.Light, Element.Water),              // 78 gold, silver and beasts
        (Element.Fire, Element.Dark),                // 79 War
        (Element.Light, Element.Water),              // 80 axe crews with lanterns
        (Element.Spirit, Element.Water),             // 81 the Unclaimed
        (Element.Spirit, Element.Light),             // 82 Echoes
        (Element.Spirit, Element.Water),             // 83 the Unclaimed
        (Element.Fire, Element.Spirit),              // 84 Echoes of the fire
        (Element.Water, Element.Spirit),             // 85 Echoes of the pools
        (Element.Ice, Element.Spirit),               // 86 Echoes of the shut village
        (Element.Spirit, Element.Light),             // 87 the Unclaimed
        (Element.Spirit, Element.Water),             // 88 the Unclaimed
        (Element.Light, Element.Light),              // 89 Dream's sleepers
        (Element.Light, Element.Fire),               // 90 Dream
        (Element.Spirit, Element.Dark),              // 91 Gloam in the net
        (Element.Dark, Element.Light),               // 92 the dark in his shape
        (Element.Ice, Element.Dark),                 // 93 the grey at the gate
        (Element.Water, Element.Light),              // 94 Gloam at the ford
        (Element.Dark, Element.Ice),                 // 95 great Gloam
        (Element.Dark, Element.Light),               // 96 the man himself
        (Element.Light, Element.Water),              // 97 echoes of the five gods
        (Element.Ice, Element.Light),                // 98 Gloam on the mountain
        (Element.Dark, Element.Fire),                // 99 What He Carries
        (Element.Fire, Element.Ice),                 // 100 the last knot
        (Element.Ice, Element.Dark),                 // 101 strays over the fence
        (Element.Dark, Element.Spirit),              // 102 the last Gloam
```
