using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>Says when the effects of Isveig, Amarante and Solenne appear (the moments of their skills, their sweeps, the hits that land, the freeze) and draws all of them as one mesh, one draw (Crafts.cs says what they are, Resources/Crafts.shader paints them).</summary>
[DefaultExecutionOrder(412)]
public class CraftsDraw : MonoBehaviour
{
    static CraftsDraw one; Mesh mesh; Material skin; static readonly Bounds Everywhere = new(Vector3.zero, Vector3.one * 1e4f);
    const MeshUpdateFlags Quiet = MeshUpdateFlags.DontRecalculateBounds | MeshUpdateFlags.DontValidateIndices | MeshUpdateFlags.DontNotifyMeshUsers | MeshUpdateFlags.DontResetBoneBounds;

    /// <summary>What goes on as long as something holds: the ice around a frozen body, the stance, the night, the skill that is under way.</summary>
    class Held { public Fighter who; public int tag, turn; public Foe[] hooked; }
    static readonly List<Held> frozen = new(), stances = new(), nights = new(), turns = new();
    static int tags; float cold;

    static bool Ready()
    {
        if (one) return one.skin; if (!Application.isPlaying) return false; one = new GameObject("Crafts").AddComponent<CraftsDraw>(); Crafts.Clear(); frozen.Clear(); stances.Clear(); nights.Clear(); turns.Clear();
        var shader = Resources.Load<Shader>("Crafts"); if (!shader || !shader.isSupported) { Debug.LogWarning("Crafts.shader is missing"); return false; }
        one.skin = new Material(shader) { hideFlags = HideFlags.DontSave }; var m = one.mesh = new Mesh { name = "Crafts", hideFlags = HideFlags.DontSave }; m.MarkDynamic();
        m.SetVertexBufferParams(Crafts.Room, new VertexAttributeDescriptor(VertexAttribute.Position), new VertexAttributeDescriptor(VertexAttribute.Color, VertexAttributeFormat.Float32, 4), new VertexAttributeDescriptor(VertexAttribute.TexCoord0, VertexAttributeFormat.Float32, 2), new VertexAttributeDescriptor(VertexAttribute.TexCoord1, VertexAttributeFormat.Float32, 2));
        m.SetIndexBufferParams(Crafts.Corners, IndexFormat.UInt16); m.subMeshCount = 1; m.bounds = Everywhere; return true;
    }
    void OnDestroy() { if (mesh) Destroy(mesh); if (skin) Destroy(skin); if (one == this) { one = null; Crafts.Clear(); } }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Listen() { Hero.Acted -= Moment; Hero.Acted += Moment; Fighter.Froze -= Freezes; Fighter.Froze += Freezes; Hits.Signed -= Lands; Hits.Signed += Lands; }

    // ---------------------------------------------------------------- what every one of them has

    static void Lands(Fighter who, Hits.Mark m)
    {
        if (!Ready()) return; var grade = m.size switch { Hits.Size.Flinch => 0, Hits.Size.Heavy => 2, Hits.Size.Great => 3, _ => 1 };
        Crafts.Hit(m.look, m.at, m.way, grade); if (grade >= 2) { var foot = who.Drawn; foot.y = 0; Marks.Put(Marks.Kind.Cracks, foot, .3f + .12f * grade, m.look == Hits.Look.Ice ? 3 : m.look == Hits.Look.Night ? 4 : 5); }
    }
    /// <summary>A blow of one of them is thrown: its sweep, or its thrust.</summary>
    public static void Blow(Fighter f, in Fighter.Strike s, float? roll, Vector3 from, Transform limb)
    {
        if (!Ready() || f is not Hero h) return; var craft = Hits.Own(h); var tip = limb.position; var here = h.transform.position;
        if (craft == Hits.Look.Steel && s.far >= Hero.DrawnFar - .01f) { Crafts.DrawnCut(here, h.Aim, s.far); return; }
        if (craft == Hits.Look.Ice && s.far > 1.8f) { Crafts.Turn(h.transform, here, s.far, .34f, 0, 1); return; }
        if (roll is not { } r) { Crafts.Thrust(craft, limb.parent ? limb.parent.position : from, tip, s.heavy); return; }
        var way = tip - from; float far = way.magnitude; way = way.normalized; var back = Vector3.ProjectOnPlane(Vector3.Cross(h.transform.forward, Vector3.up), way).normalized;
        var turn = Slashes.Open(Quaternion.AngleAxis(r * (h.Right ? 1 : -1), way) * Quaternion.LookRotation(back, Vector3.Cross(back, way)), way, FollowCam.Near);
        Crafts.Swing(craft, from, turn * Vector3.right, turn * Vector3.up, Mathf.Max(far * 1.15f, .66f), s.heavy, h.transform);
    }
    /// <summary>A blow was stopped by her. away: from the one who struck to her.</summary>
    public static void Guard(Hits.Look craft, Vector3 at, Vector3 away, bool perfect) { if (Ready()) Crafts.Guard(craft, at, -away, perfect); }
    /// <summary>She rises again. False: she is not one of these.</summary>
    public static bool Rise(Hero h) { var craft = Hits.Own(h); if (craft == Hits.Look.Fire || !Ready()) return false; Crafts.Rise(craft, h.transform.position); return true; }

