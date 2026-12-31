using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>Tansy's herbs in the scene (the names are still Celeste's, who had them first). Every effect is one call that needs only fighters, places and times; it plays by itself, follows whom it belongs to and goes away. The shapes stand in HolyArt.cs.
/// Everything that shines at one moment is one mesh and one draw call. The shader lies in a Resources folder, so nothing in the scene has to know it.</summary>
[DefaultExecutionOrder(510)]          // after the bodies stand, after the camera
public class Holy : MonoBehaviour
{
    public const float Swift = 11, Carry = HolyArt.HealLands;          // metres a second of a bolt; seconds until the beam of a heal is there
    enum Kind { Bolt, Hit, Heal, Sanctuary, Vow, Call, Return, Blessed, Barrier, Cleanse, Glint, Pulse, Blink, Screen }

    class Act
    {
        public readonly int lamp = Glows.New(1); public Kind kind; public Fighter who, by; public Transform mark; public bool tied; public Vector3 from, at, way, goal; public float own, t, life, struck, blessing; public int line, shed; public System.Action<Fighter> then; public bool herbs; public int tone;
    }

    static Holy one; readonly List<Act> acts = new(); readonly Stack<Act> spare = new(); static float seed;
    Mesh mesh; Material skin; static readonly Bounds Everywhere = new(Vector3.zero, Vector3.one * 400);
    const MeshUpdateFlags Quiet = MeshUpdateFlags.DontRecalculateBounds | MeshUpdateFlags.DontValidateIndices | MeshUpdateFlags.DontNotifyMeshUsers | MeshUpdateFlags.DontResetBoneBounds;

    /// <summary>For the checks: how large the last picture's mesh was.</summary>
    public static int Corners { get; private set; } public static int Rays;          // Rays: beams of a heal so far

    /// <summary>Loads shader and mesh. Every effect does it by itself; calling it early keeps the first one from stopping the game for a moment.</summary>
    public static Holy Ready()
    {
        if (one) return one; one = new GameObject("Holy").AddComponent<Holy>(); var shader = Resources.Load<Shader>("Holy"); if (!shader) Debug.LogError("Holy.shader is missing in Assets/Game/Resources"); else one.skin = new Material(shader) { hideFlags = HideFlags.DontSave };
        one.mesh = new Mesh { name = "Holy", hideFlags = HideFlags.DontSave }; one.mesh.MarkDynamic();
        one.mesh.SetVertexBufferParams(HolyArt.Room, new VertexAttributeDescriptor(VertexAttribute.Position), new VertexAttributeDescriptor(VertexAttribute.TexCoord0, VertexAttributeFormat.Float32, 4), new VertexAttributeDescriptor(VertexAttribute.TexCoord1, VertexAttributeFormat.Float32, 4));
        one.mesh.SetIndexBufferParams(HolyArt.Corners, IndexFormat.UInt16); one.mesh.subMeshCount = 1; one.mesh.bounds = Everywhere; return one;
    }
    void OnDestroy() { if (mesh) Destroy(mesh); if (skin) Destroy(skin); if (one == this) one = null; }

    static Act Start_(Kind kind, Fighter who, float life)
    {
        var h = Ready(); var a = h.spare.Count > 0 ? h.spare.Pop() : new Act(); a.kind = kind; a.who = who; a.by = null; a.tied = who; a.mark = null; a.at = who ? who.Drawn : Vector3.zero; a.from = a.way = Vector3.zero;
        a.own = seed = (seed + 7.31f) % 60; a.t = a.struck = a.blessing = 0; a.life = life; a.line = a.shed = 0; a.then = null; a.herbs = true; a.tone = 0; h.acts.Add(a); return a;
    }

    // ---------------------------------------------------------------- the calls

    /// <summary>Where her light comes from: the bone or object called "Lantern" on her model; as long as there is none, a little above the hand on the side of the enemy.</summary>
    public static Vector3 Lantern(Fighter f)
    {
        if (Find(f.transform, "Lantern") is { } l) return l.position;
        var hand = f.GetComponent<Animator>().GetBoneTransform(f.Right ? HumanBodyBones.LeftHand : HumanBodyBones.RightHand); return (hand ? hand.position : f.Drawn + Vector3.up * .8f) + Vector3.up * .35f;
    }
    /// <summary>What a light of hers stays on: the head of her staff ("Lantern"), or the hand given here while she has none.</summary>
    public static Transform Head(Fighter f, Transform hand) => Find(f.transform, "Lantern") is { } l ? l : hand;
    /// <summary>The head of the staff her light comes from, also when it lies on somebody else; without a staff in the fight, a little above that body.</summary>
    static Vector3 Staff(Fighter on, Vector3 at) { foreach (var h in Hero.Team) if (h && Find(h.transform, "Lantern") is { } l) return l.position; return at + Vector3.up * 1.2f; }
    static Transform Find(Transform t, string name) { if (t.name == name) return t; for (int i = 0; i < t.childCount; i++) if (Find(t.GetChild(i), name) is { } found) return found; return null; }

