# play-sight: the hero and the dummies stay in sight (worker of the interface team)

Branch `claude/help-status`, `claude/interface-lead` merged first.

**Cause.** `FollowCam.LateUpdate` moved the camera toward the fight's own aim and then toward the playground's aim in the same frame. It settled about half way between them, so the panel shift was mostly lost. Worked out from the code, this puts Lin and the dummy where the Unity pictures show them.

**Mend (`Assets/Game/FollowCam.cs`, a fight team file, the only one).** In the playground only the playground aim is used (`else` around the fight's own aim; those lines are unchanged apart from the indent). `Beside` counts every dummy within 10 m of the hero (was about 5) and may zoom out to 2 (was 1.6). Outside the playground nothing changes. `Playground.cs` positions are unchanged.

**Check.** `BookCheck.cs`, `Sight` in `Yard`: for both heroes and 1, 3, 8 dummies, standing still and fighting back, every living fighter is left of the panel. Not run: it needs Unity.

**Screen x** in units of a picture 1080 high, computed from the code (hero, ally, dummies from..to; zoom = picture height against the normal one).

| 16:9, panel from 1280 | before | after |
| --- | --- | --- |
| Lin, 1 | 552, dummy 1340 | 278, dummy 1028, zoom 1.16 |
| Lin, 3 | 552, 1340..1597 | 245, 885..1068, zoom 1.36 |
| Lin, 8 | 552, 1340..2137 | 195, 665..1118, zoom 1.85 |
| Celestia, 1 | 639, ally 1148, 1891 | 229, ally 537, 1077, zoom 1.48 |
| Celestia, 3 | 639, ally 1148, 1891..2206 | 208, ally 472, 956..1107, zoom 1.68 |
| Celestia, 8 | 639, ally 1148, 1891..2784 | 132, ally 340, 762..1183, zoom 2.00 |

| 20:9, panel from 1760 | before | after |
| --- | --- | --- |
| Lin, 1 | 767, dummy 1634 | 459, dummy 1327, zoom 1.00 |
| Lin, 3 | 767, 1634..1918 | 340, 1208..1463, zoom 1.00 |
| Lin, 8 | 767, 1634..2511 | 261, 909..1538, zoom 1.34 |
| Celestia, 1 | 879, ally 1388, 2131 | 309, ally 741, 1477, zoom 1.08 |
| Celestia, 3 | 879, ally 1388, 2131..2446 | 280, ally 652, 1311..1526, zoom 1.22 |
| Celestia, 8 | 879, ally 1388, 2131..3024 | 232, ally 501, 1031..1569, zoom 1.58 |

**Open.** With 8 dummies at 16:9 the picture is up to twice as high as the normal one, so the fighters are small. The other way is to stand the dummies closer together in `Playground.cs`. Not seen in Unity: what the zoomed out picture shows at the edges of the court, and where a dash or the Dragon Flame leap ends on screen. At the left the hero of eight stands near the screen edge (132 units with Celestia).
