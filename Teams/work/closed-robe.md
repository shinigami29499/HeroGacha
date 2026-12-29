# Celestia's closed robe

- **Task:** main session, 29 December 2026 ("Go all out" on cloth where it shows). Her robe gets one closed skirt in place of a front and a back panel, as on her card. The front panel read as a thigh when it swung over her front knee.
- **Held by:** Motion lead, orca_session_id:0a415650-2394-4574-b617-1dee4d9b199c, for the code, on `claude/fine-cloth`. The Model lead (orca_session_id:866b51d9-a322-4047-874e-3c1d4fcbd6b9) builds the body, after Lin, the shield bearer and Eva, and hands it to the Motion lead.
- **Status:** the code is ready and tested against a stand-in body. It changes nothing for the body that is in the game now.
- **Rule:** the new body and this code go into the game together. The code may go first, the body never.
- **Measures agreed with the Model lead:** bones `Cloth_Skirt_0` to `_13`, rows 0 to 4, parent `J_Bip_C_Hips`; chain 0 is the middle of the front and the numbers run towards her left. Belt at 1.05 m, hem at about .20 m, about 60 cm wide and 45 cm deep. `Cloth_Front` and `Cloth_Back` go away. Cape, sleeves, tassels, staff, rest pose and open hand stay.
- **What the code does:**
  - `Cloth.cs`: a skirt on a body with a cape moves like the skirts of Eva, Mor and Lielle and lies over a raised knee.
  - `Cloth.Gather`: her free hand holds a fold at the side of the front and lifts it, and the cloth beside it comes along. This happens before the cloth settles, so the legs have the last word. `HealerCloth.Fold` tells the hand where to take hold.
  - `Joints.cs`: the size of the bones at the belt. `Tools/play_moves.py` knows the new names.
- **Stand-in:** `D:/AnimeArt/HeroGacha/work/motion/closed_robe.py celeste.bin out.bin` puts the agreed ring on the body of today. Then `Tools/sim/run.sh skirt out.bin who=healer`.
- **Checks (simulator only):** on the stand-in none of 20 moves is wrong, 0.77 corners of the legs outside a picture on average. With the body of today `cape` and `staff` are right, and the only wrong lines are the known ones: `robe` "Defeated" on both sides (35 cm) and `sleeve` "(slammed), left" (25.6 cm).
- **Still weak:** in the turn at the start of a run, a leg shows for one or two pictures.
- **Next step:** when the body comes, export it with `Tools/sim/mesh.py`, run the same checks, tune it, look at it in a Unity turn and hand both to the release lead.
