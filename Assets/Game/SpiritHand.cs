using UnityEngine;

/// <summary>The weapons of Evamor in the hands: Eva's two swords, Mor's bow, and in the true form the spear and the shield or the bow of the angel. They are light and smoke, not things. So they change hands when she turns: shield and bow are always in the hand nearer to the enemy, the sword in the other one, and every pose is drawn only once (EvamorMoves.cs). They gather when she fights and come apart when she lies, has fallen or has won.
/// The model brings each weapon on a bone of its own (Sword, Ring, Bow). Poser calls Lay after every pose, Fighter calls Keep when the whole body is done. What the pose says: staff is where the blade, or the upper limb of the bow, points (aim: how much that counts); palm is where the blade of the leading hand points, or where the shield looks (ward: how much); both: the free hand is at the string, drawn back so many metres (above).</summary>
public class SpiritHand
{
    const float Fist = 35, Back = -20, Down = 45, Up = 35;          // degrees: the blade turns in the fist towards the fingers and the other way; the wrist bends towards the little finger and towards the thumb
    const float Carried = 28, Shares = .55f, Clear = .02f;          // a blade nobody speaks of lies so many degrees from across the palm; how much of a turn of the hand the forearm makes too; metres from the point to the floor
    const float Calm = 1500, Swift = 3600;          // degrees a second the blade turns at most, carried and in a blow
    const float Comes = 4, Goes = 6;            // how fast a weapon gathers and comes apart, parts a second
    /// <summary>Metres on the body in the fight: from the fist to the point of the sword; from the middle of the bow to each end, and to its string.</summary>
    public const float Long = 1.10f * SwordSize, Limb = .56f * BowSize, String = .222f * BowSize; const float SwordSize = .76f, BowSize = .92f;
    /// <summary>So far she draws the string, metres.</summary>
    public const float Full = .20f;

    class Hand { public Transform upper, lower, hand; public Quaternion rest; public Vector3 side; public float size; public readonly Transform[] finger = new Transform[15]; public readonly Quaternion[] fingerRest = new Quaternion[15]; public float close, hook, open; }
    class Thing { public Transform bone; public int home; public Quaternion rest, held; public Vector3 grip; public float size, full; }
    readonly Hand[] hand = new Hand[2]; Thing sword, left, shield, bow; readonly Transform root;
    /// <summary>What is in the hands: her own weapons, those of the angel in either role, or nothing (the wolf). They change only while nothing is there.</summary>
    public enum Arms { Own, Spear, Bow, None } public Arms Holds_ { get; private set; } readonly Thing ownSword, ownLeft, ownBow, spear, guard, great; float hasty;
    /// <summary>For the checks and for a body that is no fighter: these arms, whatever the rules say.</summary>
    public Arms? Force;
    /// <summary>From the fist to the point, and from the fist to the end behind it: of the sword or of the spear.</summary>
    float Ahead => Holds_ == Arms.Spear ? SpiritArt.SpearAhead : Long; float Behind => Holds_ == Arms.Spear ? SpiritArt.SpearLong - SpiritArt.SpearAhead : 0; readonly Hero hero;
    /// <summary>One blade as it is wielded: [0] in the hand behind, [1] in the hand nearer to the enemy. The bow uses the first.</summary>
    class Edge { public int nowAt = -9, heldAt = -9; public Vector3 now, held, grip, way; } readonly Edge[] edge = { new(), new() };
    int laid = -9; float both, above; bool east = true;
    /// <summary>The picture in which she last struck: a blow may swing the blade faster.</summary>
    public int Struck = -9;

    /// <summary>For a body that is no fighter (Exhibit.cs): whether it holds its weapons, and seconds since its last picture; less than 0: the clock of the fight.</summary>
    public bool Shown = true; public float Step = -1;

