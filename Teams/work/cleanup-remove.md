# Clean-up: removal worker

- **Task:** remove dead code and dead files from the scan list, and mend a little clumsy code. The game must behave exactly as before. No push, no merge into main, no Unity.
- **Held by:** a worker of the Code clean-up lead, since 30 December 2026.
- **Status:** code done on branch `worktree-agent-a9539d6cdaf235ac8` (holds `claude/angry-kowalevski-1e7606` 58b5978f); simulator proof passed.
- **Plan:**
  1. [x] A. Unused C# members in the files that may be edited
  2. [x] B. Whole files
  3. [x] C. Borrowed-model and old-hero fallbacks (one commit of its own, 3ed7bd2c)
  4. [x] D. Clumsy code: one `Say` for the checks (e7cf970b), shared hand code (664d2bba)
  5. [x] Simulator set against `base131`: every file is the same byte for byte, except the five random-draw lines of `progress.txt`
  6. [x] Merge conflicts against the open branches: none new
- **Result:**
  - Removed: the red night, `Fx.Wave` and `Wear`, the camera close-up, unused counters and members, the Mixamo foot checks, Unity's 2D template leftovers, two one-off Celeste tools, Guest and `Assets/Hero`.
  - Not done: the "Full" skin toggle in `Bones.cs` and `Faces.cs` is not dead. The models in `Assets/Design` and the others do hold a "Full" body (`Tools/hero_base.py` builds it).
  - Kept until the open branches are in: `Hero.Drinks`, `Setup.BuildAndPack`.
  - Kept: `const float _Night` in `Tools/look/crater.py`, because `foot.py` finds its place by that text.
  - Both compiles and the player compile pass. Nothing was run in Unity: the fight builder (`Setup`, `Vrm`, `Chibi`, `ClothRig`) is only compiled.
- **Next step:** the Code clean-up lead joins the branch and sends the skipped items to the owners of their files.
