using UnityEngine;

/// <summary>A beaten soldier lets go of his weapon (Soldiers.cs; Design/ENEMIES.md): it flies from the hand, falls flat on the floor and stays there until he has run off. The weapon has a bone of its own below the hand (Setup.Held_), and this moves that bone after everything else has moved the body, so nothing new is drawn. Looks only.</summary>
[DefaultExecutionOrder(418)]
public class Dropped : MonoBehaviour
{
    public const string Bone = "Held";
    const float Fall = 12, Flat = .03f, Stays = 1.9f, Goes = .35f;          // metres a second, each second; metres above the floor it lies; seconds it lies, and in which it is gone
    Vector3 at, go, along, turn, size; Quaternion lies; float floor, spin, time = -1, lain; bool down;

    /// <summary>of: whose it was; way: where the weapon points in the axes of this bone; go: metres a second it leaves the hand with; floor: how high the floor is.</summary>
    public void Begin(Fighter of, Vector3 way, Vector3 go, float floor)
    {
        if (time >= 0) return; time = 0; at = transform.position; lies = transform.rotation; size = transform.localScale; along = way.normalized; this.go = go; this.floor = floor; spin = Random.Range(260f, 420f) * (Random.value < .5f ? -1 : 1); turn = new Vector3(Random.Range(-.3f, .3f), 1, Random.Range(-.3f, .3f)).normalized;
        foreach (var r in of.GetComponentsInChildren<SkinnedMeshRenderer>()) { var b = r.localBounds; b.Expand(24); r.localBounds = b; }          // it lies where the body no longer is, and is still to be drawn
    }

    void LateUpdate()
    {
        if (time < 0) return; float dt = Time.deltaTime; time += dt;
        if (!down)
        {
            go.y -= Fall * dt; at += go * dt; lies = Quaternion.AngleAxis(spin * dt, turn) * lies; var way = lies * along; var level = new Vector3(way.x, 0, way.z);
            if (level.sqrMagnitude > 1e-4f) lies = Quaternion.Slerp(Quaternion.identity, Quaternion.FromToRotation(way, level), 1 - Mathf.Exp(-(at.y - floor < .5f ? 22 : 5) * dt)) * lies;          // it comes down flat
            if (at.y <= floor + Flat) { at.y = floor + Flat; if (go.y < -1.6f) go = new Vector3(go.x * .5f, -go.y * .25f, go.z * .5f); else down = true; }
        }
        else { lain += dt; go *= Mathf.Exp(-9 * dt); go.y = 0; at += go * dt; var way = lies * along; var level = new Vector3(way.x, 0, way.z); if (level.sqrMagnitude > 1e-4f) lies = Quaternion.Slerp(Quaternion.identity, Quaternion.FromToRotation(way, level), 1 - Mathf.Exp(-30 * dt)) * lies; }
        transform.SetPositionAndRotation(at, lies); transform.localScale = size * (1 - Mathf.Clamp01((lain - Stays) / Goes));
    }
}
