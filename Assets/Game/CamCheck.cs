#if UNITY_EDITOR || DEVELOPMENT_BUILD          // the checks do not go into the game
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using Phase = UnityEngine.InputSystem.TouchPhase;

/// <summary>Only for checks: dragging the view. Most of it calls Down, Move and Up, which is what a real finger calls. The last part (Glass) puts fingers on a touch screen that is made up for the check, so that the way from the screen is walked too, in the fight and in the playground.</summary>
public static class CamCheck
{
    const int Finger = -100, Other = -101;          // no real touch and not the mouse

    public static IEnumerator Run(StringWriter log, System.Func<string, IEnumerator> shot = null)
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

        foreach (string name in new[] { "face0", "face4", "pause", "auto", "speed" })
        {
            var spot = Hud.Where(name); bool was = Hero.Auto; float fast = Fx.Speed;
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

        // Two fingers. Their middle stands still, their distance goes from a to b (shares of the height of the glass).
        float Tall() => 2 * FollowCam.Away * Mathf.Tan(cam.fieldOfView * Mathf.Deg2Rad / 2); var heart = new Vector2(w * .6f, h * .62f);
        IEnumerator Apart(float a, float b) { for (int i = 1; i <= 20; i++) { var half = Vector2.right * Mathf.Lerp(a, b, i / 20f) * h / 2; CamDrag.Move(Finger, heart - half); CamDrag.Move(Other, heart + half); yield return Frame(); } }
        bool Both(float a) { var half = Vector2.right * a * h / 2; return CamDrag.Down(Finger, heart - half) & CamDrag.Down(Other, heart + half); }
        IEnumerator Calm() { for (int i = 0; i < 200 && (FollowCam.Closeup > 0 || FollowCam.Wide > -1.5f) && Hero.One; i++) yield return Frame(); }
        CamDrag.Zoom = 1; CamDrag.Home(); yield return Pass(3); yield return Calm();
        took = Both(.3f); float plain = Tall(); jump = 0; yield return Frame(); bool idle = !CamDrag.Pinching; yield return Apart(.3f, .42f); bool two = CamDrag.Pinching; for (int i = 0; i < 15; i++) yield return Frame(); float near_ = Tall(), kept = CamDrag.Zoom;
        CamDrag.Up(Other); for (int i = 0; i < 10; i++) { CamDrag.Move(Finger, heart + Vector2.up * h * .03f * i); yield return Frame(); } bool alone = !CamDrag.Held; CamDrag.Up(Finger); var gone = CamDrag.View; yield return Pass(4);
        log.WriteLine($"zoom: two fingers taken {Say(took)}, resting they do nothing {Say(idle)}, apart: {plain:0.0} to {near_:0.0} m high {Say(two && near_ < plain * .9f)}, the finger left behind does not drag {Say(alone)}, 4 s later the same {Say(CamDrag.Zoom == kept && kept < .9f)}, the camera follows by itself {Say(!CamDrag.Held && (CamDrag.View - CamDrag.Goal).magnitude < .05f)}, largest step {jump:0.00} m {Say(jump < .4f)}");
        yield return Swipe(from, from + Vector2.right * w * .1f); took = CamDrag.Held; yield return Pass(6); log.WriteLine($"zoom: a drag comes home and the size stays {Say(took && !CamDrag.Held && CamDrag.Zoom == kept)}");

        for (int i = 0; i < 3; i++) { Both(.1f); yield return Apart(.1f, .7f); CamDrag.Up(Finger); CamDrag.Up(Other); } yield return Pass(.6f); yield return Calm(); float low = Tall(), out_ = 0; for (int i = 0; i < 90; i++) { yield return Frame(); if (Hero.One && !CamDrag.Held) { var v = cam.WorldToViewportPoint(Hero.One.transform.position + Vector3.up * .6f); if (v.x is < 0 or > 1 || v.y is < .1f or > 1) out_++; } } if (shot != null) yield return shot("zoom-near");
        for (int i = 0; i < 3; i++) { Both(.7f); yield return Apart(.7f, .1f); CamDrag.Up(Finger); CamDrag.Up(Other); } yield return Pass(.6f); yield return Calm(); float top = Tall(); if (shot != null) yield return shot("zoom-far");
        log.WriteLine($"zoom: from {low:0.00} m {Say(low > CamDrag.Nearest - .02f && low < CamDrag.Nearest + .1f)} to {top:0.00} m high {Say(top > CamDrag.Farthest - .1f && top < CamDrag.Farthest + .02f)}; closest, the leader is out of the picture in {out_:0} of 90 pictures {Say(out_ < 9)}");
        Both(.7f); yield return Apart(.7f, .1f); float edge = CamDrag.Zoom; yield return Apart(.1f, .16f); log.WriteLine($"zoom: from the limit the way back answers at once {Say(CamDrag.Zoom < edge * .9f)}"); CamDrag.Up(Other); CamDrag.Up(Finger);
        kept = CamDrag.Zoom; foreach (string name in new[] { "face0", "auto", "speed" })
        {
            var spot = Hud.Where(name); took = CamDrag.Down(Finger, spot); bool free = CamDrag.Down(Other, heart); CamDrag.Move(Finger, spot + Vector2.left * h * .1f); yield return Frame(); two = CamDrag.Pinching; CamDrag.Up(Finger); CamDrag.Up(Other);
            log.WriteLine($"zoom: one finger on {name} and one on the fight is no pinch {Say(!took && free && !two && CamDrag.Zoom == kept)}");
        }
        Both(.3f); yield return Apart(.3f, .4f); Hud.Open("pause"); for (int i = 0; i < 20; i++) yield return null; kept = CamDrag.Zoom; yield return Apart(.4f, .6f); still = CamDrag.Zoom == kept && !CamDrag.Pinching; Hud.Open(""); while (Hud.Fading) yield return null;
        CamDrag.Zoom = 1.06f; Both(.3f); yield return Apart(.3f, .33f); CamDrag.Up(Finger); CamDrag.Up(Other); float caught = CamDrag.Zoom;
        log.WriteLine($"zoom: a page ends it {Say(still)}, near the camera's own size it takes that again {Say(caught == 1)}");

        CamDrag.Zoom = 1; CamDrag.Home(); yield return Pass(3); yield return Glass(log);
        CamDrag.Zoom = 1; FollowCam.Shaking = shook; Hero.Auto = auto;
    }

