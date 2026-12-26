using UnityEngine;

/// <summary>2.25D camera: from the side and a little from above, so the ground has depth; slides along the fight, shakes on hits.</summary>
public class FollowCam : MonoBehaviour
{
    const float High = 2.9f, Lens = 30, Tilt = 7;     // metres of the world from top to bottom of the picture
    static float shake;
    float x;

    public static void Kick(float amount) => shake = Mathf.Max(shake, amount);

    void Awake() { shake = 0; GetComponent<Camera>().fieldOfView = Lens; }

    void LateUpdate()
    {
        var hero = Hero.One;
        if (!hero) return;
        float dt = Time.unscaledDeltaTime, me = hero.transform.position.x, near = 5, lean = hero.transform.forward.x * .35f;
        foreach (var f in Fighter.All)
            if (f != hero && f.Alive && Mathf.Abs(f.transform.position.x - me) < near) { near = Mathf.Abs(f.transform.position.x - me); lean = (f.transform.position.x - me) * .4f; }
        x = Mathf.Lerp(x, me + lean, 1 - Mathf.Exp(-6 * dt));
        shake *= Mathf.Exp(-9 * dt);
        var turn = Quaternion.Euler(Tilt, 0, 0);
        float away = High / 2 / Mathf.Tan(Lens / 2 * Mathf.Deg2Rad);
        var jolt = Random.insideUnitCircle * shake * .3f;
        transform.SetPositionAndRotation(new Vector3(x + jolt.x, .96f + jolt.y, 0) - turn * Vector3.forward * away, turn);
    }
}
