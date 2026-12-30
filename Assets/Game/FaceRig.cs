using UnityEngine;

/// <summary>Moves the face bones (Face_*, made by Tools/hero_rig.py) on top of the expressions: the jaw drops with an open mouth, brows, lids, cheeks, nose and lips pull with the feeling. A body without them shows the expressions alone, as before.</summary>
public partial class Mood
{
    /// <summary>One face bone: where it rests, and in its parent the ways outwards (away from the nose), up and forwards, as long as the width of one brow.</summary>
    class Nerve { public Transform bone; public Vector3 rest, outward, up, ahead; public Quaternion turned; }
    Nerve jaw; Nerve[] brows, lidsUp, lidsLow, cheeks, noses, corners, lipsUp, lipsLow;

    void Face()
    {
        var bones = new System.Collections.Generic.Dictionary<string, Transform>(); foreach (var t in GetComponentsInChildren<Transform>(true)) if (t.name.StartsWith("Face_")) bones[t.name] = t;
        if (!bones.TryGetValue("Face_Jaw", out var chin) || !bones.ContainsKey("Face_Brow_L_2")) return;
        // Her own directions, read from the bones themselves, so that they hold in any pose.
        Vector3 Spot(string n) => bones[n].position;
        var side = Spot("Face_Brow_L_2") - Spot("Face_Brow_R_2"); var high = (Spot("Face_Brow_L_1") + Spot("Face_Brow_R_1")) / 2 - Spot("Face_LipUp_C");
        side.Normalize(); high = Vector3.ProjectOnPlane(high, side).normalized; var front = Vector3.Cross(side, high); if (Vector3.Dot(front, Spot("Face_LipUp_C") - chin.position) < 0) front = -front;
        float unit = Vector3.Distance(Spot("Face_Brow_L_0"), Spot("Face_Brow_L_2"));
        Nerve One(string name, float way = 1)
        {
            var b = bones[name]; var p = b.parent;
            return new() { bone = b, rest = b.localPosition, turned = b.localRotation, outward = p.InverseTransformVector(side * unit * way), up = p.InverseTransformVector(high * unit), ahead = p.InverseTransformVector(front * unit) };
        }
        Nerve[] Both(params string[] names) { var all = new System.Collections.Generic.List<Nerve>(); foreach (var n in names) foreach (var k in "LR") if (bones.ContainsKey(n.Replace("?", k.ToString()))) all.Add(One(n.Replace("?", k.ToString()), k == 'L' ? 1 : -1)); return all.ToArray(); }
        jaw = One("Face_Jaw"); jaw.outward = chin.parent.InverseTransformDirection(side);          // the axis the chin turns about
        brows = Both("Face_Brow_?_0", "Face_Brow_?_1", "Face_Brow_?_2"); lidsUp = Both("Face_LidUp_?_0", "Face_LidUp_?_1", "Face_LidUp_?_2"); lidsLow = Both("Face_LidLow_?_0", "Face_LidLow_?_1", "Face_LidLow_?_2");
        cheeks = Both("Face_Cheek_?_0", "Face_Cheek_?_1"); noses = Both("Face_Nose_?"); corners = Both("Face_Corner_?");
        lipsUp = new[] { One("Face_LipUp_L"), One("Face_LipUp_C"), One("Face_LipUp_R", -1) }; lipsLow = new[] { One("Face_LipLow_L"), One("Face_LipLow_C"), One("Face_LipLow_R", -1) };
    }

    const float Much = 1.6f;          // seen from the camera of the fight a smaller pull is lost
    static void Pull(Nerve n, float outward, float up, float ahead = 0) => n.bone.localPosition = n.rest + (n.outward * outward + n.up * up + n.ahead * ahead) * Much;

    void Features()
    {
        if (jaw == null || !Quality.Now.face) return;          // on the lightest level the expressions alone
        float At(Part p) => now[(int)p];
        float angry = At(Part.BrowAngry), sorrow = At(Part.BrowSorrow), lifted = At(Part.BrowUp), glad = At(Part.BrowJoy);
        float a = At(Part.A), i = At(Part.I), o = At(Part.O), smile = At(Part.MouthJoy), snarl = At(Part.MouthAngry), down = At(Part.MouthSorrow);
        float squint = Mathf.Max(At(Part.EyeAngry), At(Part.EyeJoy)), wide = At(Part.EyeWide), breath = Mathf.Sin(Time.time * 2.3f);
        // A face is never quite still: the lips part a little as she breathes, and now and then a brow moves.
        float t = Time.time + (GetHashCode() & 63), rest = .5f + .5f * breath, stir = Mathf.Pow(Mathf.Max(0, Mathf.Sin(t * .83f) * Mathf.Sin(t * .31f)), 3);
        jaw.bone.localRotation = Quaternion.AngleAxis(4f * a + 2.5f * o + 1f * i + .7f * rest, jaw.outward) * jaw.turned;
        lifted += .25f * stir;
        // brows: three pairs from the nose outwards, left and right in turn
        for (int k = 0; k < brows.Length; k++)
        {
            int part = k / 2; float inner = part == 0 ? 1 : part == 1 ? .4f : -.2f;
            Pull(brows[k], -.02f * angry * (part == 0 ? 1 : 0), .06f * lifted + .02f * glad * (part == 1 ? 1 : .5f) - .05f * angry * inner + .06f * sorrow * inner, .012f * angry * inner);
        }
        for (int k = 0; k < lidsUp.Length; k++) Pull(lidsUp[k], 0, .03f * wide - (k / 2 == 0 ? .025f : .008f) * At(Part.EyeAngry) - .012f * At(Part.EyeSorrow) * (k / 2 == 2 ? 1 : 0));
        foreach (var n in lidsLow) Pull(n, 0, .030f * squint - .012f * wide);
        foreach (var n in cheeks) Pull(n, .02f * smile, .05f * smile + .025f * squint, .02f * smile + .004f * breath);
        foreach (var n in noses) Pull(n, .010f * (angry + snarl) * .5f + .004f * Mathf.Max(0, breath), .012f * snarl);
        foreach (var n in corners) Pull(n, .05f * i + .03f * smile - .06f * o, .05f * smile - .04f * down - .02f * snarl);
        for (int k = 0; k < 3; k++)
        {
            bool middle = k == 1;
            Pull(lipsUp[k], 0, (middle ? .012f : .006f) * a + .02f * snarl, .030f * o);
            Pull(lipsLow[k], 0, -(middle ? .015f : .008f) * a - .01f * i, .030f * o);
        }
    }
}