    /// <summary>For effects and checks: 0 the weapons are gone .. 1 they are whole.</summary>
    public float Gathered { get; private set; }
    /// <summary>The sword in the hand behind: the fist, the way of the blade, its point. Then the same of the one in the hand nearer to the enemy, if she has two (Twin).</summary>
    public Vector3 Grip => edge[0].grip; public Vector3 Way => edge[0].way; public Vector3 Point => Grip + Way * Ahead; public bool Twin => left != null; public Vector3 Grip2 => edge[1].grip; public Vector3 Way2 => edge[1].way; public Vector3 Point2 => Grip2 + Way2 * Long;
    /// <summary>The shield of the angel: its middle and where it looks.</summary>
    public Vector3 Middle { get; private set; } public Vector3 Faces { get; private set; }
    /// <summary>Bow: its middle, where the upper limb points and where an arrow goes; the place of the hand at the string, and how far it is drawn, 0 to 1.</summary>
    public Vector3 Bow { get; private set; } public Vector3 Upper { get; private set; } public Vector3 Arrow { get; private set; } public Vector3 Nock { get; private set; } public float Drawn { get; private set; }
    public bool Archer => bow != null; public Transform Root => root;
    /// <summary>Towards the camera that looks at her; nothing said: the camera of the fight.</summary>
    public Vector3 Near;
    /// <summary>Blades or shield have just stopped a blow at this place: they light up for a moment. Met: seconds ago.</summary>
    public void Meet(Vector3 at) { MetAt = at; Met = 0; } public Vector3 MetAt { get; private set; } public float Met { get; private set; } = 9;
    /// <summary>For the checks: how far a hand is from what it should hold, metres; how deep the blade runs through her own trunk or head.</summary>
    public float Off { get; private set; } public float Pierced => sword == null || Gathered < .5f ? 0 : Mathf.Max(Within(At(Rear, Blade(Rear)), Way), Twin ? Within(At(Lead, left), Way2) : 0);
    /// <summary>For the checks: where the pose wants the blade or the upper limb of the bow to point, and how far the wrist and the grip in the fist are turned for it, degrees.</summary>
    public Vector3 Asked { get; private set; } public Vector3 Asked2 { get; private set; } public float Wrist { get; private set; } public float Turn { get; private set; }
    readonly Transform hips, chest, neck, head;

    /// <summary>Null: this body has none of these weapons. To be made while it still stands in its rest pose.</summary>
    public static SpiritHand Find(Animator body)
    {
        Transform s = null, l = null, r = null, b = null; foreach (var t in body.GetComponentsInChildren<Transform>()) if (t.name == "Sword") s = t; else if (t.name == "Sword_L") l = t; else if (t.name == "Ring") r = t; else if (t.name == "Bow") b = t;
        if (s && !l) l = r;          // until her new body is there: the second sword has the place of the ring
        return s && l || b ? new SpiritHand(body, s, l, b) : null;
    }

    SpiritHand(Animator body, Transform s, Transform l, Transform b)
    {
        root = body.transform; hero = body.GetComponent<Hero>(); var back = Quaternion.Inverse(root.rotation); Transform B(HumanBodyBones x) => body.GetBoneTransform(x); hips = B(HumanBodyBones.Hips); chest = B(HumanBodyBones.UpperChest); neck = B(HumanBodyBones.Neck); head = B(HumanBodyBones.Head);
        for (int k = 0; k < 2; k++)
        {
            bool left = k == 0; var h = hand[k] = new Hand { upper = B(left ? HumanBodyBones.LeftUpperArm : HumanBodyBones.RightUpperArm), lower = B(left ? HumanBodyBones.LeftLowerArm : HumanBodyBones.RightLowerArm), hand = B(left ? HumanBodyBones.LeftHand : HumanBodyBones.RightHand), side = left ? Vector3.left : Vector3.right };
            h.rest = back * h.hand.rotation; h.size = h.hand.lossyScale.x; for (int i = 0; i < 15; i++) if (B((left ? HumanBodyBones.LeftThumbProximal : HumanBodyBones.RightThumbProximal) + i) is { } t && t) { h.finger[i] = t; h.fingerRest[i] = back * t.rotation; }
        }
        Thing Make(Transform t, int home, float full) => t ? new Thing { bone = t, home = home, rest = back * t.rotation, held = Quaternion.identity, grip = back * (t.position - hand[home].hand.position), size = root.lossyScale.x, full = full } : null;
        sword = ownSword = Make(s, 1, SwordSize); bow = ownBow = Make(b, 0, BowSize); left = ownLeft = Make(l, 0, SwordSize); if (left != null) left.grip = new Vector3(-sword.grip.x, sword.grip.y, sword.grip.z); SpiritDraw.Take(s, l, b);
        if (sword == null) return; Thing Light(int home) => new() { home = home, rest = Quaternion.identity, held = Quaternion.identity, grip = home == 1 ? sword.grip : left.grip, size = root.lossyScale.x, full = 1 }; spear = Light(1); guard = Light(0); great = Light(0);
    }

