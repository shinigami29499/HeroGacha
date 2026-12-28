using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

/// <summary>The player moves the view: one finger dragged over the free part of the fight (PC: left button) carries the floor along, as on a map. While the finger is down and Stays seconds after it,
/// the camera does not move by itself; then it comes back softly. Two fingers there (PC: the wheel) pull the picture closer or push it away: that stays, and the camera goes on following. A finger that began on a button, a card or a page belongs to that and never moves the view. The playground is a page that leaves the fight in sight: outside its panel both work there too. Runs by the real clock.</summary>
public static class CamDrag
{
    public const float Stays = 2.5f;                                  // seconds the view stays where the player left it
    public const float Beyond = 1.5f, Near = -2.7f, Far = 3;          // metres of void the picture may show past the sides of the court; how far the middle may go to us and away from us
    const float Small = 3;                                            // millimetres a finger may move and still be a tap
    const float Spring = 3.5f, Back = 2.5f, Slide = 8, Fastest = 14;  // the way back; the glide after letting go, how fast it dies and its limit in m/s
    const int None = int.MinValue, Mouse_ = -1;

    /// <summary>Metres: the lowest and the highest picture the player can make. By itself it is 4.7 to 6.7 m high, 8.1 when a round begins.</summary>
    public const float Nearest = 3.1f, Farthest = 8.5f;
    const float Catch = .05f, Follows = 22, Notch = 1.1f;             // so close to the camera's own height it takes that again; how fast the picture follows the fingers; one step of the wheel

    enum Way { Auto, Held, Returning }
    static Way way; static int finger = None; static bool dragging, shut; static Vector2 down, last, now;
    static Vector3 held, speed, left, view, goal; static float wait, since, began; static Hero leader;
    static int other = None; static bool pinching, spent; static Vector2 second; static float apart, from, aim = 1, zoom = 1, own = 1;          // the second finger; spent: one finger of a pinch is left and does nothing any more; aim, zoom: share of the camera's own height, wanted and shown; own: that height
    static PointerEventData probe; static EventSystem system; static readonly List<RaycastResult> under = new();

    /// <summary>The player has the view: the finger is down or its time still runs.</summary>
    public static bool Held => way == Way.Held;
    /// <summary>Two fingers are changing the size of the picture.</summary>
    public static bool Pinching => pinching;
    /// <summary>For the checks: what the player made of the camera's own height. 1 = nothing.</summary>
    public static float Zoom { get => aim; set { aim = zoom = value; } }
    /// <summary>For the checks: the middle of the view now, and where the camera would be by itself.</summary>
    public static Vector3 View => view; public static Vector3 Goal => goal;
    /// <summary>For the checks: how far a finger has to go to be a drag, in points of the screen.</summary>
    public static float Threshold => Screen.dpi > 0 ? Screen.dpi * Small / 25.4f : Screen.height * .018f;

    /// <summary>The height of the picture, in metres, from the one the camera takes by itself.</summary>
    public static float Tall(float by, float dt) { own = by; zoom = Mathf.Lerp(zoom, aim, 1 - Mathf.Exp(-Follows * dt)); return Mathf.Clamp(by * zoom, Low, Top); }
    static float Low => Mathf.Min(Nearest, own); static float Top => Mathf.Max(Farthest, own);          // the playground's own picture may be higher

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Fresh() => Zoom = 1;
    public static void Reset() { way = Way.Auto; finger = None; Single(); dragging = false; shut = false; speed = left = view = goal = Vector3.zero; leader = null; began = Arena.Began; }

    /// <summary>The fight is in sight: no page over it, or the page of the playground.</summary>
    static bool Seen => Hud.Page is "" or "play";

