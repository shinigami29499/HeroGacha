# Motion team

Written by the Motion lead only (rules: "Teams" and "Write it down as you go" in WORKING.md).

- **Task:** how every body in the fight moves. Owner, 29 December 2026: "should fight lead handle both motion and fight rule?", then "Yes, start one".
- **Held by:** Claude Code session "Motion lead", branch `claude/motion-lead-0f59e7`, since 29 December 2026, 02:05, from the fight lead (`claude/celestia-staff` `67df973d`, which held merges only).
- **Status (29 December, 03:40):** the owner picked stance B, after Ali, and set the rule that every body stands straight from the front; both are built on `claude/motion-lead-0f59e7` for 1.25.1 (joins at 05:15), with Celestia's own body and the model lead's repaired shoulders `c3209ce3`. Simulator only, **nothing has run in Unity yet**; the window comes at about 04:30, after the 1.25 build. `claude/motion-lielle` still holds the older stance C: bring this branch in before its Unity turn. `Celeste.OwnBody` stays off until the coordinator has judged the film.
- **Running programs, workers:** none.
- **Next step:** the Unity turn of this branch: Lin's stance (job 4) and Celestia's own body (job 1). If staff, hands and sleeves look right in the film, `Celeste.OwnBody` goes on for 1.25.1 without asking (coordinator, 29 December 2026). 1.25.1 joins at 05:15. Then the turn of job 2 (branch `claude/motion-lielle`).

## Who owns what

- **Mine:** `Poses.cs` (with `Poser`), `PosesSkills.cs`, `Gait.cs`, `Footwork.cs`, `Runner.cs`, `Sway.cs`, `Cloth.cs`, `HealerBody.cs`, `HealerCloth.cs`, `HealerMoves.cs`, `HealerFighter.cs`, `HolyDress.cs`, `Tools/play_moves.py`, and in `Tools/sim` the files `Staff.cs`, `Sleeve.cs`, `Robe.cs`, `Draw.cs`, `Cape.cs`, `Chin.cs`, `Guard.cs`.
- **Shared, ask the fight lead first:** `Fighter.cs`, `Hero.cs`, `HeroDodge.cs`. When a blow counts, reach and numbers are the fight lead's.
- **Model lead's:** `Assets/Celeste/*`, `Assets/Lielle/*`, `Tools/make_celeste.py`, `Tools/celeste_parts.py`; settle bones, weights and exports there. Asked for (29 December): bone names, rest pose, the open hand and the origin of the bone `Staff` stay the same; agreed. Lielle's skeleton is final.
- **Design lead's:** the verdict on looks. The closed hand (`HealerBody.Closed`) has the design lead's turns from `Design/models/celestia-grip.md`; the hand in the model stays open.

## Job 1: Celestia's own body, for 1.25.1

Owner: "hand should be close like grabing the staff"; "why is celes model still haven t go in yet?"; "The physic on her sleeve and staf still bad". Off behind `Celeste.OwnBody`. The switch goes on only after the film is good.

### What is wrong (from the films of 28 December, `D:/AnimeArt/HeroGacha/work/owner-fixes-2026-12-28`)

1. **The staff is not in her fist.** Her fingers come from Lin's boxing recording, a tight fist with no room for a shaft. The staff stands in front of the knuckles; only the fingertips touch it.
2. **The check could not see that.** `Grasp` measures from a calculated point of the palm, not from the fingers. `Gap` is 0 whenever the second hand is not on the staff. The simulator's `staff` leaves out every picture in which she lies: "Defeated" counted 0 pictures.
3. **The robe swings up to her hips** when she turns round quickly (`third light, right, from the side`, pictures 38, 45, 73).
4. **The sleeves stand up like cups** on a raised arm: their rest shape turns with the forearm. Plan of the design lead: `Design/celeste/PHYSICS.md` on `claude/design-lead-3-396d51`, changes 1 to 3.

### What was done (29 December 2026)

