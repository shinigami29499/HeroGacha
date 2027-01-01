# Rules for whoever tests, releases or closes work: the three checks, what runs after a release, shipping

Part of [WORKING.md](../../WORKING.md), with the same weight. Read it when your task needs it, not at every start.

## Testing

### Test only what is complex

The owner on 31 December 2026: "release lead new rule. don't test easy case. don't test for degrade. keep test only for complex stuff. keep track of test list. also keep track of bug after release. so we can improve work flow". This comes before everything below that asks for more.

- **No test for an easy case:** words, a picture, a colour, a layout move, a single number, anything a compile or one look would show.
- **No test for degrade:** what already worked and was not the subject of the change is not tested again. No sweeps over pages, heroes or fights.
- **Tests only for complex work:** saved progress, updates and signing, fight rules that act on each other, new systems, code every fighter or screen runs on. Before a release the game still builds and starts, and the old-save and update checks stand, because a fault there cannot be taken back.
- **The test list** is [Teams/test-list.md](../test-list.md). A test is added there with why it is complex, and removed when that stops being true. A test that is not on the list is not run.
- **The bug list** is [Teams/bugs.md](../bugs.md): every fault found after a release, by the owner or anyone, gets a line in the same turn, with what would have caught it. The House chore round reads it and improves the work flow from it.

### Before a release: three checks, no more

The owner on 30 December 2026, "do it", from the version after 1.31. Before a release stand only:

1. **It builds, starts and plays one fight** with no exception: a demo fight on the joined commit, then `bash Tools/three.sh fight <project folder>`.
2. **Old saves load:** `bash Tools/three.sh saves` (no Unity, under half a minute).
3. **The update downloads:** `bash Tools/three.sh update` after publishing. A fault here is mended before the release is reported.

Every other check (pages, pictures, balance, `touch` parts, a phone) runs **after** the release, on the released `main`, by the team it belongs to; its faults go into the next version. A release waits for no team's Unity turn. Still before a release: the second pair of eyes on code for saves, updates, signing and the download server, and the look that nothing borrowed or secret is pushed. A team's READY needs `compile.sh`, `comments.py` and its `Tools/sim` modes, all outside Unity.

**Close the editor after the job** (owner, 30 December 2026: "Yes, close them"). A team closes the Unity editor it started when its job is done. An editor the owner opened is left alone, and so is one another job still uses. This replaces "Unity stays open" of 28 December. If a release build has too little memory while the owner's editor is open, say so to the owner and ask.

**Blender work visibility** (owner, 29 December 2026). During an assigned Blender turn, show the scene or model in the editor so the owner can watch the work live. Automated checks and exports can supplement the visible session, but do not replace it. For Unity, use the editor for the selected checks; a live owner-visible demo or review is not required. Keep the existing Unity turn and lock rules, and report if the editor cannot be opened or reused safely.

The owner on 27 December 2026: "it is importance for any work to be build and tested live on start up", "each core team should have their own tester [...] if problem can affect other team they they go ask that team", "each test should only test what actually might be affected", "in this case they should book a testing session", and on 28 December: "for testing base on my req, u define what the best flow and apply".

No separate tester session. In each team the member who did not make a thing tests it; a lead with one member or none tests itself.

- A check that did not run is reported as "not run", with the reason.
- **Second check:** work where a mistake costs most (saved settings and progress, updates, the download server, signing) is checked by a worker that did not write it, on every plan.
- **Review before approval:** a document others will build from (a design, a specification) is reviewed by a session that did not write it, before the owner approves it.

### The flow

1. **Name what is touched:** the main change and what else uses the changed code (Graphify, below). Pick the checks from the table. Nothing else is run.
2. **Test outside Unity first**, any time, all teams at once: `bash Tools/compile.sh`, `Tools/comments.py`, for fight rules `Tools/sim`. Do not join the queue before these pass.
3. **Another team's area touched?** The lead asks that team's lead now, not after a fail.
4. **Join the queue for the Unity window** with the release lead, only when the commit is ready to run (with `main` already merged in): team, commit, checks.
5. **In its turn:** the game starts, then the picked checks. Read the log, not the exit code; look at the pictures. No repair work: on a fail give the window back.
6. **Pass before a release:** the three checks above. A fault found by any later check goes to its team for the next version; one that stops play (will not start, exception, hang) is mended and released at once.
7. **Fail:** fix in the team, then run again only what failed and what the fix touches.
8. **READY** to the release lead: commit, checks run with results, what was not tested.
9. **Release lead:** joins the READY commits, runs the three checks and ships. It tests no features. A fail goes to its team; if one branch keeps the set failing, it comes out and the rest ships.

