using System.Collections.Generic;
using UnityEngine;

/// <summary>What hangs on Isveig and Amarante and has weight of its own: the dragon tail (Drake_*), the chains behind the axes (Chain_L_*, Chain_R_*) and the crystal at the hip of Isveig (Charm_*); the chain with the cross at the end of the katana (Charm_* too) and the strap at the right thigh of Amarante (Thigh_ribbon_*). The braided cords at the belt of Suyin (Cord_*) lie on her long panels, and her gourd (Gourd_*) is heavy and swings little; her hat (Hat) is tipped back, and her empty scabbard (Scabbard) gives way to the floor. Hair and cloth have Sway.cs and Cloth.cs.
/// The tail is a limb and no rope: thick and slow, it holds up its own curve, trails a little behind every turn and swings past before it settles; it stays off her legs and above the floor and lies down when she lies. A chain only falls.</summary>
[DefaultExecutionOrder(205)]          // after the pose, the axes and the hair, before the cloth
public class Dangle : MonoBehaviour
{
    /// <summary>Seconds this picture takes, given by whoever shows the body outside the fight (Exhibit.cs); below 0: the time of the game.</summary>
    public float Own = -1;

    class Strand
    {
        public bool tail, free, near, cord; public int axe = -1;          // axe: the chain behind the left (0) or right (1) one; free: a chain that swings with a blade; near: lies on the leg; cord: lies on the cloth before or behind the leg
        public Transform[] bone; public Quaternion[] rest; public Vector3[] axis; public float[] length, hold, thick; public Vector3[] now, last;          // hold: how strongly a piece goes back to its shape, per second
        public Transform[,] over; public Transform behind; public float drag, bend, falls, goes;          // bend: most a piece may turn away from the one before it, radians; falls: metres a second squared; goes: how much of the way of the body it goes along at once; over: the long panel a cord lies on, its chains from her right to her left and their pieces from the top down; behind: a place of the other panel, which lies on the inner side
    }
    /// <summary>How far the straw hat of Suyin is tipped back in the fight, degrees (bone Hat, which stands at the rear edge of the opening for her knot of hair; at rest the hat sits as on her sheet). From the camera of the game, 44 degrees above her, the brim hid her whole face; the card of the owner shows the hat tipped back. 17 degrees are the least that show both eyes while she stands half turned to the camera, 25 while she runs, when she looks further away from it.</summary>
    public const float HatTip = 25;
    public static float Tip = HatTip;          // only the simulator changes it, for pictures of other tips
    readonly List<Strand> all = new(); Transform hips, neck; readonly Transform[,] leg = new Transform[2, 3]; Fighter fighter; AxeHands axes; (Vector3 at, Quaternion turn) before, trunk; float lies; bool begun; Vector3 flown, faced;
    static readonly float[] Thick = { .060f, .064f, .062f, .056f, .046f, .036f, .028f, .020f, .014f };          // half the width of the tail at each bone, metres

    // What hangs on Celestia: three turquoise tassels at each hip, the sun and two loops of the chain belt, the drops at her puffed sleeves and her earrings.
    static readonly string[] Worn = { "Hang_tasselL0", "Hang_tasselL1", "Hang_tasselL2", "Hang_tasselR0", "Hang_tasselR1", "Hang_tasselR2", "Hang_sun", "Hang_loopL", "Hang_loopR", "Hang_puffL", "Hang_puffR", "Hang_dropL", "Hang_dropR" };

    void Start() { var body = GetComponent<Animator>(); fighter = GetComponent<Fighter>(); Begin(body, GetComponentsInChildren<Transform>(), fighter ? fighter.Frame?.Axes : null); }

