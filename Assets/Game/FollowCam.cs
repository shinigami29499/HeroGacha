using UnityEngine;

/// <summary>Looks down on the fight at a steep slant, like in League of Legends. Follows the middle between her and the enemies near her; goes down to her face for the finisher.</summary>
public class FollowCam : MonoBehaviour
{
    public const float Slope = 44, Away = 12; const float Tilt = Slope;    // degrees down, metres: distance. Steep and with some perspective, like the view of League of Legends
    float High => Playground.On ? 4.7f : CourtView.High(lens.aspect);          // the playground has its own picture beside its panel
    public const float Lift = .38f;          // the camera looks at a point this high over the floor
    /// <summary>The middle of the view on the floor: what the camera follows by itself, or where the player has dragged it. The leader need not be in the picture.</summary>
    public static Vector3 Middle { get; private set; }

    static readonly int Pan = Shader.PropertyToID("_Pan");
    static float shake, push, roll, close, closing; static Fighter star;      // close: 0 the fight .. 1 her face; closing: seconds the close-up lasts
    public static float Closeup => close;
    /// <summary>In the close-up: 1 her face, more = further back; Wide: seconds the fight is seen from further away.</summary>
    public static float Zoom = 1, Wide; static float wide;
    /// <summary>How the camera looks: flat effects are turned with it.</summary>
    public static Quaternion View { get; private set; } = Quaternion.Euler(Tilt, 0, 0);
    /// <summary>One step towards the camera.</summary>
    public static Vector3 Near => View * Vector3.back;

    /// <summary>Goes up to a fighter for a moment.</summary>
    public static void Close(Fighter f, float seconds) { star = f; closing = seconds; }

    /// <summary>The player may switch the shaking off in the menu.</summary>
    public static bool Shaking { get => shaking ??= Saved.Shake; set { shaking = value; Saved.Shake = value; if (!value) { shake = push = roll = drop = 0; } } }
    static bool? shaking;

    static float drop, fallen = 9;          // drop: metres of the push down; fallen: seconds since it

    /// <summary>A blow shakes the picture; a heavy one also pushes in and tilts it. down: one short hard push down, in metres, that swings out softly.</summary>
    public static void Kick(float amount, float down = 0)
    {
        if (!Shaking) return;
        if (down > drop * Mathf.Exp(-Damp * fallen)) { drop = down; fallen = 0; }
        shake = Mathf.Max(shake, amount); if (amount < .25f) return;
        push = Mathf.Max(push, Mathf.Min(1, amount * 2)); roll = (Random.value < .5f ? -1 : 1) * Mathf.Min(2, amount * 5);
    }

    /// <summary>Only for films (FilmCheck, "side"): while set, the camera stands level with the hips of this one and looks straight from the side.</summary>
    public static Transform Level;

    static Vector3 also; static float keep;           // a place that has to stay in the picture as well, and for how many seconds
    /// <summary>The camera goes softly so far that this place is seen together with the leader.</summary>
    public static void Include(Vector3 at, float seconds) { also = at; keep = seconds; }

    const float Damp = 6; Camera lens; Vector3 mid; float room = 1, tall = 5; Vector2 shaken;

    void Awake() { shake = push = roll = drop = close = closing = Wide = wide = keep = 0; Zoom = 1; CamDrag.Reset(); Middle = Vector3.zero; lens = GetComponent<Camera>(); lens.nearClipPlane = .3f; lens.farClipPlane = 160; }