    // ---- one hand

    /// <summary>How the hand is turned now: from the standing body to the world.</summary>
    static Quaternion Frame(Hand h) => h.hand.rotation * Quaternion.Inverse(h.rest);
    static Quaternion Base(Hand h) => Quaternion.Inverse(Quaternion.LookRotation(Vector3.forward, h.side));

    /// <summary>The hand holds something whose line points to "to": it turns in the fist as far as it may, the wrist bends the rest. Gives back how the held thing is turned: its line and, across it, the fingers.</summary>
    Quaternion Holds(Hand h, Vector3 to, float fistMost, float fistLeast, float share)
    {
        var before = h.hand.rotation; var thumb = Frame(h) * Vector3.forward; var fore = (h.hand.position - h.lower.position).normalized; var across = Vector3.ProjectOnPlane(to, fore); if (across.sqrMagnitude < 1e-4f) across = Vector3.ProjectOnPlane(thumb, fore); across = across.normalized;
        float asked = Mathf.Atan2(Vector3.Dot(to, across), Vector3.Dot(to, fore)) * Mathf.Rad2Deg, fist = Mathf.Clamp(90 - asked, fistLeast, fistMost), wrist = Mathf.Clamp(90 - fist - asked, -Up, Down), angle = 90 - fist - wrist; Wrist = wrist; Turn = fist;
        Vector3 At(float a) => fore * Mathf.Cos(a * Mathf.Deg2Rad) + across * Mathf.Sin(a * Mathf.Deg2Rad); Turned(h, before, thumb, fore, Quaternion.LookRotation(At(90 - wrist), At(-wrist)) * Base(h), share); return Quaternion.LookRotation(At(angle), At(angle - 90));
    }
    static void Turned(Hand h, Quaternion before, Vector3 thumb, Vector3 fore, Quaternion full, float share)
    {
        Vector3 a = Vector3.ProjectOnPlane(thumb, fore), b = Vector3.ProjectOnPlane(full * Vector3.forward, fore); if (a.sqrMagnitude > 1e-3f && b.sqrMagnitude > 1e-3f) h.lower.rotation = Quaternion.AngleAxis(Vector3.SignedAngle(a, b, fore) * Shares * share, fore) * h.lower.rotation;          // the forearm turns along, so the wrist is not wrung
        h.hand.rotation = Quaternion.Slerp(before, full * h.rest, share);
    }
    /// <summary>The arm brings the wrist to this place; the elbow stays on its side.</summary>
    static void Reach(Hand h, Vector3 goal)
    {
        Transform a = h.upper, b = h.lower, c = h.hand; float x = Vector3.Distance(a.position, b.position), y = Vector3.Distance(b.position, c.position); var to = goal - a.position; float d = Mathf.Clamp(to.magnitude, Mathf.Abs(x - y) + .02f, (x + y) * .998f); to = to.normalized;
        var hint = Vector3.ProjectOnPlane(b.position - a.position, to); hint = hint.sqrMagnitude > 1e-6f ? hint.normalized : Vector3.ProjectOnPlane(Vector3.down, to).normalized; float k = Mathf.Clamp((x * x + d * d - y * y) / (2 * x * d), -1, 1); var joint = to * (k * x) + hint * (Mathf.Sqrt(1 - k * k) * x);
        a.rotation = Quaternion.FromToRotation(b.position - a.position, joint) * a.rotation; b.rotation = Quaternion.FromToRotation(c.position - b.position, a.position + to * d - b.position) * b.rotation;
    }

