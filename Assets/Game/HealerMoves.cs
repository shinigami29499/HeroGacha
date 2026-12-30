using System.Collections.Generic;
using UnityEngine;

/// <summary>The healer's own key poses, moves and walk: upright, feet close together, the staff beside or before her, both hands on it when she thrusts or pushes; she only walks.
/// The numbers are those of Tools/healer_moves.py, which plays them in Blender: change both together.</summary>
public static class HealerMoves
{
    static Vector2 H(float x, float y) => new(x, y);
    static Vector3 P(float x, float y, float z) => new(x, y, z);
    /// <summary>Written from her own body (ahead, up, to her right), so that it stays right whatever way she is turned.</summary>
    static Vector3 Body(float twist, Vector3 v) { float a = twist * Mathf.Deg2Rad; return new Vector3(v.x * Mathf.Cos(a) - v.z * Mathf.Sin(a), v.y, v.x * Mathf.Sin(a) + v.z * Mathf.Cos(a)); }
    static Pose Gentle(float turn, float twist, Vector3 staffHand, Vector3 freeHand, System.Action<Pose> more = null)
    {
        var p = new Pose
        {
            hip = H(0, .985f), pelvis = 1, turn = turn, chest = 2, twist = twist, roll = 0, lead = Body(twist, staffHand), rear = Body(twist, freeHand), leadElbow = Body(twist, P(-.25f, -1, -.55f)), rearElbow = Body(twist, P(-.25f, -1, .55f)),
            leadFoot = P(.13f, 0, -.05f), rearFoot = P(-.10f, 0, .07f), leadKnee = Body(turn, P(1, 0, -.02f)), rearKnee = Body(turn, P(1, 0, .06f)), leadHeel = 0, rearHeel = 0, open = .75f,
        };
        more?.Invoke(p); return p;
    }

