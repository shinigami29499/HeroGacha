using System.Collections.Generic;
using UnityEngine;

/// <summary>Lets hair, tails and skirt bones trail behind the body like soft springs.</summary>
[DefaultExecutionOrder(200)]
public class Sway : MonoBehaviour
{
    class Link
    {
        public Transform bone;
        public Quaternion rest;
        public Vector3 axis, tip, last;               // axis: rest direction to the tip in bone space
        public float length, stiff, hang, bend;             // hang: how much cloth falls straight down instead of following the thigh
    }

    readonly List<Link> links = new();
    Transform hips;
    Matrix4x4 before;

    Fighter figure;

    void Start()
    {
        figure = GetComponent<Fighter>();
        var body = GetComponent<Animator>();
        hips = body.GetBoneTransform(HumanBodyBones.Hips);
        var human = new HashSet<Transform>();
        for (var b = HumanBodyBones.Hips; b < HumanBodyBones.LastBone; b++) { var t = body.GetBoneTransform(b); if (t) human.Add(t); }
        Collect(hips, human);
        before = transform.localToWorldMatrix;
    }

    void Collect(Transform t, HashSet<Transform> human)
    {
        foreach (Transform c in t)
        {
            string n = c.name.ToLowerInvariant();
            bool hair = n.Contains("hair") || n.Contains("tail") || n.Contains("ribbon"), cloth = n.Contains("skirt");
            if (!human.Contains(c) && (hair || cloth) && !n.StartsWith("cloth_") && !n.Contains("_end"))
            {
                var tip = c.childCount > 0 ? c.GetChild(0).localPosition : c.localPosition;
                if (tip.sqrMagnitude > 1e-8f)
                {
                    var l = new Link { bone = c, bend = n.StartsWith("hair_") ? .3f : 1.1f,   /* a long tail of many links must not fold upwards */ rest = c.localRotation, axis = tip.normalized, stiff = cloth ? 140 : 70, hang = !cloth ? 0 : n.Contains("0_") && !n.Contains("coat") ? .25f : .75f };
                    l.length = c.TransformVector(tip).magnitude;
                    l.tip = l.last = c.TransformPoint(tip);
                    links.Add(l);
                }
            }
            Collect(c, human);
        }
    }

    void LateUpdate()
    {
        float time = Mathf.Min(figure.Drawn, .1f);
        if (time <= 0) return;
        // Hair follows most of the body's own travel and turns; only the rest makes it swing. Quick turns no longer throw it.
        var carry = transform.localToWorldMatrix * before.inverse;
        // When the body flips to the other side the hair goes along completely, or it would end up in front of the face.
        float along = Vector3.Dot(before.GetColumn(2), transform.forward) < 0 ? 1 : .8f;
        before = transform.localToWorldMatrix;
        var chest = hips.position + Vector3.up * .22f;
        foreach (var l in links)
        {
            l.tip = Vector3.Lerp(l.tip, carry.MultiplyPoint3x4(l.tip), along); l.last = Vector3.Lerp(l.last, carry.MultiplyPoint3x4(l.last), along);
        }
        int steps = Mathf.CeilToInt(time * 60 - .01f); float dt = time / steps;
        for (int step = 0; step < steps; step++) foreach (var l in links)
        {
            l.bone.localRotation = l.rest;
            var root = l.bone.position;
            var way = l.bone.TransformDirection(l.axis);
            if (l.hang > 0) way = Vector3.Slerp(way, (Vector3.down + new Vector3(way.x, 0, way.z) * .35f).normalized, l.hang);
            var want = root + way * l.length;
            var speed = (l.tip - l.last) * Mathf.Exp(-9 * dt);
            l.last = l.tip;
            var p = l.tip + speed + ((want - l.tip) * l.stiff + Vector3.down * 7) * dt * dt;
            p = Vector3.Lerp(p, want, 1 - Mathf.Exp(-(l.stiff > 100 ? 14 : 5) * dt));
            // Keep out of the body: one upright capsule around hips and chest.
            var axis = new Vector3(chest.x, Mathf.Clamp(p.y, chest.y - .45f, chest.y + .3f), chest.z);
            var off = p - axis;
            if (l.stiff < 100)
            {
                // Below the shoulders hair stays behind: a leaning body would else carry a lock in front of its chest.
                float ahead = Vector3.Dot(off, transform.forward) + .03f;
                if (ahead > 0 && p.y < chest.y + .16f) off -= transform.forward * ahead;
                if (off.magnitude < .13f) off = off.normalized * .13f;
                p = axis + off;
            }
            // A lock never folds back on itself.
            p = root + Vector3.RotateTowards((want - root).normalized, (p - root).normalized, l.bend, 0) * l.length;
            l.tip = p;
            l.bone.rotation = Quaternion.FromToRotation(l.bone.TransformDirection(l.axis), p - root) * l.bone.rotation;
        }
    }
}
