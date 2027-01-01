using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// Skirt and sleeves as real cloth: rings of points that fall, swing, keep their distance to each other and stay outside legs and arms.
/// The bones "Cloth_name_chain_row" are made by the setup (ClothRig), or come with the model (Tools/make_celeste.py: Front, Back, Cape, SleeveL, SleeveR; her rules are in HealerCloth.cs).
/// </summary>
[DefaultExecutionOrder(210)]
public partial class Cloth : MonoBehaviour
{
    /// <summary>Seconds this picture takes, given by whoever shows the body outside the fight (Exhibit.cs); below 0: the time of the game.</summary>
    public float Own = -1;

    class Limb { public Transform a, b; public Vector3 from, to; public float radius, longer; public bool arm; public float reach, far; public Vector3 way; public Vector3[] side; }          // from, to: where it is in this picture; way, far: its direction and length; side: for each chain of the skirt, and for the middle to the next one, where the outside is, turned with the limb; reach: cloth deeper on the wrong side than this is left alone

    /// <summary>How far something turned about the upright, degrees.</summary>
    internal static float Yaw(Quaternion now, Quaternion was)
    {
        var d = now * Quaternion.Inverse(was); return Mathf.DeltaAngle(0, 2 * Mathf.Atan2(d.y, d.w) * Mathf.Rad2Deg);
    }

    class Sheet
    {
        public Transform anchor; public Vector3 wasAt; public Quaternion wasTurned; public bool seen;          // where it was in the last picture
        public Transform[] bone;                      // chain * rows + row
        public int chains, rows;
        public Vector3[] rest, now, last, aim;        // rest: seen from the anchor
        public Quaternion[] turn;
        public float[] down, side;                    // distance to the point above and to the next chain
        public Limb[] limbs;
        public float hold, weight, along;
        public Vector3[] outward, outside; public Vector3 upward;          // a closed skirt: where the outside of each chain is and where up is, seen from the anchor
        public Vector3[] off;                         // the same skirt laid round her legs: which way each place of it faces
        public Vector3[] laid;                        // where the front panel of Solenne's skirt wants to hang: along with her right leg
        public Vector3[] fitted, shown; public float fit; public bool gown; public bool strip;          // gown: a closed dress down to the shins, laid round her legs in a fall like the robe; shown: what the bones get; fit: how far a fallen robe lies round the legs, 0 to 1
        public float sunk;                            // a gown on a body that lies: how far its upper side has sunk onto her legs, 0 to 1
        public bool open;                             // a coat or a cloak: open in front, its last chain is not tied to the first
        public int split = -1;                        // the cloth also stands open behind this chain: Lin's hangs in two pieces, one at each hip
        public bool light;                            // Tansy's torn cloak: it streams behind her when she goes and stirs in the air when she stands
        public bool drapes;                           // Solenne's long sleeves and her skirt: they hang straight down from a raised arm, and in a fall the skirt lies on and beside her legs by its own weight
        public Vector3 drag;                          // how far the hem of Solenne's skirt stays behind her hips in a fall
        public bool shawl, band, slant;               // Celestia: her short shoulder cape; her two long ribbons and the ends of her bow; her skirt, short in front and long behind
        public bool heavy;                            // Lin's long coat: the air takes it when she goes, and it swings on after her
    }

    readonly List<Sheet> sheets = new();
    Matrix4x4 before; Fighter who; Dangle cords; Vector3 flown;          // flown: how far the angel was off her place in the last picture (Fighter.Raised)

