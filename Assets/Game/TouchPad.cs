using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>The keys of a PC: J calls the leader's ultimate, L the skill, K auto, Esc pause, 1 to 5 choose a hero. The player does not walk a hero (owner, 28 December 2026); only a check can, through Demo.</summary>
public class TouchPad : MonoBehaviour
{
    public static Vector2 Stick { get; private set; }

    /// <summary>The way the autopilot walks the leader for its pictures, zero in normal play.</summary>
    public static Vector2 Demo;

    static readonly float Squash = Mathf.Sin(FollowCam.Slope * Mathf.Deg2Rad);

    /// <summary>The way on the floor that looks like this way on the screen. We look down at a slant, so depth is seen shorter than width.</summary>
    public static Vector3 World(Vector2 stick) => new Vector3(stick.x, 0, stick.y / Squash).normalized;

    void Awake() { Frames.Apply(); Saved.Wake(); }

    void Update()
    {
        var k = Keyboard.current;
        if (k != null)
        {
            if (k.escapeKey.wasPressedThisFrame) Hud.Back();
            if (!Fx.Paused)
            {
                if (k.jKey.wasPressedThisFrame && Hero.One) Hero.One.Ask();
                if (k.lKey.wasPressedThisFrame && Hero.One) Hero.One.AskSkill();
                if (k.kKey.wasPressedThisFrame) Hud.SetAuto(!Hero.Auto);
                for (int i = 0; i < Amounts.TeamMost && i < Hero.Team.Count; i++) if (k[Key.Digit1 + i].wasPressedThisFrame) Hud.Choose(Hero.Team[i]);
            }
        }
        Stick = Demo;
    }
}
