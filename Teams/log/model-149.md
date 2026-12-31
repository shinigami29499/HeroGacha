# Model lead 149: Suyin (tights, cloth, Chinese sword motion). Branch `claude/model-suyin-cn`

## 1. Legs: done, committed and pushed (`fdfe43ba`)
Close tights instead of trousers. Seen in Blender pictures only, not in Unity. A small ledge may still show at the hip: the `h` build tightens the top ring.

## 2. Cloth: done, committed
443 bones (were 373): robe 30 chains of 6, longer ribbons, lighter silk in `Cloth.cs`. Hip ledge ring tightened. Simulator `coat who=lielle` (her body is not in it): legs in attacks and steps 1.2 to 3.3 cm, knocked down 6.0 (old model 6.3); sleeves unchanged. Not seen in Unity.

## 3. Motion: done, committed
`Assets/Game/SuyinMoves.cs` (empty-step guard with sword fingers, thrust, chop, level sweep), hooked in `LielleFighter.cs` (her blade bone is `Rapier`, so she goes the fencing way, not `SwordHand.cs`). Timing, reach and damage untouched; dash and reactions are still Lielle's.
Seen in the simulator with her own body (`draw <bin> <folder> "Idle,Attack 1" who=suyin way=left see=side`); Attack 2 and facing right not looked at.
Not filmed in Unity: in this worktree `film suyin,...` stops with `ArgumentOutOfRangeException` at `FilmCheck.cs:280` (no heroes spawned; the same known batch fault as in `Teams/model.md`, Lielle). The Unity batch `build` passed with the new legs and robe. Next: film from a worktree where films run, before it ships.