    public static readonly Dictionary<string, Pose> Calm = new()
    {
        // At rest and while she draws a shot (that is most of a fight) her knees are nearly straight and her hips over her feet: the camera looks down on her at a slant, and near the edge of the picture the smallest bend looks as if she sat.
        ["stand"] = Gentle(42, 46, P(.52f, -.36f, -.16f), P(.34f, -.4f, -.5f), p => { p.hip = H(.02f, 1.012f); p.pelvis = 1; p.chest = 2; p.leadFoot = P(.10f, 0, -.05f); p.rearFoot = P(-.07f, 0, .06f); }),
        ["breath"] = Gentle(42, 47, P(.52f, -.34f, -.16f), P(.36f, -.38f, -.49f), p => { p.hip = H(.02f, 1.015f); p.pelvis = 1; p.chest = 1; p.leadFoot = P(.10f, 0, -.05f); p.rearFoot = P(-.07f, 0, .06f); }),
        ["shy"] = Gentle(48, 50, P(.56f, -.34f, .06f), P(.4f, -.4f, -.4f), p => { p.both = 1; p.above = -.1f; p.chest = 4; p.rearHeel = 6; }),
        ["draw"] = Gentle(62, 74, P(.3f, -.1f, .02f), P(.5f, -.2f, -.3f), p => { p.hip = H(0, 1.008f); p.pelvis = 0; p.chest = 0; p.staff = P(-.3f, 1, .06f); p.leadFoot = P(.10f, 0, -.05f); p.rearFoot = P(-.09f, 0, .07f); p.both = 1; p.above = -.2f; }),
        ["send"] = Gentle(30, 26, P(.62f, .08f, .1f), P(.3f, -.42f, .3f), p => { p.hip = H(.07f, 1.004f); p.pelvis = 3; p.chest = 8; p.staff = P(.62f, 1, .04f); p.both = 1; p.above = -.12f; p.leadFoot = P(.19f, 0, -.04f); p.rearFoot = P(-.11f, 0, .07f); p.rearHeel = 7; }),
        ["hug"] = Gentle(48, 50, P(.34f, -.34f, .2f), P(.3f, -.34f, -.3f), p => { p.hip = H(-.08f, .95f); p.pelvis = -3; p.chest = -6; p.staff = P(-.05f, 1, .12f); p.both = 1; p.above = .17f; p.leadFoot = P(.1f, 0, -.04f); p.rearFoot = P(-.16f, 0, .06f); p.leadHeel = 10; }),
        ["push"] = Gentle(24, 20, P(.82f, -.16f, .22f), P(.8f, -.1f, -.2f), p => { p.hip = H(.15f, .945f); p.pelvis = 9; p.chest = 14; p.staff = P(.11f, 1, .14f); p.both = 1; p.above = .19f; p.leadFoot = P(.27f, 0, -.04f); p.rearFoot = P(-.15f, 0, .06f); p.rearHeel = 38; }),
        // The push as a critical blow: the staff hugged to her chest, then her whole weight behind it, on a long step.
        ["brace"] = Gentle(50, 52, P(.36f, -.36f, .2f), P(.32f, -.36f, -.3f), p => { p.hip = H(-.17f, .9f); p.pelvis = -5; p.chest = -9; p.staff = P(-.04f, 1, .12f); p.both = 1; p.above = .17f; p.leadFoot = P(.06f, 0, -.04f); p.rearFoot = P(-.26f, 0, .07f); p.leadHeel = 24; }),
        ["shove"] = Gentle(16, 10, P(.93f, -.06f, .22f), P(.91f, -.02f, -.2f), p => { p.hip = H(.27f, .89f); p.pelvis = 15; p.chest = 21; p.staff = P(.2f, 1, .14f); p.both = 1; p.above = .19f; p.leadFoot = P(.5f, 0, -.05f); p.rearFoot = P(-.24f, 0, .07f); p.rearHeel = 52; }),
        ["gather"] = Gentle(50, 52, P(.56f, -.42f, .02f), P(.4f, -.46f, -.42f), p => { p.hip = H(.01f, 1.003f); p.pelvis = 2; p.chest = 6; p.staff = P(.04f, 1, .05f); p.both = 1; p.above = .12f; p.leadFoot = P(.10f, 0, -.05f); p.rearFoot = P(-.08f, 0, .07f); }),
        ["lift"] = Gentle(50, 52, P(.42f, .72f, -.1f), P(.7f, -.02f, .34f), p => { p.hip = H(.02f, 1.058f); p.pelvis = -1; p.chest = -4; p.staff = P(.1f, 1, .04f); p.leadFoot = P(.09f, 0, -.05f); p.rearFoot = P(-.07f, 0, .06f); p.leadHeel = 12; p.rearHeel = 14; p.open = 1; }),
        ["shrink"] = Gentle(52, 56, P(.52f, -.26f, .04f), P(.32f, -.3f, -.3f), p => { p.hip = H(-.12f, .925f); p.pelvis = 3; p.chest = 8; p.staff = P(.1f, 1, .1f); p.both = 1; p.above = -.09f; p.leadFoot = P(.05f, 0, -.04f); p.rearFoot = P(-.2f, 0, .07f); p.rearHeel = 16; p.leadKnee = P(.4423f, 0, .9235f); p.rearKnee = P(.7575f, 0, .6772f); }),
        ["lean"] = Gentle(50, 52, P(.56f, -.22f, .02f), P(.4f, -.28f, -.34f), p => { p.hip = H(-.02f, .93f); p.pelvis = 3; p.chest = 8; p.staff = P(.1f, 1, .02f); p.both = 1; p.above = -.09f; p.leadKnee = P(.5202f, 0, .8689f); p.rearKnee = P(.7347f, 0, .6889f); }),
        ["kneel"] = Gentle(78, 76, P(.58f, -.02f, -.1f), P(.42f, -.12f, -.34f), p => { p.hip = H(-.05f, .37f); p.pelvis = 6; p.chest = 14; p.staff = P(.12f, 1, .06f); p.both = 1; p.above = -.09f; p.leadFoot = P(-.14f, .02f, -.52f); p.rearFoot = P(-.32f, .02f, -.44f); p.leadHeel = 80; p.rearHeel = 80; p.leadKnee = P(.35f, -.9f, 1); p.rearKnee = P(.1f, -.9f, 1); }),
        ["tip"] = Gentle(88, 88, P(.4f, -.34f, .1f), P(.44f, .2f, .1f), p => { p.hip = H(-.1f, .08f); p.pelvis = -52; p.chest = -56; p.staff = P(-.9f, .3f, .2f); p.leadFoot = P(.66f, -.34f, .03f); p.rearFoot = P(.68f, -.27f, -.03f); p.leadFree = 1; p.rearFree = 1; p.leadHeel = 50; p.rearHeel = 50; p.leadKnee = P(.3f, .1f, 1); p.rearKnee = P(.3f, .05f, 1); p.lying = .5f; }),
        ["lie"] = Gentle(90, 88, P(.62f, -.34f, .1f), P(.5f, .34f, -.06f), p => { p.hip = H(-.14f, -.17f); p.pelvis = -87; p.chest = -85; p.staff = P(-1, 0, .1f); p.leadFoot = P(.86f, -.18f, .02f); p.rearFoot = P(.87f, -.11f, -.02f); p.leadFree = 1; p.rearFree = 1; p.leadHeel = 50; p.rearHeel = 50; p.leadKnee = P(.2f, .15f, 1); p.rearKnee = P(.2f, 0, 1); p.lying = 1; }),
    };