    /// <summary>To be called while the body stands in its rest pose or any pose in which nothing has moved these bones yet.</summary>
    public void Begin(Animator body, IEnumerable<Transform> bones, AxeHands hands)
    {
        if (begun) return; begun = true; axes = hands; fighter = GetComponent<Fighter>(); hips = body.GetBoneTransform(HumanBodyBones.Hips); neck = body.GetBoneTransform(HumanBodyBones.Neck);
        for (int i = 0; i < 2; i++) { leg[i, 0] = body.GetBoneTransform(i == 0 ? HumanBodyBones.LeftUpperLeg : HumanBodyBones.RightUpperLeg); leg[i, 1] = body.GetBoneTransform(i == 0 ? HumanBodyBones.LeftLowerLeg : HumanBodyBones.RightLowerLeg); leg[i, 2] = body.GetBoneTransform(i == 0 ? HumanBodyBones.LeftFoot : HumanBodyBones.RightFoot); }
        var by = new Dictionary<string, Transform>(); foreach (var t in bones) by[t.name] = t;
        bool sword = by.ContainsKey("Katana"); Grow("Drake", 9); Grow("Chain_L", 6); Grow("Chain_R", 6); Grow("Charm", sword ? 4 : 2); if (sword) { Grow("Charm_left", 5); Grow("Charm_right", 6); } Grow("Thigh_ribbon", 3); Grow("Thigh_band", 3); Grow("Cord_front0", 6); Grow("Cord_front1", 6); Grow("Cord_back", 5); Grow("Gourd", 2); foreach (var k in Worn) Grow(k, 2);          // left, right, band: the two silk ribbons on the blade of Amarante and the knot on her other thigh
        if (by.TryGetValue("Hat", out var hat)) hat.rotation = Quaternion.AngleAxis(-Tip, by.TryGetValue("J_Adj_L_FaceEye", out var left) && by.TryGetValue("J_Adj_R_FaceEye", out var right) ? (right.position - left.position).normalized : transform.right) * hat.rotation;          // once: no pose turns this bone. About the line through her eyes: the head bone's own axes lie otherwise in Unity than in Tools/sim, and by them the hat tipped forward over her face
        before = Stands(transform); trunk = Stands(hips); faced = Facing; if (!sword && by.TryGetValue("Scabbard", out sheath) && by.TryGetValue("Scabbard_end", out var tip)) { sheathRest = sheath.localRotation; sheathAt = sheath.localPosition; sheathTip = tip.localPosition; } else sheath = null;
        void Grow(string name, int n)
        {
            if (!by.ContainsKey(name + "_0")) return; var s = new Strand { tail = name == "Drake", axe = name == "Chain_L" ? 0 : name == "Chain_R" ? 1 : -1, free = sword && name.StartsWith("Charm"), near = name.StartsWith("Thigh_") || name.StartsWith("Hang_"), cord = name.StartsWith("Cord_"), bone = new Transform[n], rest = new Quaternion[n], axis = new Vector3[n], length = new float[n], hold = new float[n], thick = new float[n], now = new Vector3[n], last = new Vector3[n] };
            for (int i = 0; i < n; i++)
            {
                var b = s.bone[i] = by[$"{name}_{i}"]; var tip = by.TryGetValue(i + 1 < n ? $"{name}_{i + 1}" : name + "_end", out var end) ? end.localPosition : b.localPosition; s.rest[i] = b.localRotation; s.axis[i] = tip.normalized; s.length[i] = tip.magnitude;
                float t = i / (float)(n - 1); s.hold[i] = s.tail ? Mathf.Lerp(26, 5.5f, Mathf.Sqrt(t)) : s.axe >= 0 || s.free ? 0 : 3; s.thick[i] = s.tail ? Thick[i] : name == "Gourd" ? .036f : .012f; s.now[i] = s.last[i] = b.TransformPoint(tip);
            }
            (s.drag, s.bend, s.falls, s.goes) = s.tail ? (2.4f, .42f, 1.6f, .72f) : s.axe >= 0 || s.free ? (1.6f, 1.25f, 9.8f, .80f) : (2.2f, name == "Gourd" ? .45f : .9f, 9.8f, .85f); all.Add(s);
            if (s.cord && by.ContainsKey("Cloth_Apron_6_8") && by.ContainsKey("Cloth_Train_6_8")) { string mine = name == "Cord_back" ? "Train" : "Apron"; s.over = new Transform[7, 9]; for (int c = 0; c < 7; c++) for (int r = 0; r < 9; r++) s.over[c, r] = by[$"Cloth_{mine}_{c}_{r}"]; s.behind = by[mine == "Train" ? "Cloth_Apron_3_0" : "Cloth_Train_3_0"]; }
        }
    }

    Vector3 Facing => Vector3.ProjectOnPlane(fighter ? fighter.Front : transform.forward, Vector3.up).normalized;

    static (Vector3, Quaternion) Stands(Transform t) => (t.position, t.rotation);

    void LateUpdate() { Hang(); Lean(); }

