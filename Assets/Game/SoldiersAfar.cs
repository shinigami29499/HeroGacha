using UnityEngine;

/// <summary>How the two who fight from afar look (rules: FoeAfar.cs; the others: Soldiers.cs): what they hold and in which hand, how they stand, aim, shoot, throw, reload and lift the lamp. Drawn like the other soldiers for the side facing left: there "lead" is the right hand of the body and "rear" the left one. Looks only.</summary>
public partial class Foe
{
    /// <summary>A long pole, a spear or the staff with the lamp.</summary>
    bool Pole_ => Long_ || kind is "goldmage" or "goldcaster";
    Deed shown;          // the shot he is drawn in, also while he recovers from it
    float empty; Transform flask;          // seconds until he has the next flask in his hand

    /// <summary>What he holds. False: he is none of those who fight from afar.</summary>
    bool ArmAfar_()
    {
        Vector3 Out(float lean) => new(-Mathf.Sin(lean), 0, Mathf.Cos(lean));
        switch (kind)
        {
            case "goldmage": poser.Hold(HumanBodyBones.LeftHand, Out(.30f), 1.00f, .52f, V(.30f, .95f, .05f)); return true;
            case "goldcaster": poser.Hold(HumanBodyBones.LeftHand, Out(.30f), .97f, .32f, V(.30f, .95f, .05f)); return true;
            case "silverbow":
            case "goldbow": poser.Hold(HumanBodyBones.RightHand, V(0, 0, 1), .70f, .70f, V(.12f, 1, .04f)); if (!GetComponent<BowString>()) gameObject.AddComponent<BowString>(); return true;
            case "alchemist": poser.Hold(HumanBodyBones.LeftHand, V(0, 0, 1), .29f, .03f, V(0, 1, 0)); return true;          // the flask stays upright; what sprays is strapped to the other hand
            case "crossbow": poser.Hold(HumanBodyBones.LeftHand, Out(1), .50f, .22f, null); return true;
            default: return false;
        }
    }

    /// <summary>The same pose with both hands and what he holds placed anew.</summary>
    static Pose Hands(Pose p, Vector3 staff, Vector3 lead, Vector3 leadElbow, Vector3 rear, Vector3 rearElbow) { var q = Wield(p, staff, rear, rearElbow); q.lead = lead; q.leadElbow = leadElbow; return q; }
    static Pose Feet(float ahead, float high, float pelvis, float turn, float chest, float twist, float front = .36f, float back = -.36f) => new() { hip = new(ahead, high), pelvis = pelvis, turn = turn, chest = chest, twist = twist, leadFoot = V(front, 0, -.08f), rearFoot = V(back, 0, .10f), rearHeel = 12, leadKnee = V(1, 0, .2f), rearKnee = V(.4f, 0, 1) };
    static (Pose up, Pose low) Stands(Vector3 staff, Vector3 lead, Vector3 leadElbow, Vector3 rear, Vector3 rearElbow, float pelvis, float chest, float turn, float twist)
    {
        var (up, low) = Both(lead, leadElbow, rear, rearElbow, pelvis, chest, turn, twist); return (Wield(up, staff, rear, rearElbow), Wield(low, staff, rear, rearElbow));
    }

