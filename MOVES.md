# Moves for the test fight

Download at mixamo.com (free Adobe account). Settings for every move: Format "FBX for Unity (.fbx)", Skin "Without Skin", 60 frames per second. Tick "In Place" where it is offered.
Put the files into `Assets/Moves`. Names may stay as Mixamo gives them; the setup recognises these words.

| Search for | Used as | File name must contain |
| --- | --- | --- |
| fighting idle | standing | idle |
| fast run | running | run |
| dodge, or stand to roll | dodge | dodge or roll |
| jab | hit 1 | jab |
| cross punch | hit 2 | cross |
| hook punch | hit 3, also the enemy's punch | hook |
| side kick (description "Side Kick") | hit 4 | kick; the roundhouse is used only while there is no other |
| mma kick | counter after a block or dodge | mma kick |
| center block | block | block |
| head hit | being hit | head hit |
| falling back death | knocked out | death |
| victory | win | victory |

Then in Unity: menu Game / Build test fight, and press Play. PC keys: WASD, J hit, K dodge, L finisher, I block (hold).
Raw Mixamo files must not be handed out as files (Adobe staff post, 2022); they stay out of git.

## Added by the owner on 26 December 2026 (Mixamo, not in git)
Copied into `Assets/Moves` under these names, which `Setup.cs` looks for:
- `Illegal Knee.fbx` as `X Bot@Illegal Knee.fbx` (hit7: knee, flying knee)
- `Right Hook.fbx` as `X Bot@Right Hook.fbx` (hit8)
- `Hook.fbx` as `X Bot@Step Hook.fbx` (hit9: hook with a step)
- `Hit To Body.fbx` as `X Bot@Hit To Body.fbx` (body: folds up after a knee)
- `Lead Jab.fbx` and `Head Hit.fbx` were there already.