    /// <summary>Her shot with more of her in it (owner, 30 December 2026): she leans back as she draws the light and sends it with a step of the hips. The knees stay as they were (the camera's slant).</summary>
    static HealerMoves()
    {
        var draw = Calm["draw"]; draw.hip.x -= .08f; draw.chest -= 12; draw.pelvis -= 3;
        var send = Calm["send"]; send.hip.x += .07f; send.chest += 12; send.pelvis += 4; send.lead.y += .10f; send.rearHeel += 12;
    }

    public static Pose Stand(float t) => Pose.Mix(Calm["stand"], Calm["breath"], .5f + .5f * Mathf.Sin(t * 2.3f));

    /// <summary>A move of hers: drawn back to coil, thrown to hit at wind seconds (the light leaves then), held, let go over let seconds.</summary>
    public readonly struct Act
    {
        public readonly string coil, hit; public readonly float wind, hold, let;
        public Act(string coil, string hit, float wind, float hold, float let) { this.coil = coil; this.hit = hit; this.wind = wind; this.hold = hold; this.let = let; }
        public Pose At(float t, Pose start, Pose end)
        {
            const float over = .03f; float u = t / wind;
            if (u < .55f) return Pose.Mix(start, Calm[coil], Mathf.SmoothStep(0, 1, u / .55f));
            if (u < .68f) return Calm[coil];
            if (u < 1) { float k = (u - .68f) / .32f; return Pose.Mix(Calm[coil], Calm[hit], k * k * (2.2f - 1.2f * k)); }
            float held = t - wind; var out_ = Pose.Mix(Calm[coil], Calm[hit], 1 + over * Mathf.Exp(-held * 7) * Mathf.Sin(held * 14));
            return held < hold ? out_ : Pose.Mix(out_, end, Mathf.SmoothStep(0, 1, (held - hold) / let));
        }
    }
    /// <summary>ranged: the plain attack and the heal of every third one; push: close up; shove: the same as a critical blow; heal: the staff goes up.</summary>
    public static readonly Dictionary<string, Act> Acts = new()
    {
        ["ranged"] = new("draw", "send", .38f, .1f, .37f),
        ["push"] = new("hug", "push", .34f, .08f, .4f),
        ["shove"] = new("brace", "shove", .34f, .16f, .48f),
        ["heal"] = new("gather", "lift", .45f, .3f, .75f),
    };