    void Start()
    {
        var body = GetComponent<Animator>();
        Limb L(HumanBodyBones a, HumanBodyBones b, float r, float longer = 0) => new() { a = body.GetBoneTransform(a), b = body.GetBoneTransform(b), radius = r, longer = longer };
        var legs = new[]
        {
            L(HumanBodyBones.LeftUpperLeg, HumanBodyBones.LeftLowerLeg, .085f), L(HumanBodyBones.LeftLowerLeg, HumanBodyBones.LeftFoot, .065f),
            L(HumanBodyBones.RightUpperLeg, HumanBodyBones.RightLowerLeg, .085f), L(HumanBodyBones.RightLowerLeg, HumanBodyBones.RightFoot, .065f),
        };
        if (body.GetBoneTransform(HumanBodyBones.Hips).Find("Spirit_0") is { } flame) legs = new[] { new Limb { a = flame, b = flame.GetChild(0).GetChild(0), radius = .06f } };          // no legs, only the tail of flame (SpiritTail.cs)
        var trunk = L(HumanBodyBones.Hips, HumanBodyBones.Neck, .1f); middle = trunk.a; middleWas = middle.rotation;
        var groups = GetComponentsInChildren<Transform>().Where(t => t.name.StartsWith("Cloth_")).GroupBy(t => t.name.Split('_')[1]).ToArray();
        if (groups.Any(g => g.Key == "Cape")) { Sew(body, groups.Where(g => g.Key != "Skirt").ToArray()); groups = groups.Where(g => g.Key == "Skirt").ToArray(); }          // the healer: cape and sleeves have their own rules, a closed robe is a long skirt
        foreach (var g in groups)
        {
            var all = g.Select(t => (t, n: t.name.Split('_'))).OrderBy(x => int.Parse(x.n[2])).ThenBy(x => int.Parse(x.n[3])).Select(x => x.t).ToArray();
            bool apron = g.Key is "Apron" or "Train", skirt = g.Key == "Skirt" || apron, ribbon = g.Key.StartsWith("Stream") || g.Key.StartsWith("Bow"), mantle = g.Key.StartsWith("Mantle"), cloak = g.Key == "Cloak" || ribbon, left = g.Key.EndsWith("L");          // apron: the narrow panel before the legs of Amarante, a piece of a skirt; Apron and Train: the two long panels of Suyin, before and behind her legs
            var s = new Sheet { bone = all, rows = all.Max(t => int.Parse(t.name.Split('_')[3])) + 1, anchor = all[0].parent, hold = skirt ? 8 : cloak ? 7 : 12, weight = skirt || cloak ? 13 : 10, along = skirt ? .84f : cloak ? .86f : .9f };
            s.chains = all.Length / s.rows;
            s.rest = all.Select(t => s.anchor.InverseTransformPoint(t.position)).ToArray();
            s.turn = all.Select(t => Quaternion.Inverse(s.anchor.rotation) * t.rotation).ToArray();
            s.now = all.Select(t => t.position).ToArray(); s.last = (Vector3[])s.now.Clone(); s.aim = new Vector3[all.Length];
            s.down = all.Select((t, i) => i % s.rows == 0 ? 0 : Vector3.Distance(s.now[i], s.now[i - 1])).ToArray();
            s.side = all.Select((t, i) => Vector3.Distance(s.now[i], s.now[(i + s.rows) % all.Length])).ToArray();
            s.limbs = skirt ? legs : new[] { left ? L(HumanBodyBones.LeftLowerArm, HumanBodyBones.LeftHand, .036f, .08f) : L(HumanBodyBones.RightLowerArm, HumanBodyBones.RightHand, .036f, .08f), trunk };
            float others = 0; for (int c = 1; c < s.chains; c++) others += s.side[c * s.rows - 1] / (s.chains - 1);
            bool wing = !skirt && !cloak && !mantle && s.rows > 5; s.strip = apron && s.rows > 6 || wing; if (s.strip) s.along = .94f;          // wing: the long open sleeves of Suyin, which hang from her upper arms to her knees
            if (wing) s.limbs = s.limbs.Concat(new[] { L(HumanBodyBones.LeftUpperLeg, HumanBodyBones.LeftLowerLeg, .085f), L(HumanBodyBones.RightUpperLeg, HumanBodyBones.RightLowerLeg, .085f) }).ToArray();
            s.open = cloak || mantle || apron || wing || skirt && s.side[^1] > others * 1.4f;          // a closed skirt has the same gap everywhere
            // Reinhart's coat, eighteen chains from one front edge to the other: open over his right leg, but it swings and lies on the legs like a closed skirt. As a coat of loose strips its hem never came to rest.
            bool parted = apron || skirt && s.open && (s.chains == 18 || s.chains == 22); if (parted && !apron) for (int k = 0; k < legs.Length; k++) legs[k].radius += s.chains == 22 && k == 0 ? .002f : .015f;          // over Solenne's bent left thigh the front panel stood out like a bump
            if (skirt && !s.open || parted)
            {
                var back = Quaternion.Inverse(s.anchor.rotation); var mid = Vector3.zero; for (int c = 0; c < s.chains; c++) mid += s.now[c * s.rows] / s.chains; if (apron) mid = s.anchor.position;
                s.upward = back * Vector3.up; s.outward = new Vector3[s.chains]; s.outside = new Vector3[s.chains];
                for (int k = 0; k < legs.Length; k++) legs[k].reach = k % 2 == 0 ? .35f : .12f;          // a shin folded under its raised thigh must not pull down the cloth that lies on the thigh
                // A dress down to the shins (Tansy): the boots swing under the hem, so the shin counts to the sole, as thick as a boot, and pushes from further inside. Measured with Tools/sim skirt.
                if (!s.strip && legs.Length == 4 && s.now[s.rows - 1].y < Mathf.Lerp(legs[1].b.position.y, legs[1].a.position.y, .5f)) { s.gown = true; for (int k = 1; k < 4; k += 2) { legs[k].reach = .32f; legs[k].longer = .06f; legs[k].radius = .08f; } }
                for (int c = 0; c < s.chains; c++) s.outward[c] = back * Vector3.ProjectOnPlane(s.now[c * s.rows + s.rows - 1] - mid, Vector3.up).normalized;
                // The two long panels of Suyin hang before both legs and behind both: every chain has the front, or the back, as its outside (Hang).
                if (s.strip) { var ahead = back * Vector3.ProjectOnPlane(s.now.Aggregate(Vector3.zero, (sum, p) => sum + p / s.now.Length) - mid, Vector3.up).normalized; for (int c = 0; c < s.chains; c++) s.outward[c] = (ahead + s.outward[c] * .2f).normalized; }
            }
            // Under a coat are thick trousers and armoured boots; a cloak hangs over the coat and behind the arms.
            if (cloak || s.open && !parted && !wing && !mantle)
            {
                float more = cloak ? .03f : 0;
                s.limbs = new[] { L(HumanBodyBones.LeftUpperLeg, HumanBodyBones.LeftLowerLeg, .12f + more), L(HumanBodyBones.LeftLowerLeg, HumanBodyBones.LeftFoot, .115f + more), L(HumanBodyBones.RightUpperLeg, HumanBodyBones.RightLowerLeg, .12f + more), L(HumanBodyBones.RightLowerLeg, HumanBodyBones.RightFoot, .115f + more) };
            }
            if (cloak && !ribbon)
            {
                Limb A(HumanBodyBones a, HumanBodyBones b, float r, float longer = 0) { var l = L(a, b, r, longer); l.arm = true; return l; }
                trunk.radius = .15f;
                s.limbs = s.limbs.Append(trunk).Concat(new[] { A(HumanBodyBones.LeftUpperArm, HumanBodyBones.LeftLowerArm, .06f), A(HumanBodyBones.LeftLowerArm, HumanBodyBones.LeftHand, .07f, .08f), A(HumanBodyBones.RightUpperArm, HumanBodyBones.RightLowerArm, .06f), A(HumanBodyBones.RightLowerArm, HumanBodyBones.RightHand, .07f, .08f) }).ToArray();
            }
            s.heavy = skirt && s.open && s.chains == 10 && s.rows > 6; if (s.heavy) { s.hold = 4; s.split = 4; }          // only hers is open and has ten chains of many pieces: five at each hip, open in front and behind
            if (skirt && s.open && s.chains == 30) { s.hold = 6; s.weight = 11; }          // Suyin's silk robe, thirty chains: it gives to the air and settles slowly (owner, 31 December 2026: "sway naturally")
            s.light = cloak && s.rows > 4; if (s.light) { s.hold = 1.5f; s.weight = 9; }          // owner, 1 January 2027: "2 floating ribbon b2 her still stiff"
            // Only Solenne's sleeves have nine falls of five pieces, only her skirt has 22 chains. The sleeves hang from a band on the upper arm, far longer than cut for a lowered arm: held to that cut they stood off a raised arm like a board.
            s.drapes = parted && s.chains == 22 || !skirt && !cloak && s.chains == 9 && s.rows == 5; if (s.drapes && !skirt) { s.hold = 1.2f; s.weight = 15; }
            if (s.drapes && skirt && body.GetBoneTransform(HumanBodyBones.LeftToes) && body.GetBoneTransform(HumanBodyBones.RightToes)) s.limbs = s.limbs.Concat(new[] { L(HumanBodyBones.LeftFoot, HumanBodyBones.LeftToes, FootThick, .05f), L(HumanBodyBones.RightFoot, HumanBodyBones.RightToes, FootThick, .05f) }.Select(l => { l.reach = .14f; return l; })).ToArray();          // her toes came through the cloth above the hem
            if (s.drapes && !skirt) s.limbs = new[] { s.limbs[0], left ? L(HumanBodyBones.LeftUpperArm, HumanBodyBones.LeftLowerArm, .052f) : L(HumanBodyBones.RightUpperArm, HumanBodyBones.RightLowerArm, .052f), trunk };          // her upper arm came through the thin cloth as a pale spot
            // Celestia: the two long ribbons behind her and the ends of her bow stream like Tansy's cloak and lie on her trunk and legs; her short cape lies on her shoulders and upper arms.
            s.band = ribbon; s.slant = skirt && groups.Any(x => x.Key == "StreamL");
            if (ribbon) s.limbs = s.limbs.Append(L(HumanBodyBones.Hips, HumanBodyBones.Neck, .12f)).ToArray();
            if (mantle) { s.limbs = new[] { left ? L(HumanBodyBones.LeftUpperArm, HumanBodyBones.LeftLowerArm, .042f) : L(HumanBodyBones.RightUpperArm, HumanBodyBones.RightLowerArm, .042f), L(HumanBodyBones.Hips, HumanBodyBones.Neck, .08f) }; s.hold = 9; s.shawl = true; }
            sheets.Add(s); if (cloak && !ribbon) Cape = s.now;
        }
        before = transform.localToWorldMatrix; who = GetComponent<Fighter>(); cords = GetComponent<Dangle>(); stood = transform.position;
    }

    const float FootThick = .045f;                    // Solenne's foot in its sandal
    const float Leaps = 40;                           // degrees her hips turn in one picture when her pose is mirrored in the middle of a turn
    const float Stretches = 2.1f;                       // most a piece of an open coat may stretch in one picture
    const float Gives = 1.25f;                          // most a piece of a fine strip may stretch
    const float RobeFallUp = .86f;                     // about 30 degrees from upright
    const float RobeFitIn = .08f, RobeFitOut = .25f, RobeSinks = .35f;   // seconds
    Quaternion faced = Quaternion.identity;           // which way she looked in the last picture
    Transform middle; Quaternion middleWas;           // her hips, and how they stood in the last picture
    Vector3 stood, air; float clock;                  // air: what the air does to a heavy coat while she goes, m/s2; it comes and goes, so that the coat swings on when she stops

