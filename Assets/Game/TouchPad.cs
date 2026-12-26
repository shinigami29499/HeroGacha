using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

/// <summary>Touch stick, the four skills and their waiting times drawn on screen. On a PC: W A S D, J skill 4, K auto.</summary>
public class TouchPad : MonoBehaviour
{
    public enum Key { Power, Auto }

    public static Vector2 Stick { get; private set; }
    public static Vector2 Look { get; private set; }

    /// <summary>Stick of the autopilot, zero in normal play.</summary>
    public static Vector2 Demo;
    public static void Press(Key k) => pressed[(int)k] = Time.unscaledTime;

    static readonly float[] pressed = { -1, -1 };
    static readonly UnityEngine.InputSystem.Key[] Keys = { UnityEngine.InputSystem.Key.J, UnityEngine.InputSystem.Key.K };

    static readonly Color Red = new(.86f, .09f, .15f), Bone = new(.93f, .92f, .9f), Ink = new(.03f, .03f, .05f, .82f);

    Texture2D disc, plate, badge;
    GUIStyle text;
    int stickId = -1, lookId = -1;
    Vector2 start, now;

    /// <summary>True once per tap. A tap stays valid for a moment, so early taps still count.</summary>
    public static bool Take(Key k)
    {
        bool ok = pressed[(int)k] > 0 && Time.unscaledTime - pressed[(int)k] < .3f;
        if (ok) pressed[(int)k] = -1;
        return ok;
    }

    static float Unit => Screen.height / 100f;
    /// <summary>Buttons: 0 skill 4, 1 auto. The other skills work by themselves and are only shown: 2, 3, 4 = skills 1, 2, 3.</summary>
    static Vector2 Spot(int i) => i switch
    {
        0 => new Vector2(Screen.width - 16 * Unit, 17 * Unit),
        1 => new Vector2(Screen.width - 10 * Unit, 36 * Unit),
        _ => new Vector2(Screen.width - (69 - 15.5f * (i - 2)) * Unit, 10 * Unit),
    };
    static float Size(int i) => (i == 0 ? 10.5f : i == 1 ? 4.6f : 6.4f) * Unit;

    void Awake()
    {
        Application.targetFrameRate = 60;
        disc = new Texture2D(128, 128, TextureFormat.RGBA32, false);
        for (int y = 0; y < 128; y++)
            for (int x = 0; x < 128; x++)
            {
                float r = Vector2.Distance(new Vector2(x, y), new Vector2(63.5f, 63.5f)) / 63f;
                disc.SetPixel(x, y, new Color(1, 1, 1, Mathf.Clamp01((1 - r) * 40) * (r > .92f ? 1 : .35f)));
            }
        disc.Apply();
        // Button: a square standing on its corner, dark, with a thin double edge.
        plate = Shape(192, 192, (x, y) =>
        {
            float d = Mathf.Abs(x * 2 - 1) + Mathf.Abs(y * 2 - 1);
            bool edge = d > .93f || d is > .84f and < .865f;
            return d > 1 ? Color.clear : edge ? Color.white : new Color(.04f, .04f, .06f, .72f);
        });
        // Badge of a fighter: a red disc with a white fist-like diamond.
        badge = Shape(96, 96, (x, y) =>
        {
            float r = Vector2.Distance(new Vector2(x, y), new Vector2(.5f, .5f)) * 2, d = Mathf.Abs(x - .5f) + Mathf.Abs(y - .5f);
            return r > 1 ? Color.clear : r > .84f ? new Color(.96f, .93f, .86f) : d < .26f && d > .13f || d < .07f ? Color.white : new Color(.78f, .16f, .14f);
        });
    }

    static Texture2D Shape(int w, int h, System.Func<float, float, Color> at)
    {
        var t = new Texture2D(w, h, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                // Four samples a point, for smooth edges.
                var c = Color.clear; float a = 0;
                for (int s = 0; s < 4; s++) { var p = at((x + .25f + s % 2 * .5f) / w, (y + .25f + s / 2 * .5f) / h); c += p * p.a; a += p.a; }
                t.SetPixel(x, y, a > 0 ? new Color(c.r / a, c.g / a, c.b / a, a / 4) : Color.clear);
            }
        t.Apply();
        return t;
    }

