# Test list

Only these are run (`Teams/rules/testing.md`, "Test only what is complex"). Add a line with the reason; remove it when the work is no longer complex.

| Test | When | How | Why it is complex |
| --- | --- | --- | --- |
| Builds, starts, plays one demo fight | before every release | demo fight, then `bash Tools/three.sh fight <folder>` | everything runs together only here |
| Old saves load | before every release | `bash Tools/three.sh saves` | lost progress cannot be given back |
| The update downloads | after publishing | `bash Tools/three.sh update` | a broken updater cannot mend itself |
| Fight rules that changed | when such a rule changes | that rule's `Tools/sim` mode | rules act on each other |
| Second reader for saves, updates, signing, download server | when that code changes | a worker that did not write it | costly mistakes |
| Reinhart's rules (`oath`) | when `HeroOath.cs` or the knight's block changes | `bash Tools/sim/run.sh oath` | skill, passive and ultimate act on the whole team |
| Suyin's rules (`gourd`) | when `HeroGourd.cs` or `Whet` changes | `bash Tools/sim/run.sh gourd` | skill, passive and ultimate act on many fighters |
