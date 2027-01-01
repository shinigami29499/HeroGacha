using UnityEngine;

/// <summary>Where Solenne's own moves (SolenneMoves.cs) come into the fight. All of it only on her own body, which has the empty hands of NightHands.cs: on a borrowed one she moves like everybody.</summary>
public partial class Hero
{
    /// <summary>Her own body.</summary>
    bool Conjures => Frame.Night != null;

    string gesture; Pose gestureFrom; float gestureAt = -9, gestureFor, gestureSeen = -9, flickAt = -9; Vector3 gestureTo;          // what her hand is doing, the pose it began in, when, how long until it counts, the picture before, the last burst of night stars, the place
    /// <summary>Her stars leave a blow that has a wind-up of its own (Shoot_): the finger rises in it and comes down with the star.</summary>
    protected override bool Freely => Conjures && move != null && strike.art == Art.Bolt;
    bool pointed;          // the star of this shot has been called, so its place is known
    /// <summary>For the checks: the moment her hand is in now, how many seconds it has lasted, after how many it counts, and the place it is meant for.</summary>
    public string Gesture => gesture; public float Gestured => Time.time - gestureAt; public float GestureFor => gestureFor; public Vector3 GestureTo => gestureTo;
    /// <summary>The pose of what Acts tells of her now (HeroNight.cs); null: nothing. Her stars tell of themselves in between, and that does not end what her hand is doing. While she runs only her arms do it (Glides_).</summary>
    Pose Gestures_
    {
        get
        {
            if (!Conjures || Runs) return null; if (Gestured_() is not { } p) return null; if (gestureRan < Time.frameCount - 1) return Time.time - calmAt < .16f ? Pose.Mix(calmFrom, p, Mathf.SmoothStep(0, 1, (Time.time - calmAt) / .16f)) : p;
            // The run has just ended: what is nearly over is over, the rest goes on out of the run.
            gestureRan = -9; if (gesture is "point" or "sweep" && Time.time - gestureAt > gestureFor + .10f) { gesture = null; return null; } calmFrom = Pose.Mix(Posed, Posed, 0); calmAt = Time.time; return calmFrom;
        }
    }
    int gestureRan = -9; Pose calmFrom; float calmAt = -9;

    Pose Gestured_()
    {
        if (!Alive) { gesture = null; return null; }
        if (Freely && raised < strike.windup && (gesture is not ("point" or "sweep") || pointed)) { Begin((shots + 1) % 2 == 0 ? "sweep" : "point", Time.time, strike.windup + .45f); pointed = false; }
        if (Act is "point" or "sweep" && ActedAt != toldAt && Time.time - ActedAt < .2f) { toldAt = ActedAt; if (gesture != Act || pointed) Begin(Act, ActedAt, ActFor); pointed = true; gestureTo = ActAt; gestureFor = ActedAt + ActFor - gestureAt; }
        if (Act is "dark" or "night" or "dawn" && ActedAt != toldAt && Time.time - ActedAt < .2f) { toldAt = ActedAt; Begin(Act, ActedAt, ActFor); }
        if (gesture == null) return null; float t = Time.time - gestureAt; bool broken = gesture is "point" or "sweep" && !pointed && !Freely || gesture is "dark" or "night" && !casting && t < gestureFor || gesture == "night" && !casting || Time.time - gestureSeen > .1f && t > .1f;          // broken off, or somebody has struck her meanwhile
        gestureSeen = Time.time; if (broken || t > gestureFor + .58f && gesture != "night") { gesture = null; return null; }
        if (gesture == "night" && Act == "burst") flickAt = ActedAt;
        if (gesture == "point" && pointed) { var way = transform.InverseTransformDirection(gestureTo - transform.position).normalized; Frame.Night.Aim(gestureTo, Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.50f, .93f, t / gestureFor)) * (1 - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(gestureFor + (Runs ? .03f : .16f), gestureFor + (Runs ? .15f : .34f), t))) * Mathf.InverseLerp(-.6f, -.2f, way.z)); }          // not behind her back, and once she runs only until the star is down
        return gesture switch
        {
            "point" => SolenneMoves.Points(gestureFrom, t, Frame.Night.Toward(gestureTo, Right), gestureFor),
            "sweep" => SolenneMoves.Sweeps(gestureFrom, t, gestureFor),
            "dark" => SolenneMoves.Shuts(gestureFrom, t, gestureFor),
            "night" => SolenneMoves.Calls(gestureFrom, t, gestureFor, Time.time - flickAt),
            _ => SolenneMoves.Ends(gestureFrom, t, gestureFor),
        };
    }

    void Begin(string what, float at, float lasts) { gesture = what; gestureAt = at; gestureFor = lasts; gestureFrom = Pose.Mix(Posed, Posed, 0); flickAt = -9; gestureSeen = Time.time; } float toldAt = -9;

    /// <summary>Her walk and her run. She points while she goes: then the arms and the chest are those of the gesture.</summary>
    Pose Glides_(Pose run)
    {
        var p = SolenneMoves.Carried(run, Softly > .5f ? 1 : 0); if (Gestured_() is not { } arms) return p; gestureRan = Time.frameCount; float back = gesture is "point" or "sweep" ? S_(gestureFor + .02f, gestureFor + .20f, Time.time - gestureAt) : 0; var q = p.Armed(arms); q.chest = arms.chest; q.twist = arms.twist; if (back <= 0) return q; var r = Pose.Mix(q, p, back); if (gesture == "sweep") r.lead += new Vector3(.40f, -.08f, -.22f) * Mathf.Sin(Mathf.PI * back); return r;          // the arm goes back round her front, not through her
        static float S_(float a, float b, float t) => Mathf.SmoothStep(0, 1, Mathf.InverseLerp(a, b, t));
    }

    protected override Pose Reels_ => Conjures ? SolenneMoves.Reels : base.Reels_;
    /// <summary>The head goes back when she calls the night and sinks when it ends.</summary>
    protected override float Chin
    {
        get
        {
            if (!Conjures) return 10 * Unhides; if (chinAt == Time.frameCount) return chin; chinAt = Time.frameCount; float t = Time.time - gestureAt, goal = current is not ("idle" or "hit1" or "win") ? 0 : gesture == "night" && t > .2f ? 24 : gesture == "dawn" && t < gestureFor ? -10 : 9;          // 9: a proud chin, and the slanted camera sees more than hair
            return chin = Mathf.Lerp(chin, goal, 1 - Mathf.Exp(-9 * Time.deltaTime));
        }
    }
    float chin; int chinAt = -1;

    float wonAt = -9, wonSeen = -9; readonly Pose won_ = new();
    Pose Yawns_ { get { if (Time.time - wonSeen > .2f) wonAt = Time.time; wonSeen = Time.time; return SolenneMoves.Wins(Time.time - wonAt, won_); } }
}