    static readonly (Pose up, Pose low)
        Archer = Stands(V(.12f, 1, .04f), V(.80f, -.22f, -.05f), V(-.1f, -1, -.15f), V(.20f, -.42f, .46f), V(-.6f, -.6f, .8f), 4, 8, 52, 56),
        Shooter = Stands(V(.92f, -.28f, .12f), V(.58f, -.62f, .44f), V(-.2f, -1, -.2f), V(.34f, -.50f, .42f), V(-.67f, -.20f, .57f), 5, 8, 40, 30),
        Brewer = Stands(V(0, 1, 0), V(.70f, -.60f, -.08f), V(-.2f, -1, -.3f), V(.42f, -.36f, .66f), V(-.5f, -.8f, .7f), 6, 12, 36, 26);
    // He sets the crossbow on the floor, bends over it, hauls the string up, lays the bolt in: the shield on his back towards the heroes.
    static readonly Pose[] Loads =
    {
        Hands(Feet(-.04f, .66f, 18, 96, 44, 104), V(.25f, -.96f, .10f), V(.30f, -.90f, .30f), V(-.2f, -.4f, 1), V(.14f, -.62f, .40f), V(-.8f, -.2f, .6f)),
        Hands(Feet(-.06f, .74f, 8, 96, 16, 104), V(.25f, -.96f, .10f), V(.20f, -.46f, .44f), V(-.4f, .3f, 1), V(.14f, -.66f, .40f), V(-.8f, -.2f, .6f)),
        Hands(Feet(-.04f, .72f, 10, 84, 24, 88), V(.78f, -.55f, .25f), V(.52f, -.52f, .42f), V(-.2f, -.6f, 1), V(.22f, -.50f, .44f), V(-.8f, -.2f, .6f)),
    };

    Pose Stands_(bool low)
    {
        if (Reloading) { float done = 1 - reload / Reloads; return Armed(Loads[done < .30f ? 0 : done < .68f ? 1 : 2]); }
        var p = kind switch { "goldbow" or "silverbow" => Archer, "crossbow" => Shooter, "alchemist" => Brewer, _ => Pikeman }; return Armed(low ? p.low : p.up);
    }

    // ---- shots: drawn back, there at the moment it leaves the hand, and what follows (wide)
    static readonly global::Blow
        // High over the line in front. The bow stands across the way of the arrow, its upper end towards the viewer: the string passes in front of the helmet.
        Arrow_ = new() { part = global::Blow.Part.RearHand, coil = Hands(Feet(-.04f, .84f, 2, 70, -6, 72), V(-.40f, .88f, .24f), V(.76f, .42f, -.06f), V(-.1f, -1, -.2f), V(.52f, .10f, .16f), V(-.4f, .1f, 1)), hit = Hands(Feet(-.10f, .82f, -2, 72, -14, 84), V(-.40f, .87f, .28f), V(.84f, .50f, -.06f), V(-.1f, -1, -.2f), V(.12f, .02f, .46f), V(-1, .05f, .5f)), wide = Hands(Feet(-.06f, .84f, 0, 70, -8, 84), V(-.28f, .93f, .20f), V(.88f, .44f, -.06f), V(-.1f, -1, -.2f), V(-.46f, .10f, .40f), V(-1, .3f, .4f)) },
        Bolt_ = new() { part = global::Blow.Part.RearHand, coil = Aiming(0, 1, 0, 0), hit = Aiming(-.02f, 1, .01f, 0), wide = Aiming(-.09f, .90f, .42f, -.10f) },
        Flask_ = new() { part = global::Blow.Part.RearHand, coil = Hands(Feet(-.16f, .82f, -4, 70, -14, 92), V(-.40f, .92f, 0), V(.82f, .10f, -.10f), V(-.1f, -1, -.4f), V(-.42f, .62f, .24f), V(-.8f, .4f, .6f)), hit = Hands(Feet(.14f, .78f, 10, 40, 18, 12), V(.55f, .83f, 0), V(-.10f, -.50f, -.30f), V(-1, -.1f, -.6f), V(.66f, .60f, .02f), V(.2f, -.2f, 1)), wide = Hands(Feet(.18f, .74f, 16, 36, 32, 2), V(1, .1f, 0), V(-.24f, -.46f, -.34f), V(-1, .1f, -.6f), V(.80f, -.30f, -.12f), V(0, -.4f, 1)) },
        // He bows over the lamp, then lifts it over everybody.
        Lamp_ = Lifts(),
        Spark_ = new() { part = global::Blow.Part.RearHand, coil = Hands(Feet(-.12f, .84f, 0, 60, -6, 72), V(-.30f, .95f, .05f), V(.60f, -.10f, -.06f), V(-.1f, -1, -.4f), V(-.06f, -.10f, .46f), V(-1, -.2f, .6f)), hit = Hands(Feet(.12f, .78f, 8, 44, 14, 22), V(.84f, .54f, 0), V(-.16f, -.50f, -.30f), V(-1, -.1f, -.6f), V(.80f, .02f, .10f), V(0, -.6f, .8f)) };
    static Pose Aiming(float back, float ahead, float up, float hand) => Hands(Feet(back, .76f, 8, 46, 12, 40, .44f, -.46f), V(ahead, up, 0), V(.72f + hand, -.16f, .26f), V(-.1f, -1, -.1f), V(.34f + hand, -.10f - hand * .4f, .28f), V(-.7f, -.3f, .8f));
    static global::Blow Lifts()
    {
        var low = Hands(Feet(-.02f, .76f, 12, 50, 30, 44), V(.50f, .86f, .08f), V(.44f, -.50f, .16f), V(-.1f, -1, -.4f), V(.36f, -.46f, .34f), V(-.4f, -.8f, .8f)); var mid = Hands(Feet(0, .86f, 4, 50, 4, 44), V(.16f, .98f, .04f), V(.44f, .10f, .16f), V(.1f, -1, -.5f), V(.34f, .14f, .26f), V(-.2f, -.8f, .9f));
        return new() { part = global::Blow.Part.RearHand, coil = low, back = low, way = mid, hit = Hands(Feet(.02f, .95f, -4, 48, -14, 40, .30f, -.30f), V(.06f, 1, .02f), V(.40f, .62f, .10f), V(.2f, -.8f, -.7f), V(.34f, .74f, .18f), V(0, -.7f, .9f)) };
    }

