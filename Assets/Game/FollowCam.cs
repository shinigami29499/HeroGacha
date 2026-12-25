using UnityEngine;

/// <summary>Camera behind the hero that leans toward the nearest enemy and shakes on hits.</summary>
public class FollowCam : MonoBehaviour
{
    static float shake;
    Vector3 focus;
    float yaw;

    public static void Kick(float amount) => shake = Mathf.Max(shake, amount);

    void LateUpdate()
    {
        var hero = Hero.One;
        if (!hero) return;
        float dt = Time.unscaledDeltaTime;
        Fighter near = null; float best = 9;
        foreach (var f in Fighter.All)
            if (f != hero && f.Alive && Vector3.Distance(f.transform.position, hero.transform.position) is var d && d < best) { best = d; near = f; }
        var aim = hero.transform.position + Vector3.up * 1.15f;
        if (near) aim = Vector3.Lerp(aim, near.transform.position + Vector3.up * 1.15f, .32f);
        focus = Vector3.Lerp(focus, aim, 1 - Mathf.Exp(-7 * dt));
        yaw += TouchPad.Look.x * .18f;
        if (near)
        {
            // Swing to the side of the fight, so both bodies and the hit can be seen.
            var line = near.transform.position - hero.transform.position;
            float along = Mathf.Atan2(line.x, line.z) * Mathf.Rad2Deg;
            float side = Mathf.DeltaAngle(along, yaw) >= 0 ? 62 : -62;
            yaw = Mathf.LerpAngle(yaw, along + side, 1 - Mathf.Exp(-1.6f * dt));
        }
        var turn = Quaternion.Euler(9, yaw, 0);
        shake *= Mathf.Exp(-9 * dt);
        transform.SetPositionAndRotation(focus - turn * Vector3.forward * (near ? 3.9f : 4.5f) + Random.insideUnitSphere * shake * .35f, turn);
    }
}