    public void Hang()
    {
        float dt = Mathf.Min(Own < 0 ? Time.deltaTime : Own, 1 / 30f); if (dt <= 0 || all.Count == 0) return;
        var was = before; var core = trunk; before = Stands(transform); trunk = Stands(hips); var front = Facing; bool leaps = Vector3.Dot(was.turn * Vector3.forward, transform.forward) < 0 || Vector3.Angle(faced, front) > 70;          // a body that changes its side is mirrored in one picture: what hangs on it goes along as a whole
        faced = front; var up = fighter ? fighter.Raised : Vector3.zero; var rises = (up - flown) * Fighter.Flies; flown = up;
        var spine = (neck.position - hips.position).normalized; lies = Mathf.MoveTowards(lies, spine.y < .45f && (!fighter || fighter.Lying) ? 1 : 0, dt * 4); float floor = transform.position.y; int steps = Mathf.Max(1, Mathf.CeilToInt(dt * 120 - .01f)); float h = dt / steps;
        foreach (var s in all)
        {
            var (a, b) = leaps ? (core, trunk) : (was, before); var by = b.turn * Quaternion.Inverse(a.turn); float with = leaps ? 1 : s.goes; int n = s.bone.Length;
            for (int i = 0; i < n; i++) { s.now[i] = Vector3.Lerp(s.now[i], b.at + by * (s.now[i] - a.at), with) + rises; s.last[i] = Vector3.Lerp(s.last[i], b.at + by * (s.last[i] - a.at), with) + rises; }
            float size = s.bone[0].lossyScale.x, keep = Mathf.Exp(-s.drag * h), soft = s.tail ? lies : 0; var top = s.bone[0].position; var holder = s.bone[0].parent.rotation; bool taut = s.axe >= 0 && axes != null && axes.Away(s.axe == 0); var home = taut ? axes.Palm(s.axe == 0) : Vector3.zero;
            for (int step = 0; step < steps; step++)
            {
                var root = top; var turn = holder; var over = holder * s.rest[0] * s.axis[0];
                for (int i = 0; i < n; i++)
                {
                    float long_ = s.length[i] * size, wide = s.thick[i] * size; turn *= s.rest[i]; var want = turn * s.axis[i]; if (s.tail && soft < 1) { float far = i / (n - 1f); var behind = (Vector3.up * Mathf.Lerp(-.75f, .45f, far) - transform.forward).normalized; var tilt = Quaternion.Slerp(Quaternion.identity, Quaternion.FromToRotation(want, behind), Mathf.Lerp(.10f, .34f, far) * (1 - soft)); turn = tilt * turn; want = tilt * want; }          // however her hips turn in a blow, the tail reaches back, away from the enemy, and carries its end up: it is her counterweight
                    var p = s.now[i]; var go = p - s.last[i]; if (go.sqrMagnitude > .0196f) go = go.normalized * .14f;
                    // A slow breath through the tail, so that it never stands quite still.
                    var next = p + go * keep + Vector3.down * ((s.falls + 8 * soft) * h * h); if (s.tail && soft < 1) next += turn * Vector3.right * (Mathf.Sin((Own < 0 ? Time.time : Time.unscaledTime) * 1.5f - i * .5f) * .5f * (1 - soft) * i / n * h * h * 8);
                    var free = next; next = Vector3.Lerp(next, root + want * long_, 1 - Mathf.Exp(-s.hold[i] * (1 - .93f * soft) * h)); free = Vector3.Lerp(free, next, .30f);          // a part of the way back becomes speed: it swings past and settles
                    if (taut) next = free = Vector3.Lerp(next, root + (home - root).normalized * long_, .94f);          // on the way out the chain is pulled straight
                    else if (s.axe < 0 || i > 0) Off(ref next, wide, s.axe >= 0 || s.free || s.near ? 0 : s.tail ? .02f : s.cord ? .016f : s.thick[i] > .03f ? .004f : .035f);
                    if (next.y < floor + wide + .004f) { next.y = floor + wide + .004f; var stays = (p - next) * .5f; stays.y = 0; next += stays; }
                    var line = (next - root).normalized; if (line.sqrMagnitude < .5f) line = want; var from = s.tail || s.near && i == 0 ? want : i == 0 ? line : over; float most = s.bend + (s.tail ? .5f * soft : 0); if (Vector3.Angle(from, line) > most * Mathf.Rad2Deg) line = Quaternion.RotateTowards(Quaternion.identity, Quaternion.FromToRotation(from, line), most * Mathf.Rad2Deg) * from;
                    var stood = root + line * long_; if (s.tail && i > 0) for (int k = 0; k < 3; k++) { Off(ref stood, wide, .01f); line = (stood - root).normalized; stood = root + line * long_; }          // a leg that kicks back pushes the tail further than it bends by itself
                    if (stood.y < floor + wide) { var flat = line; flat.y = 0; flat = flat.sqrMagnitude > 1e-4f ? flat.normalized : -Facing; float y = Mathf.Clamp((floor + wide - root.y) / long_, -1, .95f); line = flat * Mathf.Sqrt(1 - y * y) + Vector3.up * y; stood = root + line * long_; }          // the floor has the last word
                    s.last[i] = p + (next - free) + (stood - next); s.now[i] = stood; over = line; turn = Quaternion.FromToRotation(want, line) * turn; root = stood;
                    if (step == steps - 1) s.bone[i].rotation = turn;
                }
            }
        }
    }