    /// <summary>Up close they only push, all but the mage, who has a staff.</summary>
    global::Blow Shot_(in Strike s) => s.art == Art.Wave ? shown switch { Deed.Arrow => Arrow_, Deed.Bolt => Bolt_, Deed.Flask => Flask_, Deed.Lamp or Deed.Sun => Lamp_, Deed.Spark => Spark_, _ => null } : Pole_ ? null : Bash;

    /// <summary>Where the shot is seen to leave.</summary>
    Vector3 Muzzle_ => poser?.Pole is { Gone: false } p ? kind == "alchemist" ? p.Grip + p.Way * .13f : p.Grip : Drawn + Vector3.up * .9f;
    /// <summary>The string is drawn: how far, 0 to 1.</summary>
    public bool Draws_ => deed == Deed.Arrow;

    /// <summary>The lamp of the golden mage throws its light on everybody round him, more while he lifts it: then a pool of light grows on the floor as far as it will heal, so that it can be seen in time to stop him.</summary>
    void Shines_()
    {
        if (kind != "goldmage" || !Alive || poser?.Pole is not { Gone: false } p) return; if (glow < 0) glow = Glows.New(1); bright = Mathf.MoveTowards(bright, deed == Deed.Lamp ? 1 : 0, Time.deltaTime * 1.4f);
        var at = p.Point - p.Way * .16f; Glows.Put(glow, at, .60f + 1.4f * bright, new Color(1, .74f, .36f), .40f + .75f * bright); Pyre.Glow(at, .55f + 1.1f * bright, .22f + .45f * bright, -.1f);
        if (bright > 0) { float wide = 2 * LampWide * Mathf.SmoothStep(.25f, 1, bright); Pyre.Floor(Flat(transform.position), wide, wide, .42f * bright); }
    }
    int glow = -1; float bright;

    /// <summary>The flask has left his hand, and after a while he has taken the next from his strap.</summary>
    void Refills_()
    {
        if (kind != "alchemist" || poser?.Pole is not { Gone: false } pole) return; if (!flask) flask = pole.Hand.Find(Dropped.Bone); empty -= Time.deltaTime; if (flask) flask.localScale = Vector3.one * Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.25f, 0, empty));
    }
}