    void LateUpdate()
    {
        float dt = Mathf.Min(Own < 0 ? Time.deltaTime : Own, 1 / 30f);
        if (dt <= 0) return;
        var carry = transform.localToWorldMatrix * before.inverse;
        bool flip = Vector3.Dot(before.GetColumn(2), transform.forward) < 0 || Mathf.Abs(Yaw(middle.rotation, middleWas)) > Leaps; middleWas = middle.rotation;
        float spun = Yaw(transform.rotation, faced); faced = transform.rotation; before = transform.localToWorldMatrix; var up = who ? who.Raised : Vector3.zero; var rise = (up - flown) * Fighter.Flies; flown = up;
        if (hers != null) Drape(carry, flip, dt);
        var gone = transform.position - stood; stood = transform.position; gone.y = 0; clock += dt;
        air = flip ? Vector3.zero : Vector3.Lerp(air, Vector3.ClampMagnitude(gone / dt, 6) * -3.6f, 1 - Mathf.Exp(-9 * dt));
        foreach (var s in sheets)
        {
            foreach (var l in s.limbs) { l.from = l.a.position; l.to = l.b.position; }
            // The boot of a stretched leg pushes the hem from far inside; a shin folded under its raised thigh would fling the whole front up to her belt.
            if (s.gown) for (int k = 1; k < 4; k += 2) s.limbs[k].reach = Mathf.Lerp(.20f, .32f, Vector3.Dot((s.limbs[k].to - s.limbs[k].from).normalized, (s.limbs[k - 1].to - s.limbs[k - 1].from).normalized) * 1.6f - .6f);
            // When her pose is mirrored her hips leap about, or she does and they hardly turn: in that picture the cloth goes with what it hangs on, or a leg stands beside it.
            Vector3 at = s.anchor.position, was = s.wasAt; var turned = s.anchor.rotation;
            // Follow the hips through the pitch of a fall before resolving collisions with the legs.
            bool fallingRobe = (hers != null || s.gown || s.strip) && s.outward != null && Vector3.Dot(turned * s.upward, Vector3.up) < RobeFallUp;
            var by = fallingRobe ? turned * Quaternion.Inverse(s.wasTurned) : Quaternion.AngleAxis(Yaw(turned, s.wasTurned), Vector3.up);
            float yaw = Yaw(turned, s.wasTurned); s.wasAt = at; s.wasTurned = turned; bool about = (flip || fallingRobe) && s.seen, twist = s.drapes && s.outward != null && s.seen && !about; s.seen = true; if (s.drapes) s.drag = flip ? Vector3.zero : Vector3.Lerp(s.drag, Vector3.ClampMagnitude((at - was) / dt * -.030f, .045f), 1 - Mathf.Exp(-9 * dt));
            if (twist) by = Quaternion.AngleAxis((yaw - spun * s.along) * .9f, Vector3.up);          // in the spin of her second attack the hips turn faster than she does: her open skirt goes with them, or the legs leave it through the opening
            for (int i = 0; i < s.now.Length; i++)
            {
                s.aim[i] = s.anchor.TransformPoint(s.rest[i]);
                float along = flip ? 1 : s.along; if (about) { s.now[i] = at + by * (s.now[i] - was); s.last[i] = at + by * (s.last[i] - was); }
                else { s.now[i] += rise; s.last[i] += rise; s.now[i] = Vector3.Lerp(s.now[i], carry.MultiplyPoint3x4(s.now[i]), along); s.last[i] = Vector3.Lerp(s.last[i], carry.MultiplyPoint3x4(s.last[i]), along); if (twist) { s.now[i] = at + by * (s.now[i] - at); s.last[i] = at + by * (s.last[i] - at); } }
                if ((s.now[i] - s.aim[i]).sqrMagnitude > (s.strip ? 3 : .6f)) s.now[i] = s.last[i] = s.aim[i];
            }
            if (hers != null && s.outward != null) fold = Gather(s, Held, Palm, HeldLeft);          // before the cloth settles, so the legs have the last word
            if (s.outward != null || s.strip) { int parts = Mathf.Clamp(Mathf.CeilToInt(dt * 120 - .01f), 2, 4); if (s.strip) for (int k = 0; k < parts; k++) Hang(s, dt / parts, air, k == 0); else for (int k = 0; k < parts; k++) Swing(s, dt / parts); }
            else { var wind = s.heavy ? air : s.light ? air * .7f + transform.right * (Mathf.Sin(clock * 1.5f) * 6) - transform.forward * (7 + 7 * Mathf.Sin(clock * 2.1f + 1)) : Vector3.zero; Step(s, dt / 2, -transform.forward, wind, clock); Step(s, dt / 2, -transform.forward, wind, clock + dt / 2); }
            s.shown = s.now;
            if ((hers != null || s.gown) && s.outward != null)
            {
                // In a fall the robe is laid round her legs; it goes over to that and back in a few pictures, not in one.
                bool tumbles = fallingRobe || who && who.RobeTumbling;
                s.fit = Mathf.MoveTowards(s.fit, tumbles ? 1 : 0, dt / (tumbles ? RobeFitIn : RobeFitOut));
                if (s.gown) s.sunk = Mathf.MoveTowards(s.sunk, tumbles && at.y < .45f ? 1 : 0, dt / (tumbles ? RobeSinks : RobeFitOut));
                if (s.fit > 0) { if (s.drapes) WrapLegs(s); else FitFallenRobe(s); }
            }
            for (int i = 0; i < s.now.Length; i++)
            {
                bool tip = i % s.rows == s.rows - 1;
                int a = tip ? i - 1 : i;
                var way = s.shown[a + 1] - s.shown[a];
                if (s.strip)
                {
                    // Across as well as down: an arm that is raised turns a sleeve by more than a right angle, and the shortest way down alone leaves every chain twisted in its own way.
                    int c = a / s.rows, l = Mathf.Max(0, c - 1) * s.rows + i % s.rows, m = Mathf.Min(s.chains - 1, c + 1) * s.rows + i % s.rows; Vector3 cut = s.aim[a + 1] - s.aim[a], side = Vector3.Cross(s.aim[m] - s.aim[l], cut), now = Vector3.Cross(s.shown[m] - s.shown[l], way);
                    if (side.sqrMagnitude > 1e-9f && now.sqrMagnitude > 1e-9f) { s.bone[i].SetPositionAndRotation(s.shown[i], Quaternion.LookRotation(way, now) * Quaternion.Inverse(Quaternion.LookRotation(cut, side)) * s.anchor.rotation * s.turn[i]); continue; }
                }
                var lies = Quaternion.FromToRotation(s.aim[a + 1] - s.aim[a], way);
                if (s.drapes && (s.outward == null || s.fit > 0)) lies = Facing(s, i, lies, way) * lies;
                s.bone[i].SetPositionAndRotation(s.shown[i], lies * s.anchor.rotation * s.turn[i]);
            }
        }
        if (cords) cords.Lay();
    }

    /// <summary>Solenne's sleeves, and her skirt in a fall: a piece of cloth also turns about its own length, so that it faces where the cloth between its two neighbours faces. Otherwise its folds crumpled and took the light of the place where they were cut.</summary>
    static Quaternion Facing(Sheet s, int i, Quaternion lies, Vector3 way)
    {
        int n = s.now.Length, next = i + s.rows, last = i - s.rows; if (next >= n) next = s.open ? i : next - n; if (last < 0) last = s.open ? i : last + n;
        var was = Vector3.ProjectOnPlane(lies * (s.aim[next] - s.aim[last]), way); var now = Vector3.ProjectOnPlane(s.shown[next] - s.shown[last], way);
        float sure = Mathf.Clamp01(Mathf.Min(now.magnitude / (was.magnitude + 1e-5f), was.magnitude / .02f) * 1.5f - .2f) * (s.outward != null ? s.fit : 1);          // where the cloth is pressed together it has no direction
        return Quaternion.AngleAxis(Mathf.Clamp(Vector3.SignedAngle(was, now, way), -70, 70) * .8f * sure, way.normalized);
    }