    // ---- the empty scabbard of Suyin (bone Scabbard, which stands between the two cords that hold it to the back of her belt)

    Transform sheath; Quaternion sheathRest; Vector3 sheathAt, sheathTip, ownEnd, ownMouth, stoodEnd; bool leans;          // ownEnd, ownMouth: its two ends in the last picture, as her hips carry them; stoodEnd: where its end was in the world
    const float Before = .34f, SheathThick = .028f;          // from the cords to its mouth, as a share of the way to its end; half its width, metres
    static readonly float[] Along = { 0, .17f, .34f, .5f, .67f, .84f, 1 };          // the places that are kept out of the floor and of her

    /// <summary>It hangs at her hips and swings a little; the floor turns it, and when she lies it comes to rest along the floor beside her. Only places in the world are used, for the axes of a bone differ between Unity and Tools/sim.</summary>
    public void Lean()
    {
        float dt = Mathf.Min(Own < 0 ? Time.deltaTime : Own, 1 / 30f); if (!sheath || dt <= 0) return;
        sheath.localRotation = sheathRest; sheath.localPosition = sheathAt; float size = sheath.lossyScale.x, wide = SheathThick * size, floor = transform.position.y; Vector3 tied = sheath.position, end0 = sheath.TransformPoint(sheathTip), mouth0 = tied - (end0 - tied) * Before; float long_ = (end0 - mouth0).magnitude;
        var end = leans ? hips.TransformPoint(ownEnd) : end0; var mouth = leans ? hips.TransformPoint(ownMouth) : mouth0; leans = true; var lags = stoodEnd - end; if (lags.magnitude < .25f) end += lags * (.12f * (1 - lies));          // the end trails a little behind every step and turn; a body that changes its side or place takes it along
        float back = 1 - Mathf.Exp(-Mathf.Lerp(14, 0, lies) * dt); end = Vector3.Lerp(end, end0, back); mouth = Vector3.Lerp(mouth, mouth0, back); var down = Vector3.down * (.9f * lies * dt); end += down; mouth += down; end = Vector3.Lerp(end0 + Vector3.ClampMagnitude(end - end0, Swings * size), end, lies);
        for (int k = 0; k < 14; k++)
        {
            if (lies > 0) foreach (float t in Along) { var p = Vector3.Lerp(mouth, end, t); var push = Clear(p, wide) * lies; Push(t, push); }
            var line = (end - mouth).normalized; var mid = (end + mouth) / 2; end = mid + line * (long_ / 2); mouth = mid - line * (long_ / 2);
            var off = Vector3.Lerp(mouth, end, Before / (1 + Before)) - tied; var held = Vector3.ClampMagnitude(off, Mathf.Lerp(.01f, Loosens, lies) * size) - off; end += held; mouth += held;
            foreach (float t in Along) { float y = Mathf.Lerp(mouth.y, end.y, t); if (y < floor + wide) Push(t, Vector3.up * (floor + wide - y)); }
        }
        var way = (end - mouth).normalized; sheath.rotation = Quaternion.FromToRotation((end0 - mouth0).normalized, way) * sheath.rotation; sheath.position = Vector3.Lerp(mouth, end, Before / (1 + Before)); ownEnd = hips.InverseTransformPoint(end); ownMouth = hips.InverseTransformPoint(mouth); stoodEnd = end;
        void Push(float t, Vector3 by) { float a = 1 - t, b = t, n = a * a + b * b; mouth += by * (a / n); end += by * (b / n); }
    }
    const float Swings = .035f, Loosens = .12f;          // metres of the grown body: how far its end swings while she stands; how far the cords let it go from her belt when she lies