    // For each joint, on top of the one before, the turn against the open right hand, in the axes of her body as she stands (as in RapierHand.cs); the left hand has the mirror image.
    static Quaternion Curl(float degrees) => Quaternion.AngleAxis(-degrees, Vector3.forward); static Quaternion Thumb(float across, float roll) => Quaternion.AngleAxis(across, Vector3.up) * Quaternion.AngleAxis(roll, Vector3.right);
    static readonly Quaternion[] Closed = { Thumb(26, 24), Thumb(30, 0), Thumb(26, 0), Curl(72), Curl(72), Curl(50) }, Hooked = { Thumb(18, 20), Thumb(20, 0), Thumb(16, 0), Curl(30), Curl(74), Curl(40) }, Flat = { Thumb(4, 4), Thumb(4, 0), Thumb(4, 0), Curl(5), Curl(8), Curl(6) }, Loose = { Thumb(12, 12), Thumb(14, 0), Thumb(10, 0), Curl(26), Curl(32), Curl(18) };
    void Fingers(Hand h, bool left, float share)
    {
        if (share <= 0) return; var stands = Frame(h); var turn = Quaternion.identity; float rest = Mathf.Clamp01(1 - h.close - h.hook - h.open);
        for (int i = 0; i < 15; i++)
        {
            int j = i < 3 ? i : 3 + i % 3; var c = Quaternion.Slerp(Loose[j], Flat[j], h.open / Mathf.Max(.001f, h.open + rest)); if (h.hook > 0) c = Quaternion.Slerp(c, Hooked[j], h.hook); if (h.close > 0) c = Quaternion.Slerp(c, Closed[j], h.close); if (left) c = new Quaternion(c.x, -c.y, -c.z, c.w);
            turn = i % 3 == 0 ? c : turn * c; if (h.finger[i]) h.finger[i].rotation = Quaternion.Slerp(h.finger[i].rotation, stands * turn * h.fingerRest[i], share);
        }
    }

    // ---- every picture

    Vector3 ahead_, near_; void Axes(bool toEast) { east = toEast; ahead_ = root.forward; near_ = east ? Vector3.Cross(Vector3.up, ahead_) : Vector3.Cross(ahead_, Vector3.up); }
    Vector3 World(Vector3 v) => ahead_ * v.x + Vector3.up * v.y + near_ * v.z; Vector3 Told(Vector3 w) => new(Vector3.Dot(w, ahead_), w.y, Vector3.Dot(w, near_));
    Hand Lead => hand[east ? 0 : 1]; Hand Rear => hand[east ? 1 : 0];

    /// <summary>The hands after a pose has set the arms.</summary>
    public void Lay(Pose p, bool toEast, float share) { if (share <= 0) return; laid = Time.frameCount; Axes(toEast); Set(p, share); }

