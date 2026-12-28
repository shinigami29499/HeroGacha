using UnityEngine;

/// <summary>The body of Celestia in the fight: her own stance, moves and walk (HealerMoves.cs) with staff, robe and level head (HealerBody.cs). In the air, on the floor and while she stands up she moves like everybody; the staff stays in her fist all the time.
/// Any body with a cape is hers.</summary>
public partial class Fighter
{
    HealerBody hers; readonly HealerMoves.Walk gliding = new(); float after, dropped; bool own_;          // after: seconds since her blow landed; dropped: 0 she is up .. 1 she is down, the staff flat in her fist; own_: Glide has posed her in this picture
    /// <summary>For the checks: her own body, null for everybody else; whether she is posed by it now.</summary>
    public HealerBody Hers => hers; public bool Glides => own_;

    /// <summary>Cloth and hair measure themselves at their start: they shall find her as small as she fights, her soles on the floor.</summary>
    void Settled_()
    {
        Transform foot = body.GetBoneTransform(HumanBodyBones.LeftFoot), hips = body.GetBoneTransform(HumanBodyBones.Hips); float ankle = (foot.position.y - transform.position.y) * Joints.Feet;
        joints.Build(true); hips.position -= Vector3.up * (foot.position.y - transform.position.y - ankle);
    }

    /// <summary>Which of her moves a blow is: the staff goes up for whatever is called down, is sent to the enemy for a shot, is pushed close up.</summary>
    HealerMoves.Act Plays(in Strike s) => HealerMoves.Acts[s.art == Art.Call || s.pose is "sanctuary" or "rebirth" or "cast" ? "heal" : s.art == Art.Bolt ? "ranged" : Fated ? "shove" : "push"];

    /// <summary>One picture of her on her feet. The light leaves, or the staff lands, exactly when the fight says so: her move is played as fast as the blow is.</summary>
    void Glide(float dt)
    {
        if (mineAt >= Time.frameCount - 1) pose = mine;          // a hit puts the common flinch into the pose, one picture long; she goes on from her own
        var calm = HealerMoves.Stand(beat); var goal = calm; float speed = 14;
        if (move != null)
        {
            var act = Plays(strike); if (!landed) after = 0; else if (freeze <= 0) after += dt;
            goal = act.At(landed ? act.wind + after : act.wind * Mathf.Clamp01(raised / strike.windup), calm, calm); speed = landed || raised > strike.windup * .5f ? 999 : 24;          // into the move softly, out of whatever she did before
        }
        else if (stun > 0) { goal = HealerMoves.Calm[Dizzy ? "lean" : "shrink"]; if (hurting < .13f) speed = 45; }
        else if (current == "win") { goal = Pose.Mix(calm, HealerMoves.Calm["lift"], .75f); speed = 6; }
        var v = poser.Along(Going) * poser.Leg; var next = gliding.Step(goal, stun > 0 ? Vector2.zero : new Vector2(v.x, v.z), poser.Leg, dt);
        if (dt > 0) pose = speed > 900 ? next : Pose.Mix(pose, next, 1 - Mathf.Exp(-speed * dt)); posed = 1; dropped = 0; var seen = Upright(pose, dt); poser.Apply(seen, 1, lift); hers.Lay(seen); mine = pose; mineAt = Time.frameCount;
    }
    const float Against = .65f, Most = .13f;          // how much of the slant is taken back, in parts; how far she leans for it at most: metres to a metre of height
    float against;
    /// <summary>How far she leans against the slant now, along her way, metres to a metre of height.</summary>
    public float Leans { get; private set; }
    /// <summary>The camera looks down from near by: towards the edges of the picture whatever is upright leans outwards, and in her long robe she then looks as if she sat. She leans a few degrees against it, over feet that stay where they are.</summary>
    Pose Upright(Pose p, float dt)
    {
        var cam = Camera.main; float goal = 0;
        if (cam) { var eye = cam.transform; var to = transform.position - eye.position; float deep = Vector3.Dot(to, eye.forward); if (deep > 4) goal = Mathf.Clamp(Against * Vector3.Dot(to, eye.right) * eye.forward.y / deep, -Most, Most) * (1 - FollowCam.Closeup); }
        against = Mathf.Lerp(against, goal, 1 - Mathf.Exp(-6 * dt)); float by = cam ? against * Vector3.Dot(transform.forward, cam.transform.right) : 0; Leans = by; if (Mathf.Abs(by) < .002f) return p;
        var q = Pose.Mix(p, p, 0); float tips = Mathf.Atan(by) * Mathf.Rad2Deg; q.hip.x += by; q.pelvis += tips; q.chest += tips; q.staff.x += by * q.staff.y; return q;
    }
    Pose mine; int mineAt = -9;          // her pose in the picture before

    /// <summary>Whatever else has posed her: the staff goes with her fist, over with her body and flat on the floor when she lies.</summary>
    void Droop(float dt)
    {
        bool down = Lying && !flying && tumble.Now is not (Tumble.Part.Flies or Tumble.Part.Rises) || tumble.Now == Tumble.Part.Rises && tumble.Time_ < Tumble.Up * .5f; dropped = Mathf.MoveTowards(dropped, down ? 1 : 0, dt * 6);
        var p = Pose.Mix(pose, pose, 0); Transform hips = body.GetBoneTransform(HumanBodyBones.Hips), neck = body.GetBoneTransform(HumanBodyBones.Neck); var spine = (neck.position - hips.position).normalized; var near = poser.East ? Vector3.Cross(Vector3.up, transform.forward) : Vector3.Cross(transform.forward, Vector3.up);
        var along = new Vector3(Vector3.Dot(spine, transform.forward), spine.y, Vector3.Dot(spine, near)); float tips = Mathf.SmoothStep(0, 1, (Vector3.Angle(spine, Vector3.up) - 30) / 25);          // as her body goes over, the staff in her hand goes over with it: it never stands upright beside somebody who lies in the air
        p.staff = Vector3.Slerp(new Vector3(.05f, 1, .02f), along, tips); p.lying = dropped; p.both = p.hold = 0; hers.Lay(p, false);
    }
}