    /// <summary>The way out of her trunk and legs, each a round limb, for a ball of this thickness.</summary>
    Vector3 Clear(Vector3 p, float wide)
    {
        var way = Vector3.zero; float deepest = 0; Part(hips.position, neck.position, .105f); for (int i = 0; i < 2; i++) { Part(hips.position, leg[i, 0].position, .095f); Part(leg[i, 0].position, leg[i, 1].position, .078f); Part(leg[i, 1].position, leg[i, 2].position, .060f); } return way * deepest;
        void Part(Vector3 a, Vector3 b, float thick)
        {
            var ab = b - a; var off = p - a - ab * Mathf.Clamp01(Vector3.Dot(p - a, ab) / Mathf.Max(ab.sqrMagnitude, 1e-6f)); float deep = thick * hips.lossyScale.x + wide - off.magnitude; if (deep > deepest) { deepest = deep; way = off.sqrMagnitude > 1e-8f ? off.normalized : Vector3.up; }
        }
    }

    /// <summary>For the checks: how far the scabbard is under the floor, how deep in her trunk or legs, metres; how far it is turned from its place at her hips, degrees, and how far its cords give; how far this place of her hand is from its middle line, and how far it was from there as her hips carry it.</summary>
    public (float floor, float body, float turned, float gives, float held, float hung) Leans(Vector3 palm)
    {
        if (!sheath) return default; var end = sheath.TransformPoint(sheathTip); var mouth = sheath.position - (end - sheath.position) * Before; float wide = SheathThick * sheath.lossyScale.x, under = 0, deep = 0; foreach (float t in Along) { var p = Vector3.Lerp(mouth, end, t); under = Mathf.Max(under, transform.position.y + wide - p.y); deep = Mathf.Max(deep, Clear(p, wide).magnitude); }
        var hung = sheath.parent.TransformPoint(sheathAt); var way = sheath.parent.rotation * sheathRest * Quaternion.Inverse(sheath.rotation) * (end - sheath.position);
        return (under, deep, Quaternion.Angle(sheath.localRotation, sheathRest), (sheath.position - sheath.parent.TransformPoint(sheathAt)).magnitude, Far(mouth, end), Far(hung - way * Before, hung + way));
        float Far(Vector3 a, Vector3 b) { var ab = b - a; return (palm - a - ab * Mathf.Clamp01(Vector3.Dot(palm - a, ab) / ab.sqrMagnitude)).magnitude; }
    }

    /// <summary>The cords of Suyin lie on the outer side of her long panels. Called by Cloth.cs when the cloth of this picture stands: only then one knows where the panels are, and a raised thigh or a stride carries them far from where the cords would hang by themselves.</summary>
    public void Lay()
    {
        foreach (var s in all)
        {
            if (s.over == null) continue;
            float size = s.bone[0].lossyScale.x; int n = s.bone.Length; Vector3 root = s.bone[0].position, top = root;
            for (int i = 0; i < n; i++)
            {
                float long_ = s.length[i] * size, room = (i < n - 2 ? CordLies : TasselLies) * size; var at = s.now[i];
                for (int k = 0; k < 6; k++)
                {
                    at += Under(s, at, room); at += Under(s, (root + at) / 2, room) * 2;          // its middle too: the cloth may bend between the two ends of a piece
                    var line = at - root; at = root + (line.sqrMagnitude > 1e-8f ? line.normalized : Vector3.down) * long_;
                }
                s.last[i] += at - s.now[i]; s.now[i] = at; root = at;
            }
            root = top; var turn = s.bone[0].parent.rotation;
            for (int i = 0; i < n; i++) { turn *= s.rest[i]; turn = Quaternion.FromToRotation(turn * s.axis[i], s.now[i] - root) * turn; s.bone[i].rotation = turn; root = s.now[i]; }
        }
    }
    const float CordLies = .020f, TasselLies = .024f;          // how far the middle of a cord stands off the cloth, metres of the grown body