    /// <summary>A closed robe on a body that tumbles or lies: rings round the line from her hips to her feet, wide enough for both legs, never longer than cut or much shorter, never under the floor.</summary>
    static void FitFallenRobe(Sheet s)
    {
        var hip = (s.limbs[0].from + s.limbs[2].from) * .5f;
        var ankle = (s.limbs[1].to + s.limbs[3].to) * .5f;
        var down = (ankle - hip).normalized;
        if (down.sqrMagnitude < .001f) return;
        s.fitted ??= new Vector3[s.now.Length];
        s.shown = s.fitted;
        for (int c = 0; c < s.chains; c++) s.shown[c * s.rows] = s.now[c * s.rows];
        float cut = 0; for (int row = 1; row < s.rows; row++) cut += s.down[row];
        float length = Mathf.Clamp(Mathf.Max(Vector3.Dot(s.limbs[1].to - hip, down), Vector3.Dot(s.limbs[3].to - hip, down)), cut * .8f, cut);
        var swing = Quaternion.FromToRotation(s.anchor.rotation * -s.upward, down);
        // Cloth has weight: what lies above her legs comes down onto them and the hem spreads on the floor, or the dress stands open like a barrel.
        float sinks = s.sunk * Mathf.Clamp01(1.6f - 2 * Mathf.Abs(down.y)); var across = Vector3.Cross(Vector3.up, down).normalized;
        for (int row = 1; row < s.rows; row++)
        {
            float step = length / (s.rows - 1), at = step * row;
            var center = hip + down * at;
            var old = Vector3.zero;
            for (int c = 0; c < s.chains; c++) old += s.aim[c * s.rows + row] / s.chains;
            for (int c = 0; c < s.chains; c++)
            {
                int i = c * s.rows + row;
                var offset = swing * (s.aim[i] - old);
                var outward = Vector3.ProjectOnPlane(offset, down).normalized;
                float clearance = 0;
                foreach (var l in s.limbs)
                {
                    var a = l.from - hip; var b = l.to - hip;
                    float start = Vector3.Dot(a, down), end = Vector3.Dot(b, down);
                    if (start > end) { (start, end) = (end, start); (a, b) = (b, a); }
                    float radius = l.radius + .02f, lo = at - step - radius, hi = at + step + radius;
                    if (end < lo || start > hi) continue;
                    float span = Mathf.Max(.001f, end - start);
                    float lift = Mathf.Max(Vector3.Dot(Vector3.Lerp(a, b, Mathf.Clamp01((lo - start) / span)), outward), Vector3.Dot(Vector3.Lerp(a, b, Mathf.Clamp01((hi - start) / span)), outward));
                    clearance = Mathf.Max(clearance, (lift + radius) * 1.05f);
                }
                var p = center + outward * Mathf.Max(clearance, Vector3.Dot(offset, outward));
                if (sinks > 0 && outward.y > 0)
                {
                    float q = Vector3.Dot(p - hip, across), cover = .055f;
                    foreach (var l in s.limbs)
                    {
                        var a = l.from - hip; var b = l.to - hip; float start = Vector3.Dot(a, down), end = Vector3.Dot(b, down), radius = l.radius + .03f;
                        if (start > end) { (start, end) = (end, start); (a, b) = (b, a); }
                        if (end < at - step - radius || start > at + step + radius) continue;
                        for (int side = -1; side <= 1; side += 2)
                        {
                            var leg = Vector3.Lerp(a, b, Mathf.Clamp01((at + side * step - start) / Mathf.Max(.001f, end - start)));
                            cover = Mathf.Max(cover, hip.y + leg.y + radius - .8f * Mathf.Max(0, Mathf.Abs(q - Vector3.Dot(leg, across)) - .5f * radius));          // like a tent over each leg
                        }
                    }
                    p.y = Mathf.Lerp(p.y, Mathf.Min(p.y, cover), sinks * (row == 1 ? .5f : 1));
                }
                p.y = Mathf.Max(p.y, .03f);
                s.shown[i] = Vector3.Lerp(s.now[i], p, s.fit);
            }
        }
    }

    /// <summary>Solenne's open skirt on a body that tumbles or lies: it follows both legs through the knees and lies close round them, the front edge over the other one, and spreads a little on the floor beside them. So it neither swells nor bares a thigh.</summary>
    static void WrapLegs(Sheet s)
    {
        s.fitted ??= new Vector3[s.now.Length]; s.off ??= new Vector3[s.now.Length]; s.laid ??= new Vector3[s.now.Length]; s.shown = s.fitted; int rows = s.rows, all = s.chains; var hips = s.anchor.rotation * -s.upward;
        var a = s.limbs[0]; var b = s.limbs[1]; var c = s.limbs[2]; var d = s.limbs[3];
        for (int k = 0; k < all; k++) s.shown[k * rows] = s.now[k * rows];
        for (int row = 1; row < rows; row++)
        {
            var old = Vector3.zero; float far = 0; for (int k = 0; k < all; k++) { old += s.aim[k * rows + row] / all; for (int j = 1; j <= row; j++) far += s.down[k * rows + j] / all; }
            var left = Down(a, b, far, out var wayL, out float roomL); var right = Down(c, d, far, out var wayR, out float roomR);
            var mid = (left + right) * .5f; var way = (wayL + wayR).normalized; if (way.sqrMagnitude < .5f) way = hips; var swing = Quaternion.FromToRotation(hips, way);
            Vector3 Out(int k) => Vector3.ProjectOnPlane(swing * (s.aim[k * rows + row] - old), way).normalized;
            var gap = (Out(0) + Out(all - 1)).normalized; float part = row / (rows - 1f);
            for (int k = 0; k < all; k++)
            {
                int i = k * rows + row, edge = Mathf.Min(k, all - 1 - k); var side = Out(k); if (edge < 5) side = (side + (gap - side) * ((k < 5 ? 1.3f : 1.8f) * (1 - edge / 5f))).normalized;          // the front edge lies over the other: the opening showed as a dark stripe down the skirt
                float room = Mathf.Max(Vector3.Dot(left - mid, side) + roomL, Vector3.Dot(right - mid, side) + roomR) + .05f * part * s.sunk * (1 - Mathf.Abs(side.y)) + (k >= all - 5 ? .008f : 0);
                // Cloth has weight: between two knees it sinks in, it falls in folds and its hem comes after her. Stretched evenly round both legs it was a stiff sack.
                float apart = (left - right).magnitude, lead = Vector3.Dot(left - right, side); if (apart > .05f) room -= Mathf.Min(.06f, apart * .3f) * Mathf.Exp(-lead * lead / (apart * apart * .1f)) * Mathf.Max(0, side.y);
                room += .011f * part * Mathf.Cos(k * 2.1f) * (edge < 2 ? 0 : 1);
                var p = mid + side * room + s.drag * (part * part); p.y = Mathf.Max(Mathf.Lerp(p.y, .03f, s.sunk * part * .6f * Mathf.Clamp01(1 - Mathf.Abs(side.y) * 2)), .03f);
                var piece = p - s.shown[i - 1]; p = s.shown[i - 1] + piece.normalized * Mathf.Clamp(piece.magnitude, s.down[i] * .7f, s.down[i] * Gives);
                s.shown[i] = Clears(s, p, side); s.off[i] = side;
            }
        }
        // Round a bent hip or knee the way is longer than the cut: every piece of a fall gives its part, or the uppermost alone was three times as long.
        for (int k = 0; k < all; k++)
        {
            int o = k * rows; float cut = 0, way = 0, walked = 0, want = 0; for (int row = 1; row < rows; row++) { cut += s.down[o + row]; way += (s.shown[o + row] - s.shown[o + row - 1]).magnitude; s.laid[o + row] = s.shown[o + row]; }
            s.laid[o] = s.shown[o]; int at = 1; float piece = (s.laid[o + 1] - s.laid[o]).magnitude;
            for (int row = 1; row < rows - 1; row++)
            {
                want += s.down[o + row] / cut * way; while (at < rows - 1 && walked + piece < want) { walked += piece; at++; piece = (s.laid[o + at] - s.laid[o + at - 1]).magnitude; }
                s.shown[o + row] = Vector3.Lerp(s.laid[o + row], Vector3.Lerp(s.laid[o + at - 1], s.laid[o + at], (want - walked) / Mathf.Max(1e-4f, piece)), .5f);
            }
        }
        if (s.fit < 1) for (int i = 0; i < s.now.Length; i++) s.shown[i] = Vector3.Lerp(s.now[i], s.shown[i], s.fit);
        // The legs have the last word, also on the way there and back and in the middle between the falls: one drawn up under her ran through the cloth, 8 cm deep.
        for (int turn = 0; turn < 2; turn++)
        {
            for (int k = 0; k < all - 1; k++) for (int row = 1; row < rows; row++)
            {
                int i = k * rows + row, j = i + rows; var side = (s.off[i] + s.off[j]).normalized; Vector3 low = (s.shown[i] + s.shown[j]) * .5f, mid = (low + (s.shown[i - 1] + s.shown[j - 1]) * .5f) * .5f;
                var push = Vector3.ClampMagnitude(Clears(s, low, side) - low, .02f); s.shown[i] += push; s.shown[j] += push; push = Vector3.ClampMagnitude(Clears(s, mid, side) - mid, .02f); s.shown[i] += push; s.shown[j] += push; if (row > 1) { s.shown[i - 1] += push; s.shown[j - 1] += push; }
            }
            for (int i = 0; i < s.now.Length; i++) if (i % rows > 0) { s.shown[i] = Clears(s, s.shown[i], s.off[i]); if (s.shown[i].y < .03f) s.shown[i].y = .03f; }
            if (s.limbs.Length > 4) for (int k = 0; k < all; k++) for (int row = rows - 2; row < rows; row++) for (int part = 1; part < (row == rows - 1 ? 13 : 7); part++)          // a foot is so small that it stood through the cloth between two points, and through the hem, which reaches almost a piece below the last point
            {
                int i = k * rows + row, j = part % 2 == 0 && k < all - 1 ? i + rows : i; float t = (part + 1) / 2 * .3f; var side = (s.off[i] + s.off[j]).normalized; var q = ((s.shown[i - 1] + s.shown[j - 1]) * (1 - t) + (s.shown[i] + s.shown[j]) * t) * .5f;
                var push = Vector3.ClampMagnitude(Clears(s, q, side, 4) - q, .06f) / Mathf.Max(1, t); float above = Mathf.Max(0, 1 - t); s.shown[i] += push; s.shown[i - 1] += push * above; if (j != i) { s.shown[j] += push; s.shown[j - 1] += push * above; }
            }
        }
        for (int i = 0; i < s.now.Length; i++) if (s.fit >= 1) s.now[i] = s.last[i] = s.shown[i];          // while it lies round her legs the free cloth waits there, and begins from there when she stands up
    }

