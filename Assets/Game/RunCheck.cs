using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using static Verdict;

/// <summary>Only for checks (Autopilot.Touch): how the body is held while running, in all eight directions. The leader is led by hand (TouchPad.Demo), all others are watched while they run by themselves.</summary>
public static class RunCheck
{
    static readonly HumanBodyBones[] Parts = { HumanBodyBones.Hips, HumanBodyBones.Spine, HumanBodyBones.UpperChest, HumanBodyBones.Neck, HumanBodyBones.Head }; static readonly string[] Names = { "pelvis", "lower back", "chest", "neck", "head" };
    static readonly float[] Behind = { 13, 18, 22, 12, 12 }; const float Upright = 16;          // a knight with the shield up bends the chest a little more than anybody else (PosesSkills.cs, ShieldBlocked)
    static readonly WaitForEndOfFrame End = new();          // only then body and legs belong to the same picture
    static Vector3 Flat(Vector3 v) { v.y = 0; return v; } static bool Blocks(Fighter f) => f is Ranked { Covered: true };

    class Seen { public int pictures; public readonly float[] low = { 99, 99, 99, 99, 99 }, high = { -99, -99, -99, -99, -99 }; public float fold, side, slide, hipLow = 99, hipHigh = -99, seconds, way, stood, first, last; public int steps; public string low_, slid; public bool boxer, walks, blocks, mixed; }          // mixed: many fighters at different speeds, whose hips are not equally high; one walking picture among them is enough for the limits of a walk
    class Last { public float runs; public readonly bool[] stood = new bool[2]; public Vector3 at; public readonly Vector3[] foot = new Vector3[2], spot = new Vector3[2]; }

    /// <summary>Looks at one fighter for one picture. Only after a third of a second of running, not right after a blow, which jerks chest and head, and not over a hole in the floor, where knees and feet follow the ground.</summary>
    static void Look(Fighter f, Seen s, Last l)
    {
        if (l.runs > .33f) { s.seconds += Time.deltaTime; s.way += Flat(f.transform.position - l.at).magnitude; } l.at = f.transform.position;
        l.runs = !f.Runs || f is Ranked { Dashing: true } or Hero { Piercing: true } || f.Carried || f.Pushed || f.Jerked || f.Seat != 0 || f.Shift != Vector3.zero ? 0 : l.runs + Time.deltaTime; if (l.runs < .33f) { l.stood[0] = l.stood[1] = false; return; }
        var body = f.GetComponent<Animator>(); s.pictures++; s.walks = f is Ranked { Walks: true } || s.mixed && s.walks; s.boxer |= f is Hero { Class: Job.Warrior }; float pelvis = f.Frame.Tilt(HumanBodyBones.Hips).x, chest = f.Frame.Tilt(HumanBodyBones.UpperChest).x; s.fold = Mathf.Max(s.fold, Mathf.Abs(pelvis - chest), Mathf.Abs(pelvis - f.Frame.Tilt(HumanBodyBones.Spine).x));
        for (int i = 0; i < Parts.Length; i++) { var t = f.Frame.Tilt(Parts[i]); s.low[i] = Mathf.Min(s.low[i], t.x); s.high[i] = Mathf.Max(s.high[i], t.x); if (i < 3) s.side = Mathf.Max(s.side, Mathf.Abs(t.y)); }
        float hip = (body.GetBoneTransform(HumanBodyBones.LeftUpperLeg).position.y - f.Drawn.y) / f.Frame.Leg; string Now() => $"{f.name}, {l.runs:0.0} s into the run, at {f.transform.position.x:0.0} {f.transform.position.z:0.0}"; if (hip < s.hipLow) { s.hipLow = hip; if (hip < 1.02f) s.low_ = Now(); } s.hipHigh = Mathf.Max(s.hipHigh, hip);
        for (int i = 0; i < 2; i++)
        {
            bool stands = f.Legs.Stands(i, out var spot); var toe = Flat(body.GetBoneTransform(i == 0 ? HumanBodyBones.LeftToes : HumanBodyBones.RightToes).position - f.Drawn + f.transform.position);
            if (stands && l.stood[i] && (spot - l.spot[i]).sqrMagnitude < .0001f) { float way = (toe - l.foot[i]).magnitude / Mathf.Max(1, Time.deltaTime * 60); if (way > s.slide) { s.slide = way; if (way > .03f) s.slid = Now(); } } if (stands) s.stood += Time.deltaTime; if (stands && !l.stood[i] && l.runs > .4f) { if (s.steps++ == 0) s.first = Time.time; s.last = Time.time; } l.stood[i] = stands; l.spot[i] = spot; l.foot[i] = toe;
        }
    }

    static string Tell(Seen s)
    {
        if (s.pictures < 12) return $"{s.pictures} pictures, too few to judge"; string all = ""; for (int i = 0; i < Parts.Length; i++) all += $"{Names[i]} {s.low[i]:0.0} to {s.high[i]:0.0}{(i < 4 ? ", " : "")}";
        bool held, rest = true; float most = s.blocks ? Upright : 10;
        if (s.blocks) { held = s.low[3] > -8 && s.low[4] > -7; for (int i = 0; i < Parts.Length; i++) held &= s.high[i] < Behind[i] && (i > 2 || s.low[i] > 1.5f); }
        else
        {
            // Each hero has her own posture (Character.cs, RunStyle): Isveig and Eva lean far into the run, Nashira leans back a little.
            held = s.low[3] > (s.walks ? -11 : -8) && s.high[3] < 13; for (int i = 0; i < 3; i++) held &= s.low[i] > -8 && s.high[i] < (s.boxer ? 20 : 28);          // Lin runs bent forward, but her head stays level like everybody's (owner, 28 December 2026); the neck joins the two
                     // the neck goes with the head, which looks ahead and not at the floor. A walker holds the chest nearly upright, so her neck bends a little further back to keep the head level.
            rest = s.low[4] > -7 && s.high[4] < 9;
        }
        return $"{s.pictures} pictures, degrees ahead: {all} {Say(held && rest)}, pelvis against back at most {s.fold:0.0} {Say(s.fold < most)}, to the side {s.side:0.0} {Say(s.side < 6)}, hips {s.hipLow:0.00} to {s.hipHigh:0.00} legs high {Say(s.hipLow > .97f && s.hipHigh - s.hipLow < (s.mixed ? .12f : .10f))}{(s.low_ == null ? "" : $" ({s.low_})")}, standing foot slides {s.slide * 100:0.0} cm in 1/60 s {Say(s.slide < .03f)}{(s.slid == null ? "" : $" ({s.slid})")}";
    }