    /// <summary>Fingers on the glass itself: a made-up touch screen, read by the game as that of a phone.</summary>
    static IEnumerator Glass(StringWriter log)
    {
        static string Say(bool ok) => ok ? "ok" : "WRONG";
        var glass = InputSystem.AddDevice<Touchscreen>(); var settings = InputSystem.settings; var background = settings.backgroundBehavior; settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
#if UNITY_EDITOR
        var view = settings.editorInputBehaviorInPlayMode; settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;          // else the editor keeps the fingers while its game view is not in front
#endif
        float w = Screen.width, h = Screen.height; int id = 1;
        void Put(int finger, Phase phase, Vector2 at) => InputSystem.QueueStateEvent(glass, new TouchState { touchId = finger, phase = phase, position = at });
        IEnumerator Frames(int n) { for (int i = 0; i < n; i++) yield return null; }
        // One finger from a to b; says whether the view went along.
        bool went = false;
        IEnumerator Drag(Vector2 a, Vector2 b)
        {
            CamDrag.Home(); yield return Frames(90); int f = id++; Put(f, Phase.Began, a); yield return null; for (int i = 1; i <= 15; i++) { Put(f, Phase.Moved, Vector2.Lerp(a, b, i / 15f)); yield return null; }
            went = CamDrag.Held; Put(f, Phase.Ended, b); yield return Frames(3);
        }
        // Two fingers apart, each from its place half the way further out from their middle; says how the size changed.
        float size = 1;
        IEnumerator Pinch(Vector2 a, Vector2 b)
        {
            CamDrag.Zoom = 1; CamDrag.Home(); yield return Frames(30); int f = id++, g = id++; var mid = (a + b) / 2; Put(f, Phase.Began, a); Put(g, Phase.Began, b); yield return Frames(2);
            for (int i = 1; i <= 15; i++) { float out_ = 1 + .4f * i / 15; Put(f, Phase.Moved, mid + (a - mid) * out_); Put(g, Phase.Moved, mid + (b - mid) * out_); yield return null; }
            size = CamDrag.Zoom; Put(f, Phase.Ended, a); Put(g, Phase.Ended, b); yield return Frames(3);
        }
        var low = new Vector2(w * .08f, h * .3f);          // low at the left, just above the hero blocks, where the stick was
        yield return Frames(3);
        yield return Pinch(new Vector2(w * .45f, h * .62f), new Vector2(w * .65f, h * .62f)); log.WriteLine($"glass: two fingers in the fight change the size to {size:0.00} {Say(size < .9f)}");
        yield return Pinch(low, new Vector2(w * .92f, h * .3f)); log.WriteLine($"glass: two thumbs low at the sides change the size to {size:0.00} {Say(size < .9f)}");
        yield return Drag(low, low + new Vector2(w * .15f, h * .15f)); log.WriteLine($"glass: a drag low at the left moves the view {Say(went)}");
        var card = Hud.Where("face0"); yield return Drag(card, card + Vector2.up * h * .25f); log.WriteLine($"glass: a drag from a hero's card does not {Say(!went)}");
        // The playground: a page, with the fight in sight beside its panel.
        CamDrag.Zoom = 1; Playground.Enter(Job.Warrior); for (int i = 0; i < 600 && Hud.Page != "play"; i++) yield return null; yield return Frames(120);
        log.WriteLine($"glass: in the playground {Say(Hud.Page == "play")}");
        yield return Pinch(new Vector2(w * .2f, h * .45f), new Vector2(w * .4f, h * .45f)); log.WriteLine($"glass: two fingers there change the size to {size:0.00} {Say(size < .9f)}");
        yield return Pinch(low, new Vector2(w * .5f, h * .2f)); log.WriteLine($"glass: two thumbs low beside the panel change the size to {size:0.00} {Say(size < .9f)}");
        yield return Drag(new Vector2(w * .3f, h * .4f), new Vector2(w * .45f, h * .55f)); log.WriteLine($"glass: a drag there moves the view {Say(went)}");
        var panel = Hud.Where("playpanel"); yield return Drag(panel, panel + Vector2.left * w * .25f); log.WriteLine($"glass: a drag from the panel does not {Say(!went)}");
        CamDrag.Zoom = 1; Playground.Leave(); for (int i = 0; i < 600 && Hud.Page != ""; i++) yield return null; yield return Frames(60);
        InputSystem.RemoveDevice(glass); settings.backgroundBehavior = background;
#if UNITY_EDITOR
        settings.editorInputBehaviorInPlayMode = view;
#endif
    }
}
#endif
