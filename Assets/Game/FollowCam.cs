using UnityEngine;

/// <summary>2.5D camera: stands low like in a fighting game, with the horizon above the middle of the picture (the lens is shifted, so everything upright stays upright). Slides along the fight, pushes in and tilts on heavy hits.</summary>
public class FollowCam : MonoBehaviour
{
    const float High = 3.4f, Away = 6, Eye = 1.25f, Middle = 1.02f;     // metres: height of the picture at the fight, distance, height of the eye, height of the middle of the picture

    /// <summary>Where a point of a figure is seen. row: z of the figure.</summary>
    public static Vector3 Side(Vector3 p, float row) => new(p.x, p.y, row);

    static readonly int Pan = Shader.PropertyToID("_Pan");
    static float shake, push, roll;
    float x;

    /// <summary>A blow shakes the picture; a heavy one also pushes in and tilts it.</summary>
    public static void Kick(float amount)
    {
        shake = Mathf.Max(shake, amount); if (amount < .25f) return;
        push = Mathf.Max(push, Mathf.Min(1, amount * 2)); roll = (Random.value < .5f ? -1 : 1) * Mathf.Min(3, amount * 7);
    }

    Camera lens;

    void Awake() { shake = push = roll = 0; lens = GetComponent<Camera>(); lens.fieldOfView = 2 * Mathf.Atan(High / 2 / Away) * Mathf.Rad2Deg; }

    void LateUpdate()
    {
        var hero = Hero.One;
        if (!hero) return;
        float dt = Time.unscaledDeltaTime, me = hero.transform.position.x, near = 5, lean = hero.transform.forward.x * .35f;
        foreach (var f in Fighter.All)
            if (f != hero && f.Alive && Mathf.Abs(f.transform.position.x - me) < near) { near = Mathf.Abs(f.transform.position.x - me); lean = (f.transform.position.x - me) * .4f; }
        x = Mathf.Lerp(x, me + lean, 1 - Mathf.Exp(-6 * dt));
        shake *= Mathf.Exp(-9 * dt);
        push *= Mathf.Exp(-4.5f * dt); roll *= Mathf.Exp(-5 * dt);
        var jolt = Random.insideUnitCircle * shake * .3f;
        float near_ = lens.nearClipPlane, away = Away - push * 1.1f, half = High / 2 / Away, low = (Middle - Eye) / Away, wide = half * lens.aspect;
        lens.projectionMatrix = Matrix4x4.Frustum(-wide * near_, wide * near_, (low - half) * near_, (low + half) * near_, near_, lens.farClipPlane);
        Shader.SetGlobalVector(Pan, new Vector4(x + jolt.x, jolt.y, High / 2 * lens.aspect, High / 2));       // the painted sky moves with it
        transform.SetPositionAndRotation(new Vector3(x + jolt.x, Eye + jolt.y - push * .1f, -away), Quaternion.Euler(0, 0, roll * .6f));
    }
}
