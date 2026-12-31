# Model lead 149: Suyin (tights, cloth, Chinese sword motion). Branch `claude/model-suyin-cn`

## 1. Legs: done, committed and pushed (`fdfe43ba`)
Close tights instead of trousers. Seen in Blender pictures only, not in Unity. A small ledge may still show at the hip: the `h` build tightens the top ring.

## 2. Cloth: in the working tree, not built or checked
`make_assassin.py` 30 chains of 7 (about 457+ bones), longer ribbons; `assassin_parts.py` finer panels; `Cloth.cs` lighter silk for 30 chains.
Next: build (`D:/AnimeArt/HeroGacha/work/assassin/build-cn.sh h` through `heavy.py`), check bone count, `python cmp.py h`, simulator `mesh.py` + `run.sh coat <bin> who=lielle` (run.sh build first), copy `h/out/*` to `Assets/Suyin/`, commit.

## 3. Motion: written, compiles in the simulator, not filmed
New `Assets/Game/SuyinMoves.cs` (empty-step guard, thrust, chop, level sweep); hooked in `SwordHand.cs`, `LielleFighter.cs`; helpers in `LielleMoves.cs` made internal; `sim.csproj` lists it.
Next: film in batch Unity (`work/assassin/unity.sh` with R set to this worktree; its `.meta` appears then: commit it). Timing and damage untouched.
