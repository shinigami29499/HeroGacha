using System;
using UnityEngine;

/// <summary>How richly the game is drawn: the player's choice out of four levels, 0 the lightest and 3 the richest. The fight gives the same results on every level. What a level holds is the VFX lead's; the settings page only reads and sets Level.</summary>
public static class Quality
{
    public const int Count = 4;
    /// <summary>Called after the level has changed, for whatever has to be built anew.</summary>
    public static Action Changed;

    /// <summary>The level this device starts on.</summary>
    public static int Suits => Application.isMobilePlatform ? 1 : 3;

    /// <summary>The player's choice, or the one that suits the device while nothing is chosen. A new one is saved and shown at once.</summary>
    public static int Level
    {
        get => Mathf.Clamp(PlayerPrefs.GetInt("graphics", Suits), 0, Count - 1);
        set { value = Mathf.Clamp(value, 0, Count - 1); bool other = value != Level; PlayerPrefs.SetInt("graphics", value); PlayerPrefs.Save(); if (other) { Apply(); Changed?.Invoke(); } }
    }

    /// <summary>Sets everything a level holds.</summary>
    public static void Apply() { }
}