    void Set(Pose p, float share)
    {
        float aim = p == null ? 0 : p.aim, g = Gathered; both = above = 0; foreach (var h in hand) h.close = h.hook = h.open = 0; Lead.open = p == null ? 0 : p.open; Rear.open = p == null ? 0 : p.open;
        Vector3 Between(Vector3 own, Vector3 asked) => aim <= 0 || asked.sqrMagnitude < 1e-6f ? own : aim >= 1 ? asked.normalized : Round(own, asked.normalized, aim);
        if (sword != null)
        {
            Vector3 Wields(Hand h, Edge e, Vector3 to)
            {
                to = Off_(h, Eased(e, Above(At(h, Blade(h)), to))); var t = Blade(h); if (g > 0) { var w = Holds(h, to, Fist, Back, share * g) * Base(h) * t.rest; t.held = Quaternion.Inverse(h.hand.rotation) * w; } h.close = g; h.open *= 1 - g; return to;
            }
            Vector3 Carries(Hand h) => Frame(h) * (Quaternion.AngleAxis(Carried * h.side.x, Vector3.up) * Vector3.forward);
            Asked = Between(Carries(Rear), World(p == null ? Vector3.zero : p.staff)); Wields(Rear, edge[0], Asked);
            if (left != null) { var own = Carries(Lead); var asked = p == null ? Vector3.zero : World(p.palm); Asked2 = asked.sqrMagnitude < 1e-6f ? own : Round(own, asked.normalized, p.ward * aim); Wields(Lead, edge[1], Asked2); }
            else if (shield != null)
            {
                // The shield floats before the closed fist and looks where the pose says; at rest it looks out over the back of the hand.
                var l = Lead; var own = Vector3.ProjectOnPlane(ahead_ * .8f + Frame(l) * Vector3.up * .6f, Vector3.up * .3f).normalized; var asked = p == null ? Vector3.zero : World(p.palm); Asked2 = Eased(edge[1], asked.sqrMagnitude < 1e-6f ? own : Round(own, asked.normalized, p.ward * aim)); l.close = g; l.open *= 1 - g;
            }
        }
        if (bow != null)
        {
            var h = Lead; var own = Frame(h) * Vector3.forward; Asked = Between(own, World(p == null ? Vector3.zero : p.staff)); var to = Eased(edge[0], Asked);
            if (g > 0) { var w = Holds(h, to, 0, 0, share * g); bow.held = Quaternion.Inverse(h.hand.rotation) * (Quaternion.LookRotation(w * Vector3.up, w * Vector3.forward) * bow.rest); } h.close = g; h.open *= 1 - g;
            both = p == null ? 0 : p.both * g * share; above = p == null ? 0 : p.above; if (both > 0) { var a = At(h, bow); var way = Aims(h); Pull(Rear, a, way, Limbs(h)); Rear.hook = both; Rear.open *= 1 - both; }
        }
        Fingers(hand[0], true, share); Fingers(hand[1], false, share);
    }
    /// <summary>A blade held there, pointing there: its point stays above the floor.</summary>
    Vector3 Above(Vector3 at, Vector3 way)
    {
        float least = Mathf.Clamp((root.position.y + Clear - at.y) / Ahead, -1, .95f), most = Behind > 0 ? Mathf.Clamp((at.y - root.position.y - Clear) / Behind, -.95f, 1) : 1; if (most < least) most = least; if (way.y >= least && way.y <= most) return way; if (way.y > most) least = most;          // the spear has an end behind the fist too
        var level = Vector3.ProjectOnPlane(way, Vector3.up); level = level.sqrMagnitude > 1e-5f ? level.normalized : ahead_; return level * Mathf.Sqrt(1 - least * least) + Vector3.up * least;
    }
    /// <summary>From one way to the other; if they are nearly opposite, past our side, or the way between them is nowhere.</summary>
    Vector3 Round(Vector3 a, Vector3 b, float t)
    {
        if (Vector3.Dot(a, b) > -.85f) return Vector3.Slerp(a, b, t).normalized; var by = (near_ * .85f + Vector3.down * .5f).normalized; return (t < .5f ? Vector3.Slerp(a, by, t * 2) : Vector3.Slerp(by, b, t * 2 - 1)).normalized;
    }
    /// <summary>The sword this hand has: each hand its own, or the only one.</summary>
    Thing Blade(Hand h) => left != null && h == hand[0] ? left : sword;
    /// <summary>What she should have in her hands now.</summary>
    Arms Due => Force ?? (ownSword == null || !hero ? Holds_ : hero.Beastly ? Arms.None : hero.Borrowed || hero.Form == Form.Spear ? Arms.Spear : hero.Form == Form.Bow ? Arms.Bow : Arms.Own);
    void Take(Arms arms) { Holds_ = arms; hasty = .6f; bool own = arms == Arms.Own; sword = own ? ownSword : arms == Arms.Spear ? spear : null; left = own ? ownLeft : null; shield = arms == Arms.Spear ? guard : null; bow = own ? ownBow : arms == Arms.Bow ? great : null; foreach (var e in edge) e.nowAt = e.heldAt = -9; both = above = 0; }
    Vector3 Aims(Hand h) => h.hand.rotation * bow.held * Quaternion.Inverse(bow.rest) * Vector3.forward; Vector3 Limbs(Hand h) => h.hand.rotation * bow.held * Quaternion.Inverse(bow.rest) * Vector3.up;