    void Update()
    {
        Look = Vector2.zero;
        var stick = Vector2.zero;
        if (Touchscreen.current != null)
            foreach (TouchControl t in Touchscreen.current.touches)
            {
                int id = t.touchId.ReadValue();
                var p = t.position.ReadValue();
                if (t.press.wasPressedThisFrame) Down(id, p);
                if (t.press.isPressed && id == stickId) now = p;
                if (t.press.isPressed && id == lookId) Look = t.delta.ReadValue();
                if (t.press.wasReleasedThisFrame) { if (id == stickId) stickId = -1; if (id == lookId) lookId = -1; }
            }
        if (stickId != -1) stick = Vector2.ClampMagnitude((now - start) / (11 * Unit), 1);

        var k = Keyboard.current;
        if (k != null)
        {
            var w = new Vector2((k.dKey.isPressed ? 1 : 0) - (k.aKey.isPressed ? 1 : 0), (k.wKey.isPressed ? 1 : 0) - (k.sKey.isPressed ? 1 : 0));
            if (w != Vector2.zero) stick = w.normalized;
            for (int i = 0; i < 2; i++) if (k[Keys[i]].wasPressedThisFrame) pressed[i] = Time.unscaledTime;
        }
        var m = Mouse.current;
        if (m != null && Touchscreen.current == null)
        {
            if (m.leftButton.wasPressedThisFrame) Down(-7, m.position.ReadValue());
            if (m.leftButton.isPressed && lookId == -7) Look = m.delta.ReadValue();
            if (m.leftButton.isPressed && stickId == -7) now = m.position.ReadValue();
            if (m.leftButton.wasReleasedThisFrame) { if (stickId == -7) stickId = -1; if (lookId == -7) lookId = -1; }
        }
        Stick = Demo != Vector2.zero ? Demo : stick;
    }

    void Down(int id, Vector2 p)
    {
        for (int i = 0; i < 2; i++)
            if (Vector2.Distance(p, Spot(i)) < Size(i) * 1.15f) { pressed[i] = Time.unscaledTime; return; }
        if (p.x < Screen.width * .45f) { stickId = id; start = now = p; } else lookId = id;
    }

    void Disc(Vector2 c, float r, Color col)
    {
        GUI.color = col;
        GUI.DrawTexture(new Rect(c.x - r, Screen.height - c.y - r, r * 2, r * 2), disc);
    }

