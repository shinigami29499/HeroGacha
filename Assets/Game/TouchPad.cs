using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>What the player wants: the direction of the stick and the keys of a PC. W A S D runs, J calls the leader's ultimate, L the skill, K auto, Esc pause, 1 to 5 choose a hero. The touch stick itself is drawn by the Hud.</summary>
public class TouchPad : MonoBehaviour
{
    public static Vector2 Stick { get; private set; }

    /// <summary>Stick of the autopilot, zero in normal play.</summary>
    public static Vector2 Demo;
    /// <summary>The stick on the glass, set by the Hud.</summary>
    public static Vector2 Glass;
    /// <summary>The part of the lower left of the glass that belongs to the stick (shares of width and height). A finger anywhere else in the fight moves the view (CamDrag).</summary>
    public static readonly Vector2 Zone = new(.26f, .55f);

    static readonly float Squash = Mathf.Sin(FollowCam.Slope * Mathf.Deg2Rad);

    /// <summary>The way on the floor that looks like this way on the screen. We look down at a slant, so depth is seen shorter than width.</summary>
    public static Vector3 World(Vector2 stick) => new Vector3(stick.x, 0, stick.y / Squash).normalized;

    void Awake() { Application.targetFrameRate = 60; Glass = Vector2.zero; }

    void Update()
    {
        var stick = Glass; var k = Keyboard.current;
        if (k != null)
        {
            var w = new Vector2((k.dKey.isPressed ? 1 : 0) - (k.aKey.isPressed ? 1 : 0), (k.wKey.isPressed ? 1 : 0) - (k.sKey.isPressed ? 1 : 0));
            if (w != Vector2.zero) stick = w.normalized;
            if (k.escapeKey.wasPressedThisFrame) Hud.Back();
            if (!Fx.Paused)
            {
                if (k.jKey.wasPressedThisFrame && Hero.One) Hero.One.Ask();
                if (k.lKey.wasPressedThisFrame && Hero.One) Hero.One.AskSkill();
                if (k.kKey.wasPressedThisFrame) Hud.SetAuto(!Hero.Auto);
                for (int i = 0; i < 5 && i < Hero.Team.Count; i++) if (k[Key.Digit1 + i].wasPressedThisFrame) Hud.Choose(Hero.Team[i]);
            }
        }
        Stick = Demo != Vector2.zero ? Demo : stick;
    }
}