    /// <summary>A bolt of light flies to somebody and bursts there. Gives back the seconds it flies. met: called when it arrives, with whom it was meant for; that one may have fallen meanwhile.</summary>
    public static float Shoot(Vector3 from, Fighter target, System.Action<Fighter> met = null)
    {
        var a = Start_(Kind.Bolt, target, 0); a.from = a.at = from; a.goal = target.Drawn + Chest; a.way = (target.Drawn + Chest - from).normalized; a.then = met; return a.life = Mathf.Max(.12f, (target.transform.position + Chest - from).magnitude / Swift);
    }
    static readonly Vector3 Chest = Vector3.up * .72f;

    /// <summary>Only the burst of a bolt. away: where it flew.</summary>
    public static void Hit(Vector3 at, Vector3 away) { var a = Start_(Kind.Hit, null, HolyArt.HitTime); a.at = a.goal = at; a.goal.y = 0; a.way = away.sqrMagnitude > .001f ? away.normalized : Vector3.right; }

    /// <summary>A soft light where her spell leaves, which goes with it: the head of the staff, without one the hand (HolyHand.cs).</summary>
    public static void Glint(Fighter by, Transform hand) { var a = Start_(Kind.Glint, by, HolyArt.GlintTime); a.mark = hand; a.at = hand.position; HolyArt.Scatter(a.at, by.Aim * .9f, 0, 2, 5, .45f, .08f, .6f); }

    /// <summary>Third Light: a holy beam comes down on the one who is healed. healed: called when it arrives.</summary>
    public static void Third(Fighter ally, System.Action<Fighter> healed = null) { Start_(Kind.Heal, ally, HolyArt.HealTime).then = healed; Rays++; }

    /// <summary>She calls for Return to Light, for so many seconds.</summary>
    public static void Call(Fighter by, float seconds) { var a = Start_(Kind.Call, by, seconds + .35f); a.struck = seconds; }

    /// <summary>Sanctuary around one body. Call it for her and for the ally. seconds: how long it protects; it is seen a moment longer.</summary>
    public static void Sanctuary(Fighter who, float seconds) => Start_(Kind.Sanctuary, who, seconds + HolyArt.Linger);
    /// <summary>Herb Screen begins on this one.</summary>
    public static void Screen(Fighter who) { Start_(Kind.Screen, who, HolyArt.ScreenTime); HolyArt.Scatter(who.Drawn + Vector3.up * .3f, Vector3.up * .9f, 0, 2, 3, .5f, .4f, .8f); }
    /// <summary>A blow met the barrier of somebody: the petals on that side give way and shine. from: where the blow came from.</summary>
    public static void Met(Fighter who, Vector3 from) { if (one) foreach (var a in one.acts) if (a.kind == Kind.Sanctuary && a.who == who) { var d = from - a.at; d.y = 0; a.way = d.sqrMagnitude > .001f ? d.normalized : Vector3.right; a.line = 1; } }

    /// <summary>Only for checks: so much of every barrier is left, 0..1; below 0 usual.</summary>
    public static float Left = -1;
    /// <summary>A barrier of light around a body, for so many seconds. herbs: a barrier that Tansy gave, of leaves; else a ring in the colour of who gave it (from): ice for Isveig, steel for Severine and Reinhart, light for everybody else. vow: the one of Unbroken Vow, always whole; else the one of Return to Light, which loses a part of its halo with every sixth that is used up and goes when it is gone.</summary>
    public static void Barrier(Fighter who, float seconds, bool vow, bool herbs = false, Fighter from = null)
    {
        int line = vow ? 1 : 0, tone = from is Hero { job: Job.Frost } ? HolyArt.Iced : from is Hero { job: Job.Knight or Job.Guard, half: Hero.Half.None } ? HolyArt.Steeled : 0; foreach (var x in Ready().acts) if (x.kind == Kind.Barrier && x.who == who && x.line == line) { x.life = x.t + seconds + HolyArt.BarrierFall; x.herbs = herbs; x.tone = tone; return; }
        var a = Start_(Kind.Barrier, who, seconds + HolyArt.BarrierFall); a.line = line; a.herbs = herbs; a.tone = tone; a.struck = 1; a.shed = HolyArt.Sixths;
    }
    /// <summary>Something bad is taken off: motes and small petals rise from the body.</summary>
    public static void Cleansed(Fighter who) { Start_(Kind.Cleanse, who, HolyArt.CleanseTime); HolyArt.Scatter(who.Drawn + Vector3.up * .25f, Vector3.up * 1.5f, 0, 3, 8, .35f, .34f, .9f); }
    /// <summary>Weaken takes hold: a few petals sink from above the head.</summary>
    public static void Weakened(Fighter who) { Ready(); HolyArt.Scatter(who.Drawn + Vector3.up * 1.35f, Vector3.down * 1.1f, 0, 6, 3, .15f, .22f, .9f); }

