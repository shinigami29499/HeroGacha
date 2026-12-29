using UnityEngine;

/// <summary>How long the pictures of a fight take on this phone: the middle one, and the time that 95 of 100 stay under. Counted in boxes of a quarter of a thousandth of a second, so nothing grows and no memory is given out.
/// Shown in the settings. The figures of the last fight that ran long enough stay after the game is closed.</summary>
public static class FrameLog
{
    const int Boxes = 800, Enough = 600, Skipped = 10; const float Box = .25f;          // up to 200 ms; pictures until the figures count; pictures left out after each break
    static readonly int[] boxes = new int[Boxes]; static int count, rest = Skipped, kept;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Fresh() => Clear();
    /// <summary>A new field begins the count anew.</summary>
    public static void Begin() { Keep(); Clear(); }
    static void Clear() { System.Array.Clear(boxes, 0, Boxes); count = kept = 0; rest = Skipped; }

    /// <summary>Every picture: this one took so many seconds. on: it belongs to the fight and not to a page or a break.</summary>
    public static void Take(bool on, float seconds)
    {
        if (!on) { if (rest != Skipped) { rest = Skipped; Keep(); } return; } if (rest > 0) { rest--; return; }
        boxes[Mathf.Clamp((int)(seconds * 1000 / Box), 0, Boxes - 1)]++; count++;
    }

    static void Keep() { if (count < Enough || count == kept) return; kept = count; PlayerPrefs.SetFloat("frame middle", Under(.5f)); PlayerPrefs.SetFloat("frame slow", Under(.95f)); Quality.Felt(Under(.5f)); }

    /// <summary>The time in thousandths of a second that this part of the pictures stays under.</summary>
    static float Under(float part) { int want = Mathf.CeilToInt(count * part), sum = 0; for (int i = 0; i < Boxes; i++) if ((sum += boxes[i]) >= want) return (i + .5f) * Box; return Boxes * Box; }

    /// <summary>The figures of the last fight in thousandths of a second; null: none was long enough yet.</summary>
    public static (float middle, float slow)? Last { get { Keep(); float middle = PlayerPrefs.GetFloat("frame middle", 0); return middle > 0 ? (middle, PlayerPrefs.GetFloat("frame slow", 0)) : null; } }
}