    /// <summary>Small gliding steps in any direction; a foot on the floor stays where it is. In a hurry she turns all the way round and walks forwards.</summary>
    public class Walk
    {
        float phase, much, yaw; Vector2 way;
        static float Wrap(float d) => Mathf.Repeat(d + 180, 360) - 180;
        /// <summary>goal: x to the enemy, y to the viewer, metres a second. leg: metres of her leg (Poser.Leg).</summary>
        public Pose Step(Pose at, Vector2 goal, float leg, float dt)
        {
            way += (goal - way) * (1 - Mathf.Exp(-7 * dt)); float v = way.magnitude; much = Mathf.Min(1, v / .5f);
            if (v < .04f) { yaw = 0; return at; }
            float haste = Mathf.Clamp01((v - 1.1f) / .6f), more = Mathf.Clamp01((v - 1.7f) / .5f), time = .62f - .13f * haste - .07f * more - .10f * Mathf.Max(0, 1 - v / .9f);
            phase = (phase + dt / time) % 1; float part = .60f - .05f * haste; var go = way * (time * part / leg); var p = Pose.Mix(at, at, 0); float near = much;
            float face = Mathf.Atan2(way.y, way.x) * Mathf.Rad2Deg; bool ahead_ = way.x > .3f * v;
            float aim = ahead_ && Mathf.Abs(face) < 60 ? 20 : 42; if (ahead_ && Mathf.Abs(face) > 20) aim = Mathf.Clamp(face, -20, 75);
            float whole = Wrap(face - p.turn); if (whole < -150) whole += 360;
            float want = (aim - p.turn) * (1 - haste) + whole * haste;                  // the long way round if it shows us her face
            yaw += (want - yaw) * (1 - Mathf.Exp(-9 * dt)); float d = yaw * near; p.turn += d; p.twist += d;
            Vector3 Round(Vector3 q) { float r = -d * Mathf.Deg2Rad; return new Vector3(q.x * Mathf.Cos(r) + q.z * Mathf.Sin(r), q.y, -q.x * Mathf.Sin(r) + q.z * Mathf.Cos(r)); }
            p.lead = Round(p.lead); p.rear = Round(p.rear); p.leadElbow = Round(p.leadElbow); p.rearElbow = Round(p.rearElbow); p.leadKnee = Round(p.leadKnee); p.rearKnee = Round(p.rearKnee);
            float a = p.turn * Mathf.Deg2Rad; var right = new Vector2(-Mathf.Sin(a), Mathf.Cos(a)); float front = Mathf.Max(0, Vector2.Dot(way / v, new Vector2(Mathf.Cos(a), Mathf.Sin(a))));
            void Foot(float offset, float side, ref Vector3 foot, ref float heel)
            {
                float u = (phase + offset) % 1, k, up = 0, h; var own = right * (side * .078f);
                if (u < part) { k = .5f - u / part; h = 26 * Mathf.SmoothStep(0, 1, (u / part - .62f) / .38f) * front; }
                else { float s = (u - part) / (1 - part); k = Mathf.SmoothStep(0, 1, s) - .5f; up = (.085f + .04f * haste) * Mathf.Sin(s * Mathf.PI) * near; h = 26 * (1 - Mathf.SmoothStep(0, 1, s * 1.6f)) * front; }
                var f = own + go * k; foot = foot * (1 - near) + new Vector3(f.x, up, f.y) * near; heel = heel * (1 - near) + h * near;
            }
            Foot(0, -1, ref p.leadFoot, ref p.leadHeel); Foot(.5f, 1, ref p.rearFoot, ref p.rearHeel);
            float beat = Mathf.Cos((phase - part / 2) * 4 * Mathf.PI), sway = Mathf.Sin((phase - part / 2) * 2 * Mathf.PI + Mathf.PI / 2);
            p.hip = H(0, .994f + .012f * beat - .008f * haste - .012f * more); p.pelvis += (1 + 1.5f * haste) * near; p.chest += 1.5f * haste * near; p.twist += 3.5f * sway * near; p.roll += 1.3f * sway * near;
            var on = new Vector3(way.x, 0, way.y) / v; p.lead += on * (.07f * sway * near) + Vector3.up * (.02f * beat); p.staff += on * ((.05f + .06f * sway) * near);
            p.hold = haste * near * Mathf.Max(0, 1 - Mathf.Abs(want - yaw) / 40);          // once she has turned
            return p;
        }
    }
}