    // ---------------------------------------------------------------- the moments of their skills

    static void Freezes(Fighter f, Hero by)
    {
        if (by.job != Job.Frost || !Ready()) return; var h = new Held { who = f, tag = ++tags }; frozen.Add(h);
        Crafts.Frozen(f.transform.position, Mathf.Max(.9f, f.transform.lossyScale.y), h.tag); foreach (var x in Hero.Team) if (x && x.Alive) Crafts.Cooled(x.transform.position);
    }
    static Held Of(List<Held> list, Fighter who) { foreach (var x in list) if (x.who == who) return x; var h = new Held { who = who }; list.Add(h); return h; }
    static Transform Hand(Hero h, HumanBodyBones bone) { var a = h.GetComponent<Animator>(); var t = a && a.isHuman ? a.GetBoneTransform(bone) : null; return t ? t : h.transform; }

    static void Moment(Hero h)
    {
        var craft = Hits.Own(h); if (craft == Hits.Look.Fire || !Ready()) return;
        Vector3 here = h.transform.position, at = h.ActAt; float time = h.ActFor;
        switch (h.Act)
        {
            case "haul":
            {
                var t = Of(turns, h); t.hooked = h.Hooks_(); int side = 1;
                foreach (var f in t.hooked) { Crafts.Haul(Hand(h, side > 0 ? HumanBodyBones.RightHand : HumanBodyBones.LeftHand), f.transform, f.transform.position, time, false, side); side = -side; }
                if (t.hooked.Length == 0) Crafts.Haul(Hand(h, HumanBodyBones.RightHand), null, here + h.Aim * 3, time, false, 1);
                break;
            }
            case "hauled":
            {
                var t = Of(turns, h); int side = 1; if (t.hooked != null) foreach (var f in t.hooked) if (f) { Crafts.Haul(Hand(h, side > 0 ? HumanBodyBones.RightHand : HumanBodyBones.LeftHand), f.transform, f.transform.position, time, true, side); side = -side; }
                break;
            }
            case "ring": Of(turns, h).turn = 0; Crafts.RingBegins(here, Hero.RingWide, time + Hero.RingTurns * .34f); break;
            case "turn": Crafts.Turn(h.transform, here, Hero.RingWide, time, Of(turns, h).turn++); break;
            case "crash": Crafts.Crash(here, Hero.RingWide, time); break;
            case "shards": Crafts.Shatter(at, Hero.ShardWide, time); break;

            // Her parry itself is the block that Fx.Block shows (Guard above).
            // Reinhart and Suyin.
            case "stand": Crafts.Rampart(here, Hero.StandWide, time, false); break;
            case "wall": Crafts.Rampart(here, Hero.UnbrokenWide, time, true); break;
            case "draw": Crafts.Drawn(here, Hero.DrawWide, time); break;
            case "cross": Crafts.Crossing(at, time); break;

            case "riposte": Crafts.Riposte(here, at - here, Hero.RiposteWide, Hero.RiposteHalf); break;
            case "stance": Crafts.Stance(here, Hero.StanceWide, time); break;
            case "sheathe": Crafts.Sheathe(here, at, Hero.SeverHalf, time); break;
            case "sever": Crafts.Sever(here, at, Hero.SeverHalf); foreach (var x in Hero.Team) if (x && x.Alive) Crafts.Covered(x.transform.position, .2f); break;

            case "point": Crafts.Pointing(Hand(h, HumanBodyBones.RightHand).position); Crafts.Falls(at, time, 1); break;
            case "sweep":
            {
                var way = at - here; way.y = 0; way.Normalize(); var side = new Vector3(-way.z, 0, way.x) * Hero.SweepApart;
                Crafts.Pointing(Hand(h, HumanBodyBones.RightHand).position); Crafts.Falls(at - side, time, .85f); Crafts.Falls(at, time, .85f); Crafts.Falls(at + side, time, .85f); break;
            }
            case "star": Crafts.StarLands(at, Hero.StarWide_ * .9f); break;
            case "dark": Crafts.Pointing(Hand(h, HumanBodyBones.RightHand).position); Crafts.Seeds(at, time); break;
            case "draws": Crafts.Draws(at, Hero.DarkDraws, time); break;
            case "bursts": Crafts.Collapses(at, Hero.DarkWide); Crater.Dig(at, .25f, 0); break;
            case "night": { var n = Of(nights, h); n.tag = ++tags; Crafts.Pointing(Hand(h, HumanBodyBones.RightHand).position); Crafts.Night(at, Hero.NightWide, time, n.tag); break; }
            case "burst": Crafts.Bursts(at, h.ActOn ? h.ActOn.NightStars : 1); break;
            case "dawn": { var n = Of(nights, h); Crafts.End(n.tag); n.tag = 0; Crafts.Dawn(at, Hero.NightWide); break; }
        }
    }