    /// <summary>A place of the laid skirt that lies in a leg goes outwards until it is free of both legs.</summary>
    static Vector3 Clears(Sheet s, Vector3 p, Vector3 side, int first = 0)
    {
        for (int turn = 0; turn < 2; turn++) for (int k = first; k < s.limbs.Length; k++)
        {
            var l = s.limbs[k]; if (k < 4 && k % 2 == 0) { p = Round(p, l.to, side, .118f); }          // a bent knee stands out
            float thick = k > 3 ? FootThick + .018f : k % 2 == 0 ? .106f : .084f; Vector3 way = l.to - l.from; way += way.normalized * l.longer; float all = way.sqrMagnitude;
            float Room(Vector3 q) => (q - l.from - way * Mathf.Clamp01(Vector3.Dot(q - l.from, way) / all)).magnitude - thick;
            if (Room(p) > -.001f) continue;
            var out_ = Vector3.ProjectOnPlane(side, way); if (out_.sqrMagnitude < .1f) out_ = Vector3.ProjectOnPlane(p - l.from, way); out_ = out_.normalized;          // straight off the leg: along a leg that lies across the skirt it would be a long way
            for (int n = 0; n < 14; n++) { float room = Room(p); if (room > -.001f) break; p -= out_ * room; }
        }
        return p;
    }

    /// <summary>A place inside a ball goes out of it that way.</summary>
    static Vector3 Round(Vector3 p, Vector3 middle, Vector3 side, float size)
    {
        var d = p - middle; float over = Vector3.Dot(d, side), room = size * size - d.sqrMagnitude + over * over; return room > 0 && over * Mathf.Abs(over) < room ? p + side * (Mathf.Sqrt(room) - over) : p;
    }

    /// <summary>The place so far down a leg, through the knee; which way the leg goes there and how thick it is.</summary>
    static Vector3 Down(Limb thigh, Limb shin, float far, out Vector3 way, out float room)
    {
        float upper = (thigh.to - thigh.from).magnitude, lower = (shin.to - shin.from).magnitude; Vector3 a = (thigh.to - thigh.from) / upper, b = (shin.to - shin.from) / lower; float over = Mathf.InverseLerp(-.1f, .1f, far - upper);
        way = Vector3.Slerp(a, b, over); room = Mathf.Lerp(.128f, .072f, Mathf.Clamp01(far / (upper + lower))) + .05f * (1 - Mathf.Clamp01(Vector3.Dot(a, b))) * Mathf.Clamp01(1.4f - Mathf.Abs(far - upper) / .11f);          // a bent knee stands out between two rows
        return far < upper ? thigh.from + a * far : thigh.to + b * Mathf.Min(far - upper, lower);
    }

    static void Step(Sheet s, float h, Vector3 behind, Vector3 wind, float time)
    {
        float keep = Mathf.Exp((s.heavy ? -3.5f : -5) * h), weight = s.heavy ? 16 : s.weight, gust = wind.magnitude;
        float fine = (s.rows - 1) / 3f;          // the rules are written for a strip of three pieces; a finer one counts its rows by how far down they are
        for (int i = 0; i < s.now.Length; i++)
        {
            int row = i % s.rows;
            if (row == 0) { s.now[i] = s.last[i] = s.aim[i]; continue; }
            var speed = (s.now[i] - s.last[i]) * keep; float deep = row / fine;
            if (s.open || s.drapes) speed = Vector3.ClampMagnitude(speed, (s.open ? 2.5f : 3.5f) * h);          // a leg that pushes the coat away does not fling it up
            s.last[i] = s.now[i];
            // The hem is nearly free, the upper rows keep more of the cut of the dress.
            // The air takes the hem more than the seat, and a wave runs down the cloth while she runs.
            var pull = Vector3.down * weight + (wind + Vector3.up * (Mathf.Sin(time * 11 - deep * 1.6f + i / s.rows * .9f) * gust * .3f)) * (row / (s.rows - 1f));
            s.now[i] = Vector3.Lerp(s.now[i] + speed + pull * (h * h), s.aim[i], 1 - Mathf.Exp(-s.hold / (deep * deep) * 2 * h));
        }
        for (int turn = 0; turn < (s.open ? 5 : 3); turn++)
        {
            for (int i = 0; i < s.now.Length; i++)
            {
                if (i % s.rows == 0 || s.open && i + s.rows >= s.now.Length || i / s.rows == s.split) continue;
                int k = (i + s.rows) % s.now.Length;
                var d = s.now[k] - s.now[i]; float far = d.magnitude, want = Mathf.Clamp(far, s.side[i] * .82f, s.side[i] * 1.12f);
                if (far > 1e-5f && want != far) { d *= (far - want) / far * .5f; s.now[i] += d; s.now[k] -= d; }
            }
            if (s.band && s.chains > 2) for (int row = 1; row < s.rows; row++)          // a ribbon may curl, but not fold up into a cord
            {
                int i = row, k = (s.chains - 1) * s.rows + row; float cut = 0; for (int c = 0; c < s.chains - 1; c++) cut += s.side[c * s.rows + row]; var d = s.now[k] - s.now[i]; float far = d.magnitude, want = Mathf.Max(far, cut * .82f); if (far > 1e-5f && want != far) { d *= (far - want) / far * .5f; s.now[i] += d; s.now[k] -= d; }
            }
            if (s.open) Between(s, behind);
            for (int i = 0; i < s.now.Length; i++)
            {
                if (i % s.rows == 0) continue;
                foreach (var l in s.limbs) s.now[i] = Outside(s.now[i], l, l.arm ? l.to + behind : s.aim[i]);          // a cloak leaves an arm to the back
                if (s.now[i].y < .03f) s.now[i].y = .03f;
                // A quick jump may lift the cloth, but not crush or turn it inside out.
                s.now[i] = s.aim[i] + Vector3.ClampMagnitude(s.now[i] - s.aim[i], s.down[i] * (i % s.rows) * (s.open ? 1.1f : s.drapes ? 2.2f : .7f));
                var d = s.now[i] - s.now[i - 1];
                s.now[i] = s.now[i - 1] + d.normalized * s.down[i];
                // A long coat goes with every step: here the leg has the last word, and the cloth may give a little.
                if (s.open || s.drapes) for (int again = s.drapes ? 2 : 1; again > 0; again--) foreach (var l in s.limbs) s.now[i] = Outside(s.now[i], l, l.arm ? l.to + behind : s.aim[i]);
                // Where her legs cross, the one leg puts a point into the other: those of her two hip pieces leave to the back.
                if (s.split >= 0) foreach (var l in s.limbs) if (!l.arm && Outside(s.now[i], l, s.aim[i]) != s.now[i]) foreach (var m in s.limbs) if (!m.arm) s.now[i] = Outside(s.now[i], m, m.to + behind);
                // Many short pieces would each give a little to the leg and add up to a coat half as long again.
                if (fine > 1 || s.shawl) { var piece = s.now[i] - s.now[i - 1]; if (piece.magnitude > s.down[i] * Gives) s.now[i] = s.now[i - 1] + piece.normalized * (s.down[i] * Gives); }
            }
        }
    }