    /// <summary>A finger came down. True if it may move the view.</summary>
    public static bool Down(int id, Vector2 screen)
    {
        if (Fx.Paused || !Seen || shut) return false;          // shut: the same touch may just have closed a page
        if (!Free(screen)) return false;
        if (finger != None)
        {
            if (other != None || id == finger || finger == Mouse_) return false;
            other = id; second = screen; apart = (now - second).magnitude; pinching = false; if (dragging) { dragging = false; speed = Vector3.zero; wait = Stays; } return true;
        }
        finger = id; Single(); dragging = false; down = last = now = screen; speed = Vector3.zero; return true;
    }

    public static void Move(int id, Vector2 screen)
    {
        if (id == other && other != None) { second = screen; Pinch(); return; }
        if (id != finger) return; now = screen; if (other != None) { Pinch(); return; }
        if (spent || dragging || (screen - down).magnitude < Threshold) return;
        dragging = true; last = down + (screen - down).normalized * Threshold;          // without the small way before, so the view does not jump
        if (way != Way.Held) { held = view; way = Way.Held; }
    }

    public static void Up(int id)
    {
        if (other != None && (id == finger || id == other))
        {
            if (id == finger) { finger = other; now = second; }
            other = None; spent = pinching; pinching = false; down = last = now; if (Mathf.Abs(aim - 1) < Catch) aim = 1; return;          // two fingers never leave at the same moment: the last one must not drag the view
        }
        if (id != finger) return; bool tap = !spent && !dragging && Hud.Page == ""; finger = None; spent = false; if (tap) Hero.Tapped(now); if (!dragging) return; dragging = false; wait = Stays;
        if (speed.magnitude < .4f) speed = Vector3.zero; else speed = Vector3.ClampMagnitude(speed, Fastest);
    }

    static void Single() { other = None; pinching = spent = false; }

    /// <summary>The picture grows as the fingers go apart. At a limit the measure goes along, so the way back answers at once.</summary>
    static void Pinch()
    {
        float gap = Mathf.Max(1, (now - second).magnitude);
        if (!pinching) { if (Mathf.Abs(gap - apart) < Threshold) return; pinching = true; apart = gap; from = aim; return; }
        Size(from * apart / gap); if (aim != from * apart / gap) { from = aim; apart = gap; }
    }
    static void Size(float to) => aim = Mathf.Clamp(to, Low / own, Top / own);

    /// <summary>The automatic camera takes over again, softly and at once.</summary>
    public static void Home()
    {
        finger = None; Single(); dragging = false; speed = Vector3.zero;
        if (way != Way.Held) return; way = Way.Returning; left = view - goal; since = 0;
    }

    /// <summary>Not on anything that reacts to a finger. A hero's card also brings the camera back.</summary>
    static bool Free(Vector2 screen)
    {
        var events = EventSystem.current; if (!events) return false;
        if (probe == null || system != events) { system = events; probe = new PointerEventData(events); }
        probe.position = screen; under.Clear(); events.RaycastAll(probe, under);
        if (under.Count > 0)
        {
            if (under[0].gameObject.TryGetComponent<Tap>(out _))
                for (int i = 0; i < Hero.Team.Count; i++) if (Hero.Team[i].Alive && RectTransformUtility.RectangleContainsScreenPoint((RectTransform)under[0].gameObject.transform, Hud.Where("face" + i))) { Home(); break; }
            return false;
        }
        return Hud.Page == "play" || !Hud.OnBlocks(screen);          // the playground hides the blocks
    }

