# Motion team

Written by the Motion lead only (rules: "Teams", "Write it down as you go" and "One task per session" in WORKING.md). The long history up to 30 December 2026: `git show 62f84f5d:Teams/motion.md`.

## Left at the second wrap-up of 31 December: start here

1. **`claude/weapon-hand` `63139ddf` is ready to merge** (the section below). Merging it into `origin/main` was tried without committing and gave no conflict.
2. **`claude/hero-dash`, on top of it, is not ready.** Owner, 31 December: "Dash animation in is diff per hero intead of same for all".
   - Written: `Assets/Game/HeroDash.cs`, an own crouch, way and stop for Lin, Reinhart, Suyin and Tansy, used in the run to a blow, the dash and the hop; a Dash button for Reinhart and Suyin in the playground. Lielle, Severine, Isveig, Nashira and the sisters already had their own.
   - Checked: game and editor code compile. **None of the new poses has been looked at.** Lin's and Reinhart's Dash were drawn by the simulator (`Logs/dash/`, not committed) but not opened.
   - Open: `draw` stops for Suyin ("Sequence contains no matching element", `Tools/sim/Draw.cs` line 18); Tansy has no Dash button and does not run to blows, so her poses show only when she dashes or hops in a fight.
   - Next: look at the four in the simulator, then film all heroes side by side in Unity before `merge_ready`.
3. Also still waiting for merge from the morning: `claude/lin-braid-2` `5fb1121f`, `claude/tansy-idle` `a437f71b`, `claude/reinhart-guard` `18910dd9`, if the release has not taken them.

## The weapon stays in its hand (31 December, branch `claude/weapon-hand`)

Owner: "Lielle still attack from wrong hand when swaping direction".

- **Cause, Lielle:** `NightHands.Fits` knows Nashira by a hair bone, `Ribbon_lily_0_0`, and Lielle's model has it too. In the running game Lielle got Nashira's empty-handed flick in place of her thrusts, led by the front hand; facing right that is the empty one. The simulator's stand-in body has no such bone, so its checks never saw it. Now no body with a weapon becomes an empty-handed caster (`Poses.cs`).
- **Also mended:** her rush and dash lead with the sword hand both ways; Reinhart and Suyin had only the common punches, which are mirrored, and now strike with the sword hand (`SwordHand.cs`); Mor's bow and the angel's bow stay in the left hand.
- **Still changes hands:** the angel's spear and shield. Their poses are drawn once, and exchanging the arms runs the spear through her; it needs poses for the other side. Severine was right already; Isveig and Eva hold one weapon in each hand.
- **Checks:** `blade` now also turns her in the middle of blows and looks for an empty hand that leads (11 lines WRONG: Parting Smile passes the enemy by design, the rest come from the dummy jumping). A film writes WRONG when Lielle's or Severine's empty hand leads in a blow. The film word "swapped Attack 1" turns the hero mid-blow.
- **Seen in Unity:** Lielle, Attack 1 and 2, Silent Current and Parting Smile, both ways: the sword leads. Three single pictures are still flagged (Attack 1 facing right, picture 41; Parting Smile turned, 19 and 20), in the change between poses and during the dive. Reinhart, Suyin and the sisters were seen in the simulator or not at all, not in Unity.
- **Films:** `D:/AnimeArt/HeroGacha/work/motion/hand-2026-12-31/` (`turn` before, `fixed` after).
- **Next:** each hero's own dash (owner, 31 December).

## Captured Muay Thai and taekwondo for Lin (31 December 2026, branch `claude/motion-capture`)

- **Owner:** "use this motion pack as u wished. change lin motion combat to use cherry pick from muaythai and karate". The pack has no karate; taekwondo stands for it.
- **What:** eight of her blows (three of Attack 1, three of Attack 2 with `linlow` and `linside`, the two counter punches) play a sampled capture: `Tools/capture.py` writes `LinCapture.cs`, `Capture` in `LinLively.cs` fits it, `Captured` in `Fighter.cs` plays it. At the hit the striking limb is the old one (reach and moment unchanged). Includes `claude/motion-runs-136`.
- **Kept ours:** stance (a Muay Thai high guard failed `guard`), flying knee, ultimate, Fire Dome, reactions, falls (the pack has no hit reactions).
- **Checked:** compile; `guard`, `strikes`, `play`, `linc`, `light`, `chin` without WRONG; `straight` 2 and `posture` 21 as before; seen in Unity (film Attack 1 and 2, windowless, no exception).
- **Not checked:** the phone, a whole fight, critical blows and facing left by picture, braid and coat checks, the new Lin of `claude/model-sheet-3`.
- **Honest grade:** wind-ups and recoveries differ; contact poses look as before. **Next:** harder contact poses for the kicks, then reactions.
- **Pictures:** `D:/AnimeArt/HeroGacha/work/motion/capture-2026-12-31/` (old above, new below; `unity-*.png`).

## A run that differs from hero to hero (30 December 2026, branch `claude/motion-runs-136`)

- **Held by:** Claude Motion lead, from `claude/motion-lively-3` `19a86a68`. Status: delivered, waits for a release.
- **What:** `Character.cs`: every hero but Celestia (her own walk already differs) has her own stride (`Strides`: length of a double step, height of the lifted foot, width of the feet; `Runner.Tread`), lean, height, arms and weapon carry. Lin charges low on wide feet; Lielle upright, long leaps, free arm high behind; Severine low and level, small steps, katana up beside her head; Isveig bent far in, wide stamps, axes out on both sides; Nashira leans back, slow floating steps, arms spread; Eva head first, blades swept back; Mor low, bow held flat before her. Speeds, reach and timing are unchanged.
- **Check limits widened** (`RunCheck.cs`): chest up to 28 degrees ahead (Lin 20), down to 8 back, hips from .97 legs.
- **Pictures and film:** `D:/AnimeArt/HeroGacha/work/motion/runs-2026-12-30/` (simulator with the real bodies and the recorded run; `draw ... leads`).
- **Checked:** game and editor code compile; `blade`, `katana`, `axes`, `spirit`, `staff`, `skirt ... run`, `coat ... run` no worse than `19a86a68`. `posture 0 4` and `straight` crash on both, not looked into.
- **Not checked:** Unity, the phone, a whole fight, `RunCheck` (it runs only in Unity), the walk by picture.