    /// <summary>One of the pushes after Unbroken Vow. number: 1 to 3; wide: how far it reaches, metres.</summary>
    public static void Pulse(Fighter who, int number, float wide) { var a = Start_(Kind.Pulse, who, HolyArt.PulseTime); a.line = number; a.struck = wide; HolyArt.Scatter(who.Drawn + Vector3.up * .2f, Vector3.up * .5f, 0, 0, 5, 1.6f, .45f, .6f); }
    /// <summary>She is gone from one place and stands at another one, both on the floor.</summary>
    public static void Blink(Fighter who, Vector3 from, Vector3 to) { var a = Start_(Kind.Blink, null, HolyArt.BlinkTime); a.from = from; a.goal = to; HolyArt.Scatter(from + Vector3.up * .5f, Vector3.up * .6f, 1, 0, 6, .5f, .2f, .7f); }
    /// <summary>Unbroken Vow. line: 1 at 66 %, 2 at 33 %.</summary>
    public static void Vow(Fighter who, int line) { var a = Start_(Kind.Vow, who, HolyArt.VowTime); a.line = line; }

    /// <summary>Return to Light for somebody who has fallen: the beam, the way up, the landing. blessing: seconds the white light stays afterwards.
    /// stands: called when the body is on its way up from the knee (HolyArt.Stands). That is the moment to give the health back; before it the fighter must neither move nor be hurt.</summary>
    public static void Return(Fighter fallen, float blessing, System.Action<Fighter> stands = null)
    {
        foreach (var x in Ready().acts) if (x.kind == Kind.Return && x.who == fallen) return;          // already on the way
        var a = Start_(Kind.Return, fallen, HolyArt.Done); a.mark = Bone(fallen, HumanBodyBones.Hips); a.blessing = blessing; a.then = stands; Entrance.Begin(fallen);
    }
    public static bool Returning(Fighter f) { if (one) foreach (var a in one.acts) if (a.kind == Kind.Return && a.who == f) return true; return false; }

    /// <summary>Return to Light for somebody who still stands: the beam of a heal, broader, then the white light.</summary>
    public static void Grace(Fighter ally, float blessing) { Start_(Kind.Heal, ally, HolyArt.HealTime).line = 1; Rays++; if (blessing > 0) Bless(ally, blessing); }

    /// <summary>The white light of the buff. A new one never shortens one that still runs. ring: with the circle at the feet, for the ultimate; Third Remedy has none.</summary>
    public static void Bless(Fighter who, float seconds, bool ring = true)
    {
        foreach (var x in Ready().acts) if (x.kind == Kind.Blessed && x.who == who) { x.life = Mathf.Max(x.life, x.t + seconds); if (ring) x.line = 0; return; } Start_(Kind.Blessed, who, seconds).line = ring ? 0 : 1;
    }

    /// <summary>Everything goes at once: a new game begins.</summary>
    public static void Clear() { if (!one) return; foreach (var a in one.acts) one.Give(a); one.acts.Clear(); }

    static Transform Bone(Fighter f, HumanBodyBones b) => f.GetComponent<Animator>().GetBoneTransform(b);
    void Give(Act a) { a.who = a.by = null; a.mark = null; a.then = null; spare.Push(a); }

    // ---------------------------------------------------------------- one picture