    /// <summary>Her free hand has a fold at the side of the front of a closed robe and lifts it; what hangs below goes along, without swing of its own. Returns where the hand takes hold.</summary>
    static Vector3 Gather(Sheet s, float held, Vector3 palm, bool left)
    {
        int c = left ? 1 : s.chains - 1, i = c * s.rows + 2;
        if (held > 0)
        {
            var d = Vector3.ClampMagnitude((palm - s.now[i]) * held, .09f);
            for (int side = -2; side <= 2; side++) for (int row = 1; row < s.rows; row++)
            {
                // The cloth round the hand comes along, less with every chain and row, or the fold is a sharp point.
                float part = (1 - Mathf.Abs(side) / 3f) * (row == 2 ? 1 : row == 1 ? .4f : .6f); int k = (c + side + s.chains) % s.chains * s.rows + row; s.now[k] += d * part; s.last[k] += d * part;
            }
        }
        return s.aim[i] + Vector3.up * .06f;
    }

    /// <summary>A closed skirt: like Step, but the outside of each chain is fixed, so a raised thigh lifts the front of the skirt and does not come through it, and the surface between the points is kept clear too.</summary>
    static void Swing(Sheet s, float h)
    {
        float keep = Mathf.Exp(-5 * h); int n = s.now.Length; var up = s.anchor.rotation * s.upward; var home = s.aim;
        for (int c = 0; c < s.chains; c++) s.outside[c] = s.anchor.rotation * s.outward[c];
        if (s.drapes) { LayPanel(s); home = s.laid; }
        foreach (var l in s.limbs)
        {
            l.way = l.to - l.from; l.far = l.way.magnitude; l.way /= l.far; l.far += l.longer; var lean = Quaternion.FromToRotation(-up, l.way); if (l.side == null || l.side.Length != s.chains * 2) l.side = new Vector3[s.chains * 2];
            for (int c = 0; c < s.chains; c++) { l.side[c * 2] = lean * s.outside[c]; l.side[c * 2 + 1] = lean * (s.outside[c] + s.outside[(c + 1) % s.chains]).normalized; }
        }
        for (int i = 0; i < n; i++)
        {
            int row = i % s.rows;
            if (row == 0) { s.now[i] = s.last[i] = s.aim[i]; continue; }
            var speed = Vector3.ClampMagnitude((s.now[i] - s.last[i]) * keep, 3 * h);          // a leg that lifts the skirt does not fling it up
            s.last[i] = s.now[i];
            s.now[i] = Vector3.Lerp(s.now[i] + speed + Vector3.down * (s.weight * h * h), home[i], 1 - Mathf.Exp(-(s.drapes && i >= n - PanelChains * s.rows ? PanelHold : s.hold / (row * row)) * 2 * h));
        }
        for (int turn = 0; turn < 4; turn++)
        {
            for (int i = 0; i < n; i++)
            {
                bool edge = s.open && i + s.rows >= n; if (i % s.rows == 0 || edge && !(s.drapes && i % s.rows < 3)) continue;          // the opening of Solenne's skirt stays nearly shut down to the band on her thigh: a bent leg spread it up to her hip
                int k = (i + s.rows) % n; var d = s.now[k] - s.now[i]; float far = d.magnitude, want = Mathf.Clamp(far, edge ? 0 : s.side[i] * .75f, s.side[i] * (!edge ? 1.2f : i % s.rows == 1 ? .6f : .5f));
                if (far > 1e-5f && want != far) { d *= (far - want) / far * .5f; s.now[i] += d; s.now[k] -= d; }
            }
            for (int i = 0; i < n; i++)
            {
                int row = i % s.rows, c = i / s.rows, next = (c + 1) % s.chains, k = next * s.rows + row; if (row == 0 || s.open && next == 0) continue;
                foreach (var l in s.limbs)
                {
                    if (Over((s.now[i] + s.now[k]) * .5f, l, l.side[c * 2 + 1], out var push)) { s.now[i] += push; s.now[k] += push; }
                    if (Over((s.now[i] + s.now[k] + s.now[i - 1] + s.now[k - 1]) * .25f, l, l.side[c * 2 + 1], out push)) { s.now[i] += push; s.now[k] += push; if (row > 1) { s.now[i - 1] += push; s.now[k - 1] += push; } }
                }
                if (s.drapes && row > s.rows - 3) for (int f = 4; f < s.limbs.Length; f++) for (int part = 1; part < (row == s.rows - 1 ? 13 : 7); part++)          // Solenne's feet, smaller than the gaps between the points, and the hem reaches almost a piece below the last one: her toes stood through the cloth there
                {
                    int j = part % 2 == 0 ? k : i; float t = (part + 1) / 2 * .3f, above = Mathf.Max(0, 1 - t); var l = s.limbs[f];
                    if (Over(((s.now[i - 1] + s.now[j - 1]) * (1 - t) + (s.now[i] + s.now[j]) * t) * .5f, l, l.side[c * 2 + (j != i ? 1 : 0)], out var push)) { push /= Mathf.Max(1, t); s.now[i] += push; s.now[i - 1] += push * above; if (j != i) { s.now[j] += push; s.now[j - 1] += push * above; } }
                }
            }
            for (int i = 0; i < n; i++)
            {
                int row = i % s.rows; if (row == 0) continue;
                foreach (var l in s.limbs) if (Over(s.now[i], l, l.side[i / s.rows * 2], out var push)) s.now[i] += push;
                if (s.now[i].y < .03f) s.now[i].y = .03f;
                s.now[i] = home[i] + Vector3.ClampMagnitude(s.now[i] - home[i], s.down[i] * row * 1.3f);
                var hang = (s.now[i] - s.now[i - 1]).normalized;
                if (row > 1)
                {
                    // The hem may not fold back into the skirt: it would stay there.
                    var above = (s.now[i - 1] - s.now[i - 2]).normalized; float bend = Vector3.Dot(hang, above);
                    if (bend < .3f) { var aside = hang - above * bend; if (aside.sqrMagnitude < .01f) aside = s.outside[i / s.rows]; hang = above * .3f + (aside - above * Vector3.Dot(aside, above)).normalized * .954f; }
                }
                s.now[i] = s.now[i - 1] + hang * s.down[i];
                foreach (var l in s.limbs) if (Over(s.now[i], l, l.side[i / s.rows * 2], out var push)) s.now[i] += push;          // the leg has the last word, the cloth gives a little
                if (s.drapes) s.now[i] = s.now[i - 1] + Vector3.ClampMagnitude(s.now[i] - s.now[i - 1], s.down[i] * 1.15f);          // but not as far as rubber: where her knees cross in a spin it glides over them
            }
        }
        for (int i = 0; i < n; i++) if (i % s.rows > 0) s.now[i] = s.last[i] + Vector3.ClampMagnitude(s.now[i] - s.last[i], 12 * h);          // cloth that comes free glides back, it does not jump
        // That brake holds the hem behind in a knock-down while the hips are gone already, and the hip end of a raised thigh pushes the short first piece at her back far out: the coat was pulled to four times its length (Amarante).
        // So a piece follows before that. The leg still has the last word.
        if (s.open || s.slant) for (int i = 0; i < n; i++)
        {
            int row = i % s.rows; if (row == 0) continue;
            var piece = s.now[i] - s.now[i - 1]; float most = s.down[i] * (s.slant ? Gives : Stretches); if (piece.sqrMagnitude <= most * most) continue;
            s.now[i] = s.now[i - 1] + piece.normalized * most;
            foreach (var l in s.limbs) if (row == 1) s.now[i] = Outside(s.now[i], l, s.now[i]); else if (Over(s.now[i], l, l.side[i / s.rows * 2], out var push)) s.now[i] += push;          // the first one leaves the hip by the shortest way
        }
    }

