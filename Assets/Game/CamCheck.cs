using System.Collections;
using System.IO;
using UnityEngine;

/// <summary>Only for checks: dragging the view. The finger is not simulated by the glass: Down, Move and Up are what a real one calls.</summary>
public static class CamCheck
{
    const int Finger = -100;          // no real touch and not the mouse

    public static IEnumerator Run(StringWriter log)
    {
        bool shook = FollowCam.Shaking, auto = Hero.Auto; FollowCam.Shaking = false; Hero.Auto = false;
        if (Hero.Beaten || Hud.Page != "") { Fx.Paused = false; if (Hero.Beaten) Arena.Restart(); else Hud.Open(""); for (int i = 0; i < 200; i++) yield return null; }
        static string Say(bool ok) => ok ? "ok" : "WRONG";
        var cam = Camera.main; float w = Screen.width, h = Screen.height, small = CamDrag.Threshold; var from = new Vector2(w * .66f, h * .62f); float jump = 0; Vector3 before = CamDrag.View;
        void Nurse() { foreach (var f in Fighter.All) if (f.Alive) f.Leave(1); }          // nobody falls, so no new round takes the view back in between
        IEnumerator Frame() { Nurse(); yield return null; jump = Mathf.Max(jump, (CamDrag.View - before).magnitude); before = CamDrag.View; }
        IEnumerator Pass(float seconds) { for (float t = 0; t < seconds; t += Mathf.Max(Blaze.Real, .001f)) yield return Frame(); }
        Vector3 Floor(Vector2 at) { var ray = cam.ScreenPointToRay(at); return ray.GetPoint(-ray.origin.y / ray.direction.y); }
        // A finger goes from a place to another and rests there before it leaves, so nothing glides.
        IEnumerator Swipe(Vector2 a, Vector2 b) { CamDrag.Down(Finger, a); for (int i = 1; i <= 12; i++) { CamDrag.Move(Finger, Vector2.Lerp(a, b, i / 12f)); yield return Frame(); } for (int i = 0; i < 20; i++) yield return Frame(); CamDrag.Up(Finger); }

        for (int i = 0; i < 100 && (FollowCam.Closeup > 0 || FollowCam.Wide > -1.5f) && Hero.One; i++) yield return Frame();          // calm picture
        CamDrag.Home(); yield return Pass(3);
        bool took = CamDrag.Down(Finger, from); CamDrag.Move(Finger, from + Vector2.right * small * .7f); yield return Frame(); CamDrag.Up(Finger); yield return Frame();
        log.WriteLine($"camera: free place takes the finger {Say(took)}, a tap of {small * .7f:0} points is no drag {Say(!CamDrag.Held)}");

        CamDrag.Down(Finger, from); var at = from + Vector2.left * small * 1.2f; CamDrag.Move(Finger, at); yield return Frame(); yield return Frame();
        var floor = Floor(at); var to = at + new Vector2(CamDrag.View.x > 0 ? w * .16f : -w * .16f, CamDrag.View.z > 0 ? h * .1f : -h * .1f); jump = 0;          // towards the middle of the court, away from its limits
        for (int i = 1; i <= 30; i++) { CamDrag.Move(Finger, Vector2.Lerp(at, to, i / 30f)); yield return Frame(); }
        float off = (Floor(to) - floor).magnitude; var went = CamDrag.View;
        for (int i = 0; i < 20; i++) yield return Frame(); CamDrag.Up(Finger);
        log.WriteLine($"camera: the floor stays under the finger, {off:0.00} m beside it {Say(off < .15f && CamDrag.Held)}, the view stands {went.x - CamDrag.Goal.x:0.0} m right and {went.z - CamDrag.Goal.z:0.0} m beyond its own place, largest step {jump:0.00} m {Say(jump < .4f)}");

        var left = CamDrag.View; jump = 0; yield return Pass(2.1f); bool stays = CamDrag.Held && (CamDrag.View - left).magnitude < .02f;
        yield return Pass(.7f); bool goes = !CamDrag.Held; yield return Pass(3); float home = (CamDrag.View - CamDrag.Goal).magnitude;
        log.WriteLine($"camera: after 2.1 s still there {Say(stays)}, after 2.8 s on the way back {Say(goes)}, home to {home:0.00} m {Say(home < .05f)}, largest step {jump:0.00} m {Say(jump < .4f)}");

        yield return Swipe(from, from + Vector2.right * w * .15f); yield return Pass(1.8f); yield return Swipe(from, from + Vector2.up * h * .1f); yield return Pass(1.8f);
        log.WriteLine($"camera: a new drag starts the time again {Say(CamDrag.Held)}");
        jump = 0; var card = Hud.Where("face" + Mathf.Max(0, Hero.Team.IndexOf(Hero.One))); CamDrag.Down(Finger, card); yield return Frame();
        bool back = !CamDrag.Held; CamDrag.Up(Finger); yield return Pass(3);
        log.WriteLine($"camera: the card of the leader brings it back at once {Say(back && jump < .4f)}");

        foreach (string name in new[] { "face0", "face4", "pause", "auto", "speed", "stick" })
        {
            var spot = name == "stick" ? new Vector2(w * .12f, h * .4f) : Hud.Where(name); bool was = Hero.Auto; float fast = Fx.Speed;
            took = CamDrag.Down(Finger, spot); CamDrag.Move(Finger, spot + new Vector2(w * .2f, h * .2f)); yield return Frame(); bool moved = CamDrag.Held; CamDrag.Up(Finger);
            log.WriteLine($"camera: a drag from {name} does nothing {Say(!took && !moved && !Fx.Paused && Hero.Auto == was && Fx.Speed == fast)}");
        }

        // The limits, to all four sides.
        var far = 0f; float deep = 0, near = 0;
        foreach (var way in new[] { Vector2.left, Vector2.right, Vector2.up, Vector2.down })
        {
            for (int i = 0; i < 6; i++) { var a = new Vector2(w * .7f - way.x * w * .25f, h * .65f - way.y * h * .2f); yield return Swipe(a, a + Vector2.Scale(way, new Vector2(w * .5f, h * .4f))); }
            far = Mathf.Max(far, Mathf.Abs(CamDrag.View.x)); deep = Mathf.Max(deep, CamDrag.View.z); near = Mathf.Min(near, CamDrag.View.z);
        }
        float side = CamDrag.Side(cam, 4.7f);          // the narrowest picture of the fight
        log.WriteLine($"camera: stays at the court, sideways {far:0.0} m of at most {side:0.0} {Say(far <= side + .05f)}, in depth {near:0.0} to {deep:0.0} m {Say(near >= CamDrag.Near - .05f && deep <= CamDrag.Far + .05f)}");

        CamDrag.Down(Finger, from); CamDrag.Move(Finger, from + Vector2.left * w * .1f); yield return Frame(); Hud.Open("pause"); for (int i = 0; i < 20; i++) yield return null; left = CamDrag.View;
        CamDrag.Move(Finger, from); for (int i = 0; i < 20; i++) yield return null; bool still = (CamDrag.View - left).magnitude < .001f && !CamDrag.Down(Finger, from);
        Hud.Open(""); while (Hud.Fading) yield return null; before = CamDrag.View; jump = 0; yield return Pass(6);
        log.WriteLine($"camera: paused it stands and takes no finger {Say(still)}, after the pause home again {Say(!CamDrag.Held && (CamDrag.View - CamDrag.Goal).magnitude < .05f)}");

        FollowCam.Shaking = shook; Hero.Auto = auto;
    }
}
