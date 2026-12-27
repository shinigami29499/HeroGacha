using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

/// <summary>The player moves the view: one finger dragged over the free part of the fight (PC: left button) carries the floor along, as on a map. While the finger is down and Stays seconds after it,
/// the camera does not move by itself; then it comes back softly. A finger that began on a button, a card, a page or the stick belongs to that and never moves the view. Runs by the real clock.</summary>
public static class CamDrag
{
    public const float Stays = 2.5f;                                  // seconds the view stays where the player left it
    public const float Beyond = 1.5f, Near = -2.7f, Far = 3;          // metres of void the picture may show past the sides of the court; how far the middle may go to us and away from us
    const float Small = 3;                                            // millimetres a finger may move and still be a tap
    const float Spring = 3.5f, Back = 2.5f, Slide = 8, Fastest = 14;  // the way back; the glide after letting go, how fast it dies and its limit in m/s
    const int None = int.MinValue, Mouse_ = -1;

    enum Way { Auto, Held, Returning }
    static Way way; static int finger = None; static bool dragging, shut; static Vector2 down, last, now;
    static Vector3 held, speed, left, view, goal; static float wait, since, began; static Hero leader;
    static PointerEventData probe; static EventSystem system; static readonly List<RaycastResult> under = new();

    /// <summary>The player has the view: the finger is down or its time still runs.</summary>
    public static bool Held => way == Way.Held;
    /// <summary>For the checks: the middle of the view now, and where the camera would be by itself.</summary>
    public static Vector3 View => view; public static Vector3 Goal => goal;
    /// <summary>For the checks: how far a finger has to go to be a drag, in points of the screen.</summary>
    public static float Threshold => Screen.dpi > 0 ? Screen.dpi * Small / 25.4f : Screen.height * .018f;

    public static void Reset() { way = Way.Auto; finger = None; dragging = false; shut = false; speed = left = view = goal = Vector3.zero; leader = null; began = Arena.Began; }

    /// <summary>A finger came down. True if it may move the view.</summary>
    public static bool Down(int id, Vector2 screen)
    {
        if (Fx.Paused || Hud.Page != "" || shut) return false;          // shut: the same touch may just have closed a page
        if (!Free(screen)) return false;
        if (finger != None) return false;
        finger = id; dragging = false; down = last = now = screen; speed = Vector3.zero; return true;
    }

    public static void Move(int id, Vector2 screen)
    {
        if (id != finger) return; now = screen; if (dragging || (screen - down).magnitude < Threshold) return;
        dragging = true; last = down + (screen - down).normalized * Threshold;          // without the small way before, so the view does not jump
        if (way != Way.Held) { held = view; way = Way.Held; }
    }

    public static void Up(int id)
    {
        if (id != finger) return; finger = None; if (!dragging) return; dragging = false; wait = Stays;
        if (speed.magnitude < .4f) speed = Vector3.zero; else speed = Vector3.ClampMagnitude(speed, Fastest);
    }

    /// <summary>The automatic camera takes over again, softly and at once.</summary>
    public static void Home()
    {
        finger = None; dragging = false; speed = Vector3.zero;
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
        float card = Hud.Where("face0").y; return card < 0 || screen.y > card * 2;          // beside the faces stand the bars of the blocks: no buttons, but not the fight either
    }

    static void Read()
    {
        bool touched = false;
        if (Touchscreen.current is { } glass)
        {
            var all = glass.touches; bool there = false;
            for (int i = 0; i < all.Count; i++)
            {
                var t = all[i]; bool pressed = t.press.isPressed, fresh = t.press.wasPressedThisFrame; if (!pressed && !fresh && !t.press.wasReleasedThisFrame) continue;
                touched = true; int id = t.touchId.ReadValue(); var at = t.position.ReadValue();
                if (fresh) Down(id, at);
                if (id != finger) continue; there = true; Move(id, at); if (!pressed) Up(id);
            }
            if (finger > 0 && !there) Up(finger);                     // the finger is gone without saying so
        }
        if (Mouse.current is { } mouse)
        {
            var button = mouse.leftButton;
            if (!touched && button.wasPressedThisFrame) Down(Mouse_, mouse.position.ReadValue());
            if (finger == Mouse_) { Move(Mouse_, mouse.position.ReadValue()); if (!button.isPressed) Up(Mouse_); }
        }
    }

    /// <summary>Once a picture, from the camera. auto: where it would look by itself; high and away: the picture of the fight; dt: real seconds, 0 while paused; close: a close-up has the picture.</summary>
    public static Vector3 Step(Camera lens, Vector3 auto, float high, float away, float dt, bool close)
    {
        goal = auto; if (way == Way.Auto) view = auto;
        bool open = Fx.Paused || Hud.Page != "";
        if (open) { finger = None; dragging = false; speed = Vector3.zero; if (Hud.Page == "end") Home(); }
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
