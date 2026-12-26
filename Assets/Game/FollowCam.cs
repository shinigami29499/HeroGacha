using UnityEngine;

/// <summary>2.5D camera: stands low like in a fighting game, with the horizon above the middle of the picture (the lens is shifted, so everything upright stays upright). Slides along the fight, pushes in and tilts on heavy hits.</summary>
public class FollowCam : MonoBehaviour
{
    const float High = 3.4f, Away = 6, Eye = 1.25f, Middle = 1.02f;     // metres: height of the picture at the fight, distance, height of the eye, height of the middle of the picture

    /// <summary>Where a point of a figure is seen. row: z of the figure.</summary>
    public static Vector3 Side(Vector3 p, float row) => new(p.x, p.y, row);

    static readonly int Pan = Shader.PropertyToID("_Pan");
    static float shake, push, roll, close, closing; static Fighter star;      // close: 0 the fight .. 1 her face; closing: seconds the close-up lasts
    public static float Closeup => close;

    /// <summary>Goes up to a fighter for a moment.</summary>
    public static void Close(Fighter f, float seconds) { star = f; closing = seconds; }
    float x;

    /// <summary>A blow shakes the picture; a heavy one also pushes in and tilts it.</summary>
    public static void Kick(float amount)
    {
        shake = Mathf.Max(shake, amount); if (amount < .25f) return;
        push = Mathf.Max(push, Mathf.Min(1, amount * 2)); roll = (Random.value < .5f ? -1 : 1) * Mathf.Min(3, amount * 7);
    }

    Camera lens;

    void Awake() { shake = push = roll = close = closing = 0; lens = GetComponent<Camera>(); lens.fieldOfView = 2 * Mathf.Atan(High / 2 / Away) * Mathf.Rad2Deg; }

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
        // A cut in, a slow drift closer, a quick way back.
        closing -= dt; close = closing > 0 && star ? Mathf.Max(close, .86f) + (1 - Mathf.Max(close, .86f)) * (1 - Mathf.Exp(-2.5f * dt)) : Mathf.MoveTowards(close, 0, dt * 9);
        var jolt = Random.insideUnitCircle * shake * .3f;
        float near_ = lens.nearClipPlane, away = Mathf.Lerp(Away - push * 1.1f, 2.25f, close), half = High / 2 / Away, low = Mathf.Lerp((Middle - Eye) / Away, 0, close), wide = half * lens.aspect;
        lens.projectionMatrix = Matrix4x4.Frustum(-wide * near_, wide * near_, (low - half) * near_, (low + half) * near_, near_, lens.farClipPlane);
        Shader.SetGlobalVector(Pan, new Vector4(x + jolt.x, jolt.y, High / 2 * lens.aspect, High / 2));       // the painted sky moves with it
        var face = star ? star.transform.position + new Vector3(Mathf.Sign(star.transform.forward.x) * .22f, 1.12f, 0) : Vector3.zero;
        transform.SetPositionAndRotation(new Vector3(Mathf.Lerp(x, face.x, close) + jolt.x, Mathf.Lerp(Eye - push * .1f, face.y, close) + jolt.y, Mathf.Lerp(0, face.z, close) - away), Quaternion.Euler(0, 0, roll * .6f + (star ? -5 * Mathf.Sign(star.transform.forward.x) : 0) * close));
    }
}
