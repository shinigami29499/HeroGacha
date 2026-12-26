using UnityEngine;

/// <summary>2.25D camera: looks down on the floor, so several rows of fighters fit. The fighters themselves are still drawn exactly from the side (Side, and Flat in Toon.shader); slides along the fight, shakes on hits.</summary>
public class FollowCam : MonoBehaviour
{
    const float High = 4.4f, Lens = 26, Tilt = 22;     // metres of the world from top to bottom of the picture
    static readonly Vector3 Up = Quaternion.Euler(Tilt, 0, 0) * Vector3.up;

    /// <summary>Where a point of a figure is seen: the figure stands upright in the picture on its spot of the floor. row: z of the figure.</summary>
    public static Vector3 Side(Vector3 p, float row) => new Vector3(p.x, 0, row) + Up * p.y;

    static readonly int Pan = Shader.PropertyToID("_Pan");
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
        float away = High * (1 - Mathf.Min(shake, .32f) * .22f) / 2 / Mathf.Tan(Lens / 2 * Mathf.Deg2Rad);
        var jolt = Random.insideUnitCircle * shake * .3f;
        float half = High * (1 - Mathf.Min(shake, .32f) * .22f) / 2;
        Shader.SetGlobalVector(Pan, new Vector4(x + jolt.x, jolt.y, half * GetComponent<Camera>().aspect, half));       // the painted stage moves with it
        transform.SetPositionAndRotation(new Vector3(x + jolt.x, 1.2f + jolt.y, 0) - turn * Vector3.forward * away, turn);
    }
}