    /// <summary>The hand at the string: the fingers hook round it, pointing along the arrow.</summary>
    void Pull(Hand h, Vector3 middle, Vector3 way, Vector3 limb)
    {
        var nock = middle - way * (String + above); var full = Quaternion.LookRotation(limb, way) * Base(h) * h.rest; var wrist = nock - way * (Hook * h.hand.lossyScale.x / h.size * bow.size); var from = h.hand.position; Reach(h, Vector3.Lerp(from, wrist, both)); h.hand.rotation = Quaternion.Slerp(h.hand.rotation, full, both); Nock = nock; Off = both > .98f ? Vector3.Distance(h.hand.position, wrist) : 0;
    }
    const float Hook = .085f;          // metres on a hand of size 1, from the wrist to where the string lies in the fingers

    /// <summary>Where a held thing has its middle.</summary>
    Vector3 At(Hand h, Thing t) { var grip = t.grip; if (hand[t.home] != h) grip.x = -grip.x; return h.hand.position + Frame(h) * grip * (h.hand.lossyScale.x / h.size); }

    /// <summary>The blade never leaps: it turns only so far from one picture to the next, and a long way round goes low and on our side.</summary>
    Vector3 Eased(Edge e, Vector3 to)
    {
        if (e.nowAt != Time.frameCount) { e.held = e.now; e.heldAt = e.nowAt; e.nowAt = Time.frameCount; } var goal = Told(to);
        var held = e.held; if (e.heldAt == Time.frameCount - 1 && Time.deltaTime > 0) { float most = (Struck >= Time.frameCount - 1 ? Swift : Calm) * Time.deltaTime, far = Vector3.Angle(held, goal); if (far > most) { var axis = Vector3.Cross(held, goal); if (far > (Twin ? 95 : 120)) { var by = new Vector3(0, -.5f, e == edge[0] ? .85f : -.85f); axis = Vector3.Cross(held, by).normalized * Vector3.Angle(held, by) + Vector3.Cross(by, goal).normalized * Vector3.Angle(by, goal); } if (axis.sqrMagnitude > 1e-9f) goal = Quaternion.AngleAxis(most, axis.normalized) * held; } }
        e.now = goal; return World(goal);
    }