    /// <summary>The playground: its panel covers this much of the right side, in points of a picture 1080 high. Everybody stands in the middle of the rest: the heroes, and the dummies within 10 m of the hero. The fight's own aim is not used here: two aims would leave the camera half way between them.</summary>
    const float Panel = Hud.Covered_ * Hud.Size;
    void Beside(Hero hero, float dt)
    {
        float from = hero.transform.position.x, to = from, deep = hero.transform.position.z; foreach (var f in Fighter.All) if (f.Alive && Mathf.Abs(f.transform.position.x - hero.transform.position.x) < 10) { from = Mathf.Min(from, f.transform.position.x); to = Mathf.Max(to, f.transform.position.x); }
        float left = Mathf.Max(.6f, lens.aspect - Panel / 1080); if (!CamDrag.Held && !CamDrag.Pinching) room = Mathf.Lerp(room, Mathf.Clamp((to - from + 2.4f) / (left * High), 1, 2), 1 - Mathf.Exp(-2.5f * dt));
        mid = Vector3.Lerp(mid, new Vector3((from + to) / 2 + Panel / 2160 * tall, 0, Mathf.Clamp(deep, -.6f, 1.2f)), 1 - Mathf.Exp(-4.5f * dt));
    }

    /// <summary>The fight is decided: close enough to see the winners, all of them in the picture.</summary>
    void Winners(float dt)
    {
        float left = 99, right = -99, back = -99, front = 99;
        foreach (var f in Fighter.All) if (f.Alive && (f is Foe) == Arena.Over < 0) { var at = f.transform.position; left = Mathf.Min(left, at.x); right = Mathf.Max(right, at.x); front = Mathf.Min(front, at.z); back = Mathf.Max(back, at.z); }
        if (right < left) return;
        float want = Mathf.Clamp(Mathf.Max((right - left + 2) / (lens.aspect * High), (back - front + 2) / High), Nearest, 1.3f);
        float side = CamDrag.Side(lens, tall);          // never past the sides of the court, like the fight's own aim
        mid = Vector3.Lerp(mid, new Vector3(Mathf.Clamp((left + right) / 2, -side, side), 0, (front + back) / 2), 1 - Mathf.Exp(-3 * dt)); room = Mathf.Lerp(room, want, 1 - Mathf.Exp(-2.5f * dt));
    }
    const float Nearest = .65f;          // at the closest so much of the usual height of the picture