## Each hero's basic attacks, own wind-up and follow-through (30 December 2026, branch `claude/motion-lively-3`)

- **Held by:** Claude Motion lead 4, worktree `.claude/worktrees/motion-lively-3` (from `claude/motion-lively-2`, `bf1014e1` joined), under the coordinator `orca eacae95c-6600-42bb-b00d-581118090b53`. Status: delivered.
- **What:** in each `*Moves.cs` a static constructor gives the basic blows their own wind-up (and follow-through) for Lielle, Severine, Isveig, Eva (two swords and spear), Mor, Nashira and Celestia. The pose in which a blow counts is untouched; no reach, time or number changed. `Fighter.cs`: the follow-through pose (`Blow.wide`, Lin's and the critical ones too) is reached after 40 % of the hold, not at its end.
- **Films, old and new:** `D:/AnimeArt/HeroGacha/work/motion/lively-3-2026-12-30/` (`<hero>.mp4` old left, `<hero>.png` old above). First attack only, facing right, real models.
- **Honest grade at game distance:** plain for Severine (sword high by her head, blade low after), Eva (swords wide) and Celestia's lean; visible but modest for Isveig and Lielle; small for Mor (arm flung back) and Nashira. The combo cuts a follow-through short at the end of the hold, so wind-ups carry the difference.
- **Limits found:** Lielle's thrusts cannot be drawn further back (the rapier goes through her side, `blade`); Eva's `Shears` wind-up is left shared (sword 5.9 cm into her with its own).
- **Checked (simulator):** game and editor code compile; `blade` 50 of 50, `lielle 8`, `strikes` clean; `katana`, `axes`, `spirit`, `posture`, `staff`, `straight` have as many WRONG lines as `claude/motion-lively-2`.
- **Not checked:** Unity, the phone, a whole fight, facing left by picture, attack 2 by picture, the angel and her spear by picture, critical blows by picture, `coat`; the checks were run before `bf1014e1` was joined (it changes hair and model files), after it only the build and compile.
- **Not done:** the run that differs plainly. **Next:** that run (`Character.cs`, `RunCheck.cs`), then a Unity film of these attacks.

## Each hero stands and runs in her own way (30 December 2026, branch `claude/motion-lively-2`)

- **Held by:** Claude Motion lead 3, worktree `.claude/worktrees/motion-lively-2` (from `claude/motion-lively`, with `claude/lin-look` joined), under the coordinator `orca eacae95c-6600-42bb-b00d-581118090b53`. Status: finished and stopped on 30 December 2026 (coordinator's order); Motion lead 4 has the next batch, the attack poses included.
- **Standing** (`Character.cs`): every few seconds Lin throws jabs and a cross, Lielle salutes, Severine shakes her blade clean, Isveig heaves an axe onto her shoulder, Nashira stretches, Eva twirls a blade, Mor tries the bowstring, Celestia lifts her face and hand to the light.
- **Running** (`Character.cs`): own arms, spring and height. The difference is small beside the standing one: `posture` (RunCheck) holds the lean at 1.5 to 13 degrees (Lin 19) and the hips within .10 leg lengths.
- **Lin's braid** (`Sway.cs`): the version of `claude/lin-look-2` (`ce88041f`) replaced the one made here. Its braid over the left shoulder (`0fdf39b5`, joined here) looks right in idle and Attack 2; `braid` says 16 WRONG: arms 2 to 4 cm, trunk up to 8.8 cm in attacks facing left, not visible at picture size, not mended.
- **Films, old and new:** `D:/AnimeArt/HeroGacha/work/motion/lively-2-2026-12-30/`. Stick figures (`run.sh film <file> <job> Stand,Way`); Lin's braid with her model.
- **Checked (simulator):** game and editor code compile; `coat` with the new Lin clean; `posture`, `blade`, `spirit`, `straight`, `linc`, `chk`, `katana`, `strikes` no worse than before; `staff` 1 WRONG (2 before).
- **Not checked:** Unity, the phone, a whole fight by picture, weapons in the new gestures by picture (axes, rapier, katana, bow), `axes` check, facing left by picture, Mor and Eva's true forms.
- **Next:** own key poses for the other heroes' basic attacks (`*Moves.cs`), not started. Judge the gestures in a Unity film first.

## Liveliness and new motion (30 December 2026, branch `claude/motion-lively`)

- **Held by:** Claude Motion lead, worktree `.claude/worktrees/motion-lively` (from `claude/motion-weapons`, with `claude/model-bones` `9d0cd5ce` joined), under the coordinator `orca eacae95c-6600-42bb-b00d-581118090b53`.
- **Every hero** (`Liveliness.cs`): idle breath, weight from foot to foot and a settling now and then, a rhythm of each one's own (Celestia's very small: robe and staff); blows gathered, thrown from the hips, followed through; a hit rings through the trunk, left and right in turn. Nothing of it is there when a blow counts.
- **Lin's new key poses** (`LinLively.cs`, `PosesSkills.cs`, `Fighter.cs`): deeper and quicker bounce, hands circling, blows wound up lower and carried through, bigger hit poses, run with more arm and bob. Hit poses of her blows untouched.
- **390 bones:** coat rows count by depth and a piece stretches 25 % at most (`Cloth.cs`); finer hair bends and holds as the old one did as a whole (`Sway.cs`); the face breathes and a brow stirs (`FaceRig.cs`).
- **Research:** `Design/MOTION.md`. It is thin: nothing on Tekken itself was found.
- **Checked (simulator):** old against new, no check has more WRONG; `coat` with the new Lin clean. Lines that were WRONG before still are (`daze` 19, `spirit` 5, `posture` 4, `staff` 4, `katana` 4, `night` 3, `straight` 3, `axes` 1, `blade` 1). Game and editor code compile.
- **For the owner:** `D:/AnimeArt/HeroGacha/work/motion/lively-2026-12-30/` `lin-old-new.mp4` and `lin-attacks-old-new.png` (old left or above).
- **Not checked:** Unity (face, twist bones, the look in the game), the phone, a whole fight, the other heroes by picture, facing left by picture.
- **Honest grade:** the difference shows in wind-ups, follow-through and being hit; idle and run differ only a little at fight size. Not yet "plainly different" everywhere.
- **Next:** a Unity film; bolder idle and run for Lin; then own key poses for the other heroes (`*Moves.cs`).
- **Braid over the shoulder** (`claude/lin-look` `20f03b07`, not joined here): `Sway.cs` knows a braid cut to hang in front and keeps it there; before, it went 82 to 98 % of the time behind her, through her body. `braid <lin.bin>` (new check): still up to 8.6 cm into the trunk in a few pictures of Attack 1 and 2 and of one fall, up to 4.3 cm into an arm (the old braid: 4.4). The old braid moves as before. Not seen by picture or in Unity.
- **Shared files touched:** `Fighter.cs` (one call `Lively`, Lin's two hit poses, her run), `HealerFighter.cs` (the same call). Fight lead's, no rule changed.

## Weapons and the rapier guard (30 December 2026, branch `claude/motion-weapons`)

- **Held by:** Claude Motion lead, `orca c887e0b5-bc56-4ba3-b6c7-2128ac1c0717`, worktree `.claude/worktrees/motion-weapons` (main and `claude/lin-sleeve` joined), under the coordinator `orca eacae95c-6600-42bb-b00d-581118090b53`.
- **Cause:** the fight stands Eva and the angel .84 m from the enemy (their blows measure the distance of a fist), so the hand arrived and the blade went far past. Lielle's skills came to 1.15 m. In whole fights the same happens to Lielle and Severine when an enemy crowds them.
- **Mend (no reach, moment or number changed):** `Armslength` (`BladeFighter.cs`): the closer the enemy, the more the elbow is bent and the hips held back. Severine's cut back is out of the parry one picture sooner (her point reached .3 m, now 1.2 m).
- **Guard:** Lielle stands in a fencer's guard: deeper, wider, the sword arm out, the point at the throat, the free hand raised behind.
- **Checked (simulator):** `strikes` (new): fists now short of the enemy for all sword heroes; in fights the middle distance from Eva's fist to the enemy's middle is .74 m, was .50. `blade` 50 of 50 (also `CRIT=1`), `spirit` 154 of 154, `lielle 8` clean, `skirt lielle` 16 of 16, `katana` 45 of 48 (as before), `play` clean. `straight` (Nashira) and `posture` have WRONG lines in code this batch does not touch; not compared with `main` today. Game and editor code compile.
- **Pictures:** `D:/AnimeArt/HeroGacha/work/motion/weapons-2026-12-30/before-after.png`.
- **Not checked:** Unity, the phone, a film in motion, Severine and the angel by picture.
- **Bones:** names and drivers agreed with the Model lead (they write the twist and helper part of `Joints.cs` and `FaceRig.cs`; Motion keeps `Sway.cs`, `Cloth.cs`, poses). When Lin's model with more bones is in: retune `Cloth.cs` (rows 1 to 3 pushed by index, stiffness per piece) and `Sway.cs`.

### Handed over by the Model lead, not begun: cloth and hair for Lin's new bones

- **Model:** `claude/model-bones` `9d0cd5ce` (merge it first). Coat `Cloth_Skirt_0..7_0..9` (10 rows, was 4). Braid `Hair_tail_0..15` (was 0..7). Loose strands longer; new `Hair_lock_side{L,R}`, `Hair_lock_nape0..3`, `Hair_lock_temple{L,R}{0,1}`, `Ribbon_tassel`.
- **To do:** tune `Cloth.cs` and `Sway.cs` (sender: `orca dc51d612-7373-458c-b1a5-0497f605008f`). The kick push near `Cloth.cs` line 233 takes rows 1 to 3 by number, and stiffness works per piece, so with 10 rows it pushes high and hangs soft. No simulator check has run with these chains: run `coat who=lin` first.

### Next batch: liveliness (owner, 30 December: "Some char motion is too simple ... treat this as triple a or fighting game like tekken"), not begun

1. Idle of every hero: a breath and weight shift of her own (now two near-equal poses, `Resting` and `Sunken`), the blade or hands never quite still, the head following.
2. Attacks: more wind-up in hips and shoulders, a follow-through pose (`Blow.wide`) for every weapon blow that has none, a recovery through a middle pose.
3. Walk and run of heroes that borrow the common ones; hit reactions that differ by side and height.
4. Judge all heroes from films in Unity first, then mend the flattest.

## Owner, 30 December 2026, said in the Model lead chat (the coordinator session had ended, so it is written here)

- Verbatim: "Some char motion is too simple. Lack of liviness. Please treat this as triple a or fighting gsme like tekken expect but diff view". No characters named: judge all of them. Not begun; no motion was changed on `claude/lin-sleeve`.

## Lielle on her new body, the angel's wings (30 December, branch `claude/motion-lielle`)

- **Held by:** Claude Motion lead, worktree `motion-lielle`, under the coordinator `7f390958-ba90-45a5-b8f7-7ea4dad754b5`. Holds Lin's cloth and `claude/model-twins-lielle` (`75df99de`).
- **Result: merge_ready.** Lielle's moves fit the 5.5-head body; checked in the simulator only, at `BUILD=2`.
- **Blade:** 4 of 50 were WRONG on the new sizes (5.1 cm into her in one picture, limit 5; one 70 degree turn in a throw). Mended in `RapierHand.cs`: a long way round goes a little further outside her. Now 50 of 50, also with `CRIT=1` and at the old sizes. Severine shares it: `katana` 45 of 48, was 44.
- **Skirt:** 18 of 18 ok, fewer leg corners outside than on the old body. **Hair:** drawn pictures of stance, run, attack 1, knocked down beside the old body: nothing worse.
- **Angel's wings:** `FormBody.cs` now beats them slowly (still when she falls). Compiles; **never seen**: needs `Setup.TrueForms` and a Unity turn, as the model itself does. Its numbers (`Beat`, `Opens`, `Follows`) are guesses to judge there.
- **Not checked:** Unity, the phone, a whole fight. `lielle 8` has 1 WRONG ("enemy brought down by a hit"), the same before this change: a rule line, for the Fight lead.

## Lin's cloth (owner, 30 December: "Lin model now need better cloth physic.")

- **Held by:** Claude Motion lead, branch `claude/motion-lin-cloth` (worktree of the same name), since 30 December, under the coordinator `7f390958-ba90-45a5-b8f7-7ea4dad754b5`.
- **Faults found** (simulator, battle camera): the braid whipped, kinked and flipped up over her head in every quick move; the coat hardly moved by itself, hung like a stiff bag in the run and did not swing on.
- **Changed, for her body only** (`a3cc9ce9` and one later commit): the braid (`Hair_tail_0` with eight pieces or more, `Sway.cs`) is heavier, takes less wind and goes with most of every move of her head. The coat (an open skirt of eight chains, `Cloth.cs`) holds its cut less, so its weight shows, and the air takes it back while she goes. No other body matches either rule.
- **Checked:** game and editor code compile; `coat who=lin` clean in every run. The fastest hem points (25 to 70 m/s in attacks, where her pose is mirrored) are as before.
- **Seen in Unity** (battle camera, both ways): stance, run, attack 1 and 2, Dragon Flame, launch, slam, defeat; no exception. Run, attack 2 and defeat were looked at picture by picture on sheets (facing right); the other scenes were not looked through.
- **Films** in `D:/AnimeArt/HeroGacha/work/motion/lin-cloth-2026-12-30`: `lin-cloth-before-after-sim.mp4` (side by side, simulator), `lin-cloth-before-unity.mp4` (the game before, other scenes partly), `lin-cloth-after-unity.mp4`.
- **A trap:** a fresh worktree has no `Assets/Moves`; make the folder and copy the files before a Unity turn, or she is built without her moves.
- **Not seen:** the phone, the frame rate, a whole fight with her in the team.
- **Bones:** no change needed from the Model lead.

## Now

- **Task:** how every body in the fight moves. Owner, 29 December 2026: "should fight lead handle both motion and fight rule?", then "Yes, start one".
- **Held by:** Claude Motion lead, session of worktree `vigilant-pascal-ef5c18` (branch `claude/vigilant-pascal-ef5c18`), since 30 December 2026, from the Claude Motion lead on `claude/cool-goldwasser-ec5584` (`63fe7585`), under the coordinator `local_1269bfa5-8fc0-4a4b-aac2-a014d2d3417f`.
- **Status:** Isveig, Severine and Nashira READY, all three seen in Unity (30 December). `main` with 1.32 and Fight (`fb761b2c` and one later commit) are joined here (`68e45359`). That last merge was checked outside Unity only.
- **Her body:** only the covered one may ship: `git rev-parse --short HEAD:Assets/Isveig/Hero.fbx` must say `481da3f2`. `ac1d85f8` and `a380dd04` are the open shirt: never take `Assets/Isveig` from an older commit.
- **Checked on the merge, outside Unity:** `axes` 50 of 50 (6 of 6 critical), hip cloth 34 of 34, `frost 8`, old saves. `blade`, `spirit`, `daze`, `guard`, `staff`, `play`, `straight`, `light`, `posture`, `held` and `lielle` have as many WRONG as `main`.
- **Unity with the covered body** (battle camera, both ways or one): stance, run, dash, attack 1 and 2, haul, ultimate, push, stun, heavy hit, falls, defeat, victory and the figure of the hero page are good; no exception. Not seen: the light hit (no enemy comes in that film scene), the shards of Shatter, a whole fight with her in the team, the phone, the frame rate.
- **A film run by itself:** `python -I .claude/scripts/heavy.py "<who>" --need 8 -- bash Logs/turn/whole.sh` (copy in `D:/AnimeArt/HeroGacha/work/motion`): starts Unity, runs `build`, films, stops when memory gets low, closes Unity. Cyan patches in the first pictures of a scene are the editor compiling a shader, not a fault: they come only the first time an effect is shown.
- **Severine: READY.** Bodies must be `b23a66dd` (hers) and `481da3f2` (Isveig). Both switches, `Hero.FrostBody` and `Hero.KnightBody`, are on here, agreed with the Fight lead: with them both heroes are playable. Film for the owner: `D:/AnimeArt/HeroGacha/work/motion/severine-2026-12-30/severine-in-game.mp4` (87 s, 29 scenes). Details below.
- **Nashira: READY.** Body must be `4456f637`. `Amounts.Nashira` is still off: it is the Fight lead's switch and can follow now; 1.32 offers no new hero before she has card pictures. Film for the owner: `D:/AnimeArt/HeroGacha/work/motion/nashira-2026-12-30/nashira-in-game.mp4` (64 s, 24 scenes). Details below.
- **Next:** nothing is open here. The next order comes from the coordinator; what was found for others stands in the parts of the three heroes.

## This batch (for the release after 1.30)

Owner: "K expect better model , better form as well", and "i think ur model and motion of the unquiet is very good. So i will let u decide the motion from now on. after model confirm please redesign current motion (all) as u see fit. no limit". Lin first: how she stands, runs, strikes and falls at fight size. Celestia and Evamor wait for their new bodies.

**Done, checked offline only. Nothing of it has been seen in Unity** (30 December: the Release lead held the slot and 3.4 GB of RAM was free, 6 are needed).

- **Lin stands** in an open triangle: feet .35 and -.33 apart, the back knee turned out, the chest open to us (`Boxer`, `BoxerLow`). **Runs** with a little more lean.
- **Lin strikes**: hooks and jab wind up further from the hips and drift on after the hit (`Poses.Past`); reach is the same within .003. The critical back hook sweeps down across her: away from us it looked like a raised arm. In the side kick the free fist is off her face.
- **Lin is hit**: her own two hit poses are bigger, and the light flinch of every body is 14 degrees in place of 9 (`Jolt`).
- **Falls, every body**: lying bodies touch the floor (6.6 to 8.6 cm above it before), legs closer together, the arms of the dead beside the body. Celestia keeps the back leg lower (`Tumble.Gown`): a raised knee lifted her hem.
- **Lielle is hit**: poses of her own in place of the unarmed ones (`Struck`, `Folded`, `Totters` in `LielleMoves.cs`); the blade stays in front of her. To see them: `draw ... "staggered,struck low" who=lielle`.
- Knight and Mage lean less in their guard.

For the owner: `D:\AnimeArt\HeroGacha\work\motion\lin-form-2026-12-30\lin-before-after.mp4` (42 s, simulator, before and after side by side). The stance, the lying body and the hit show the difference most; run and punches changed only a little.

**Still WRONG in the checks, all of it also before this batch:** `daze`, hero knocked away and stunned, 2.6 cm off the floor (limit .5, was 8.6); `CRIT=1 straight 0 2 mixed`, Lielle's victory pose (69 pictures); `robe`, Celestia "Defeated", hem 35 cm; `sleeve`, 3 lines; `lielle 8`, her skill from 12 places works in 10 (a rule line, for the Fight lead).

**Checked at the sizes of build 2 as well** (`BUILD=2`, team `lin`): guard, straight, posture, linc, light, dodge, chin, play, held and blow are clean. `daze` is WRONG there: the hips move up to 16.5 cm in a picture when a stunned body lies down (the same before this batch) and, in some runs, the enemy lies 1.1 to 1.4 cm off the floor (8.4 before).

**Seen in Unity on 30 December, with the new Lin (`8a2f596a`): READY.** Filmed from the battle camera in the playground, both ways. Lin: stance, run at 5 m/s, both attacks with the kicks, flying knee, stagger, push, heavy hit, thrown, knocked down, defeat and victory; Lielle: stance, attack 1, stagger, heavy hit, knocked down; Celestia: knocked down, thrown. All of it reads at fight size, and nothing had to be mended. For the Model lead: brows and amber eyes stand clear of the fringe, she blinks, the temple locks hang and swing on their own, the coat lies over the raised leg in the kicks, Lielle's rapier sits in the hand. A cyan block shows for one picture where the editor compiles an effect for the first time; it is not in a build. Not seen: a whole fight, the phone, and the frame rate. Film: `D:/AnimeArt/HeroGacha/work/motion/lin-form-2026-12-30/new-lin-in-game.mp4` (45 s).

`main` with 1.30 is merged; 1.30 had taken the changes of `claude/motion-lin` out (`1911e875`), `09489c76` brings them back, so whoever merges this branch gets them with a plain merge. The film tool can press the reactions of the common board again (`FilmCheck.cs`; "Stun", "Push", "Heavy hit", "Slam" and "Throw" had moved there).

**A Unity turn in this worktree** (scripts also in `D:/AnimeArt/HeroGacha/work/motion`; the path of the worktree stands inside them and has to be changed for another one): pictures filled in with `git lfs checkout`, `Library` and the borrowed folders copied from the main folder (all ignored by Git). `Logs/turn/turn.sh begin` (in the background), then `Logs/turn/live.sh build` (a new editor opens an empty scene; without it a film hangs), `glass wide`, `turn.sh film <name> <scenes>`, `turn.sh end`. A film run empties `Logs/film`. Afterwards put back the tracked files that Unity rewrote (scene, `.meta`, project settings). Later: Lielle's longer stillness before the thrust with the Fight lead.

**Severine, the tank with the katana: READY.** All of her moves are her own.

- **Moves** (`SeverineMoves.cs`, joined in `BladeFighter.cs`): stance, walk, run, dash, attack 1 and 2, parry, cut back, Come Closer, the drawn cut of Third Lesson, Clean Cut (blade home, stillness, one cut), stagger, blow into the belly, stun, guard, falls, victory (blade home, one look to us).
- **Hand** (`RapierHand.cs`, shared with Lielle): second fist on the grip, left hand on the scabbard, the blade slides in and out of it. New weights in the pose: `both`, `hold`, `sheath`. The left hand lets go for a moment where a wide cut takes the grip out of its reach.
- **What hangs** (`Dangle.cs`): cross at the end of the katana, strap at the thigh. The hip cloth is in `Cloth.cs`.
- **Checks:** `katana` (new) 44 of 48, critical blows 6 of 6; `coat ... who=severine` 26 of 26. The four WRONG are one to three pictures in quick moves: two throws, the turn into the run, the draw of Clean Cut to the left. Nothing of it shows in the film.
- **Seen in Unity** from the battle camera, both ways: every move above but the walk and the blow into the belly. No exception. Not seen: a whole fight with her in the team, the phone, the frame rate.
- **For others:** her blows wear Lin's fire, and Clean Cut has only a small ring (VFX). In the warm beam of light on the court her black clothes look brown, in the shade they are black (Model or VFX, a matter of taste). The buttons of the playground show the fire picture for all her skills (Interface).

**Isveig, the frost warrior: READY.** All of her moves are hers now, none is a recording of the common body (the last seconds of a defeat are the common fall with her own axes and tail).

- **Moves** (`IsveigMoves.cs`, joined in `FrostFighter.cs`): stance (one axe ahead, one low behind, face free), run, walk, dash both ways, leap, attack 1 and 2 (in attack 2 the third blow flies out on its chain), `haul`, the ultimate (both axes round her on their chains, then the leap and both down), stagger, blow into the belly, stun, shield, falls, victory (one axe raised).
- **Axes** (`AxeHands.cs`): the pose says where each head points (`Pose.leadAxe`, `rearAxe`). Wrist and fist turn within limits, the edge goes ahead of the swing, an axe gives way to her own body, stays off the floor and lies flat when she lies. `Fly` sends it out on its chain.
- **Tail, short chains, crystal** (`Dangle.cs`): the tail is a counterweight, reaches away from the enemy, carries its end up, stays off her legs and lies when she lies.
- **Long chains** (`ChainLinks.cs`, only in Unity): laid from `Link.fbx` from the fist to the short chain, one mesh for both. The links are about 1.5 times as large as on her belt, so that they are seen from the battle camera. The axis of the file does not matter, the code takes the longest side.
- **Setup:** `Game / Build Isveig` or `live.sh isveig`; `Setup.Build` does it too. `Arena.Of` loads her for `Job.Frost`, the hero page shows her with her axes (`Exhibit.cs`), films take the word `isveig` (`film isveig,Attack 1`). `Amounts.Frost` stays false, the player is not offered her yet: that is for the Fight lead.
- **Checks:** `axes` (new, `Tools/sim/README.md`) 50 of 50 clean, also with `CRIT=1`; hip cloth with her own moves clean in 30 of 30; `frost 8` clean. Against the state before (`63fe7585`, `BUILD=2`) `blade`, `spirit`, `staff`, `guard`, `light`, `held`, `straight`, `posture`, `daze` and `lielle` have not one WRONG more. `CRIT=1 frost 4` has one WRONG (haul drags 5 of 8); the same line with the same numbers stands before this work, for the Fight lead.
- **Seen in Unity**, battle camera, facing right and left: stance, run, dash, both attacks, haul, shatter, ultimate, heavy hit, push, stun, knocked down, thrown, launched, defeat, victory, figure of the hero page. Not seen: the light hit (the film scene "Light hit" brings no enemy to her; clean in the simulator), a whole fight with her in the team, the phone, the frame rate.
- **Changed in files of the Fight lead**, small and only for a body with axes: `Fighter.cs` (`poser.Holds`, the hook `Hurls`, `Axes.Keep` at the end of `LateUpdate`), `HeroCounter.cs`, `HeroDodge.cs`, `HeroRush.cs`, `Arena.cs`, `FilmCheck.cs`. `Daze.cs`: the four falling poses say where axes point; bodies without axes ignore it.
- **For the VFX lead:** her blows still wear Lin's fire and red trails, and the fire starts at the hand. A slash should start at `Frame.Axes.Top(left)`, the middle of the head of the axe; on the chain it is the same call. Ring and crash of the ultimate are Lin's colours too.
- **Film:** `D:/AnimeArt/HeroGacha/work/motion/isveig-2026-12-30/isveig-in-game.mp4` (76 s, 24 scenes with their names, covered body; the older film is replaced). The effects in it are still Lin's, and the skill pictures in the playground are placeholders.
- **For the Release lead:** `Assets/Game/WindowsUpdate.cs` has no `.meta` in Git; every editor makes a new one. It should be committed once.

**Merging the silver soldiers:** only from `claude/bright-guard` (`b5c8c886`, Soldiers lead, 30 December: "please join only that one"). `claude/jolly-cray-ff390a` is parked and never delivered; it holds Isveig's open shirt. `bright-guard` has nothing in `Assets/Isveig`. Tried without changing anything, five files clash: `Fighter.cs`, `Poses.cs`, `Stacks.cs`, `FilmCheck.cs` and `sim.csproj`.
- `Setup.cs` joins by itself. With the soldiers' READY the weapon bone is made on the finished fighter: `Held_(go)` after `Body(...)`, no longer `Held_(body)` before it. Take their version of `Setup.Unquiet`.
- `Fighter.cs`: in the "win" line and after `poser.Apply` use `poser.Holds`, add the branch `Gathering`, take `ShieldUp`, keep `Upright` and `Hurls`/`Axes.Keep`, add `poser.Pole?.Keep()`.
- `Poses.cs`: keep `Axes` and `Pole`; `Holds` gets `|| Pole != null` (a soldier who wins then stands `Upright` too: look at it); lay both at the end of `Apply`.
- `Stacks.cs`: `Riposte` replaced `DragonWall` (`2c634bb4`), so keep `Riposte` and add theirs.
- `FilmCheck.cs` and `sim.csproj`: both sets of words and files.

**Merging the Fight lead's newer branch** (`78c69aba`, `claude/lucid-chatelet-20cec9`; `claude/twelve-chapters` holds the same): tried without changing anything.
- `Assets/Isveig/Hero.fbx`: they took the open shirt out (`7af30f5b`), so Git asks: keep the file from here.
- `Setup.cs`, `Live.cs`, `Arena.cs`, `FilmCheck.cs`: both build Isveig; keep `Frost()` with `Fetter` from here, next to their Severine and Nashira. Their switch `Hero.FrostBody` (off, "she borrows Lin's") goes, or is set to true.
- `Game.cs`, `Main.cs`, `sim.csproj` in `Tools/sim`: both sets of lines.

**Next task, for a fresh Motion session: Severine, the tank who parries with a katana** (`Teams/confirmed/katana-tank.md`). First body, face not accepted yet, bones final: `D:/AnimeArt/HeroGacha/work/katana-tank/build5/severine/out`; `severine.bin` lies with the other simulator bodies, `BUILD=2`. Her torn cloth passes the coat check, 24 of 24; one thing to watch: facing left she stands with the hem at 8 m/s in Lin's stance, so look at it in her own. `Charm_0..3` at the end of the handle is stiff until we write code. `Thigh_ribbon_0..2` is moved by `Sway.cs`, which takes it for short hair because of its name; look whether that is good enough. `Katana` and `Scabbard` have the same curve, so she can draw and sheathe. From the Model lead: keep her chin up, or the peak of the cap hides her eyes, and keep the upright blade out of her face.

**Nashira, the mage with empty hands: READY.** All of her moves are her own.

- **Moves** (`NashiraMoves.cs`, joined in `NightFighter.cs`): stance with one finger raised beside her cheek, walk, run, attack 1 (the finger to the sky, then onto the place), attack 2 (one flat sweep), Dark Star (both hands close round a ball), Nightfall (the arm straight up, a flick for each burst, then the hand closes), stagger, blow into the belly, stun, guard, step aside, shove by hand, falls, victory (a yawn behind her hand, then the finger).
- **Hands** (`NightHands.cs`): a pose says where the fingers of each hand point, where the palm looks and whether only the first finger is stretched (`leadFingers`, `leadPalm`, `leadOne`, the same for `rear`). `Aim` holds the finger on a place in the world, `brow` and `yawn` bring a hand to her face. Only on her own body, known by the bone `Ribbon_lily_0_0` (`Hero.Conjures`).
- **Shared files changed:** `Fighter.cs` (hooks `Chin` and `Freely`, the call `Night?.Keep()`) and `Daze.cs` (`Reels_`), without effect for everybody else.
- **Her gesture remembers itself:** `star`, `burst`, `bursts` and `draws` overwrite `Act`, so `NightFighter.cs` keeps what her hand is doing. The finger rises already in the wind-up of the common shot; .69 s until the star lands.
- **Checks:** `night` (new, `Tools/sim/Nashira.cs`) 52 runs, 2 WRONG, both the same picture: she runs away to the left after attack 2 and the forearm is turned 109 degrees. The finger is 1.3 to 2.1 degrees off the place when the star lands. `coat who=nashira`: only the run is WRONG on her feet (skirt 2.8 to 3.1 cm in a leg, 2 allowed); in the falls 8 lines (skirt up to 3.7 cm in a leg, a sleeve up to 6.7 cm in the trunk).
- **`coat` measures differently since then:** sleeves against forearm and trunk, a skirt against 8.5 cm thighs and 6.5 cm shins as `Cloth.cs` has them (10.5 cm before), limit 2.05 cm (2.0 before). With the old measure Nashira has 16 WRONG in nine moves in place of 3 and Lielle 9 in place of 4. Older numbers cannot be compared.
- **Seen in Unity,** battle camera, both ways: stance, run, both attacks, Dark Star, Nightfall, push, heavy hit, throw, stun, defeat, victory; no exception. **Not seen:** walk, guard, step aside, shove by hand, the dash (nothing in the playground makes her do it), the gallery and the team screen, Nightfall with many enemies, a whole fight, the phone, the frame rate.
- **Small things left:** when she turns away right after an attack the pointing hand changes sides during the turn; walk and run use the common stride, the plan wanted smaller steps; in the run the hem crumples over the raised knee for a moment.
- **Film from the left:** the post of a hero who fights from afar lay at 7.4 m, outside the court (6 m), and she walked on the spot. Mended in `FilmCheck.cs`; Celestia's older films from the left had the same place. The scene `pace 5` still sends everybody to 7 m: cut it after 85 pictures.
- **For others:** her stars, Dark Star and Nightfall have no effects of their own yet, only landing circles and cracks (VFX); the playground buttons show the fire picture (Interface).

## Where the earlier work stands

- **In `main` or in 1.30, nothing left to do:** skirts and Celestia's closed robe (`550cfa7d`), Evamor's moves (through Interface), critical blows, the crushing blow, victory poses, Lin's boxing stance B, Celestia's robe in falls.
- **On this branch only, seen in Unity on 30 December except the angel's draw** (from `claude/motion-lin`): walk and run upright in the picture, hips leaning less than chest, more swing of shoulders and arms (`Runner.cs`, `Fighter.Stage`, `HealerFighter.Upright`); Lin's fists closed in code (`Fist.cs`); Celestia known by the bone `Staff` in place of her cape bones; the angel's poses and draw for "At Your Side" (`Rallies_`, also alone as `ed7f3098` on `claude/motion-angel`).
- **Lin's body `13aea0ea` is dropped** (30 December: the owner says her face looks bad). The new Lin (`8a2f596a`) is merged here and ships together with this branch (coordinator, 30 December).

## Waits for others

- **The new Lin** (Model lead, `local_88c3671c-d1d7-4ce1-a74d-2e5e3547ef73`): final since 30 December, face accepted by the Design lead: `8a2f596a` on `claude/great-jepsen-5dbf3f` (also `D:/AnimeArt/HeroGacha/work/lin-model/build4-2026-12-30/red/out/`). She needs this branch. The join of both branches has no conflict, its game code is the same as here, and it compiles. **Her coat needs no change in `Cloth.cs`**: on the moves of this branch `BUILD=2 run.sh coat <lin.bin> who=lin` is clean with the final body in 24 of 24 runs (stance, run, both attacks, dash, flying knee, steps, three falls, two staggers), the hem at most 2.9 m/s while she stands. Closer spacing was tried and is worse: with 11 and 10.5 cm 2 of 12 are wrong, with 10 and 10 cm 6 of 12. The jumping hem seen before was Nashira's coat, not hers. Agreed: sizes of `FORM 2` stay equal to build 2 in `Builds.cs`; finger bones and rest pose stay; braid `Hair_tail_*`; coat `Cloth_Skirt_0..7_0..3`, open in front; no bones with the names of other heroes' things. Seen in Unity on 30 December.
- Celestia's new short dress (Model lead, after the Design card). Rules agreed: comes in only with `a0d9b98c` (on this branch); keeps the bone `Staff`, no other body gets a bone of that name; skirt `Cloth_Skirt_<chain>_<row>`, 10 chains of 4, one closed ring with even gaps (a gap over 1.4 times the others counts as an open coat); built at the size of her hips as Lielle's, not with the .805 of the robe; opaque tights, the hem rises in falls. After the export check skirt, staff and falls before Unity.
- Evamor's four new bodies (Design card first): then prefabs `Resources/Angel` and `Resources/Wolf`, the wings (bones `Wing_L_0..3`, `Wing_L_Fan_0..4`, same for R, no movement written), build 2 sizes in the second entry of `Builds.all`, take the stand-in `Ring` out of `SpiritHand.Find` once Eva has `Sword_L`. The sisters' motion redesign waits too.

## Redesign order, after Lin

Fixed: the hit moments, reach and numbers of the fight rules; no body leans left or right; no chevron shapes; the fight camera decides what reads. The mark is the Unquiet: one outline per hero, told apart at fight size without colour, few poses, each clean.

1. **Lin** (hot, forward, never still). Stance, punches, hits and falls are done (above); open: her kicks, block and victory.
2. **Celestia** (upright, soft, hopeful). Each of the four spells gets its own gathering gesture with the staff; victory and defeat of her own; getting up by planting the staff.
3. **Lielle** (narrow, still, sudden). Her own hit and stagger are done; open: longer stillness before the thrust and a quicker blade. The last lunge of Attack 1 and 2 already opens towards us facing right.
4. **Evamor** (two that move as one). Each sister's rhythm set off from the other's; plain poses, skirts kept down, no low camera.
5. **Shared reactions and falls.** Weight and order (head first, then chest, then arms), no body lying above the floor.
6. **The Unquiet** stay the mark; touched only where a hero's new reaction needs an answer. The soldiers are parked (owner).

## Who owns what

- **Mine:** `Poses.cs` (with `Poser`), `PosesSkills.cs`, `Gait.cs`, `Footwork.cs`, `Runner.cs`, `Sway.cs`, `Cloth.cs`, `Fist.cs`, `HealerBody.cs`, `HealerCloth.cs`, `HealerMoves.cs`, `HealerFighter.cs`, `HolyDress.cs`, `RapierHand.cs`, `LielleMoves.cs`, `LielleFighter.cs`, `Tools/play_moves.py`, and in `Tools/sim` the files `Staff.cs`, `Sleeve.cs`, `Robe.cs`, `Draw.cs`, `Cape.cs`, `Chin.cs`, `Guard.cs`, `Blade.cs`.
- **Shared, ask the Fight lead first:** `Fighter.cs`, `Hero.cs`, `HeroDodge.cs`. When a blow counts, reach and numbers are theirs.
- **Model lead's:** `Assets/Celeste/*`, `Assets/Lielle/*`, `Tools/make_celeste.py`, `Tools/celeste_parts.py`. Bone names, rest pose, the open hand and the origin of `Staff` stay.
- **Design lead's:** the verdict on looks.
- Two small lines of Motion are in Fight's files: `Sign(...)` in `HeroTwins.cs` and `HeroForms.cs` delay her next blow by about 0.4 s so that the look can be seen; the Fight lead measures whether it costs too much.

## Traps and tools

- `run.sh` ends with 0 even after a crash: look for "Unhandled exception" as well as "WRONG". `play` needs its numbers, `light` also a team (`light 0 8 lin`): without it, it prints nothing and checks nothing. `CRIT=1` before a command makes every blow critical, `BUILD=2` takes Lin's new body sizes.
- The pose of a hero is mirrored in the middle of a turn: hips leap about 177 degrees in one picture while the root turns smoothly. Whatever hangs on a body must notice that (`Cloth.Leaps`).
- The training place raises a fallen hero after 2.4 s, and Evamor as soon as both sisters are down; a check of a fall holds that back (`Lately` in `Tools/sim/Wolf.cs`).
- The simulator cannot play recordings; stances from recordings are not judged there. Its bodies: `D:/AnimeArt/HeroGacha/work/motion/sim-bodies`, copied to `Logs/bodies`, never to `Logs/film`, which a film run in Unity empties. It wants whole paths to them.
- Judge at the size of a fight; large close-ups misled twice. `draw ... aside=-3.4 see=leftmost` shows the edge of the screen.
- `Tools/motion`: `moves.sh`, `wolf.sh`, `skirts.sh`, `lining.py`, `ghost.py`, `union.py` (conflict in `sim.csproj`: keeps both sides), `unity.sh` (the old windowed turn; turns now run without a window, `Tools/turn.sh`).
- `measure.sh` leaves the game playing: `Tools/live.sh stop` before a refresh.
- After a Unity turn keep only what the owner needs to see; copy no test output to the Drive.
