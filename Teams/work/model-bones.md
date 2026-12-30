- **Task:** owner, 30 December: "the current model is okay but like lack bone, and face not detailed enough" and "match each or at leasst clossely around 400. Try to make the motion best as u can". Brief: `D:/AnimeArt/HeroGacha/work/briefs/model-bones-2026-12-30.md`.
- **Held by:** Claude Model lead, since 30 December 2026, under coordinator `eacae95c-6600-42bb-b00d-581118090b53`.
- **Status:** working: bone names and drivers sent to the Motion lead.
- **Plan:** [ ] 1 names agreed with Motion lead; [ ] 2 twist and joint helpers; [ ] 3 face bones and sharper face; [ ] 4 more hair and coat bones; [ ] 5 Lin built, checked, pictures, cost; [ ] 6 next heroes.
- **Result:** branch `claude/model-bones` = main + `claude/lin-sleeve`. Lin has 193 bones now.
- **Next step:** build what the Motion lead agrees to, `Tools/make_red.py`.

## Names proposed (Lin, about 400)

| Group | Names (L/R where it applies) | Count | Driver |
| --- | --- | --- | --- |
| Face, under `J_Bip_C_Head` | `Face_Jaw`, `Face_Brow_{L,R}_{0..2}`, `Face_LidUp_{L,R}_{0..2}`, `Face_LidLow_{L,R}_{0..2}`, `Face_Cheek_{L,R}_{0,1}`, `Face_Nose_{L,R}`, `Face_LipUp_{L,C,R}`, `Face_LipLow_{L,C,R}`, `Face_Corner_{L,R}` | 33 | `Mood.cs` state: on top of the blend shapes (jaw with the mouth shapes, lids with gaze and squint, brows and cheeks with the feeling) |
| Twist | `Twist_{L,R}_UpperArm_{0,1}`, `Twist_{L,R}_LowerArm_{0..2}`, `Twist_{L,R}_UpperLeg_{0,1}`, `Twist_{L,R}_LowerLeg_0` | 16 | `Joints.cs`: share of the limb's twist, no poses |
| Joint helpers | `Fix_{L,R}_` + `ElbowIn`, `KneeFront`, `Butt`, `HipFront`, `Armpit`, `Scapula`, `Pec`, `Wrist` | 16 | `Joints.cs`: a share of the swing |
| Hair | same chain names, more pieces (front 2 to 4, long 4 to 7, under 3 to 5, flick and back 2 to 4), new `Hair_lock_side{L,R}`, `Hair_lock_nape0..3` | about +75 | `Sway.cs` as now |
| Coat | `Cloth_Skirt_0..7` 4 to 7 points each (chain count stays 8), new `Cloth_Collar{L,R}_*`, `Cloth_Sleeve*` flaps | about +45 | `Cloth.cs` |
| Belts, tassels | `Ribbon_belt{L,R}_*`, `Ribbon_tassel*` | about +18 | `Sway.cs` |
