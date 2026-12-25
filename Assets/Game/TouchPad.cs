using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

/// <summary>Touch stick and buttons drawn on screen. On a PC: A and D, J hit, K dodge, L finisher.</summary>
public class TouchPad : MonoBehaviour
{
    public enum Key { Hit, Dodge, Power }

    public static Vector2 Stick { get; private set; }
    public static Vector2 Look { get; private set; }

    /// <summary>Stick of the autopilot, zero in normal play.</summary>
    public static Vector2 Demo;
    public static void Press(Key k) => pressed[(int)k] = Time.unscaledTime;

    static readonly float[] pressed = { -1, -1, -1 };
    static readonly string[] Labels = { "Hit", "Dodge", "Finisher" };
    static readonly UnityEngine.InputSystem.Key[] Keys = { UnityEngine.InputSystem.Key.J, UnityEngine.InputSystem.Key.K, UnityEngine.InputSystem.Key.L };

    Texture2D disc;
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
    static Vector2 Spot(int i) => i switch
    {
        0 => new Vector2(Screen.width - 21 * Unit, 23 * Unit),
        1 => new Vector2(Screen.width - 45 * Unit, 15 * Unit),
        _ => new Vector2(Screen.width - 17 * Unit, 52 * Unit),
    };
    static float Size(int i) => (i == 0 ? 13 : 9.5f) * Unit;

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
            for (int i = 0; i < 3; i++) if (k[Keys[i]].wasPressedThisFrame) pressed[i] = Time.unscaledTime;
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
        for (int i = 0; i < 3; i++)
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
        text.fontSize = Mathf.RoundToInt(3 * Unit);
        var hero = Hero.One;
        if (!hero) return;
        for (int i = 0; i < 3; i++)
        {
            bool ready = i != 2 || hero.Power >= 1;
            Disc(Spot(i), Size(i), ready ? (i == 2 ? new Color(1, .75f, .2f, 1) : Color.white) : new Color(1, 1, 1, .3f));
            GUI.color = new Color(1, 1, 1, ready ? 1 : .4f);
            GUI.Label(new Rect(Spot(i).x - Size(i), Screen.height - Spot(i).y - Size(i), Size(i) * 2, Size(i) * 2), Labels[i], text);
        }
        if (stickId != -1) { Disc(start, 13 * Unit, new Color(1, 1, 1, .5f)); Disc(start + Stick * 11 * Unit, 6 * Unit, Color.white); }
        Bar(new Rect(4 * Unit, 4 * Unit, 60 * Unit, 2.4f * Unit), hero.Health / hero.maxHealth, new Color(.27f, .83f, .6f));
        Bar(new Rect(4 * Unit, 7.4f * Unit, 40 * Unit, 1.4f * Unit), hero.Power, new Color(1, .75f, .2f));
        foreach (var f in Fighter.All)
        {
            if (f == hero || !f.Alive) continue;
            var s = Camera.main.WorldToScreenPoint(f.transform.position + Vector3.up * 1.95f);
            if (s.z > 0) Bar(new Rect(s.x - 8 * Unit, Screen.height - s.y, 16 * Unit, 1.1f * Unit), f.Health / f.maxHealth, new Color(1, .36f, .3f));
        }
        if (!hero.Alive && GUI.Button(new Rect(Screen.width / 2f - 20 * Unit, Screen.height / 2f - 6 * Unit, 40 * Unit, 12 * Unit), "Try again"))
            Arena.Restart();
    }

    static void Bar(Rect r, float v, Color c)
    {
        GUI.color = new Color(0, 0, 0, .6f); GUI.DrawTexture(r, Texture2D.whiteTexture);
        r.width *= Mathf.Clamp01(v);
        GUI.color = c; GUI.DrawTexture(r, Texture2D.whiteTexture);
    }
}
