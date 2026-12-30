using System.Collections.Generic;
using UnityEngine;

/// <summary>How the soldiers look in the fight (rules: FoeWatch.cs): the stance behind the shield, the thrust of the spear over the shield in front, the cuts of the swords, the captain who points the way. They are people: whoever is beaten gets up again and runs away. Looks only; when a blow lands and how hard it is stands in Foe.cs and FoeWatch.cs.
/// The weapon is in the left hand of the body and the shield on the right arm, so facing left, as enemies nearly always do, the shield is in front. Every pose is drawn for that side and turned over for the other one (Over_, Unquiet.Crossed).</summary>
public partial class Foe
{
    /// <summary>One of a squad by its body, silver or golden.</summary>
    public bool Soldier => Rank != Watch.None || Halberd;
    /// <summary>The captain of the silver kingdom (FoeMini.cs): silver like his soldiers, and as they he is beaten, not killed. His halberd is in the right hand, theirs are in the left, so his poses are turned over the other way.</summary>
    bool Halberd => Boss == Mini.Captain;
    Watch Rank => RankOf(kind); bool Long_ => Rank == Watch.Spear;
    string armed; void Arm_()
    {
        Sign_(); if (armed == kind) return; armed = kind; if (!Soldier || ArmAfar_()) return; if (Halberd) { poser.Hold(HumanBodyBones.RightHand, new Vector3(-Mathf.Sin(.30f), 0, Mathf.Cos(.30f)), 1.33f, .67f, new Vector3(.30f, .95f, .05f)); return; } float lean = Long_ ? .30f : 1; var axis = new Vector3(-Mathf.Sin(lean), 0, Mathf.Cos(lean));
        poser.Hold(HumanBodyBones.LeftHand, axis, Long_ ? 1.32f : Rank == Watch.Captain ? Golden ? .62f : .80f : .50f, Long_ ? .52f : .1f, Long_ ? new Vector3(.30f, .95f, .05f) : null);          // a spear is carried upright, a sword follows the hand
    }

    static Vector3 V(float x, float y, float z) => new(x, y, z);
    /// <summary>The same pose with the weapon hand here and the weapon pointing there.</summary>
    static Pose Wield(Pose p, Vector3 staff, Vector3 hand, Vector3 elbow) { var q = Pose.Mix(p, p, 0); q.staff = staff.normalized; q.aim = 1; q.rear = hand; q.rearElbow = elbow; q.open = 0; return q; }

    static readonly Color Silver = new(.50f, .66f, .98f); protected override bool Shines(Transform limb) => Soldier;          // steel, no fire (Steel.cs)

    // ---- standing
    static readonly (Pose up, Pose low)
        Sentry = Armoury(V(.62f, -.30f, .02f), V(-.2f, -.6f, -1), V(.20f, -.50f, .46f), V(-.7f, -.6f, 1), V(.80f, .55f, .10f)),
        Pikeman = Armoury(V(.46f, -.50f, -.05f), V(-.3f, -.6f, -1), V(.40f, -.36f, .40f), V(-.4f, -.8f, 1), V(.30f, .95f, .05f)),
        Officer = Armoury(V(.10f, -.72f, -.34f), V(-.8f, -.4f, -1), V(.42f, -.44f, .42f), V(-.4f, -.8f, 1), V(.55f, .82f, .10f)),
        // In the line: low behind the shield, only the eyes over its rim, the sword ready beside it.
        Wall = (Shut(.80f), Shut(.77f));
    static (Pose, Pose) Armoury(Vector3 lead, Vector3 leadElbow, Vector3 rear, Vector3 rearElbow, Vector3 staff)
    {
        var (up, low) = Both(lead, leadElbow, rear, rearElbow, 2, 4, 40, 34); return (Wield(up, staff, rear, rearElbow), Wield(low, staff, rear, rearElbow));
    }
    static Pose Shut(float high) => Wield(new() { hip = new(-.02f, high), pelvis = 6, turn = 42, chest = 12, twist = 34, lead = V(.60f, -.02f, .12f), leadElbow = V(-.1f, -.6f, -1), leadFoot = V(.40f, 0, -.10f), rearFoot = V(-.40f, 0, .10f), rearHeel = 14, leadKnee = V(1, 0, .2f), rearKnee = V(.2f, 0, 1) }, V(1, .22f, .05f), V(-.02f, -.06f, .56f), V(-1, -.1f, .7f));
    /// <summary>The captain points the way with his sword.</summary>
    static readonly Pose Onward = Wield(new() { hip = new(.04f, .93f), pelvis = 2, turn = 34, chest = -4, twist = 10, lead = V(-.10f, -.70f, -.35f), leadElbow = V(-1, -.2f, -.6f), leadFoot = V(.36f, 0, -.05f), rearFoot = V(-.30f, 0, .08f), rearHeel = 10 }, V(.95f, .30f, 0), V(.90f, .36f, .10f), V(0, -.6f, .8f));