### What to run

For a team, after the release or while it builds; none of it holds a release.

| What changed | What to run |
| --- | --- |
| notes, rules | nothing |
| words, pages, menus | compile; open that screen and look |
| one skill or fight rule | compile; its `Tools/sim` check; in Unity the combat checks of that hero |
| an effect, a look, an animation | compile; `demo`, `combo` or `show` of that hero, pictures |
| builds, server, updates | the build and that part; no fight checks |
| shared core: code every fighter or screen runs on | all four (`touch`, `demo`, `show`, `combo`) |

Never the whole `touch` for a small change: name the parts the change can break, the changed one and whatever may get worse from it: `bash Tools/live.sh touch <part>,<part>` (an unknown name lists the parts). The whole of it only for shared core. Until this partial run is in `main` (first in the queue, owner: "okay prio apply that rule first"), run `touch` only when fight code changed.

### The window

One Unity window on this PC (our own set-up, not a limit of Unity), so one team at a time. **A queue, not time slots** (owner, 28 December 2026: "it not like book a time slot. it should be book the order to use the 1 unity slot to test. when that one done then call next one"). The release lead keeps the queue in `Teams/release.md` (order, team, commit, done) and calls the first at once when the window is free. The one in the window says "done" as soon as it is, pass or fail, and the release lead calls the next in the same turn. A team that is not ready when called, or does not answer, loses its place to the next and joins again.

**Combine runs that overlap** (owner, 28 December 2026: yes to combining, "to prevent duplicated test func on 2 team"). When teams waiting in the queue need the same check, the release lead joins their ready commits and they are tested in one turn: each needed check once, each team reads its own lines. A combined pass also counts as the check that the work runs together, so it can ship at once. A fail with no clear owner: split them and run again one by one. Teams with no check in common take their own turns.

- The one called makes the main folder `git checkout -B unity-turn main`, merges its commit there, builds and tests, then `git checkout main` and tells the release lead. Files already uncommitted there stay untouched. New `.meta` files Unity wrote are committed on `unity-turn` and taken into the team's branch.
- While the main folder is not on `main`, nobody joins anything into `main`; the main session waits with its notes and does not edit `STATE.md` in that folder either (an edit there stopped Git from going back to `main`, 28 December).

**Finding what a change touches: Graphify** (owner's yes, 28 December 2026; installed on this PC). In your own folder: `GRAPHIFY_NO_AUTO_REFRESH=1 graphify update .` (about 10 seconds, reads code on this PC, no model, no plan use), then `graphify callers <Name>` or `graphify affected "<file>::<Name>"`. Its folder `graphify-out/` stays out of Git. It does not see scenes, prefabs or shaders, and can miss calls: a help, not proof. Do not run `graphify install` (it adds instructions of its own) and do not let it read documents or pictures (that uses the model) without the owner's yes.

## Taking over and shipping

This is the release lead's work.

- After a stop it begins by building `main` and starting the game, then runs the checks for what changed since the last test that ran to its end ("Testing"). The result goes into STATE.md.
- It checks only that the teams' work runs together. A team's work without its own test result goes back.

1. Merge the tested READY commits into the main folder, build.
2. Run the three checks, on exactly that state.
3. A fail: send the exact lines to the lead of the area. If one branch keeps the set failing, take it out and ship the rest.
4. A pass: commit, push `main`, update START.md, leave the game running for the owner.
5. Never let finished work wait; look at every lead's last report now and then, messages can get lost.
6. **Ship an APK whenever possible** (owner, 27 December 2026: "apk should ship whenever possible. always picked up for each completed feature. can grouped some within 1 release if can finished together. otherwise ship it always. tell the agent to not ask me on every release"). Each completed feature that passed goes out with a new version, notes and the update notice (`RELEASE.md`); features that finish together may share one release. **Never ask the owner whether to release.** Say afterwards which version is out and what is in it.

Nothing is pushed as game code or goes into an APK before the three checks passed on it. A report never says a thing was tested when only the three checks ran.

## Closing a worker

Before a lead is archived: `python -I .claude/scripts/retire.py <its worktree> <name>`. A subagent ends by itself. Its worktree and branch are removed only after its work is joined, and only when nothing uncommitted or ignored in it is still needed and no program runs from it. An older worker that is a session of its own is archived after the same checks: it leaves the list and can still be reopened. Deleting for good only when the owner says so.