    /// <summary>The front of Solenne's skirt, open over her left leg only. The panel hung where it is cut while her right leg stepped out from under it, and the leg pushed its front edge aside instead of ahead, because the hem is cut aslant: it slid off like a curtain and both legs were bare. So the place where the panel wants to hang goes along with the right leg, its edge to the left of that leg, and the leg pushes it ahead. Each half alone does not hold it (Tools/sim, coat panel).</summary>
    static void LayPanel(Sheet s)
    {
        s.laid ??= new Vector3[s.now.Length]; System.Array.Copy(s.aim, s.laid, s.aim.Length);
        Limb thigh = s.limbs[2], shin = s.limbs[3]; var down = s.anchor.rotation * -s.upward; var left = Vector3.ProjectOnPlane(s.limbs[0].from - thigh.from, down).normalized; var ahead = Vector3.Cross(left, down); int edge = s.chains - 1;
        for (int c = edge; c > edge - PanelChains; c--) s.outside[c] = Vector3.Slerp(ahead, s.outside[c], (edge - c) / (float)PanelChains);          // its hem is cut aslant: by its own direction the leg pushed the edge off to the side
        float above = Vector3.Dot(thigh.from - s.aim[edge * s.rows], down), far = -above;
        for (int row = 1; row < s.rows; row++)
        {
            far += s.down[edge * s.rows + row]; if (far < 0) continue;
            var leg = Down(thigh, shin, far, out var way, out _); var lean = Quaternion.FromToRotation(down, way); var straight = thigh.from + down * far;
            float more = Mathf.Max(0, PanelWide * (row < 4 ? 1 : .8f) - Vector3.Dot(s.aim[edge * s.rows + row] - straight, left));
            for (int c = edge; c > edge - PanelChains; c--)
            {
                int i = c * s.rows + row; float part = (edge - c) / (float)PanelChains, own = 1 - Mathf.Clamp01(part * 2 - 1);
                var goes = leg + lean * (s.aim[i] - straight + left * (more * (1 - part))) - s.aim[i]; float back = Vector3.Dot(goes, ahead); if (back < 0) goes -= ahead * back; float aside = Vector3.Dot(goes, left); if (row < 3 && aside < 0) goes -= left * aside;          // the upper rows stay over her lap
                s.laid[i] = s.aim[i] + goes * own;
            }
        }
    }
    const float PanelHold = 15, PanelWide = .10f; const int PanelChains = 11;          // how far the edge reaches past the middle of the leg, metres; how many chains belong to the front panel

    /// <summary>A long narrow panel, sewn on above and free on all other sides (Suyin): or a long open sleeve: silk that falls, trails in the air and glides round the legs by the shortest way, and that never gets longer than it is cut. In Swing() a leg that stepped across pulled such a panel to three times its length.</summary>
    static void Hang(Sheet s, float h, Vector3 wind, bool first)
    {
        int n = s.now.Length, rows = s.rows; float keep = Mathf.Exp(-5.5f * h); bool wing = s.outward == null; var up = s.anchor.rotation * s.upward; float lying = wing ? 0 : Mathf.Clamp01(1.2f - 1.6f * up.y) * .45f; Vector3 ahead = wing ? Vector3.down : s.anchor.rotation * s.outward[s.chains / 2], across = Vector3.Cross(up, ahead).normalized; Vector3 thigh = default;
        for (int k = 0; k < s.limbs.Length; k++)
        {
            // Where the cloth lies on a limb: on its side to the front (or the back), on top of a thigh that is raised towards the cloth, and on top of a shin that is folded under it.
            var l = s.limbs[k]; l.way = l.to - l.from; l.far = l.way.magnitude; l.way /= l.far; l.far += wing ? l.longer : k % 2 == 1 ? .05f : 0; float leans = Vector3.Dot(ahead, l.way); if (k % 2 == 0) thigh = l.way; else if (Vector3.Dot(ahead, thigh) * leans < 0) leans = Mathf.Abs(leans);
            if (l.side == null || l.side.Length != s.chains * 2) l.side = new Vector3[s.chains * 2]; if (wing) { l.side[0] = k < s.limbs.Length - 2 ? Vector3.down - l.way * Vector3.Dot(Vector3.down, l.way) : default; continue; } var flat = ahead - l.way * Vector3.Dot(ahead, l.way); l.side[0] = (flat + (up - l.way * Vector3.Dot(up, l.way)) * leans).normalized;
        }
        float stands = wing ? 0 : Mathf.Clamp01((up.y - .45f) * 4); if (stands > 0 && first) Drop(s, ahead, across);
        for (int i = 0; i < n; i++)
        {
            int row = i % rows; if (row == 0) { s.now[i] = s.last[i] = s.aim[i]; continue; }
            var speed = Vector3.ClampMagnitude((s.now[i] - s.last[i]) * keep, 4 * h); s.last[i] = s.now[i]; float deep = row / (rows - 1f); var home = s.aim[i]; if (!wing) foreach (var l in s.limbs) home += Round(home, l, .01f);          // home: where it hangs by its cut, but on a raised thigh and not in it
            if (stands > 0) home = Vector3.Lerp(home, s.laid[i], stands);
            s.now[i] = Vector3.Lerp(s.now[i] + speed + (Vector3.down * 9.8f + wind * (.30f * deep)) * (h * h), home, 1 - Mathf.Exp(-(wing ? .25f : 22f / (row * row) + 1.0f + PanelFalls * stands) * h));
        }
        for (int turn = 0; turn < 6; turn++)
        {
            for (int step = 1; step <= 3; step++) for (int i = 0; i + step * rows < n; i++)
            {
                if (i % rows == 0) continue; int k = i + step * rows; var d = s.now[k] - s.now[i]; float far = d.magnitude, cut = step == 1 ? s.side[i] : (s.aim[k] - s.aim[i]).magnitude, want = Mathf.Clamp(far, cut * .88f, cut * 1.06f);
                if (far > 1e-5f && want != far) { d *= (far - want) / far * .5f; s.now[i] += d; s.now[k] -= d; }
            }
            for (int i = 0; i < n; i++) if (i % rows > 0) foreach (var l in s.limbs) s.now[i] += Round(s.now[i], l, .008f);
            if (!wing) for (int i = 0; i + rows < n; i++)
            {
                // Nor may a knee come through between four points.
                if (i % rows == 0) continue; int k = i + rows; foreach (var l in s.limbs) { var push = Round((s.now[i] + s.now[k] + s.now[i - 1] + s.now[k - 1]) * .25f, l, .010f); if (push == Vector3.zero) continue; s.now[i] += push; s.now[k] += push; if (i % rows > 1) { s.now[i - 1] += push; s.now[k - 1] += push; } }
            }
            for (int i = 0; i < n; i++)
            {
                int row = i % rows; if (row == 0) continue; if (s.now[i].y < .025f) s.now[i].y = .025f;
                // A panel swings to the front and to the back; sideways it stays near its place, so it never slides off her lap.
                if (!wing) { float aside = Vector3.Dot(s.now[i] - s.aim[i], across), may = .015f + .20f * (1 - lying * 1.4f) * row / (rows - 1f); if (Mathf.Abs(aside) > may) s.now[i] -= across * ((Mathf.Abs(aside) - may) * Mathf.Sign(aside)); }
                // On her back the front panel stays over her lap and never falls up towards her chest.
                if (lying > 0) { float short_ = Vector3.Dot(s.now[i] - s.now[i - row], up) + lying * (s.aim[i] - s.aim[i - row]).magnitude; if (short_ > 0) s.now[i] -= up * short_; }
                // Both ends of a piece give way, or a raised arm threw the whole sleeve up over itself. A fold is round: every second row keeps its distance.
                var d = s.now[i] - s.now[i - 1]; float far = d.magnitude; if (far > 1e-5f) { d *= (s.down[i] - far) / far; if (row == 1) s.now[i] += d; else { s.now[i] += d * .5f; s.now[i - 1] -= d * .5f; } }
                // While she is up it trails behind a thigh, but never far: a quick knee threw the whole panel up into her lap.
                if (stands > .99f) { var off = s.now[i] - s.laid[i]; float high = off.y - (.02f + .05f * row / (rows - 1f)), most = .03f + PanelTrails * row / (rows - 1f); if (high > 0) { s.now[i].y -= high; off.y -= high; } if (off.sqrMagnitude > most * most) s.now[i] = s.laid[i] + off.normalized * most; }
                if (row == 1) continue; d = s.now[i] - s.now[i - 2]; far = d.magnitude; float least = (s.down[i] + s.down[i - 1]) * .8f; if (far < 1e-5f || far >= least) continue;
                d *= (least - far) / far; if (row == 2) s.now[i] += d; else { s.now[i] += d * .5f; s.now[i - 2] -= d * .5f; }
            }
        }
        // The leg has the last word, and the cloth gives a little.
        for (int i = 0; i < n; i++)
        {
            if (i % rows == 0) continue; var p = s.now[i]; foreach (var l in s.limbs) p += Round(p, l, 0);
            var piece = p - s.now[i - 1]; p = s.now[i - 1] + Vector3.ClampMagnitude(piece, s.down[i] * 1.12f); if (p.y < .02f) p.y = .02f; s.now[i] = s.last[i] + Vector3.ClampMagnitude(p - s.last[i], 14 * h);
            piece = s.now[i] - s.now[i - 1]; float most = s.down[i] * 1.2f; if (piece.sqrMagnitude > most * most) s.now[i] = s.now[i - 1] + piece.normalized * most;
        }
    }