    static void Read()
    {
        bool touched = false;
        if (Touchscreen.current is { } glass)
        {
            var all = glass.touches; bool there = false, too = false; int first = finger, next = other;
            for (int i = 0; i < all.Count; i++)
            {
                var t = all[i]; bool pressed = t.press.isPressed, fresh = t.press.wasPressedThisFrame; if (!pressed && !fresh && !t.press.wasReleasedThisFrame) continue;
                touched = true; int id = t.touchId.ReadValue(); var at = t.position.ReadValue();
                if (fresh) Down(id, at);
                if (id != finger && id != other) continue; there |= id == finger; too |= id == other; Move(id, at); if (!pressed) Up(id);
            }
            if (next > 0 && next == other && !too) Up(next); if (first > 0 && first == finger && !there) Up(first);                     // the finger is gone without saying so
        }
        if (Mouse.current is { } mouse)
        {
            var button = mouse.leftButton;
            if (!touched && button.wasPressedThisFrame) Down(Mouse_, mouse.position.ReadValue());
            float wheel = mouse.scroll.ReadValue().y; if (wheel != 0 && !Fx.Paused && Seen) { Size(aim * (wheel > 0 ? 1 / Notch : Notch)); if (Mathf.Abs(aim - 1) < Catch) aim = 1; }
            if (finger == Mouse_) { Move(Mouse_, mouse.position.ReadValue()); if (!button.isPressed) Up(Mouse_); }
        }
    }

    /// <summary>Once a picture, from the camera. auto: where it would look by itself; high and away: the picture of the fight; dt: real seconds, 0 while paused; close: a close-up has the picture.</summary>
    public static Vector3 Step(Camera lens, Vector3 auto, float high, float away, float dt, bool close)
    {
        goal = auto; if (way == Way.Auto) view = auto;
        bool open = Fx.Paused || !Seen;
        if (open) { finger = None; Single(); dragging = false; speed = Vector3.zero; if (Hud.Page == "end") Home(); }
        if (Arena.Began != began) { began = Arena.Began; Home(); }          // a new round begins with the automatic camera
        if (Hero.One != leader) { if (leader) Home(); leader = Hero.One; }
        Read(); shut = open;
        if (way == Way.Held)
        {
            if (dragging)
            {
                wait = Stays; var step = close ? Vector3.zero : On(lens, last, high, away) - On(lens, now, high, away); last = now; var moved = Shift(lens, step, high);
                if (dt > 0) speed = Vector3.Lerp(speed, moved / dt, 1 - Mathf.Exp(-22 * dt));
            }
            else if (dt > 0 && !close)
            {
                Shift(lens, speed * dt, high); speed *= Mathf.Exp(-Slide * dt); wait -= dt;
                if (wait <= 0) { way = Way.Returning; left = held - auto; since = 0; }
            }
            if (way == Way.Held) view = held;
        }
        if (way == Way.Returning)
        {
            since += dt; view = auto + left * ((1 + Spring * since) * Mathf.Exp(-Spring * since));          // begins and ends at rest
            if (since > Back) way = Way.Auto;
        }
        return view;
    }

    /// <summary>Moves the player's view, but never further out of the court. Where it already is further out, it may stay or come back.</summary>
    static Vector3 Shift(Camera lens, Vector3 by, float high)
    {
        var was = held; float side = Side(lens, high);
        held.x = Mathf.Clamp(held.x + by.x, Mathf.Min(-side, held.x), Mathf.Max(side, held.x));
        held.z = Mathf.Clamp(held.z + by.z, Mathf.Min(Near, held.z), Mathf.Max(Far, held.z));
        return held - was;
    }

    /// <summary>How far to each side the middle of the view may go, for a picture this high.</summary>
    public static float Side(Camera lens, float high) => Mathf.Max(0, Fighter.Edge + Beyond - high / 2 * lens.aspect);

    /// <summary>The place on the floor under this point of the screen, seen from the camera of the fight, measured from what it looks at. Without shake and close-up.</summary>
    static Vector3 On(Camera lens, Vector2 screen, float high, float away)
    {
        float tall = high / 2 / away, x = screen.x / lens.pixelWidth * 2 - 1, y = screen.y / lens.pixelHeight * 2 - 1;
        var turn = Quaternion.Euler(FollowCam.Slope, 0, 0); var from = Vector3.up * FollowCam.Lift + turn * (Vector3.back * away); var ray = turn * new Vector3(x * tall * lens.aspect, y * tall, 1);
        return from + ray * (from.y / Mathf.Max(.05f, -ray.y));
    }
}