    void LateUpdate()
    {
        float dt = Time.deltaTime; HolyArt.Clear(); HolyArt.Near = FollowCam.Near; HolyArt.Up = FollowCam.View * Vector3.up;
        for (int i = 0; i < acts.Count; i++)          // an effect may start another one while it plays; that one is drawn in the same picture
        {
            var a = acts[i]; a.t += dt; bool gone = a.tied && !a.who; if (!gone && a.who && a.kind != Kind.Bolt) a.at = a.who.Drawn;
            // Whoever leaves the field takes the light along, but softly.
            if (a.kind is Kind.Sanctuary or Kind.Blessed or Kind.Barrier && (gone || !a.who.Alive)) a.life = Mathf.Min(a.life, a.t + HolyArt.Falling);
            Draw(a, dt); Lamp(a);
        }
        for (int i = acts.Count - 1; i >= 0; i--) if (acts[i].t >= acts[i].life) { Give(acts[i]); acts.RemoveAt(i); }
        HolyArt.Drift(dt); int n = Corners = HolyArt.Bake(); if (n == 0 || !skin) return;
        mesh.SetVertexBufferData(HolyArt.Points, 0, 0, HolyArt.Count, 0, Quiet); mesh.SetIndexBufferData(HolyArt.Order, 0, 0, n, Quiet); mesh.SetSubMesh(0, new SubMeshDescriptor(0, n) { vertexCount = HolyArt.Count, bounds = Everywhere }, Quiet);
        Graphics.DrawMesh(mesh, Matrix4x4.identity, skin, 0, null, 0, null, false, false);
    }

    /// <summary>Her light falls on whoever stands beside it: how far and how strongly for each kind. It swells and fades with the effect.</summary>
    static void Lamp(Act a)
    {
        var (reach, power) = a.kind switch { Kind.Bolt => (.9f, .5f), Kind.Hit => (1.2f, .6f), Kind.Heal => (1.6f, .8f), Kind.Call => (1.8f, .6f), Kind.Sanctuary => (1.9f, .55f), Kind.Vow => (2.2f, .9f), Kind.Return => (2.2f, 1), Kind.Pulse => (1.8f, .5f), Kind.Blink => (1.1f, .4f), Kind.Glint => (.8f, .4f), Kind.Barrier => (1, .25f), Kind.Blessed => (1, .22f), _ => (0, 0f) };
        if (power <= 0) return; bool gold = a.kind == Kind.Barrier && !a.herbs; Glows.Put(a.lamp, a.at + Vector3.up * .6f, reach, gold ? a.tone == HolyArt.Iced ? new Color(.55f, .80f, 1) : a.tone == HolyArt.Steeled ? new Color(.82f, .86f, .95f) : new Color(1, .93f, .78f) : new Color(.55f, .85f, .35f), power * (gold ? 1 : .6f) * Mathf.SmoothStep(0, 1, a.t / .18f) * Mathf.SmoothStep(0, 1, (a.life - a.t) / .35f));
    }

    /// <summary>True once, when the effect passes this moment.</summary>
    static bool Passed(Act a, int step, float when) { if (a.shed != step || a.t < when) return false; a.shed++; return true; }

    /// <summary>Tells HolyArt which other barriers stand near this one. Those that came earlier or go later count fully all the time, a later one swells in and an earlier end lets go, so no petal jumps.</summary>
    void Neighbours(Act a)
    {
        HolyArt.Beside = 0; foreach (var b in acts)
        {
            if (b == a || b.kind != Kind.Sanctuary || HolyArt.Beside >= HolyArt.Others.Length) continue; float left = b.life - b.t, w = (b.t >= a.t - .05f ? 1 : Mathf.SmoothStep(0, 1, b.t / .5f)) * (left >= a.life - a.t - .05f ? 1 : Mathf.SmoothStep(0, 1, left / HolyArt.Falling));
            var p = b.who ? b.who.Drawn : b.at; HolyArt.Others[HolyArt.Beside++] = new Vector4(p.x, 0, p.z, w);
        }
    }

