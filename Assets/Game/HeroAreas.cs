using UnityEngine;

/// <summary>Which skills of the heroes have a marker on the ground, and with which drawing (Areas.cs). Every reach is the constant of the rule. The marker only follows what the skill does: Chart looks at it every picture, so a skill that is broken off takes its marker with it.</summary>
public partial class Hero
{
    int blow_, shelter_; float shelterHad; bool fan;          // the markers of the strike that is wound up and of Sanctuary, 0: none; shelterHad: what was left of the shelter in the last picture; fan: the marker turns with her

    /// <summary>Whose colours and shapes the markers of this hero take. The sisters have the colour they have at this moment: Mor white and Eva black, but Eva's angel is light and Mor's wolf dark.</summary>
    Areas.Theme Theme_ => half != Half.None ? Darkly ? Areas.Theme.Dark : Areas.Theme.Light : job switch { Job.Healer => Areas.Theme.Herb, Job.Assassin => Areas.Theme.Water, Job.Frost => Areas.Theme.Ice, Job.Knight => Areas.Theme.Ink, Job.Guard => Areas.Theme.Steel, Job.Captain => Areas.Theme.Steel, Job.Priest => Areas.Theme.Light, Job.Wanderer => Areas.Theme.Gourd, Job.Supporter => Areas.Theme.Light, _ => Areas.Theme.Fire };
    /// <summary>Every marker of a skill goes through this.</summary>
    int Own_(int mark) => Areas.Dress(mark, Theme_);

    /// <summary>Every picture, for every hero, also for the fallen.</summary>
    void Chart()
    {
        // Dragon Flame and Dragon Wall: from the beginning the circle where the slam will come down, until the impact.
        bool slams = Striking && strike.art == Art.Slam;
        if (slams)
        {
            var at = Centre; if (blow_ == 0) { fan = false; blow_ = Own_(Areas.Show(Areas.Kind.Attack, Areas.Sign.Fire, at, leap ? CycloneWide : SlamWide, 0, Areas.Add.Dragons)); if (leap) Areas.Core(blow_, CoreWide); }
        }
        if (blow_ != 0)
        {
            if (Striking) Areas.Grow(blow_, Mathf.Min(raised / strike.windup, .999f));
            else { if (Alive && move != null && landed) Areas.Hit(blow_); else Areas.Drop(blow_); blow_ = 0; }
        }
        // Sanctuary: as long as the petals stand, as wide as they push enemies off.
        if (haven > Mathf.Max(0, shelterHad)) { Areas.Drop(shelter_); shelter_ = Own_(Areas.Last(Areas.Kind.Help, Areas.Sign.None, transform.position, Celeste.SanctuaryTouch, haven, Areas.Add.Petals)); }
        if (shelter_ != 0) { if (!Sheltered) { Areas.Drop(shelter_); shelter_ = 0; } } shelterHad = haven;
    }

    Vector3 Centre => leap ? Eye : Flat(transform.position + Aim * .5f);          // of the slam
    /// <summary>Every picture, after everybody has moved (Areas calls it): the markers that go with this hero lie where the hero stands now. Also in the picture in which the blow lands.</summary>
    public void Follow()
    {
        if (blow_ != 0 && Alive && move != null) { if (fan) Areas.Move(blow_, transform.position, Aim); else if (Striking || !leap) Areas.Move(blow_, Centre); }
        if (shelter_ != 0 && Sheltered) Areas.Move(shelter_, transform.position);
    }

    /// <summary>To be called right after the punch of the counter has begun: the fan in front of her. half: half of its angle, degrees. So quick that only the edge is drawn.</summary>
    void Ahead(float reach, float half)
    {
        if (!Striking) return; Areas.Drop(blow_); fan = true; blow_ = Own_(Areas.Fan(Areas.Kind.Attack, Areas.Sign.Fire, transform.position, Aim, reach, half * 2, 0, Areas.Add.Tongues)); if (strike.windup < Areas.Quick) Areas.Thin(blow_);
    }

    /// <summary>To be called when Unbroken Vow stops a blow: a short edge as wide as it throws the enemies off.</summary>
    void Vowed_() => Own_(Areas.Show(Areas.Kind.Help, Areas.Sign.None, transform.position, Celeste.VowWide, .2f, Areas.Add.Petals));
}
