using System.Linq;
using UnityEngine;

/// <summary>Mor has no legs: below her skirt a tail of white flame hangs from her hips (bones Spirit_0 to Spirit_7, made by the model). It keeps the soft curve it has at rest, waves slowly from the hips to the tip, stays behind when she moves, swings round after her when she turns, and lies on the floor when she lies. It never goes into the floor.</summary>
[DefaultExecutionOrder(205)]          // after her pose, before skirt and hair
public class SpiritTail : MonoBehaviour
{
    const float Stiff = 22, Soft = 7, Drags = .15f, Most = 1.5f, Thick = .035f;          // how fast the first and the last piece follow, a second; how much a metre a second draws the tip behind, and at most; metres the pieces stay over the floor
    Transform hips, trunk; Transform[] bone; Vector3[] rest, way; Quaternion[] turn; float[] length; Quaternion stood; Vector3 was, drag; float clock; Cloth cloth;

    void Start()
    {
        var all = GetComponentsInChildren<Transform>(true).Where(t => t.name.StartsWith("Spirit_")).OrderBy(t => int.Parse(t.name.Split('_')[1])).ToArray(); if (all.Length < 3) { enabled = false; return; }
        cloth = GetComponent<Cloth>(); Begin(GetComponent<Animator>().GetBoneTransform(HumanBodyBones.Hips), all);
    }
    /// <summary>To be called while she stands in her rest pose.</summary>
    public void Begin(Transform on, Transform[] chain)
    {
        trunk = transform; hips = on; bone = chain; int n = bone.Length; var back = Quaternion.Inverse(trunk.rotation); stood = back * hips.rotation; rest = new Vector3[n]; way = new Vector3[n]; turn = new Quaternion[n]; length = new float[n];
        for (int i = 0; i < n; i++)
        {
            var to = i < n - 1 ? bone[i + 1].position - bone[i].position : (bone[i].position - bone[i - 1].position) * .8f; length[i] = to.magnitude; way[i] = to.normalized; rest[i] = back * way[i]; turn[i] = back * bone[i].rotation;
        }
        was = hips.position;
    }

    void LateUpdate() => Step(cloth && cloth.Own >= 0 ? cloth.Own : Time.deltaTime);
    public void Step(float dt)
    {
        dt = Mathf.Min(dt, 1 / 20f); if (dt <= 0) return; int n = bone.Length;
        // Upright it hangs from her hips and only turns round with them; the further she tips over, the more it goes along as a whole.
        var tilt = hips.rotation * Quaternion.Inverse(stood); var ahead = Vector3.ProjectOnPlane(tilt * Vector3.forward, Vector3.up); float lies = Mathf.InverseLerp(.75f, .30f, (tilt * Vector3.up).y);
        var frame = ahead.sqrMagnitude > .01f ? Quaternion.LookRotation(ahead, Vector3.up) : trunk.rotation; if (lies > 0) frame = Quaternion.Slerp(frame, tilt, lies);
        var speed = (hips.position - was) / dt; was = hips.position; if (speed.sqrMagnitude > 900) speed = drag;          // set down somewhere else: nothing is drawn out after her
        drag = Vector3.Lerp(drag, speed, 1 - Mathf.Exp(-9 * dt)); var behind = Vector3.ClampMagnitude(drag * Drags, Most); clock += dt * (1 + drag.magnitude * .22f);
        Vector3 right = frame * Vector3.right, front = frame * Vector3.forward, at = bone[0].position; float floor = trunk.position.y + Thick, calm = 1 / (1 + behind.magnitude * .4f);
        for (int i = 0; i < n; i++)
        {
            float k = (i + 1f) / n; var want = frame * rest[i] - behind * (k * Mathf.Sqrt(k) * 1.5f) + (front * (Mathf.Sin(clock * 3.1f - k * 3.8f) * .30f) + right * (Mathf.Sin(clock * 2.2f - k * 3.1f + 1) * .26f)) * (k * calm);
            var to = Vector3.Slerp(way[i], want.normalized, 1 - Mathf.Exp(-Mathf.Lerp(Stiff, Soft, k) * dt)).normalized; float low = (floor - at.y) / Mathf.Max(length[i], 1e-4f);
            if (to.y < low) { low = Mathf.Clamp(low, -1, .9f); var flat = new Vector3(to.x, 0, to.z); if (flat.sqrMagnitude < 1e-4f) flat = -front; to = flat.normalized * Mathf.Sqrt(1 - low * low) + Vector3.up * low; }
            way[i] = to; bone[i].SetPositionAndRotation(at, Quaternion.FromToRotation(frame * rest[i], to) * frame * turn[i]); at += to * length[i];
        }
    }
    /// <summary>For the checks: how far the tail is under the floor, metres, and the fastest piece from the hips, metres a second.</summary>
    public Vector3 Tip => bone[^1].position + way[^1] * length[^1]; public float Lowest => bone.Min(b => b.position.y) - transform.position.y;
}
