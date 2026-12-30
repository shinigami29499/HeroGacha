using System.Collections.Generic;
using UnityEngine;

/// <summary>What the player has set, read and written in this one place only; it stays after the game is closed. Sound and vibration are kept in Sound.cs.</summary>
public static class Saved
{
    public static bool Numbers { get => PlayerPrefs.GetInt("numbers", 1) == 1; set => PlayerPrefs.SetInt("numbers", value ? 1 : 0); }
    public static bool Words { get => PlayerPrefs.GetInt("words", 1) == 1; set => PlayerPrefs.SetInt("words", value ? 1 : 0); }
    public static bool Shake { get => PlayerPrefs.GetInt("shake", 1) == 1; set => PlayerPrefs.SetInt("shake", value ? 1 : 0); }
    public static bool Auto { get => PlayerPrefs.GetInt("auto", 0) == 1; set => PlayerPrefs.SetInt("auto", value ? 1 : 0); }
    /// <summary>AUTO sends an ultimate as soon as it is ready and can reach somebody, instead of waiting until it is worth it.</summary>
    public static bool AtOnce { get => atOnce ??= PlayerPrefs.GetInt("ult at once", 0) == 1; set { atOnce = value; PlayerPrefs.SetInt("ult at once", value ? 1 : 0); } }
    static bool? atOnce;          // asked in every picture of a fight
    public static int Speed { get => PlayerPrefs.GetInt("speed", 1); set => PlayerPrefs.SetInt("speed", value); }
    /// <summary>How loud the surroundings are, 0 to 1, on top of the volume of the sound. Saved at once, like that one.</summary>
    public static float Around { get => PlayerPrefs.GetFloat("surroundings", .7f); set { PlayerPrefs.SetFloat("surroundings", Mathf.Clamp01(value)); PlayerPrefs.Save(); } }
    /// <summary>How loud the music is, 0 to 1, on top of the volume of the sound.</summary>
    public static float Music { get => PlayerPrefs.GetFloat("music", .7f); set { PlayerPrefs.SetFloat("music", Mathf.Clamp01(value)); PlayerPrefs.Save(); } }
    public static int Weather { get => PlayerPrefs.GetInt("weather", 0); set => PlayerPrefs.SetInt("weather", value); }
    /// <summary>The screen does not go dark while the game is open: a fight plays without a touch.</summary>
    public static bool KeepOn { get => PlayerPrefs.GetInt("keep on", 1) == 1; set { PlayerPrefs.SetInt("keep on", value ? 1 : 0); Wake(); } }
    public static void Wake() => Screen.sleepTimeout = KeepOn ? SleepTimeout.NeverSleep : SleepTimeout.SystemSetting;
    /// <summary>How strong the toon shade and the outline of the fighters are: step 0 is 100 % (as drawn so far), then 75, 50 and 25 % (the owner, 30 December 2026). The shader takes how much is taken away, so that nothing set means all of it.</summary>
    public static int Shade { get => Mathf.Clamp(PlayerPrefs.GetInt("shade", 0), 0, Shades - 1); set { PlayerPrefs.SetInt("shade", value); PlayerPrefs.Save(); Shaded(); } }
    public const int Shades = 4;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)] static void Shaded() => Shader.SetGlobalFloat("_Soften", Shade * .25f);
    /// <summary>Frames a second the player has chosen.</summary>
    public static int Rate { get => PlayerPrefs.GetInt("fps", 60); set { PlayerPrefs.SetInt("fps", value); Frames.Apply(); } }
}

/// <summary>How many frames a second the game draws. 30 and 60 are offered on every screen, 90 and 120 only where the screen has a rate that they divide.</summary>
public static class Frames
{
    /// <summary>Only for checks, which count pictures: while above 0 this rate is drawn and the player's choice waits.</summary>
    public static int Held;
    /// <summary>Only for checks: the screen is taken to have these rates.</summary>
    public static float[] Pretend;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Fresh() { Held = 0; Pretend = null; }

    public static List<int> Offered()
    {
        var all = new List<int> { 30, 60 }; var screen = Screens();
        foreach (int rate in new[] { 90, 120 }) if (Has(screen, rate) > 0) all.Add(rate);
        return all;
    }

    /// <summary>The player's choice, or the highest below it that this screen still offers.</summary>
    public static int Chosen { get { int want = Saved.Rate, best = 30; foreach (int rate in Offered()) if (rate <= want) best = rate; return best; } }

    public static void Apply()
    {
        int rate = Held > 0 ? Held : Chosen; Application.targetFrameRate = rate;
        if (Application.platform == RuntimePlatform.Android) Ask(Has(Screens(), Mathf.Max(60, rate)));
    }

    /// <summary>The lowest rate of the screen that is this one a whole number of times, 0 if there is none.</summary>
    static float Has(float[] screen, int rate)
    {
        float best = 0;
        foreach (float s in screen) if (s > rate - 2 && Mathf.Abs(s - Mathf.Round(s / rate) * rate) < 2 && (best == 0 || s < best)) best = s;
        return best;
    }

    static float[] Screens()
    {
        if (Pretend != null) return Pretend;
        var found = new List<float>();
        if (Application.platform == RuntimePlatform.Android)
        {
            try { using var display = Activity().Call<AndroidJavaObject>("getWindowManager").Call<AndroidJavaObject>("getDefaultDisplay"); foreach (var mode in display.Call<AndroidJavaObject[]>("getSupportedModes")) using (mode) found.Add(mode.Call<float>("getRefreshRate")); }
            catch (AndroidJavaException e) { Debug.LogWarning(e.Message); }
        }
        else foreach (var r in Screen.resolutions) found.Add((float)r.refreshRateRatio.value);
        return found.ToArray();
    }

    static AndroidJavaObject Activity() { using var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"); return player.GetStatic<AndroidJavaObject>("currentActivity"); }

    /// <summary>A phone with several rates stays at its own choice unless the window asks: without this 90 would be drawn as 60 on a screen that runs at 120.</summary>
    static void Ask(float screen)
    {
        var activity = Activity();
        activity.Call("runOnUiThread", new AndroidJavaRunnable(() =>
        {
            using var window = activity.Call<AndroidJavaObject>("getWindow"); using var wish = window.Call<AndroidJavaObject>("getAttributes");
            wish.Set("preferredRefreshRate", screen); window.Call("setAttributes", wish); activity.Dispose();
        }));
    }
}