    /// <summary>What is missing to lie this far outside the panel; nothing beside the panel.</summary>
    static Vector3 Under(Strand s, Vector3 p, float room)
    {
        int C = s.over.GetLength(0), R = s.over.GetLength(1), c0 = 0, r0 = 0; float near = float.MaxValue; for (int c = 0; c < C; c++) for (int r = 0; r < R; r++) { float d = (s.over[c, r].position - p).sqrMagnitude; if (d < near) (near, c0, r0) = (d, c, r); }
        float best = float.MaxValue; Vector3 hit = p, way = Vector3.zero;
        for (int c = Mathf.Max(0, c0 - 1); c < Mathf.Min(C - 1, c0 + 1); c++) for (int r = Mathf.Max(0, r0 - 1); r < Mathf.Min(R - 1, r0 + 1); r++)
        {
            Vector3 a = s.over[c, r].position, b = s.over[c + 1, r].position, d = s.over[c, r + 1].position, e = s.over[c + 1, r + 1].position; Try(a, b, d); Try(b, e, d);
        }
        if (best == float.MaxValue) return Vector3.zero;
        // which side is the outer one: at the belt it looks away from the other panel
        var belt = Vector3.Cross(s.over[4, 0].position - s.over[2, 0].position, s.over[3, 1].position - s.over[3, 0].position); if (Vector3.Dot(belt, s.over[3, 0].position - s.behind.position) < 0) way = -way;
        var off = p - hit; float high = Vector3.Dot(off, way); return high >= room || (off - way * high).magnitude > .02f ? Vector3.zero : way * (room - high);
        void Try(Vector3 a, Vector3 b, Vector3 c)
        {
            var n = Vector3.Cross(b - a, c - a).normalized; var q = p - n * Vector3.Dot(p - a, n); float u = Vector3.Dot(Vector3.Cross(b - a, q - a), n), v = Vector3.Dot(Vector3.Cross(c - b, q - b), n), w = Vector3.Dot(Vector3.Cross(a - c, q - c), n);
            if (u < 0 || v < 0 || w < 0) { Vector3 x = Edge(q, a, b), y = Edge(q, b, c), z = Edge(q, c, a); q = (x - q).sqrMagnitude < (y - q).sqrMagnitude ? x : y; if ((z - p).sqrMagnitude < (q - p).sqrMagnitude) q = z; }
            float d = (q - p).sqrMagnitude; if (d < best) { best = d; hit = q; way = n; }
        }
        static Vector3 Edge(Vector3 p, Vector3 a, Vector3 b) { var ab = b - a; return a + ab * Mathf.Clamp01(Vector3.Dot(p - a, ab) / Mathf.Max(ab.sqrMagnitude, 1e-9f)); }
    }

    /// <summary>For the checks: how far the middle of a cord stands off its panel where it is nearest, metres; below 0 it is under the cloth.</summary>
    public float Cords() { float least = 1; foreach (var s in all) if (s.over != null) for (int i = 0; i < s.now.Length; i++) { float room = .3f; var miss = Under(s, s.now[i], room); if (miss != Vector3.zero) least = Mathf.Min(least, room - miss.magnitude); } return least; }

    /// <summary>The free end of the short chain behind an axe, in the world.</summary>
    public Vector3 End(bool left) { foreach (var s in all) if (s.axe == (left ? 0 : 1)) return s.now[^1]; return axes != null ? axes.Tail(left) : transform.position; }

    /// <summary>Out of the legs, each a round limb; more: metres of room that is kept besides.</summary>
    void Off(ref Vector3 p, float wide, float more)
    {
        for (int i = 0; i < 2; i++) for (int k = 0; k < 2; k++)
        {
            Vector3 a = leg[i, k].position, ab = leg[i, k + 1].position - a; float thick = (k == 0 ? .075f : .062f) * leg[i, k].lossyScale.x + wide + more, t = Mathf.Clamp01(Vector3.Dot(p - a, ab) / Mathf.Max(ab.sqrMagnitude, 1e-6f)); var off = p - (a + ab * t);
            if (off.sqrMagnitude < thick * thick) { var way = off.sqrMagnitude > 1e-6f ? off.normalized : -Facing; p += way * (thick - off.magnitude); }
        }
    }

    /// <summary>For the checks: how deep the tail is in a leg, and how far under the floor, metres; and the fastest a piece of it moved in this picture.</summary>
    public (float leg, float floor) Tail()
    {
        float deep = 0, under = 0; foreach (var s in all) if (s.tail) for (int i = 1; i < s.now.Length; i++)
        {
            float wide = s.thick[i] * s.bone[0].lossyScale.x; under = Mathf.Max(under, transform.position.y - s.now[i].y + wide);
            for (int j = 0; j < 2; j++) for (int k = 0; k < 2; k++) { Vector3 a = leg[j, k].position, ab = leg[j, k + 1].position - a; float t = Mathf.Clamp01(Vector3.Dot(s.now[i] - a, ab) / Mathf.Max(ab.sqrMagnitude, 1e-6f)); deep = Mathf.Max(deep, (k == 0 ? .075f : .062f) * leg[j, k].lossyScale.x + wide - (s.now[i] - a - ab * t).magnitude); }
        }
        return (deep, under);
    }
}