    void Draw(Act a, float dt)
    {
        Vector3 up = Vector3.up, near = HolyArt.Near; float u = Mathf.Clamp01(a.t / Mathf.Max(.01f, a.life));
        switch (a.kind)
        {
            case Kind.Bolt:
                if (a.who) a.goal = a.who.Drawn + Chest; var goal = a.goal; var was = a.at; a.at = Vector3.Lerp(a.from, goal, u) + up * (.18f * Mathf.Sin(u * Mathf.PI)); if ((a.at - was).sqrMagnitude > 1e-6f) a.way = (a.at - was).normalized;
                if (u >= 1) { Hit(goal - a.way * .12f, a.way); HolyArt.Scatter(goal, a.way * 2.6f, 2, 8, 6, 1.2f, .12f, .95f); var then = a.then; a.then = null; if (a.who) then?.Invoke(a.who); return; }
                HolyArt.Bolt(a.at, a.way, .16f, a.own, a.t); break;
            case Kind.Hit: HolyArt.Hit(a.at, a.way, a.goal, .62f, a.own, a.t); break;
            case Kind.Heal:
                if (Passed(a, 0, Carry)) { var ally = a.who; var then = a.then; a.then = null; HolyArt.Scatter(a.at + up * .9f, up * .5f, 0, 0, 8, .4f, .30f); if (ally) then?.Invoke(ally); }
                HolyArt.Heal(a.at, a.own, a.t, a.line == 1); break;
            case Kind.Call:
                if (a.who is Hero { Casting: false }) a.life = Mathf.Min(a.life, a.t + .2f);
                if (a.t > .3f * (a.shed + 1) && a.t < a.struck) { a.shed++; HolyArt.Scatter(a.at + up * .2f, up * 1.1f, 0, 0, 4, .25f, .55f); }
                HolyArt.Call(a.at, a.who ? Lantern(a.who) : a.at + up, a.own, a.t, a.struck); break;
            case Kind.Sanctuary:
                if (Passed(a, 0, .15f)) HolyArt.Scatter(a.at + up * .3f, up * .8f, 4, 3, 4, .7f, .9f);
                // Swells within a few pictures instead of jumping, then dies away.
                if (a.line == 1) { a.struck = Mathf.MoveTowards(a.struck, 1, dt * 14); if (a.struck >= 1) a.line = 0; } else a.struck *= Mathf.Exp(-5 * dt);
                Neighbours(a); HolyArt.Sanctuary(a.at, a.t, a.life - a.t, a.struck, a.way, a.own); break;
            case Kind.Screen: HolyArt.Screen(a.at, a.own, a.t); break;
            case Kind.Pulse: HolyArt.Pulse(a.at, a.line, a.struck, a.own, a.t); break;
            case Kind.Blink: HolyArt.Blink(a.from, a.goal, a.own, a.t); break;
            case Kind.Vow:
                if (Passed(a, 0, .1f)) HolyArt.Scatter(a.at + up * .5f, up * .6f, 8, 4, 4, 1.5f, .3f);
                HolyArt.Vow(a.at, Staff(a.who, a.at), a.line, a.own, a.t); break;
            case Kind.Return:
                if (Passed(a, 0, .5f)) HolyArt.Scatter(a.at + up * .4f, up * 1.6f, 5, 3, 6, .6f, .5f);
                if (Passed(a, 1, HolyArt.Lands)) { HolyArt.Scatter(a.at + up * .2f, up * .5f, 7, 6, 6, 1.4f, .4f); FollowCam.Kick(.10f); }
                if (Passed(a, 2, HolyArt.Stands)) { var then = a.then; a.then = null; if (a.who) { then?.Invoke(a.who); if (a.blessing > 0) Bless(a.who, a.blessing); } }
                HolyArt.Return(a.at, a.mark ? a.mark.position : a.at + up * .5f, a.own, a.t); break;
            case Kind.Blessed: HolyArt.Blessed(a.at, 1.4f, a.own, a.t, a.life - a.t, a.line == 0); break;
            case Kind.Cleanse: HolyArt.Cleanse(a.at, a.own, a.t); break;
            case Kind.Glint: if (a.mark) a.at = a.mark.position; HolyArt.Glint(a.at, a.own, a.t); break;
            case Kind.Barrier:
                float share = Left >= 0 ? Left : a.line == 1 ? 1 : a.who is Hero h ? h.LightShare : 0; if (share <= 0) a.life = Mathf.Min(a.life, a.t + HolyArt.BarrierFall); else { if (share < a.struck - .001f) a.blessing = 1; a.struck = Mathf.MoveTowards(a.struck, share, dt * 1.5f); }
                while (a.shed > 0 && a.struck * HolyArt.Sixths <= a.shed - 1 + .001f && share < 1) { a.shed--; if (a.herbs) HolyArt.Scatter(HolyArt.Sixth(a.at, a.shed), up * .3f, 0, 0, 4, .7f, .05f, .6f); else HolyArt.Motes(HolyArt.Sixth(a.at, a.shed), up * .3f, 4, .7f, .05f, .6f, a.tone); }          // a part is gone: it leaves as motes
                HolyArt.Barrier(a.at, Staff(a.who, a.at), a.own, a.t, a.life - a.t, a.struck, a.blessing, a.herbs, a.tone); a.blessing *= Mathf.Exp(-7 * dt); break;
        }
    }
}
