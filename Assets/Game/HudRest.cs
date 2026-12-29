using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

/// <summary>Battery on the pages. While a page covers the whole fight and nothing comes or goes, the camera draws nothing of the fight behind it. A page on which nothing moves and no finger is down is drawn about 30 times a second.
/// Nothing of this is seen: the camera has all back before the first picture in which the fight shows, and a finger brings the full rate back at once. The fight and the playground are never touched.</summary>
public partial class Hud
{
    const float Restless = 1;                        // seconds at the full rate after the last finger
    Camera dimmed; int dimMask; bool dimPost; AntialiasingMode dimEdges; float touched;
    readonly List<ScrollRect> lists = new();

    /// <summary>A page is fully there and nothing of the fight is seen.</summary>
    bool Covering => open is not ("" or "play") && !Parting.Left && leaves.Exists(l => Mine(l) && l.share >= 1);

    void Bare(bool on)
    {
        if (on == (bool)dimmed) return; var cam = on ? Camera.main : dimmed; if (!cam) return; var data = cam.GetUniversalAdditionalCameraData();
        if (on) { dimmed = cam; dimMask = cam.cullingMask; dimPost = data.renderPostProcessing; dimEdges = data.antialiasing; cam.cullingMask = 0; data.renderPostProcessing = false; data.antialiasing = AntialiasingMode.None; }
        else { dimmed = null; cam.cullingMask = dimMask; data.renderPostProcessing = dimPost; data.antialiasing = dimEdges; }
    }

    /// <summary>Once a picture, after the pages have moved.</summary>
    void Rest()
    {
        Bare(Covering);
        if (Pressed()) touched = Time.unscaledTime;
        bool still = Frames.Held == 0 && open is not ("" or "play") && Time.unscaledTime - touched > Restless && !Moving();          // checks take pictures: while they hold the rate every one is drawn
        int every = still ? Mathf.Max(1, Application.targetFrameRate / 30) : 1; if (OnDemandRendering.renderFrameInterval != every) OnDemandRendering.renderFrameInterval = every;
    }

    static bool Pressed()
    {
        if (Touchscreen.current is { } glass) { var all = glass.touches; for (int i = 0; i < all.Count; i++) if (all[i].press.isPressed || all[i].press.wasReleasedThisFrame) return true; }
        return Mouse.current is { } mouse && (mouse.leftButton.isPressed || mouse.scroll.ReadValue() != Vector2.zero);
    }

    /// <summary>Whether something on the page moves by itself. Every new movement of a page belongs here, except the calm one behind it (HudLife.cs): 30 pictures a second are enough for that.</summary>
    bool Moving()
    {
        static bool Comes(CanvasGroup g) => g && g.gameObject.activeInHierarchy && g.alpha < 1;
        if (Fading || reels.Count > 0 || sceneMoves || Settling || drawBeat != Beat_.None || tip != null && Comes(tipFade) || Touches.Alive > 0 || Comes(helpFade) || Comes(paneFade)) return true;          // reels: the moving cards
        foreach (var n in notices) if (n.at && Comes(n.fade)) return true;
        if (team && team.gameObject.activeSelf) foreach (var k in cards) if (k.held || k.at.anchoredPosition != k.goal) return true;
        pages.GetComponentsInChildren(false, lists); foreach (var list in lists) if (list.velocity.sqrMagnitude > 1) return true;          // a list that glides on
        return false;
    }
}
