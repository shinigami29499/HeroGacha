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
        var turn = Quaternion.Euler(17, yaw, 0);
        shake *= Mathf.Exp(-9 * dt);
        transform.SetPositionAndRotation(focus - turn * Vector3.forward * (near ? 5.2f : 5.8f) + Random.insideUnitSphere * shake * .35f, turn);
    }
}
