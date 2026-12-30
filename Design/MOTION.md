# Motion

Owner, 30 December 2026: "Some char motion is too simple. Lack of liviness. Please treat this as triple a or fighting gsme like tekken expect but diff view" and "research and apply new motiom for me".

## What was found

Web searches on 30 December 2026 gave little. The frame-data pages agree that an attack has three parts: start-up, active and recovery ([Capcom's Street Fighter V seminar](https://game.capcom.com/cfn/sfv/column/131432?lang=en), [anatomy of an enemy attack](https://www.gamedeveloper.com/game-platforms/anatomy-of-an-enemy-attack-in-dark-souls-3)). Arc System Works poses every key picture of Guilty Gear Xrd by hand, as a drawing of its own ([GDC 2015 talk](https://gdcvault.com/play/1022031/GuiltyGearXrd-s-Art-Style-The), not watched here; only summaries of it were seen). No source on how Tekken animates idle, follow-through or weight was found, and no game's motion was copied.

The rules below are the common craft of animation and of fighting games as the team knows it, not quotations.

## Rules for our fighters

1. **Gather.** Before a blow the body moves the other way: weight down and back, shoulders wound further. The longer and lower, the more the blow is believed.
2. **Hips first.** Hips turn before the chest, the chest before the arm.
3. **Snap.** Slow into the wind-up, a few pictures out to the hit. The moment the blow counts is the Fight lead's and is never moved.
4. **Hold the hit, but never frozen.** Hit stop, then the body carries on past the hit pose.
5. **Recover through a low middle pose,** the arms last.
6. **A hit goes through the body:** the trunk is thrown past its pose and swings back, the arms follow, and it dies out. Left and right take turns.
7. **Idle is alive:** breath, weight from foot to foot, now and then settling anew. Each hero has a rhythm of her own.
8. **Loose things lag:** hair and coat are moved by their own weight (`Sway.cs`, `Cloth.cs`), so the body has to give them something to lag behind.
9. **Our slanted camera:** what goes away from the viewer reads as a raised arm; what goes across the picture and up and down reads best. No leaning to the side while standing (owner, 29 December 2026; `straight` measures it). Small changes are lost at fight size.

## Where it is in the code

- `Liveliness.cs`: rules 1, 2, 5, 6 and 7 for every hero, on top of her key poses.
- `LinLively.cs`: Lin's blows wound up lower and further and carried through; `PosesSkills.cs` her deeper, quicker bounce; `Fighter.cs` her hit poses and run.
- The pose in which a blow counts is untouched everywhere, so reach and times are as before.

## Each one's own (`Character.cs`)

Told apart at fight size by what moves far: arms and weapons. A small sway is lost. So each hero has one large gesture every few seconds of standing, with stillness or her own rhythm between; a blow drops it before it counts. A runner's lean stays inside `RunCheck.cs`.

## Next

The basic attacks of the other heroes have their own wind-ups and follow-throughs (static constructors in their `*Moves.cs`). Left: a run that differs plainly, and judging all of it from a film in Unity.
