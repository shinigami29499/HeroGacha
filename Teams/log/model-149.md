# Model lead 149: Suyin (tights, cloth, Chinese sword motion). Branch `claude/model-suyin-cn`

## 1. Legs: done, committed and pushed (`fdfe43ba`)
Close tights instead of trousers. Seen in Blender pictures only, not in Unity. A small ledge may still show at the hip: the `h` build tightens the top ring.

## 2. Cloth: done, committed
443 bones (were 373): robe 30 chains of 6, longer ribbons, lighter silk in `Cloth.cs`. Hip ledge ring tightened. Simulator `coat who=lielle` (her body is not in it): legs in attacks and steps 1.2 to 3.3 cm, knocked down 6.0 (old model 6.3); sleeves unchanged. Not seen in Unity.

## 3. Motion: written and committed, not filmed
New `Assets/Game/SuyinMoves.cs` (empty-step guard, thrust, chop, level sweep); hooked in `SwordHand.cs`, `LielleFighter.cs`. Timing and damage untouched.
Next: film in batch Unity (`work/assassin/unity.sh` with R set to this worktree), commit the new `.meta`.