    // ---------------------------------------------------------------- every picture

    void LateUpdate()
    {
        for (int i = frozen.Count - 1; i >= 0; i--) if (!frozen[i].who || !frozen[i].who.Frozen) { if (frozen[i].who) Crafts.Shatter(frozen[i].who.transform.position, .8f, 0); Crafts.End(frozen[i].tag); frozen.RemoveAt(i); }
        bool ice = false;
        foreach (var h in Hero.Team)
        {
            if (!h) continue; ice |= h.job == Job.Frost;
            if (h.Stancing) { var s = Of(stances, h); if (s.tag == 0) { s.tag = ++tags; Crafts.Guarding(h.transform, h.StanceLeft, s.tag); } }
        }
        for (int i = stances.Count - 1; i >= 0; i--) if (!(stances[i].who is Hero { Stancing: true })) { Crafts.End(stances[i].tag); stances.RemoveAt(i); }
        for (int i = nights.Count - 1; i >= 0; i--) if (nights[i].tag != 0 && !(nights[i].who is Hero { Casting: true })) { Crafts.End(nights[i].tag); nights[i].tag = 0; }          // broken off: the night goes too
        if (ice && (cold -= Time.deltaTime) <= 0) { cold = .35f; foreach (var f in Fighter.All) if (f is Foe { Alive: true, Frozen: false } r && r.ChillStacks > 0) Crafts.Chilled(r.transform.position, r.ChillStacks); }
        int n = Crafts.Step(Time.deltaTime, FollowCam.Near); if (n == 0 || !skin) return;
        mesh.SetVertexBufferData(Crafts.Points, 0, 0, Crafts.Count, 0, Quiet); mesh.SetIndexBufferData(Crafts.Order, 0, 0, n, Quiet); mesh.SetSubMesh(0, new SubMeshDescriptor(0, n) { vertexCount = Crafts.Count, bounds = Everywhere }, Quiet);
        Graphics.DrawMesh(mesh, Matrix4x4.identity, skin, 0, null, 0, null, false, false);
    }
}
