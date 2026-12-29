using UnityEngine;

/// <summary>The string of the golden archer's bow and the arrow on it (SoldiersAfar.cs): the model has none, because it follows the hand that draws it. Straight between the tips while he carries the bow, bent to his hand while he draws, and it still trembles after the shot. It also lies on the floor with a bow that was dropped. Looks only.</summary>
[DefaultExecutionOrder(419)]
public class BowString : MonoBehaviour
{
    static readonly Vector3 Upper = new(-.064f, 0, .686f), Lower = new(-.064f, 0, -.686f);          // the tips from the bone of the right hand, arms spread, in the axes of the body (Model lead, 7f5b2c3b)
    const float Thick = .007f, Trembles = .30f;          // metres; seconds
    Foe foe; Transform held, draws, arm; float pull, since = 9;

    void LateUpdate()
    {
        if (!foe) foe = GetComponent<Foe>(); if (foe.Frame?.Pole is not { } pole) return; if (!draws) { draws = foe.Frame.Limb(HumanBodyBones.LeftHand); arm = foe.Frame.Limb(HumanBodyBones.LeftLowerArm); } if (!held) held = pole.Hand.Find(Dropped.Bone); var on = held ? held : pole.Hand; float size = on == held ? held.localScale.x : 1; if (size < .05f) return;
        Vector3 up = pole.From(on, Upper * size), low = pole.From(on, Lower * size), rest = (up + low) * .5f, nock = rest; bool taut = foe.Alive && !pole.Gone && foe.Draws_;
        if (taut) { since = 0; pull = Mathf.MoveTowards(pull, 1, Time.deltaTime * 7); }
        else { if (pull > 0) pull = 0; since += Time.deltaTime; if (since < Trembles) nock += (rest - pole.Grip).normalized * (.05f * (1 - since / Trembles) * Mathf.Cos(since * 95)); }
        if (taut)
        {
            var hand = draws.position + (draws.position - arm.position).normalized * (.05f * transform.lossyScale.y); nock = Vector3.Lerp(rest, hand, Mathf.SmoothStep(0, 1, pull)); var way = pole.Grip - nock;
            if (way.sqrMagnitude > .01f) { way.Normalize(); Fx.Missile(Fx.Shaft.Arrow, nock + way * .39f, way); }
        }
        Fx.Cord(up, nock, Thick); Fx.Cord(nock, low, Thick);
    }
}