    void LateUpdate()
    {
        var hero = Hero.One;
        if (!hero) return;
        if (Level)
        {
            const float Far = 8; var at = Level.position; at.y = .9f; View = Quaternion.identity; lens.fieldOfView = 2 * Mathf.Atan(2.2f / Far) * Mathf.Rad2Deg; lens.nearClipPlane = Far - 2;          // 4.4 m high; what stands in front of her is cut away
            transform.SetPositionAndRotation(at + Vector3.back * Far, View); Shader.SetGlobalVector(Pan, new Vector4(at.x, 0, 2.2f * lens.aspect, 2.2f)); return;
        }
        lens.nearClipPlane = .3f;
        float dt = Blaze.Real;
        if (Playground.On) Beside(hero, dt);
        else if (Arena.Over != 0 && !CamDrag.Held && !CamDrag.Pinching) Winners(dt);
        else
        {
            var sum = hero.transform.position * 3; float n = 3, spread = 0, low = hero.transform.position.z; foreach (var h in Hero.Team) if (h != hero && h.Alive) { sum += h.transform.position * .5f; n += .5f; spread = Mathf.Max(spread, Mathf.Abs(h.transform.position.x - hero.transform.position.x), 1.5f * Mathf.Abs(h.transform.position.z - hero.transform.position.z)); low = Mathf.Min(low, h.transform.position.z); }
            foreach (var f in Fighter.All) if (f is Foe && f.Alive && (f.transform.position - hero.transform.position).magnitude < 5) { sum += f.transform.position * .4f; n += .4f; }
            bool two = (keep -= dt) > 0 && Mathf.Abs(also.x - hero.transform.position.x) is > 2.5f and < 14; if (two) { sum += also * n; n *= 2; spread = Mathf.Max(spread, Mathf.Abs(also.x - hero.transform.position.x)); }          // half way between the two
            sum /= n; sum.y = 0; if (Arena.Between is { } between) sum.x = between;          // a round begins: both teams are in the picture, whoever leads
            float behind = Mathf.Clamp(low - (sum.z - 2.1f), -1.5f, 0);          // whoever stands nearest to us must not disappear behind the blocks
            var aim = new Vector3(sum.x, 0, Mathf.Clamp(sum.z, -1.2f, 2.1f) + behind); float near = Mathf.InverseLerp(1, .8f, tall / (High * room));
            if (near > 0) { var her = hero.transform.position; float wide_ = tall / 2 * lens.aspect * .4f; aim = Vector3.Lerp(aim, new Vector3(Mathf.Clamp(aim.x, her.x - wide_, her.x + wide_), 0, Mathf.Clamp(aim.z, her.z, her.z + tall * .2f)), near); }          // the player has pulled the picture closer: the leader stays in it
            float side_ = CamDrag.Side(lens, tall); aim.x = Mathf.Clamp(aim.x, -side_, side_);          // never past the sides of the court
            mid = Vector3.Lerp(mid, aim, 1 - Mathf.Exp(-Mathf.Lerp(4.5f, 8, near) * dt));
            if (!CamDrag.Held && !CamDrag.Pinching) room = Mathf.Lerp(room, 1 + CourtView.Apart * Mathf.InverseLerp(2.6f, 7.5f, spread), 1 - Mathf.Exp((two ? -4 : -1.5f) * dt));          // the player's picture does not zoom by itself
        }
        shake *= Mathf.Exp(-9 * dt); push *= Mathf.Exp(-4.5f * dt); roll *= Mathf.Exp(-5 * dt); fallen += dt; float swing = drop * Mathf.Exp(-Damp * fallen) * Mathf.Sin(15 * fallen);
        // A cut in, a slow drift closer, a quick way back.
        Wide -= dt; wide = Mathf.Lerp(wide, Wide > 0 ? 1 : 0, 1 - Mathf.Exp(-(Wide > 0 ? 14 : 2.2f) * dt)); closing -= dt; close = closing > 0 && star ? Mathf.Max(close, .86f) + (1 - Mathf.Max(close, .86f)) * (1 - Mathf.Exp(-2.5f * dt)) : Mathf.MoveTowards(close, 0, dt * 9);
        if (dt > 0) shaken = Random.insideUnitCircle;          // a paused game holds the shake still: the shake does not die down then, the picture would tremble on and on
        Vector3 jolt = shaken * shake * .3f; jolt.y -= swing * (1 - close); float side = star ? star.Right ? 1 : -1 : 0;
        var face = star ? star.transform.position + new Vector3(side * .22f, 1.10f, 0) : Vector3.zero;
        float away = Mathf.Lerp(Away, 2.25f * Zoom, close), fight = Mathf.Min((tall = CamDrag.Tall(High * room, dt)) * (1 + (Playground.On ? .22f : CourtView.Begins) * wide), Mathf.Max(CamDrag.Farthest, High * room * (1 + (Playground.On ? .22f : CourtView.Begins) * wide))) * (1 - .10f * push - .15f * swing), high = Mathf.Lerp(fight, 1.35f * Zoom, close);
        lens.fieldOfView = 2 * Mathf.Atan(high / 2 / away) * Mathf.Rad2Deg;
        var turn = Quaternion.Euler(Mathf.Lerp(Tilt, 3, close), 0, roll * .6f - 5 * side * close); Middle = CamDrag.Step(lens, mid, fight, Away, dt, close > .02f); var look = Vector3.Lerp(Middle + Vector3.up * Lift + Vector3.back * .62f, face, close);          // a little below the fight: the cards cover the lower edge
        View = Quaternion.Euler(Mathf.Lerp(Tilt, 3, close), 0, 0);
        transform.SetPositionAndRotation(look + turn * (jolt + Vector3.back * away), turn);
        Shader.SetGlobalVector(Pan, new Vector4(look.x, 0, high / 2 * lens.aspect, high / 2));
    }
}
