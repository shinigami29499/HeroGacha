# Story lead 154, 1 January 2027

On `claude/story-154-4a4490` (the branch of Story lead 153 with `origin/main` merged in). Three commits after the merge, in this order:

1. `a9c6a52d`: **Amarante**, hero key `Amarante`, The Red Ribbon: daughter of a war general of Garance. Title, spoken line, hero page, voices, long version.
2. `dccbf5e3`: the batch told more quietly, under the owner's rule that story text does not say the obvious: hero pages of Celestia, Tansy, Lielle (Path), Solenne, Anselm, Reinhart and Suyin, spoken lines, six call-outs, long versions, the world pages Argenmere, Orisande (changed lines), Garance, The first dawn, The hidden village, Kindness and the liar. The new pictures in them are ours (`OURS.md`, last part).
3. `eaf7b4de`: Severine's story text goes. In chapter 74 (`chapters.txt`, `scenes.txt`) an old soldier without a name stops Lin's hand. **Merge this commit only together with Amarante in the game**; without it the branch can ship and Severine keeps her texts.

**Checked:** `check_story.py` bad 0; the lengths of hero pages, spoken lines, voices and world pages; every line of `story.txt` and `world.txt` is in `WORLD.md`. **Not checked:** nothing was built or seen in Unity; the name had one web search and no trademark search.

**Merge** still waits for Solenne's and Celestia's code, as under story-153.

**Left to others:** `role.Amarante`, `role.Celestia`, `role.Anselm` (there is no `role.Solenne` either) and the removal of `role.Severine` in `screens.txt`, and the patch notes (UI writer); Amarante in code with her portrait, and Severine out of the code, `Assets/Severine`, `Assets/Generated/Severine*` and `Tools/*severine*` (Model and Fight leads); `Design/SEVERINE.md` and `Teams/confirmed/katana-tank.md` are the old hero's design notes.