    bool Sentinel => post == Watch.Guard && InLine;
    /// <summary>He gives the sign when the line begins to march, and every few seconds after it; on a golden captain's sign the spears strike.</summary>
    bool Signals => Rank == Watch.Captain && InLine && Since % (Golden ? VolleyEvery : 5.5f) < (Golden ? .9f : 1.1f);
    static float marchedAt; bool signed; void Sign_() { bool now = Alive && Signals; if (now && !signed) Sound.Play(Cue.SteelSign); signed = now; }
    Pose Drawn_(bool low)
    {
        if (Halberd) { var h = low ? Pikeman.low : Pikeman.up; return Right ? Armed(h) : Crossed(Armed(h)); } if (Afar_) return Stands_(low); if (Sentinel) return Armed(low ? Wall.low : Wall.up); if (Signals) return Armed(Onward);
        var p = Rank switch { Watch.Guard => Sentry, Watch.Spear => Pikeman, _ => Officer }; return Armed(low ? p.low : p.up);
    }

    // ---- blows: by the names of the common ones, whose moments they keep
    static readonly Pose Reach_ = Poses.Find("hit2").hit, Back_ = Poses.Find("hit2").coil;
    static Pose Lunge(Vector3 staff, Vector3 hand, float chest, float hip) { var p = Wield(Reach_, staff, hand, V(0, -.6f, .8f)); p.chest = chest; p.pelvis = 12; p.hip = new(.26f, hip); p.lead = V(-.42f, -.30f, -.40f); p.leadElbow = V(-1, .1f, -.5f); p.leadHeel = 0; return p; }
    static Pose Coiled(Vector3 staff, Vector3 hand, float hip) { var p = Wield(Back_, staff, hand, V(-1, .3f, .5f)); p.hip = new(-.22f, hip); p.lead = V(.66f, .10f, -.05f); p.leadHeel = 0; return p; }
    static global::Blow Sword(string like, Vector3 coil, Vector3 way, Vector3 hit) { var b = Poses.Find(like); Pose W(Pose p, Vector3 staff) => p == null ? null : Wield(p, staff, p.rear, p.rearElbow); return new global::Blow { part = b.part, swing = b.swing, coil = W(b.coil, coil), way = W(b.way, way), hit = W(b.hit, hit) }; }
    static readonly global::Blow
        // Over the shoulder of the one in front, a little downwards; and low, past his hip.
        High = new() { part = global::Blow.Part.RearHand, coil = Coiled(V(1, -.06f, .02f), V(-.34f, .30f, .34f), .74f), hit = Lunge(V(1, -.13f, 0), V(.97f, .20f, .02f), 22, .66f) },
        Low = new() { part = global::Blow.Part.RearHand, coil = Coiled(V(1, .04f, .05f), V(-.46f, -.26f, .34f), .66f), hit = Lunge(V(1, .03f, 0), V(.98f, -.08f, .02f), 30, .58f) },
        Down = Sword("hit3", V(-.50f, .84f, .20f), V(.35f, .93f, .10f), V(.94f, -.30f, 0)),
        Up_ = Sword("hit8", V(-.55f, -.45f, .55f), V(.70f, -.45f, .35f), V(.45f, .88f, 0)),
        Across = new() { part = global::Blow.Part.RearHand, swing = 90, coil = Wield(Poses.Find("hit3").coil, V(-.45f, .30f, .85f), V(-.40f, .12f, .78f), V(-1, .2f, .4f)), hit = Lunge(V(.86f, .02f, -.50f), V(.88f, .06f, -.26f), 24, .64f) },
        // With the shield.
        Bash = new() { part = global::Blow.Part.LeadHand, coil = Shield(-.14f, 20, 8, V(.22f, .02f, -.05f)), hit = Shield(.24f, 78, 20, V(.94f, .10f, 0)) };
    static Pose Shield(float ahead, float twist, float chest, Vector3 hand) => Wield(new() { hip = new(ahead, .70f), pelvis = 8, turn = 56, chest = chest, twist = twist, lead = hand, leadElbow = V(-.3f, -.6f, -.8f), leadFoot = V(ahead > 0 ? .62f : .34f, 0, -.04f), rearFoot = V(ahead > 0 ? -.62f : -.46f, 0, .1f), rearHeel = ahead > 0 ? 42 : 16 }, V(.40f, .85f, .30f), V(-.24f, -.40f, .44f), V(-1, -.2f, .6f));