    const float PanelFalls = 9, PanelTrails = .13f;          // how fast a panel comes to where it wants to hang, per second; how far its hem may be from there, metres

    /// <summary>Where a long panel wants to hang while she is up: straight down from her belt, over a thigh that is raised before it or a calf that is folded behind it, and from the knee straight down again. The legs bend it only where they touch it, and it folds softly to both sides and along its length.</summary>
    static void Drop(Sheet s, Vector3 ahead, Vector3 across)
    {
        int rows = s.rows, n = s.now.Length; s.laid ??= new Vector3[n]; if (Turns.Length < n) { Turns = new float[n]; Soft = new float[n]; } ahead = Vector3.ProjectOnPlane(ahead, Vector3.up).normalized; const float Step_ = .17f;
        for (int pass = 0; pass < 2; pass++)
        {
            for (int c = 0; c < s.chains; c++)
            {
                int o = c * rows; var p = s.laid[o] = s.aim[o];
                for (int i = o + 1; i < o + rows; i++)
                {
                    var cut = s.aim[i] - s.aim[i - 1]; float aside = Vector3.Dot(cut, across), long_ = Mathf.Sqrt(Mathf.Max(1e-6f, s.down[i] * s.down[i] - aside * aside)), turn = pass == 0 ? i == o + 1 ? Mathf.Max(0, Mathf.Atan2(Vector3.Dot(cut, ahead), -cut.y)) : 0 : Soft[i]; var q = p;
                    for (int t = 0; t < 12; t++, turn += Step_)
                    {
                        q = p + across * aside + (Vector3.down * Mathf.Cos(turn) + ahead * Mathf.Sin(turn)) * long_; if (pass == 1) break; bool free = true; for (int k = 0; k < s.limbs.Length && free; k++) free = !Within(q, s.limbs[k], .014f); if (free) break;
                    }
                    Turns[i] = turn; s.laid[i] = p = q;
                }
            }
            if (pass == 1) break;
            for (int i = 0; i < n; i++)          // a fold reaches over to the next chains, and it begins and ends softly
            {
                int row = i % rows; if (row == 0) continue; float most = 0; for (int c = 0; c < s.chains; c++) most = Mathf.Max(most, Turns[c * rows + row] * (1 - .16f * Mathf.Abs(c - i / rows))); Soft[i] = most;
            }
            for (int i = n - 1; i >= 0; i--) if (i % rows > 1) Soft[i] = .62f * Soft[i] + .38f * Soft[i - 1];
        }
    }
    static float[] Turns = new float[0], Soft = new float[0];
    static bool Within(Vector3 p, Limb l, float more) { var x = p - l.from; x -= l.way * Mathf.Clamp(Vector3.Dot(x, l.way), 0, l.far); float wide = l.radius + more; return x.sqrMagnitude < wide * wide; }

    /// <summary>The way out of a limb for a long panel: round it, towards the side on which the panel lies.</summary>
    static Vector3 Round(Vector3 p, Limb l, float more)
    {
        var x = p - l.from; x -= l.way * Mathf.Clamp(Vector3.Dot(x, l.way), 0, l.far); float wide = l.radius + more, room = wide * wide - x.sqrMagnitude; if (room <= 0) return default;
        var way = (x + l.side[0] * (wide * 1.1f)).normalized; float high = Vector3.Dot(x, way); return way * (Mathf.Sqrt(Mathf.Max(0, high * high + room)) - high);
    }

    /// <summary>How far p must move so that it lies on the outer side of the limb. side: the outside of the cloth there while the leg hangs down, turned with the leg, so before a raised thigh it is above it.</summary>
    static bool Over(Vector3 p, Limb l, Vector3 side, out Vector3 push)
    {
        push = default; float x = p.x - l.from.x, y = p.y - l.from.y, z = p.z - l.from.z, along = x * l.way.x + y * l.way.y + z * l.way.z;
        along = along < 0 ? 0 : along > l.far ? l.far : along; x -= l.way.x * along; y -= l.way.y * along; z -= l.way.z * along;
        float high = x * side.x + y * side.y + z * side.z, room = l.radius * l.radius - (x * x + y * y + z * z - high * high);
        if (room <= 0 || high > 0 && high * high >= room) return false;
        float more = Mathf.Sqrt(room) - high; if (more >= l.reach) return false;
        push = side * more; return true;
    }

    /// <summary>The surface between the points: a knee may not come through the middle of a panel whose four corners are clear of it.</summary>
    static void Between(Sheet s, Vector3 behind)
    {
        for (int i = 0; i + s.rows < s.now.Length; i++)
        {
            int row = i % s.rows, k = i + s.rows; if (row == 0 || i / s.rows == s.split) continue;
            Clear(s, i, k, i, k, behind); Clear(s, i, k, i - 1, k - 1, behind);          // the middle between two chains, then the middle of the panel above it
        }
    }

    static void Clear(Sheet s, int a, int b, int c, int d, Vector3 behind)
    {
        foreach (var l in s.limbs)
        {
            var mid = (s.now[a] + s.now[b] + s.now[c] + s.now[d]) / 4; var push = Outside(mid, l, l.arm ? l.to + behind : (s.aim[a] + s.aim[b] + s.aim[c] + s.aim[d]) / 4) - mid;
            if (push == Vector3.zero) continue;
            s.now[a] += push; s.now[b] += push;
            if (c != a && c % s.rows > 0) { s.now[c] += push; s.now[d] += push; }          // the uppermost row is sewn on
        }
    }

    static Vector3 Outside(Vector3 p, Limb l, Vector3 home) => Outside(p, l.from, l.to, l.radius, l.longer, home);

}