- **Fingers** (`HealerBody.Close`): four fingers and the thumb close round the shaft, 150 degrees round it. The numbers are the design lead's (`Design/models/celestia-grip.md`).
- **Turning round** (`Pass`): the old hand brings the staff to the middle, both hold it, the new hand takes it. It leapt to the other hand in one picture before.
- **Falls** (`Floor`): she lies with the staff in her hand, along her body. It does not leap when she rolls over and no end goes into the floor.
- **Weight** (`Weigh`): a staff that is only carried stays behind when she sets off and rocks 2 degrees with her steps. Off in blows, spells and falls: no hit comes later.
- **Robe** (`HealerCloth.Drape`): it goes round with her hips, no longer with her as a whole, and is left behind by 1.1 m/s at most. The hem flew up 43 to 55 cm in turns, now 5 cm; 27 cm at most when she is thrown.
- **Sleeves** (`Hang`, the fight lead's): the wide side sinks round the arm, the hem trails and comes to rest without swinging over; on a raised arm the sleeve slides down and its wide end lies up to 30 % closer. If it still reads as a cup in the game, the model needs a second joint in each strip (model lead).
- **Soft hands** (`Soft`, the fight lead's): fist and second hand go to a new best place gently, and at once when the staff would stand before her face.
- **Hits** (`HealerFighter.Glide`): a hit wrote the common flinch into her pose for one picture and her arms jerked. She goes on from her own pose now.

What was joined: the fight lead's version is the base for sleeves, soft hands and the measures "in her body" and "too near her face"; mine for fingers, passing the staff, falls and robe. The other way of doing each thing is out of the code.

### Checks (on the joined code)

`staff`, `robe` and `sleeve` (the fight lead's): every run ok, both sides, with new falls (thrown forward, thrown up and stunned, dizzy on the floor) and new limits for `staff`: at most 5 cm in her body, at most .2 s before her face while standing. `cape`, `chin`, `guard`, `vow` ok. Game and editor code compile, `comments.py` ok.

Still WRONG, and the same in the fight lead's version without my work: `holy 0 2 mixed` "called Healer", and with `OWN=1` also "after the vow" and "lightning on Unbroken Vow"; `linc 0 3 mixed` "1 of 3 judged". `daze`: bodies thrown away lie 6 to 8 cm above the floor (run before the join only; same on `67df973d`).

What is left, by the numbers: the staff passes across her face for about .17 s in every turn, because it goes from hand to hand there; falling, up to 27 cm too near her face for about .17 s, and up to 4 cm in her body (4.6 cm for a moment in Third Light).

Not checked: anything in Unity. The simulator cannot play recordings, so stances from recordings (Idle and Victory when no enemy is left, common falls) are not judged; hair stands still in its pictures.

### Films without Unity

`draw` in `Tools/sim` puts her real model on the real game code in seconds, no Blender, no lock. How: `Tools/sim/README.md`. The films of this state, from the game camera and from the side: `D:/AnimeArt/HeroGacha/work/motion/celestia-joined-2026-12-29` (`celestia-2026-12-29` is before the join).

### Steps

- [x] Fingers, staff from hand to hand, falls, weight
- [x] Sleeves that hang, robe that stays calm in turns
- [x] Checks `staff` and `robe`
- [x] Joined with the fight lead's repair
- [x] New model file (`d80bf64b`), all checks again
- [ ] Unity turn: `build` first (new models show only then), commit the new meta files of `Assets/Lielle` and `Assets/Unquiet`, film Defeated with `wide`; a whole fight and each move close up; `live.sh healer`, `celeste` check, films of walk, run, turn, stop, every spell, being hit, launched, falling; `live.sh dress`; frame time with the new cloth on the phone build
- [ ] Films to the design lead (looks) and the coordinator; then `Celeste.OwnBody` on, or 1.26

### Open

- `Tools/play_moves.py` (films in Blender) still has the old hand, staff and cloth. Do not judge by its films; use `draw`.
- "fallen: hips 108.9 cm" was seen once in Unity by the fight lead and never explained.
- Bodies thrown away lie 6 to 8 cm above the floor (`daze`), every hero.
- Getting up she carries the staff level beside her; planting it and pulling herself up on it would look better.

## Job 2: Lielle, for 1.26

Not begun. `Teams/confirmed/lielle.md` (coordinator's branch `claude/elastic-antonelli-8d5ed8`), rules on `claude/lielle`, model `Assets/Lielle` on the design lead's branch, slashes on `claude/vfx-slash`.

From the fight lead: she borrows Lin's clips (hit1, hit2, hit9); there is no setup of her prefab like `Setup.Healer`. The slash (attack 2, blow 1) comes from below or from our side, because the water crescent passes low. Watch her knee-long hair in the dash and the teleport. `windup`, `hold` and `recover` in `LielleBeats` are when blows count: ask first.

## Job 3: Evamor, for 1.27

Plan only, not begun. `Teams/confirmed/twins.md`, same branch. Poses needed. Bow: stance, draw, loose, walk, run, skill, ultimate. Sword and shield: stance, two attacks, block, walk, run, skill, ultimate. `Poser.Bone` changes the leading hand with the side a body faces, but a weapon stays in its hand.

## Job 4: Lin's boxing stance, for 1.25.1

Owner, 29 December 2026, with a picture: "bad posture. triangle hand better. bad boxing pose." and "please go watch some miketyson, muhamed alii pose".

- **Built:** stance B, after Ali ("i would pick ally"). Tall, front hand long, rear fist beside the chin, back straight, a light bounce from foot to foot. Stance C (the triangle, `7f2d9ce1`) was built before the owner chose and is replaced.
- **In the code:** `Boxer`, `BoxerLow` and `Bounce` in `PosesSkills.cs`, with `Raised`, `RaisedLow` and the poses of her punches and low kick, which stood too deep and too bent for a tall stance; `LinReel`, `LinFold`, `Feet` and the line of "idle" in `Fighter.cs`; her place after a dodge in `HeroDodge.cs`.
- **When she holds it:** standing, stepping in the stance, between blows and after a light hit. Every punch and kick starts from it and comes back to it; in a punch the free hand stays at the chin, in a kick the front hand does and the rear arm swings back (`Design/BOXING.md`, K2).
- **The run keeps its swinging arms:** the owner decided that on 28 December ("Walk and run motion of lin shouldnt have her hand raise guard"). Steps in the stance are not that walk and keep the guard.
- **Sheet the owner chose from:** `D:/AnimeArt/HeroGacha/work/motion/lin-stance-2026-12-29/lin-stances.png`. In the game the rear fist stands further to the side than on the sheet, and she bends less.
- **The shared turn (29 December 2026, after the 1.25 build, over by 05:00):** commit `7ce6e6f4` on `claude/turn-1251` holds effects, motion and the interface, without the effect of a critical blow (`bc6ce100`, reverted there for the release lead; whoever joins critical blows later has to revert that revert). The motion lead begins with it and films `lin` and `foes` with the script below; the VFX lead then moves `unity-turn` to a newer commit on top of it and films; then the motion lead films `celestia`, runs the checks "areas,hits,dome,ball,celeste,light hit,lin,run,playground" with her own body on, then `dress` and `end`.
- **Result of the shared turn (04:02 to 04:44, main folder back on `main`, lock off):** `ca055784` on `claude/turn-1251` is named to the release lead as ready for 1.25.1. Seen in Unity: Lin's stance and blows (feet stay put, face free), the four big enemies upright, Celestia's own body, the menus with the new cards, the new fire. Lin's free fist went down under the jaw, because its flame covered her mouth beside the chin.
- **Checks in Unity (on `3adabdb7`; `ca055784` adds two effect files and was only filmed):** `hits, dome, areas, run, columns, playground, light hit` without a fault. `ball` 6 WRONG (the new dome rises in another shape than the check expects; VFX lead). `lin` (burn damage) and `celeste` (2 of 4 shots landed) once each, fine on the repeat, cause not looked into. `buttons and menus` 3 WRONG, new is only `page, toWarrior: 104 x 104` (interface lead).
- **Cost on the PC, graphics chip, mean per picture:** fight 1.41 ms with and without Celestia's own body, crowd 1.43 with and 1.41 without. Not measured on a phone.
- **Celestia's own body:** film `celestia-own-body.mp4`; the coordinator decides about `Celeste.OwnBody`. Not seen in Unity: her defeat (outside the picture). Small fault for 1.26: while both hands hold the staff, the second hand is at times 4 to 5 cm off the shaft (`celeste, staff` in Unity; the simulator's `staff` shows 0.5 cm at most).
- **All films, pictures and results of the turn:** `D:/AnimeArt/HeroGacha/work/motion/unity-2026-12-29` (`unity.sh` and `rest.sh` made them).
- **In the Unity turn:** `D:/AnimeArt/HeroGacha/work/motion/unity-2026-12-29/unity.sh` does it step by step: `begin <commit>`, `lin`, `celestia`, `foes`, `checks`, `end`. The films land beside it. The film of Celestia goes to the coordinator before `Celeste.OwnBody` is switched on.
- **Only seen in the simulator:** no Unity picture yet; hair and belt hang still there and the fists are closed by the simulator, not by the recording.

## Job 5: every body stands straight

Owner, 29 December 2026: "from the front and fro the back then stand straight don't till left or right". Rule and limits: `Teams/confirmed/game-art.md`.

- **Check:** `Tools/sim/Straight.cs`, `run.sh straight <first seed> <seeds> <team> [seconds] [loud]`; with `OWN=1` Celestia wears her own body. Before the change it found 36 faults in two fights (Lin's chest usually 26 degrees to the side while standing).
- **Changed for all:** `Guard` and `Sink` bend 2 degrees instead of 7 to 11; `Cheer`; the sway of the head while standing; the tilt while stepping sideways (`Footwork.cs`); the knight's shield stance. Celestia's own body was straight already.
- **Not covered:** the check only meets the usual enemy. Shield bearer, giant, eldest and eater were straightened by their numbers (`Unquiet.cs`) and have to be looked at in Unity.
