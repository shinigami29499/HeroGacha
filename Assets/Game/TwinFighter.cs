using UnityEngine;

/// <summary>Where the own moves of Eva and Mor (EvamorMoves.cs) come into the fight, those of the angel too. All of it only while their bodies carry their weapons (SpiritHand.cs): on a borrowed body they move like everybody.</summary>
public partial class Hero
{
    /// <summary>Her own body, with blades or with the bow. The key poses keep the names of the bodies they were drawn on: in EvamorMoves the poses of Eva are those by hand (now Mor's), the poses of Mor those with the bow (now Eva's).</summary>
    public bool Armed => Frame.Spirit != null; bool Elder => half == Half.Eva;
    /// <summary>She is the angel now: in her true form, or for the one blow her sister calls her for. Afar: with the bow.</summary>
    bool Angelic => Elder && (Form >= Form.Spear || Borrowed); bool Afar => Form == Form.Bow;
    /// <summary>The body of the wolf is there and drawn instead of hers.</summary>
    public bool Beastly => shapes != null && shapes.Beast; FormBody shapes;
    /// <summary>The weapons are there: while she fights. They come apart when she lies, has fallen or has won, and outside a fight the hands are free. The angel keeps hers after the last enemy.</summary>
    public bool Wields => Alive && !Lying && (current is not ("win" or "rest") || Angelic && current == "win") && (Arena.Fighting || Playground.On);

    /// <summary>For how long after the shot the look of the arrow that marks stays, seconds.</summary>
    const float MarkShown = .5f; bool Did(string act, float seconds) => Act == act && Time.time - ActedAt < seconds;
    Blow Struck_(in Strike s) { Frame.Spirit.Struck = Time.frameCount; return Angelic ? EvamorMoves.Angel(s, Afar) : Cutter ? EvamorMoves.Eva(s) : EvamorMoves.Mor(s, Form == Form.Sister && (arrows >= MarkEvery || Did("marked", MarkShown))); }
    /// <summary>How she stands; who fights by hand crosses her blades, or the angel goes behind her shield, when somebody is at her or aims at her (Stance.cs).</summary>
    Pose Stands_(bool low) => Cutter ? Crossed_(low ? EvamorMoves.EvaSinks : EvamorMoves.EvaStands) : Between(low ? EvamorMoves.MorSinks : EvamorMoves.MorStands, low ? EvamorMoves.AngelSinks : EvamorMoves.AngelStands, low ? EvamorMoves.AngelRests : EvamorMoves.AngelWaits, true);
    /// <summary>With the blades before her, as far as she needs them.</summary>
    Pose Crossed_(Pose p) => base.Guarded > 0 ? Pose.Mix(p, EvamorMoves.EvaBlocks, Mathf.SmoothStep(0, 1, base.Guarded)) : p;
    /// <summary>What she does as Eva, as the angel with the spear and as the angel with the bow. She goes from one to the other in a moment, or a body that is only lent would jump back. guards: with the shield before her, if she needs it.</summary>
    Pose Between(Pose eva, Pose spear, Pose far, bool guards)
    {
        if (changedAt != Time.frameCount) { changedAt = Time.frameCount; float by = Time.deltaTime / Changes; angel = Mathf.MoveTowards(angel, Angelic ? 1 : 0, by); archer = Mathf.MoveTowards(archer, Afar ? 1 : 0, by); }
        float a = Mathf.SmoothStep(0, 1, angel), b = Mathf.SmoothStep(0, 1, archer); var p = a <= 0 ? eva : a >= 1 ? spear : Pose.Mix(eva, spear, a);
        if (guards && Angelic && base.Guarded > 0) p = Pose.Mix(p, EvamorMoves.AngelBlocks, Mathf.SmoothStep(0, 1, base.Guarded)); return b <= 0 ? p : b >= 1 ? far : Pose.Mix(p, far, b);
    }
    const float Changes = .22f; float angel, archer; int changedAt = -1;          // seconds from one way of standing to the other; how far she is on it
    /// <summary>How she guards herself with what she has in her hands.</summary>
    Pose Guards_ => Cutter ? EvamorMoves.EvaBlocks : Afar ? EvamorMoves.AngelShuns : Angelic ? EvamorMoves.AngelBlocks : EvamorMoves.MorBlocks;
    /// <summary>The common shield of a knight is an arm in front; hers are blades of light or a shield of light, and Severine holds her katana before her.</summary>
    protected override float Guarded => Armed || Slices ? 0 : base.Guarded;
    Pose Carries_(Pose run)
    {
        var p = Angelic || angel > 0 ? Between(EvamorMoves.Carried(run, false), EvamorMoves.Bears(run, false), EvamorMoves.Bears(run, true), false) : EvamorMoves.Carried(run, Cutter); if ((Cutter || Angelic && !Afar) && base.Guarded > 0) p = p.Armed(Pose.Mix(p, Guards_, Mathf.SmoothStep(0, 1, base.Guarded)));
        return Signing(p) ?? p;
    }
    /// <summary>In a dash of her own (Hop_): the angel behind her shield; after a parry she first throws the weapon of the enemy aside.</summary>
    Pose Hopped_ => Cutter && Act == "parry" && hop < Throws ? Pose.Mix(Posed, EvamorMoves.Parries.hit, Mathf.SmoothStep(0, 1, hop / (Throws * .7f))) : Pose.Mix(Posed, Angelic && !Afar ? EvamorMoves.AngelDarts : Cutter ? EvamorMoves.EvaDarts : EvamorMoves.MorDarts, Mathf.SmoothStep(0, 1, hop / .08f)); const float Throws = .09f;

