# The sounds of the game

Interface lead, 29 December 2026. The owner about the calculated sounds: "sound is really bad. continue to work on it". So the game gets real recordings. This is the list of what is needed. The code is ready for them: `Assets/Game/Cues.cs` holds the numbers of this list, `Assets/Game/Sound.cs` plays the files.

**State:** the first 38 sounds are cut from the free Sonniss GDC 2024 recordings (`Tools/sounds.py`, `Design/sounds.txt`) and are in the game. The owner heard the first 28 in a clip and said on 29 December 2026: "Yes, put them in". The other ten (Lielle's five, `GiantFalls`, `Defeat`, `Reward`, `LevelUp`, `Joined`) were silent in 1.26; the owner approved them on 29 December 2026 ("Sound approve . Go") and they play from 1.26.1. Which recording belongs to which moment, and what stays silent on purpose: `Design/sounds-list.md`. What the bundle does not have: real flames that rush (only one crackling stove), a punch on a body without metal, and voices for `CelestiaCall`. The rush of fire is made of steam, wind and a vortex for now. The calculated tones of before are out of the game. The switch for those ten is `Cues.TenNew` in `Assets/Game/Cues.cs`. On 30 December 2026 the menu sounds, victory and defeat were redesigned and the sounds of the game's start and of the fight's pace were added; all of these are calculated (`Tools/menu_sounds.py`), checked by measurement only, and nobody has heard them yet.

## The feeling as a whole

- Weight before brightness. A blow is a dull body with a short, soft attack; nothing whistles, rings on or crackles.
- Each hero has her own material, so that a player knows with closed eyes who is striking: **Lin** is fist, cloth and fire. **Tansy** (cues named Celestia) is bottles, brew and leaves. **Lielle** is water and a thin blade. **Evamor** is steel, a bowstring and dark air; in their true forms a wolf's throat, and wings with bells.
- The Unquiet are stone and cloth, hollow inside, and always duller than the heroes. When one falls, the stone crumbles and its small light goes out last.
- The crushing blow is the one sound that nobody may miss. It is the loudest, and nothing else sounds like it.
- Menus are quiet, dry and short, like a fingertip on wood or paper. No beeps.
- No speech, and no sound for burn and bleed.

## How to read the table

- **Seconds**: the longest a recording may be, silence cut away.
- **Level**: decibels against the loudest sound, the crushing blow that lands (0). All files are brought to the same loudness first; the game then turns them down by this number.
- **Files**: how many different recordings. The game never plays the same one twice in a row and changes the height a little each time.
- A file is called like the sound with a number: `LinPunch-1.wav`, `LinPunch-2.wav`. They lie in `Assets/Sounds/Resources/Sounds`.

## Lin

| Sound | When | How it feels | Seconds | Level | Files |
|---|---|---|---|---|---|
| `LinPunch` | her fist lands | dull and heavy, like a wrapped fist on a sandbag, with a short rush of fire behind it | 0.35 | -9 | 5 |
| `LinKick` | her kick or her flying knee lands | deeper and broader than the punch, a leg against a heavy body, cloth snapping | 0.45 | -7 | 4 |
| `LinCounter` | the great fist of fire after a block | a flame that bursts forward, a hollow roar with a soft edge | 0.7 | -5 | 3 |
| `LinLeap` | her ultimate begins and she leaps | fire draws in and climbs with her; it promises the impact and does not end by itself | 1.3 | -5 | 1 |
| `LinSlam` | she lands with the dragon | a deep blow into the ground, then a wave of fire that rolls away | 1.6 | -1 | 2 |
| `DomeRise` | the Fire Dome closes around her | a soft, quick breath of flame that shuts | 0.7 | -7 | 2 |
| `DomeHit` | the dome stops a blow or a shot | a dull knock on something round and hot | 0.3 | -10 | 4 |
| `DomeBurst` | the dome breaks and bursts | a pressure wave of fire, short and full, no glass | 1.2 | -3 | 2 |

## Tansy (cues named Celestia)

| Sound | When | How it feels | Seconds | Level | Files |
|---|---|---|---|---|---|
| `CelestiaShot` | she throws a bottle | a cork and the whoosh of the bottle | 0.35 | -15 | 4 |
| `CelestiaHit` | her bottle bursts | thin glass and a splash of the brew | 0.4 | -13 | 4 |
| `CelestiaHeal` | a remedy is poured over somebody | a pour and bubbles, leaves behind; quiet, it never stings | 1.6 | -13 | 3 |
| `CelestiaSanctuary` | Herb Screen opens | a swell of leaves with a low push under it, because it throws enemies back | 1.4 | -6 | 2 |
| `CelestiaCall` | her ultimate begins | a brew that boils up, leaves rising | 1.6 | -5 | 1 |
| `CelestiaReturn` | a fallen hero comes back | the draught is poured, leaves and bubbles, a few wooden notes | 2.2 | -4 | 1 |

## Lielle

| Sound | When | How it feels | Seconds | Level | Files |
|---|---|---|---|---|---|
| `LielleBlade` | her rapier lands | a thin, quick cut with a drop of water; no clang | 0.3 | -10 | 5 |
| `LielleDash` | she dashes through an enemy | a slim wave passing close to the ear | 0.5 | -9 | 2 |
| `LiellePierce` | the thrust into the weak point | one clean stab, then a small splash | 0.7 | -6 | 2 |
| `LielleGone` | her ultimate begins, she is gone | water closes over a stone; for a moment almost nothing | 0.6 | -6 | 1 |
| `LielleFall` | the thrust of her ultimate lands | one long, cold cut with deep water under it | 1.4 | -2 | 2 |

## Evamor

The second design (`Design/EVAMOR.md`). Eva is steel and dark air, Mor is a gut string and a cloak. The wolf is throat, teeth and hide, without any metal. The angel is the steel of a spear and a shield with bells inside it. Names in code marks are the moves of the Fight lead.

### The two sisters

| Sound | When | How it feels | Seconds | Level | Files |
|---|---|---|---|---|---|
| `EvaBlade` | Eva's two white swords land | two bright cuts so close that they are almost one; steel, no water | 0.35 | -10 | 5 |
| `EvaDash` | Eva dashes unseen (`dash`) | dark air drawn past the ear, gone before one can tell from where | 0.4 | -13 | 3 |
| `EvaParry` | Eva turns a blow away (`parry`) | one clear ring of steel on steel, the brightest moment she has | 0.7 | -6 | 2 |
| `EvaWeak` | her blow into the weak point from behind (`behind`) | a deep, single cut with a body falling after it | 0.7 | -5 | 2 |
| `EvaDoom` | Black Veil begins (`doom`) | a rush, then iron that shuts: nobody leaves this place | 1.3 | -4 | 1 |
| `MorShot` | Mor lets an arrow go | a gut string and a short breath of air | 0.35 | -15 | 4 |
| `MorHit` | her arrow lands | a dull, small knock into cloth | 0.3 | -12 | 4 |
| `MorMark` | the arrow that marks (`marked`) | the same string, lower, with one dark note that hangs over the target | 0.8 | -8 | 2 |
| `MorAway` | Mor slips away (`away`) | a cloak turned round, quick and soft | 0.45 | -13 | 2 |
| `MorVolley` | one of the three volleys (`volley1` to `volley3`) | many strings at once and a cloud of arrows leaving | 0.9 | -6 | 3 |
| `MorVeil` | the black smoke spreads after the first volley | a heavy hiss that lies down on the ground | 1.8 | -8 | 1 |
| `MorDark` | Call Her Down begins (`dark`) | a bow drawn slowly until it groans, then the string | 1.4 | -5 | 1 |

### Mor's true form: the wolf

| Sound | When | How it feels | Seconds | Level | Files |
|---|---|---|---|---|---|
| `WolfForm` | Mor becomes the wolf | a breath that turns into a growl, then the howl over a deep push | 2.8 | -2 | 1 |
| `WolfBite` | `bite` or `claw` lands | teeth and a throat, blunt and wet, no steel | 0.35 | -9 | 5 |
| `WolfMaul` | `maul` lands, the enemy goes down | a heavy body thrown on the ground, the growl on top | 0.7 | -5 | 2 |
| `WolfSmoke` | the wolf falls apart into smoke (`smoke`) | a soft hiss that is sucked away | 0.6 | -10 | 2 |
| `WolfRend` | one strike of Night Hunt (`rend`) | cloth and hide torn, very quick; each one different | 0.3 | -7 | 4 |
| `WolfHowl` | the howl (`howl`) | one clear, lonely howl; a second one answers from far away | 3 | -5 | 1 |

### Eva's true form: the angel

| Sound | When | How it feels | Seconds | Level | Files |
|---|---|---|---|---|---|
| `AngelLeap` | she takes the form and rises (`leap`) | two strokes of large wings and small bells that climb | 1.4 | -5 | 1 |
| `AngelSlam` | she comes down (`slam`) | a deep blow with a chord of bells inside it, stones afterwards | 1.8 | -1 | 2 |
| `AngelSpear` | her spear lands | a firm thrust with a short, high ring | 0.35 | -10 | 4 |
| `AngelBash` | the shield strikes (`bash`) | a broad plate of metal against a body | 0.6 | -6 | 2 |
| `AngelCone` | the wide blow in front of her (`cone`) | a long, round swing that cuts air | 0.6 | -8 | 2 |
| `AngelSwap` | she changes between spear and bow (`swap`), or becomes a sister again | feathers and glass played backwards, two bells | 1 | -10 | 1 |
| `AngelShot` | she lets an arrow of light go | a harp string and a trace of air | 0.35 | -15 | 4 |
| `AngelHit` | her arrow lands | a small, warm spark | 0.4 | -12 | 3 |
| `AngelBeam` | the arrow of light through a line (`beam`) | one straight, bright note that goes far away | 0.9 | -7 | 2 |
| `AngelRain` | a volley rains down (`rain`) | many small strings falling from high to low | 1.3 | -7 | 2 |
| `AngelHeaven` | Under Her Wings (`heaven`) | a wide, warm chord that opens like wings; calm, nothing can happen now | 3 | -3 | 1 |
| `AngelFall` | the spear from heaven lands (`spear`) | one bright cut from above, then the ground | 2 | -4 | 2 |

## All heroes

| Sound | When | How it feels | Seconds | Level | Files |
|---|---|---|---|---|---|
| `Critical` | lies on top of a critical hit | a short, hard crack with weight, not a bell | 0.4 | -8 | 3 |
| `Block` | she blocks with her arms | a dull stop, forearm on stone | 0.35 | -10 | 3 |
| `Evade` | she steps aside | cloth and air, quick | 0.35 | -13 | 4 |
| `HeroFalls` | a hero goes down | a soft body on the ground and a breath that leaves; serious, never a scream | 1.2 | -5 | 1 |

## The Unquiet

| Sound | When | How it feels | Seconds | Level | Files |
|---|---|---|---|---|---|
| `FoeHit` | their blow lands on a hero | stone on cloth, blunt | 0.35 | -12 | 5 |
| `FoeShot` | a caster throws | a cold breath out of something hollow | 0.4 | -14 | 3 |
| `FoeShotHit` | the shot lands, or comes back to them | a small, cold burst | 0.35 | -12 | 3 |
| `GiantHit` | a giant's blow lands | a boulder set down hard | 0.8 | -6 | 3 |
| `FoeFalls` | one of them falls | stones that crumble softly, and at the end a light that is put out | 1 | -9 | 4 |
| `SteelHit` | the sword or spear of a silver soldier lands on a hero | steel on cloth, bright and short | 0.35 | -11 | 4 |
| `SteelBlock` | a silver soldier stops a blow with shield or weapon | a full shield, struck | 0.4 | -10 | 3 |
| `SteelFalls` | a silver soldier goes down | armour that falls on stone and settles | 0.8 | -9 | 3 |
| `SteelSign` | their captain points the way | a blade drawn, it rings on | 0.7 | -13 | 1 |
| `GiantFalls` | a giant falls | a small rockslide, dust, then the light goes out | 2 | -3 | 1 |

## The crushing blow

| Sound | When | How it feels | Seconds | Level | Files |
|---|---|---|---|---|---|
| `CrushRise` | the weapon is raised; the blow comes after 2.6 s | something heavy that grinds upwards and grows tighter until the very end; it stops at once if an ultimate interrupts it | 2.6 | -5 | 1 |
| `CrushStopped` | an ultimate has stopped it | stone that breaks open, bright for a moment: relief | 1.2 | -2 | 2 |
| `CrushLands` | nobody stopped it | the hardest blow of the game, deep and dry, with falling stones | 1.6 | 0 | 2 |

## The end of a fight and the menus

| Sound | When | How it feels | Seconds | Level | Files |
|---|---|---|---|---|---|
| `Victory` | the fight is won | the tune of the game (A D E F sharp) climbs on harp and soft bars and settles on a warm chord of strings, a deep breath out; no fanfare | 12 | -5 | 1 |
| `Defeat` | the fight is lost | the same tune turned round, F sharp, E, D and down to B, slow and quiet, not mocking | 11 | -7 | 1 |
| `Press` | a button is pressed | a fingertip on wood | 0.1 | -11 | 3 |
| `Reward` | a gift, a letter or a mission is claimed | two small touches of wood and the last three notes of the tune going up; claimed again at once, it climbs a step higher each time | 1.2 | -10 | 2 |
| `LevelUp` | a hero has become stronger | a swell of air upwards, the tune, and one clear tone on top | 1.6 | -8 | 1 |
| `Joined` | a draw brings a new hero | air that opens upwards, the tune, two high notes and a soft low push; the festive one of the menus | 2.6 | -5 | 1 |
| `DrawWait` | recruiting: a small light floats in the dark | two far, soft bells and a breath; it may come again every 4.5 s | 4 | -17 | 2 |
| `DrawGather` | the light gathers | the tune played backwards and a rush of air, growing until the very end | 1.2 | -9 | 1 |
| `DrawCommon` | the light opens on a common result | two notes of the tune upwards, friendly, soon gone | 1.4 | -10 | 2 |
| `DrawRare` | on a rare one | the four notes of the tune, with strings under them | 2.2 | -7 | 1 |
| `DrawGreat` | on a great one, after 0.4 s of silence (`Sound.Breath`) | a deep, soft push, the whole tune climbing higher, strings that stay | 3.6 | -3 | 1 |
| `DrawCard` | one of ten small cards is turned | a flick of paper and one quiet harp note, never the same twice in a row, all notes agree | 0.4 | -14 | 5 |
| `Tap` | a card, a tab or a filter is touched; `Press` stays for real buttons | a fingernail on thin wood, softer and higher than a button | 0.07 | -13 | 3 |
| `Tick` | a number counts up, about ten times in half a second | the smallest click, on D; each one in a row is quieter and climbs a step, an octave at most | 0.04 | -15 | 4 |
| `PageOpen` | a page opens | a leaf turned upwards, no tone | 0.28 | -15 | 2 |
| `PageBack` | a page goes back | the same leaf, downwards and darker | 0.28 | -16 | 1 |
| `HeroLift` | a hero is picked up on the team page | a small swish upwards and one light harp note | 0.3 | -16 | 2 |
| `HeroSet` | the hero is set down | a wooden piece on a board and a low harp note | 0.3 | -11 | 2 |
| `NoPlace` | the hero does not go there | two dull knocks of wood, the second lower, not a buzzer | 0.22 | -13 | 1 |

## The start of the game and the pace of a fight

Sound redesign, 30 December 2026. These are tones, so that they stand clear of the music and of the blows. `Cues.Pace` says when each one is due; nothing of a fight is heard while another page covers it.

| Sound | When | How it feels | Seconds | Level | Files |
|---|---|---|---|---|---|
| `Opening` | the title appears when the game starts; once | air opens upwards and the tune is heard for the first time, unhurried | 3.2 | -8 | 1 |
| `Embark` | a battle is entered (the first round, or one begun again) | a drum, a clap of wood and two notes upwards | 1.4 | -6 | 1 |
| `Wave` | a new round begins | two knocks of wood with a note in each, upwards | 0.8 | -9 | 2 |
| `Boss` | a round with a giant begins | low strings and horn falling, a shake of 60 a second, stone; dark, the only uneasy one | 2.2 | -4 | 1 |
| `Danger` | a living hero's health becomes low; not again for 15 s | a heart that beats twice and two notes a half step down; quiet, not a siren | 0.9 | -8 | 1 |
| `LastFoe` | only one enemy is left and no more are coming; once a round | a small clear sign, two high notes upwards | 0.8 | -9 | 1 |
| `RoundWon` | a round is won and the fight goes on | two notes of the tune upwards over a low harp | 1.2 | -8 | 1 |
| `SevBlade` | a cut of Severine lands, also her cut back after a parry | thin and quick: one clean slice with a short bright edge, lighter than Eva's shears | 0.35 | -10 | 3 |
| `SevParry` | Severine turns a blow or a shot aside | one high, pure strike of a thin blade that keeps singing, clearer and higher than Eva's | 0.7 | -7 | 2 |
| `SevCut` | the drawn cut after three parries lands | a heavier cut: the blade leaves its sheath and lands in one piece | 0.8 | -5 | 1 |
| `SevStance` | her skill: she sets her stance and calls the enemies | steel set down and one calm low bell; still, not loud | 1.4 | -8 | 1 |
| `SevSheathe` | her ultimate begins: the blade goes back and she waits | a short drawn breath of steel that rises and stops | 0.7 | -7 | 1 |
| `SevSever` | the one cut along the line lands | one flat, very fast slash, then a long bright ring over a deep blow | 1.6 | -2 | 1 |
| `IsvAxe` | one of Isveig's axes lands | a short heavy chop with a chain's clink and a little frost | 0.4 | -9 | 3 |
| `IsvShards` | an enemy she chilled falls and breaks | ice that bursts and rattles down, bright but small | 0.6 | -8 | 2 |
| `IsvHaul` | her skill: both axes fly out on their chains | two heavy things whirring away, chain running behind them | 0.6 | -7 | 1 |
| `IsvHauled` | the chains pull the hooked enemies to her | chains drawn tight and dragging, rough and low | 0.7 | -9 | 1 |
| `IsvRing` | her ultimate begins: the chains start to circle | a cold wind gathering with chains in it | 0.8 | -6 | 1 |
| `IsvTurn` | each turn of the two axes around her | one broad swing through freezing air | 0.45 | -7 | 2 |
| `IsvCrash` | both axes strike the ground and everything near freezes | a deep blow, then ice cracking outward and falling | 1.8 | -1 | 1 |
| `NashStar` | a star of Nashira lands | a small dull impact with one cold glass tone falling after it | 0.5 | -10 | 3 |
| `NashCall` | she points and a star begins to fall | a thin soft whistle from above; hardly there | 0.5 | -15 | 2 |
| `NashDark` | her skill: she opens a dark star | a low hollow tone that opens, with air turning inward | 0.9 | -7 | 1 |
| `NashDraws` | the dark star drags the enemies in | a slow pull that grows: everything leans toward one point | 1.6 | -9 | 1 |
| `NashBurst` | the dark star bursts | one deep soft thud that swallows, then a few glass sparks | 1.3 | -4 | 1 |
| `NashNight` | her ultimate begins: night falls | the light goes: a slow falling chord of dark bells | 1.6 | -6 | 1 |
| `NashStarburst` | the night stars on one enemy burst | a bright, hard crack of glass with weight under it | 0.6 | -6 | 3 |
| `NashDawn` | her ultimate ends: the night is over | a last soft chord that rises and lets go | 1.6 | -5 | 1 |
| `RnhBlade` | a cut of Reinhart's long sword lands | a broad, weighty slice with a short warm ring | 0.4 | -9 | 3 |
| `RnhStand` | his skill: the shield is set on the ground and he calls the enemies | a low knock and one warm bell; firm and calm | 1.2 | -6 | 1 |
| `RnhWall` | his ultimate: the wall goes up | a deep slam, a great bell and a rising chord | 1.6 | -2 | 1 |
| `SuyBlade` | a thrust or cut of Suyin lands | very light and quick: air and a thin tick | 0.3 | -11 | 4 |
| `SuyDraw` | her skill: she drinks and sweeps | the gourd's cork and a gulp, then one wide sweep | 1 | -7 | 1 |
| `SuyCross` | her ultimate: three crossing cuts | three fast slices, each a step higher, the last with weight | 1.3 | -4 | 1 |

## How the game mixes them

- At most six sounds at once, so that each one is heard. If more are asked for, menus and light blows give way first; ultimates, falling heroes and the crushing blow never do.
- A small sound that comes again and again gets 2 dB quieter each time, 6 dB at most, and is at full strength again after a short quiet. Each one also changes its height a little.
- While one of the great sounds plays (an ultimate, a falling hero, the crushing blow), the small sounds and the surroundings step back.
- Each sound has a gap in which it cannot come again, so a crowd does not rattle.
- A limit keeps the sum of all sounds below the point where a phone distorts, at every volume.
- The files go in with one channel at 32,000 samples a second, short ones as ADPCM, long ones as Vorbis (`Assets/Editor/SoundFiles.cs` sets this by itself).
- Each finished sound is made clear by `Tools/sounds.py`: less of the muddy middle (around 320 Hz), more edge (around 3,500 Hz), and peaks are turned down softly instead of being bent.
- Every blow begins with a clear first instant (`SNAP` in `Tools/sounds.py`), made for what strikes: fist, blade, stone. Its strongest point lies within about 10 ms of the start.
- The menu sounds, victory, defeat and the sounds of the pace are calculated by `Tools/menu_sounds.py`: a fingertip on wood or paper for taps, and for what rewards one tune (A D E F sharp) on soft bars with a recorded harp, strings, horn and chime under it (CC0, see `Tools/music.py`). They have no lines in `Design/sounds.txt`.
- `Tick` and `Reward` that come again within half a second climb a step of the pentatonic each time, an octave at most (`Cues.Climb`).
- Healing uses recorded hand chimes (`play:chime:` in `Design/sounds.txt`).

## The surroundings

The owner on 29 December 2026 asked for "environment sfx". Soft loops lie under everything. `Beds` in `Assets/Game/Cues.cs` says which play where, `Assets/Game/Surroundings.cs` plays them, `Tools/surroundings.py` makes them.

| Where | What is heard |
|---|---|
| Evening | wind and leaves, birds, the fire of the braziers |
| Rain | rain on leaves, a little wind, the braziers |
| Thunder | heavy rain, wind, the braziers, and thunder after each lightning |
| Snow | a hushed wind, the braziers |
| Night | crickets and owls, a little wind, the braziers |
| Home screen and the pages behind it | the temple court: one small bird and a breeze |
| Story talk and result | the court with lanterns: a quiet hum of insects, a soft wind, lantern fire |

- A far temple bell sounds every 45 to 100 seconds, except in thunder.
- A change of place or weather fades one into the other in about two seconds.
- The surroundings follow the sound switch, stop when the game goes to the background, and have their own volume in the settings (on top of the volume of the sound).
- A loop is loaded only while it is heard.

## The music

The game's own soundtrack, Afterquiet. One tune goes through all of it: up from A to D, E and F sharp. The scores are text files in `Design/sound/music`; `Tools/music.py` plays them on recorded instruments (VSCO 2 CE and VCSL, both CC0). `Songs` in `Assets/Game/Cues.cs` says what plays where, `Assets/Game/Music.cs` plays it.

| Where | What is heard |
|---|---|
| Title, home and its pages | home theme, 1:56, D major: piano alone, then flute, violin and strings, then piano alone again. It goes on where it was left |
| Story talk, result | the same without its tune: slow piano, strings, harp |
| Fight, between the rounds | fight theme, 1:16, B minor, the quiet layer: short cellos, plucked bass, hand drum, dan tranh |
| Fight, a round at work | the full layer comes in on top: horn, violins, drums |
| Fight, the round of a giant | a piece of its own, 1:05: the tune turned over, so that it falls; heavy drums, low strings, horn |
| The fight has ended | the music goes, and the phrase of victory or defeat stands alone |

- Under a great sound the music steps back like the surroundings; in the pause it is half as loud.
- In a fight it lies about 11 dB under its file at the first volume, so that blows stay clear. By measurement only the button and a blow on the Fire Dome come close to being covered.
- It has its own volume, `Saved.Music`, first value 0.7. Its row in the settings is called "Music".

## Before a recording goes in

1. Its licence allows use in a free game without payment, and it is noted in `ASSETS.md` with its source.
2. It is cut to its length, starts without silence and ends without a click.
3. It has the same loudness as the others.
4. It has been heard on a phone in a real fight. Checks cannot judge whether a sound is good; a person has to listen.