    /// <summary>The same blow for the other side: the arms change places, the chest turns the other way into it.</summary>
    static global::Blow Over_(global::Blow b)
    {
        if (over.TryGetValue(b, out var o)) return o; static Vector3 N(Vector3 v) => new(v.x, v.y, -v.z);
        static Pose P(Pose p) { if (p == null) return null; var q = Pose.Mix(p, p, 0); q.lead = N(p.rear); q.rear = N(p.lead); q.leadElbow = N(p.rearElbow); q.rearElbow = N(p.leadElbow); q.staff = N(p.staff); q.turn = Mathf.Clamp(100 - p.turn, 14, 90); q.twist = Mathf.Clamp(90 - p.twist, -18, 116); return q; }
        return over[b] = new global::Blow { part = b.part == global::Blow.Part.RearHand ? global::Blow.Part.LeadHand : global::Blow.Part.RearHand, swing = b.swing, coil = P(b.coil), way = P(b.way), hit = P(b.hit), back = P(b.back), wide = P(b.wide) };
    }
    static readonly Dictionary<global::Blow, global::Blow> over = new();
    protected override global::Blow Own(in Strike s)
    {
        if (!Soldier) return null; if (Afar_ && Shot_(s) is { } shot) return Right ? Over_(shot) : shot; if (s.art is not (Art.None or Art.Own)) return null; if (Halberd) { var cut = s.name == "hit9" ? Across : s.name == "hit8" ? Low : High; if (poser.Pole != null) poser.Pole.Struck = Time.frameCount; return Right ? cut : Over_(cut); } if (poser.Pole != null) poser.Pole.Struck = Time.frameCount;
        var b = Pole_ ? s.name is "hit3" or "hit9" ? High : Low : s.name switch { "hit3" => Down, "hit9" => Across, "hit8" => Rank == Watch.Guard ? Bash : Up_, _ => Low }; return Right ? Over_(b) : b;
    }

    // ---- beaten, not killed
    const float Lies_ = 1.0f, Rises_ = .45f, Flight = 5.6f;          // seconds he lies and gets up; metres a second he runs away
    float fled = -1; protected override bool Flees => fled >= 0;
    static readonly Pose Scramble = new() { hip = new(-.04f, .56f), pelvis = 34, turn = 60, chest = 52, twist = 58, lead = new(.40f, -.70f, .1f), rear = new(.10f, -.72f, .3f), leadFoot = new(.34f, 0, -.05f), rearFoot = new(-.48f, 0, .1f), rearHeel = 44 };
    protected override Pose Gathering => fled is >= 0 and < Rises_ ? Scramble : null;
    /// <summary>What he holds flies out of his hand the way he is struck; the shield is strapped to his arm and stays.</summary>
    void LetGo_()
    {
        if (!Soldier || poser?.Pole is not { Gone: false } pole) return; pole.Gone = true; var held = pole.Hand.Find(Dropped.Bone); if (!held) return;
        held.gameObject.AddComponent<Dropped>().Begin(this, pole.Axis, new Vector3((transform.position.x < 0 ? .5f : -.5f) * Random.Range(.4f, 1.2f), Random.Range(2.2f, 3.2f), -Random.Range(.5f, 1.3f)), transform.position.y);
    }
    /// <summary>A beaten soldier gets up, leaves his weapon and runs off the court on his own side. False: he still lies, or this enemy is none of the soldiers.</summary>
    bool Flee_()
    {
        if (!Soldier) return false; float dt = Time.deltaTime; down += dt; if (down < Lies_ || flying_) { Tick(Vector3.zero); return true; }
        if (fled < 0) { fled = 0; body.speed = 1; Lower(false); } fled += dt; if (fled < Rises_) return true;
        Play("run", .1f); var way = new Vector3(1, 0, Mathf.Clamp(-transform.position.z * .1f, -.3f, .3f)).normalized; Head(way); transform.position += way * (Flight * Mathf.Clamp01((fled - Rises_) * 4) * dt);
        if (transform.position.x > Edge + 3) Destroy(gameObject); return true;
    }
}
