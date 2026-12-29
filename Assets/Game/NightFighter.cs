using UnityEngine;

/// <summary>Where Nashira's own moves (NashiraMoves.cs) come into the fight. All of it only on her own body, which has the empty hands of NightHands.cs: on a borrowed one she moves like everybody.</summary>
public partial class Hero
{
    /// <summary>Her own body.</summary>
    bool Conjures => Frame.Night != null;

    string gesture; Pose gestureFrom; float gestureAt = -9, gestureFor, gestureSeen = -9, flickAt = -9; Vector3 gestureTo;          // what her hand is doing, the pose it began in, when, how long until it counts, the picture before, the last burst of night stars, the place
    /// <summary>Her stars leave a blow that has a wind-up of its own (Shoot_): the finger rises in it and comes down with the star.</summary>
    protected override bool Freely => Conjures && move != null && strike.art == Art.Bolt;
    bool pointed;          // the star of this shot has been called, so its place is known
    /// <summary>For the checks: the moment her hand is in now, and how many seconds it has lasted.</summary>
    public string Gesture => gesture; public float Gestured => Time.time - gestureAt;
    /// <summary>The pose of what Acts tells of her now (HeroNight.cs); null: nothing. Her stars tell of themselves in between, and that does not end what her hand is doing. While she runs only her arms do it (Glides_).</summary>
    Pose Gestures_ => Conjures && !Runs ? Gestured_() : null;

    Pose Gestured_()
    {
        if (!Alive) { gesture = null; return null; }
        if (Freely && raised < strike.windup && (gesture is not ("point" or "sweep") || pointed)) { Begin((shots + 1) % 2 == 0 ? "sweep" : "point", Time.time, strike.windup + .45f); pointed = false; }
        if (Act is "point" or "sweep" && ActedAt != toldAt && Time.time - ActedAt < .2f) { toldAt = ActedAt; if (gesture != Act || pointed) Begin(Act, ActedAt, ActFor); pointed = true; gestureTo = ActAt; gestureFor = ActedAt + ActFor - gestureAt; }
        if (Act is "dark" or "night" or "dawn" && ActedAt != toldAt && Time.time - ActedAt < .2f) { toldAt = ActedAt; Begin(Act, ActedAt, ActFor); }
        if (gesture == null) return null; float t = Time.time - gestureAt; bool broken = gesture is "point" or "sweep" && !pointed && !Freely || gesture is "dark" or "night" && !casting && t < gestureFor || gesture == "night" && !casting || Time.time - gestureSeen > .1f && t > .1f;          // broken off, or somebody has struck her meanwhile
        gestureSeen = Time.time; if (broken || t > gestureFor + .58f && gesture != "night") { gesture = null; return null; }
        if (gesture == "night" && Act == "burst") flickAt = ActedAt;
        return gesture switch
        {
            "point" => NashiraMoves.Points(gestureFrom, t, Frame.Night.Toward(gestureTo, Right), gestureFor),
            "sweep" => NashiraMoves.Sweeps(gestureFrom, t, gestureFor),
            "dark" => NashiraMoves.Shuts(gestureFrom, t, gestureFor),
            "night" => NashiraMoves.Calls(gestureFrom, t, gestureFor, Time.time - flickAt),
            _ => NashiraMoves.Ends(gestureFrom, t, gestureFor),
        };
    }

    void Begin(string what, float at, float lasts) { gesture = what; gestureAt = at; gestureFor = lasts; gestureFrom = Pose.Mix(Posed, Posed, 0); flickAt = -9; gestureSeen = Time.time; } float toldAt = -9;

    /// <summary>Her walk and her run. She points while she goes: then the arms and the chest are those of the gesture.</summary>
    Pose Glides_(Pose run)
    {
        var p = NashiraMoves.Carried(run, Softly > .5f ? 1 : 0); if (Gestured_() is not { } arms) return p; float back = S_(gestureFor + .16f, gestureFor + .50f, Time.time - gestureAt); var q = p.Armed(arms); q.chest = arms.chest; q.twist = arms.twist; return back > 0 ? Pose.Mix(q, p, back) : q;
        static float S_(float a, float b, float t) => Mathf.SmoothStep(0, 1, Mathf.InverseLerp(a, b, t));
    }

    protected override Pose Reels_ => Conjures ? NashiraMoves.Reels : base.Reels_;
    /// <summary>The head goes back when she calls the night and sinks when it ends.</summary>
    protected override float Chin
    {
        get
        {
            if (!Conjures || chinAt == Time.frameCount) return chin; chinAt = Time.frameCount; float t = Time.time - gestureAt, goal = current is not ("idle" or "hit1" or "win") ? 0 : gesture == "night" && t > .2f ? 24 : gesture == "dawn" && t < gestureFor ? -10 : 9;          // 9: a proud chin, and the slanted camera sees more than hair
            return chin = Mathf.Lerp(chin, goal, 1 - Mathf.Exp(-9 * Time.deltaTime));
        }
    }
    float chin; int chinAt = -1;

    float wonAt = -9, wonSeen = -9; readonly Pose won_ = new();
    Pose Yawns_ { get { if (Time.time - wonSeen > .2f) wonAt = Time.time; wonSeen = Time.time; return NashiraMoves.Wins(Time.time - wonAt, won_); } }
}