    static readonly Dictionary<string, Seen> met = new(); static readonly Dictionary<Fighter, Last> lasts = new(); static bool led;
    /// <summary>Runs beside all other checks.</summary>
    public static IEnumerator Watch()
    {
        met.Clear(); lasts.Clear();
        while (true)
        {
            yield return End; if (Time.deltaTime <= 0) continue;
            foreach (var f in Fighter.All)
            {
                if (f is not Ranked r || !Judged.It(r) || led && f == Hero.One) continue; if (!lasts.TryGetValue(f, out var l)) lasts[f] = l = new Last();
                string who = Blocks(f) ? "knights with the shield up" : f is Foe ? "enemies" : r.Class == Job.Warrior ? "Lin" : r.Class == Job.Healer ? "the healer" : "the other heroes"; if (!met.TryGetValue(who, out var s)) met[who] = s = new Seen { blocks = Blocks(f), mixed = true }; Look(f, s, l);
            }
        }
    }
    public static void Tell(StringWriter log) { foreach (var (who, s) in met) log.WriteLine($"run of {who}, all directions, all over the check: {Tell(s)}"); }

    /// <summary>The leader runs once in every direction.</summary>
    public static IEnumerator Run(StringWriter log)
    {
        var first = Hero.One; if (!first) yield break; var h = Judged.It(first) ? first : Hero.Team.Find(x => x.Alive && Judged.It(x)); if (!h) yield break; Hero.One = h; bool auto = Hero.Auto; Hero.Auto = false; led = true;          // a leader whose run is judged, the old one again afterwards
        log.WriteLine(!Runner.Recorded ? "run: with our key poses, the recording is switched off" : h.set.gait is { Any: true } g ? $"run: ok, from the recording. {g}" : "run: WRONG, the recording is switched on but the move list holds none (is the file in Assets/Moves, was the fight built again?)");
        for (int d = 0; d < 8; d++)
        {
            var way = new Vector2(Mathf.Cos(d * Mathf.PI / 4), Mathf.Sin(d * Mathf.PI / 4)); var s = new Seen(); var up = new Seen { blocks = true };          // up: the pictures with the shield up, with somebody shooting at a knight
            for (int tries = 0; tries < 5 && s.pictures < 24 && up.pictures < 24; tries++)
            {
                TouchPad.Demo = Vector2.zero; for (int i = 0; i < 200 && (!h.Alive || h.Stunned || h.Casting || h.Safe || h.Guarding || h.Striking || h.Carried); i++) { foreach (var f in Fighter.All) f.Leave(1); yield return null; }
                h.Put(new Vector3(-way.x * 2, 0, .3f - way.y * 2.2f)); var l = new Last(); TouchPad.Demo = way;
                for (int i = 0; i < 52; i++) { yield return End; Look(h, Blocks(h) ? up : s, l); foreach (var f in Fighter.All) f.Leave(1); }
            }
            log.WriteLine($"run of the leader ({h.job.ToString().ToLower()}), {d * 45} degrees: {(s.pictures >= 12 || up.pictures < 12 ? Tell(s) : "")}{(up.pictures >= 12 ? (s.pictures >= 12 ? "; " : "") + "with the shield up " + Tell(up) : "")}");
        }
        // Every speed of Pace, there and back: is it a walk or a run, how long and how quick are the steps, do the feet slide.
        foreach (float pace in new[] { Pace.WalkLow, Pace.WalkMedium, Pace.WalkFast, Pace.RunLow, Pace.RunMedium, Pace.RunFast })
        {
            TouchPad.Demo = Vector2.zero; var s = new Seen(); var l = new Last(); h.Stride_(pace, pace <= Pace.WalkFast ? 1 : 0); float walked = 0; int feet = 0;
            foreach (int way in new[] { 1, -1 }) { s.steps = 0; h.Put(new Vector3(-way * 5, 0, .3f)); l = new Last(); TouchPad.Demo = new Vector2(way, 0); for (int i = 0; i < 90; i++) { yield return End; Look(h, s, l); foreach (var f in Fighter.All) f.Leave(1); } if (s.steps > 1) { feet += s.steps - 1; walked += s.last - s.first; } }          // from the first foot coming down to the last
            float went = s.way / Mathf.Max(.01f, s.seconds), quick = feet / Mathf.Max(.01f, walked), part = s.stood / Mathf.Max(.01f, 2 * s.seconds);
            log.WriteLine($"pace {pace:0.0}: {went:0.00} m/s, {quick:0.00} steps a second, a step {went / Mathf.Max(.01f, quick):0.00} m = {went / Mathf.Max(.01f, quick) / h.Frame.Leg:0.00} legs, a foot stands {part * 100:0} % of the time; {Tell(s)}");
        }
        h.Stride_(0, 0); TouchPad.Demo = Vector2.zero; led = false; Hero.Auto = auto; Hero.One = first;
    }
}