    void OnGUI()
    {
        text ??= new GUIStyle { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold, normal = { textColor = Color.white } };
        text.fontSize = Mathf.RoundToInt(2.2f * Unit);
        var hero = Hero.One;
        if (!hero) return;
        if (FollowCam.Closeup > .02f)
        {
            // Close-up: no buttons, only two dark bars that slide in.
            float bar = Screen.height * .11f * Mathf.Min(1, FollowCam.Closeup * 1.15f); GUI.color = Color.black;
            GUI.DrawTexture(new Rect(0, 0, Screen.width, bar), Texture2D.whiteTexture); GUI.DrawTexture(new Rect(0, Screen.height - bar, Screen.width, bar), Texture2D.whiteTexture); GUI.color = Color.white;
            return;
        }
        Skill(2, "Flame\nFists", hero.Stacks > 0 ? "x" + hero.Stacks : "", 1, hero.Stacks == Hero.Most ? Red : Bone);
        Skill(3, "Fire\nDome", hero.DomeWait > 0 ? Mathf.CeilToInt(hero.DomeWait).ToString() : "", 1 - hero.DomeWait / Hero.DomeRest, hero.Guarding ? Red : Bone);
        Skill(4, "Ember\nStep", Mathf.RoundToInt(Hero.Evade * 100) + "%", 1, Bone);
        Skill(0, "Dragon\nFlame", "", hero.Power, hero.Power >= 1 ? Red : Bone);
        Skill(1, "Auto", "", Hero.Auto ? 1 : 0, Hero.Auto ? Red : Bone);
        if (stickId != -1) { Disc(start, 13 * Unit, new Color(1, 1, 1, .5f)); Disc(start + Stick * 11 * Unit, 6 * Unit, Color.white); }
        foreach (var f in Fighter.All)
        {
            if (!f.Alive) continue;
            var s = Camera.main.WorldToScreenPoint(f.transform.position + Vector3.up * 1.62f); if (s.z <= 0) continue;
            float x = s.x, y = Screen.height - s.y - 2 * Unit;
            if (f != hero) { Strip(new Rect(x - 5 * Unit, y, 10 * Unit, 1.0f * Unit), f.Health / f.maxHealth, 1, new Color(.92f, .20f, .16f)); continue; }
            // Hers: green fields, below it the finisher, a badge in front.
            var bar = new Rect(x - 6 * Unit, y - .8f * Unit, 15 * Unit, 1.75f * Unit); Strip(bar, hero.Health / hero.maxHealth, 4, new Color(.42f, .82f, .20f)); Strip(new Rect(bar.x, bar.yMax + .35f * Unit, bar.width, .6f * Unit), hero.Power, 1, new Color(1, .72f, .18f));
            var c = new Vector2(bar.x - 1.9f * Unit, bar.center.y + .2f * Unit); GUI.color = Color.white; GUI.DrawTexture(new Rect(c.x - 2.6f * Unit, c.y - 2.6f * Unit, 5.2f * Unit, 5.2f * Unit), badge);
        }
        if (hero.Down > 1.7f)                         // first her fall is seen
        {
            GUI.color = Ink; GUI.DrawTexture(new Rect(0, Screen.height / 2f - 13 * Unit, Screen.width, 26 * Unit), Texture2D.whiteTexture);
            GUI.color = Red; GUI.DrawTexture(new Rect(0, Screen.height / 2f - 13 * Unit, Screen.width, .5f * Unit), Texture2D.whiteTexture);
            GUI.color = Color.white; text.fontSize = Mathf.RoundToInt(6 * Unit);
            var all = new Rect(0, Screen.height / 2f - 13 * Unit, Screen.width, 26 * Unit);
            GUI.Label(all, "Try again", text);
            if (GUI.Button(all, GUIContent.none, GUIStyle.none)) Arena.Restart();
        }
    }

    /// <summary>One skill: a square on its corner that fills up from below while it waits; a small number under the name.</summary>
    void Skill(int i, string name, string number, float ready, Color c)
    {
        float r = Size(i) * 1.18f; var at = new Rect(Spot(i).x - r, Screen.height - Spot(i).y - r, r * 2, r * 2); ready = Mathf.Clamp01(ready);
        GUI.color = new Color(1, 1, 1, .38f); GUI.DrawTexture(at, plate);
        GUI.color = c; GUI.DrawTextureWithTexCoords(new Rect(at.x, at.yMax - at.height * ready, at.width, at.height * ready), plate, new Rect(0, 0, 1, ready));
        GUI.color = new Color(1, 1, 1, ready >= 1 ? 1 : .55f); text.fontSize = Mathf.RoundToInt((i == 0 ? 2.5f : 1.75f) * Unit); GUI.Label(number == "" ? at : new Rect(at.x, at.y - 1.1f * Unit, at.width, at.height), name, text);
        if (number != "") { GUI.color = new Color(1, .80f, .30f); GUI.Label(new Rect(at.x, at.y + 3.1f * Unit, at.width, at.height), number, text); }
    }

    /// <summary>A bar of some fields in a dark frame.</summary>
    static void Strip(Rect r, float v, int fields, Color c)
    {
        float e = Mathf.Max(1, .22f * Unit); GUI.color = new Color(.05f, .07f, .08f, .85f); GUI.DrawTexture(new Rect(r.x - e, r.y - e, r.width + 2 * e, r.height + 2 * e), Texture2D.whiteTexture);
        float w = (r.width - e * (fields - 1)) / fields;
        for (int i = 0; i < fields; i++)
        {
            float full = Mathf.Clamp01(v * fields - i); if (full <= 0) break; var p = new Rect(r.x + i * (w + e), r.y, w * full, r.height);
            GUI.color = c; GUI.DrawTexture(p, Texture2D.whiteTexture); GUI.color = new Color(1, 1, 1, .35f); GUI.DrawTexture(new Rect(p.x, p.y, p.width, p.height * .38f), Texture2D.whiteTexture);
        }
    }
}
