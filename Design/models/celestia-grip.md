# Celestia's closed hand on the staff

Owner, 28 December 2026: "hand should be close like grabing the staff". Before and after: `celestia-grip.jpg`. Worked out on her fight body so that every finger lies on the shaft (deepest place 1.6 mm inside it), thumb over the fingers.

The turns are for the **left** hand, from the pose in which the model stands in the file, in the axes of the standing body as Blender has them (x to her left, y backwards, z up), each bone relative to the bone before it. Quaternion w x y z. For the right hand turn the sign of y and z.

| Bone | w | x | y | z | degrees |
| --- | --- | --- | --- | --- | --- |
| J_Bip_L_Index1 | 0.9483 | 0.0000 | 0.3173 | 0.0000 | 37 |
| J_Bip_L_Index2 | 0.8616 | 0.0000 | 0.5075 | 0.0000 | 61 |
| J_Bip_L_Index3 | 0.8949 | 0.0000 | 0.4462 | 0.0000 | 53 |
| J_Bip_L_Middle1 | 0.9703 | 0.0000 | 0.2419 | 0.0000 | 28 |
| J_Bip_L_Middle2 | 0.6561 | 0.0000 | 0.7547 | 0.0000 | 98 |
| J_Bip_L_Middle3 | 0.9914 | 0.0000 | 0.1305 | 0.0000 | 15 |
| J_Bip_L_Ring1 | 0.9744 | 0.0000 | 0.2250 | 0.0000 | 26 |
| J_Bip_L_Ring2 | 0.6088 | 0.0000 | 0.7934 | 0.0000 | 105 |
| J_Bip_L_Ring3 | 0.9914 | 0.0000 | 0.1305 | 0.0000 | 15 |
| J_Bip_L_Little1 | 0.9781 | 0.0000 | 0.2079 | 0.0000 | 24 |
| J_Bip_L_Little2 | 0.7986 | 0.0000 | 0.6018 | 0.0000 | 74 |
| J_Bip_L_Little3 | 0.9914 | 0.0000 | 0.1305 | 0.0000 | 15 |
| J_Bip_L_Thumb1 | 0.8251 | -0.2891 | 0.2693 | 0.4039 | 69 |
| J_Bip_L_Thumb2 | 0.8884 | -0.3682 | 0.2622 | -0.0805 | 55 |
| J_Bip_L_Thumb3 | 0.8628 | -0.3675 | 0.2999 | -0.1748 | 61 |

From the wrist to the middle of the shaft, same axes, in metres on the fight body: 0.0747, -0.0266, -0.0246. Radius of the shaft 0.0130. So the staff bone moves by -0.0123, 0.0000, 0.0112 against its place in the file; the file still has it in the old place, `Fit()` in `HealerBody.cs` moves it.

The scripts are in `D:\AnimeArt\HeroGacha\work\staff-grip\` (`run.sh new grip.json` draws her with the grip). Seen in Blender only, not in Unity.