    /// <summary>Where her feet go back to between the blows: with the bow she stands narrower than the others, the angel too.</summary>
    protected override Pose Feet => Conjures ? NashiraMoves.Stance : !Armed ? base.Feet : Cutter ? EvamorMoves.EvaStands : Between(EvamorMoves.MorStands, EvamorMoves.AngelStands, EvamorMoves.AngelWaits, false);
    Pose Won_ => Cutter ? EvamorMoves.EvaWon : Afar ? EvamorMoves.AngelWaits : Angelic ? EvamorMoves.AngelWon : EvamorMoves.MorWon;

    protected override bool Skirted => Armed;

    // ---- the angel in the air

    const float High = 6.5f, Behind__ = 2.4f, Leaves = .24f;          // metres: how high she rises, how far behind the place she comes down from; so much of the way up she only bends her knees
    const float Floats = .11f, Breathes = .018f; float floats; int floatedAt = -1; bool legless;          // metres a body without legs hangs over the floor, and how far she goes up and down there
    Vector3 Floats_
    {
        get
        {
            if (!legless && !(legless = GetComponent<Animator>().GetBoneTransform(HumanBodyBones.Hips).Find("Spirit_0") != null)) return Vector3.zero;
            if (floatedAt != Time.frameCount) { floatedAt = Time.frameCount; floats = Mathf.MoveTowards(floats, Alive && !Lying && !Beastly && !Angelic ? 1 : 0, Time.deltaTime * 2.5f); }
            return Vector3.up * (Mathf.SmoothStep(0, 1, floats) * (Floats + Breathes * Mathf.Sin(Time.time * 1.9f)));
        }
    }
    /// <summary>The angel rises out of the picture and comes down on the place (Descends_, HeroForms.cs); a body without legs floats.</summary>
    protected override Vector3 Raised_
    {
        get
        {
            if (!Armed || !Angelic || !Alive || Act is not ("leap" or "slam")) return Floats_; float t = Time.time - ActedAt;
            if (Act == "leap") return t > ActFor + .1f ? Vector3.zero : Vector3.up * (High * Mathf.Pow(Mathf.InverseLerp(Leaves, 1, t / ActFor), 1.4f)); float left = 1 - Mathf.Clamp01(t / ActFor); return (Vector3.up * High - Aim * Behind__) * left;
        }
    }
    bool Rises_ => Angelic && Act == "leap" && Time.time - ActedAt < ActFor + .1f;

    // ---- calls

    /// <summary>So long a call lasts, seconds; and so much later her next blow comes, or nobody would see it.</summary>
    public const float SignTime = .62f, SignHolds = .42f; Blow sign; float signed = -9, signFor = SignTime; bool full;
    /// <summary>She calls something that is no blow: only a look, what it does goes on without it. whole: the legs too, if she stands.</summary>
    void Sign(Blow call, float seconds = SignTime, bool whole = false) { if (!Armed || !Alive || move != null) return; sign = call; signed = Time.time; signFor = seconds; full = whole; next = Mathf.Max(next, seconds - SignTime + SignHolds); }
    /// <summary>The call over what she does; null: none now.</summary>
    Pose Signing(Pose under, bool stands = false)
    {
        float t = (Time.time - signed) / signFor; if (sign == null || t >= 1) return null; static float S(float a, float b, float x) => Mathf.SmoothStep(0, 1, Mathf.InverseLerp(a, b, x));
        var arms = t < .24f ? Pose.Mix(under, sign.coil, S(0, .24f, t)) : t < .76f ? Pose.Mix(sign.coil, sign.hit, S(.24f, .44f, t)) : Pose.Mix(sign.hit, under, S(.76f, 1, t)); if (full && stands) return arms; var p = under.Armed(arms); p.chest = arms.chest; p.twist = arms.twist; return p;
    }
    Pose Signs_ => Rises_ ? (Time.time - ActedAt) / ActFor < Leaves ? EvamorMoves.AngelDips : EvamorMoves.AngelSoars : Signing(Stands_(false), true);
    /// <summary>How fast she gets into what Signs_ says.</summary>
    protected override float StillSpeed => Rises_ ? 26 : sign != null && Time.time - signed < signFor ? 40 : base.StillSpeed;
}