    /// <summary>After everything else that moves the body in a picture: the hands are closed also when a recording has moved them, the weapons lie in them, and the point stays above the floor.</summary>
    public void Keep(bool toEast)
    {
        Axes(toEast); var due = Due; float beat = Step < 0 ? Time.deltaTime : Step; if (due != Holds_ && Gathered <= 0) Take(due); bool there = (hero ? hero.Wields : Shown) && due == Holds_ && due != Arms.None; hasty -= beat; Gathered = Mathf.MoveTowards(Gathered, there ? 1 : 0, beat * (there ? hasty > 0 ? Comes * 1.8f : Comes : due != Holds_ ? Goes * 1.8f : Goes)); if (laid != Time.frameCount) Set(null, 1); float g = Mathf.SmoothStep(0, 1, Gathered); Drawn = both * Mathf.Clamp01(above / Full); if (both <= 0) Off = 0;
        if (sword != null)
        {
            void Lies(Hand h, Edge e)
            {
                var t = Blade(h); var at = At(h, t); var turn = h.hand.rotation * t.held; var way = turn * Quaternion.Inverse(t.rest) * Vector3.forward;
                if (g > 0) { var up = Above(at, way); turn = Quaternion.FromToRotation(way, up) * turn; way = up; }
                Put(t, h, at, turn, g); e.grip = at; e.way = way;
            }
            Lies(Rear, edge[0]); if (left != null) Lies(Lead, edge[1]);
            if (shield != null) { Faces = World(edge[1].now); Middle = At(Lead, shield) + Faces * Off__; float low = root.position.y + SpiritArt.ShieldFar + Clear; if (Middle.y < low) Middle += Vector3.up * (low - Middle.y); }
        }
        if (bow != null) { Bow = At(Lead, bow); var turn = Lead.hand.rotation * bow.held; Arrow = Aims(Lead); Upper = Limbs(Lead); if (both <= 0) Nock = Bow - Arrow * String; Put(bow, Lead, Bow, turn, g); }
        Met += beat; if (Holds_ == Arms.Own) { Spirits.Keep(this, beat, Near == Vector3.zero ? FollowCam.Near : Near); return; }          // what they are made of (Spirits.cs)
        if (Gathered <= 0) return; if (Holds_ == Arms.Spear) { SpiritArt.HoldSpear(Grip, Way, g); SpiritArt.HoldShield(Middle, Faces, g, Mathf.Clamp01(1 - Met / Lit)); } else if (Holds_ == Arms.Bow) SpiritArt.HoldBow(Bow, Upper, Arrow, Nock, Drawn, g);
    }
    const float Off__ = .12f, Lit = .45f;          // metres from the fist to the middle of the shield; seconds it is brighter after a blow
    static void Put(Thing t, Hand h, Vector3 at, Quaternion turn, float gathered) { if (!t.bone) return; t.bone.SetPositionAndRotation(at, turn); t.bone.localScale = Vector3.one * (Mathf.Max(.001f, gathered) * t.full * t.size / Mathf.Max(.01f, t.bone.parent.lossyScale.x)); }

    // ---- her own body

    /// <summary>How deep the blade is in her trunk or head, metres; the hand's breadth next to the fist does not count.</summary>
    float Within(Vector3 q, Vector3 w)
    {
        float deep = 0; void Part(Vector3 a, Vector3 b, float thick) { var ab = b - a; float long_ = Mathf.Max(ab.sqrMagnitude, 1e-9f); for (int i = 0; i < 12; i++) { var p = q + w * Mathf.Lerp(.14f, Ahead, i / 11f); deep = Mathf.Max(deep, thick - Vector3.Distance(p, a + ab * Mathf.Clamp01(Vector3.Dot(p - a, ab) / long_))); if (Behind > 0) { p = q - w * Mathf.Lerp(.14f, Behind, i / 11f); deep = Mathf.Max(deep, thick - Vector3.Distance(p, a + ab * Mathf.Clamp01(Vector3.Dot(p - a, ab) / long_))); } } }
        Part(hips.position, chest.position, .11f); Part(neck.position, head.position + (head.position - neck.position).normalized * .14f, .13f); return deep;
    }
    /// <summary>A blade that is only carried gives way to her own body.</summary>
    Vector3 Off_(Hand h, Vector3 to)
    {
        if (Struck >= Time.frameCount - 1) return to; var q = At(h, Blade(h)); float least = Within(q, to); if (least < .01f) return to; var best = to; var side = Vector3.Cross(to, Mathf.Abs(to.y) < .9f ? Vector3.up : root.forward).normalized;
        for (int r = 1; r <= 5 && least > .004f * r; r++) for (int k = 0; k < 8; k++) { var w = Quaternion.AngleAxis(r * 10, Quaternion.AngleAxis(k * 45, to) * side) * to; float cost = Within(q, w) + r * .004f; if (cost < least) { least = cost; best = w; } }
        return best;
    }
}
