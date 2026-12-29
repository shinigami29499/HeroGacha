using UnityEngine;

/// <summary>The feet in the stance. A foot stands on its spot of the floor and stays there, whatever carries the body: its own way round the opponent, a neighbour that pushes, a turn. When the body has gone too far from it, the foot is lifted and set down where it belongs, one after the other, the one that is farther behind first.
/// So a body that is moved always shows steps and never glides. The run has its own feet (Runner), the dizzy too (Tumble).</summary>
public class Footwork
{
    const float Slack = .035f, Far = .36f, Farthest = .62f;          // leg lengths a foot may stand off its place before it steps; from here on it steps although the other one is still in the air; from here on it does not wait at all
    const float Slow = .25f, Quick = .15f, Rest = .05f;              // seconds in the air at a slow and at the fastest step; both feet on the floor in between when nothing hurries
    const float Reach = .70f;          // leg lengths from the hips along the floor that a standing foot can be; farther off it would be dragged along
    readonly Poser poser; readonly Transform root;
    struct Foot { public Vector3 spot, from; public float air, time; public bool up; } readonly Foot[] feet = new Foot[2];          // 0 the leading, 1 the rear one
    const float Deepest = .14f; Vector3 last, speed; float still, sunk; int frame = -9;
    public Footwork(Poser poser, Transform root) { this.poser = poser; this.root = root; }

    /// <summary>Held by a light blow: no new step begins; a foot that is in the air still comes down.</summary>
    public bool Held;
    /// <summary>She faces the other side now: the leading foot is the other one, both stand where they stood.</summary>
    public void Flip() => (feet[0], feet[1]) = (feet[1], feet[0]);

    /// <summary>The pose with its feet on the floor of the world. at: the stance; home: a stance that stands where the feet want to stand.</summary>
    public Pose Step(Pose at, Pose home, float dt)
    {
        var here = root.position; here.y = 0; bool fresh = Time.frameCount - frame > 1 || (here - last).magnitude > .5f; float leg = poser.Leg;
        if (fresh) { for (int i = 0; i < 2; i++) { bool known = poser.Was(i, out var there, out float high) && (there - here).magnitude < leg; if (!known) there = here + poser.Spot(Floor(i == 0 ? at.leadFoot : at.rearFoot)); there.y = 0; feet[i] = new Foot { spot = there, from = there, up = known && high > .02f, time = Slow * .7f }; } speed = Vector3.zero; }          // from where the last pose had them, also a foot that is still in the air after a kick
        else if (dt > 0) speed = Vector3.Lerp(speed, Vector3.ClampMagnitude((here - last) / dt, 3), 1 - Mathf.Exp(-14 * dt));
        last = here; frame = Time.frameCount; still += dt; float fast = Mathf.InverseLerp(.2f, 1.9f, speed.magnitude), time = Mathf.Lerp(Slow, Quick, fast); var way = speed.magnitude > .15f ? speed.normalized : Vector3.zero;
        var p = Pose.Mix(at, at, 0); int first = -1; float most = Slack, ahead = 0;
        for (int i = 0; i < 2; i++)
        {
            ref var f = ref feet[i]; var goal = here + poser.Spot(Floor(i == 0 ? home.leadFoot : home.rearFoot));
            if (f.up)
            {
                f.air += dt; float s = Mathf.Clamp01(f.air / f.time); f.spot = Vector3.Lerp(f.from, goal + speed * (f.time * .9f), Mathf.SmoothStep(0, 1, s)); if (s >= 1) { f.up = false; still = 0; }
                continue;
            }
            var off = (goal - f.spot) / leg; var from = poser.Along(f.spot - here); if ((off.magnitude > Farthest || new Vector2(from.x - at.hip.x, from.z).magnitude > Reach) && !Held) { f.up = true; f.air = 0; f.time = Quick; f.from = f.spot; continue; }          // Reach: also a foot set down ahead of a body that then stopped short of it
            float behind = way == Vector3.zero ? off.magnitude : Mathf.Max(Vector3.Dot(off, way), (off - way * Vector3.Dot(off, way)).magnitude * .8f); if (behind > Slack) { float leads = way == Vector3.zero ? behind : Vector3.Dot(goal - here, way); if (first < 0 || leads > ahead) { first = i; ahead = leads; } most = Mathf.Max(most, behind); }          // ahead of the body it stands well: the body comes to it. Of two that are due the one on the side she goes to steps first
        }
        if (first >= 0 && !Held && (!feet[1 - first].up && (still >= Rest * (1 - fast) || most > .2f) || most > Far)) { ref var f = ref feet[first]; f.up = true; f.air = 0; f.time = time; f.from = f.spot; }
        float lifted = 0; for (int i = 0; i < 2; i++)
        {
            ref var f = ref feet[i]; var v = poser.Along(f.spot - here); if (f.up) { float s = Mathf.Clamp01(f.air / f.time), far = Mathf.Clamp01((f.spot - f.from).magnitude / leg * 2.5f); v.y = Mathf.Max(.004f, Mathf.Sin(s * Mathf.PI) * Mathf.Lerp(.05f, .16f, far)); lifted = Mathf.Max(lifted, v.y); }
            v.y = Mathf.Max(v.y, i == 0 ? at.leadFoot.y : at.rearFoot.y); if (i == 0) p.leadFoot = v; else p.rearFoot = v;
        }
        var go = poser.Along(speed); float part = Mathf.Clamp01(speed.magnitude); p.hip.y += (lifted * .16f - .03f) * part;
        // A foot that is far behind lifts its heel, and the hips give just so far that the leg reaches it.
        float need = 0; for (int i = 0; i < 2; i++) { if (feet[i].up) continue; var v = i == 0 ? p.leadFoot : p.rearFoot; float far = new Vector2(v.x - p.hip.x, v.z).magnitude, more = Mathf.Clamp01((far - .42f) / .3f) * 34; if (i == 0) p.leadHeel += more; else p.rearHeel += more; far += .02f; need = Mathf.Max(need, p.hip.y - Mathf.Sqrt(Mathf.Max(.2f, .97f - far * far))); }
        sunk = fresh ? 0 : Mathf.MoveTowards(sunk, Mathf.Clamp(need, 0, Deepest), 1.6f * dt); p.hip.y -= sunk; p.chest += 2 * part; p.roll += Mathf.Clamp(go.z * .7f, -2.5f, 2.5f); return p;
    }
    static Vector3 Floor(Vector3 v) { v.y = 0; return v; }
}
