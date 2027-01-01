using System;
using UnityEngine;

/// <summary>Everything that sounds: which recording belongs to it, how loud it is against the others, how often it may come and what it gives way to. What each one should feel like: Design/sound.md. The recordings lie in Assets/Sounds/Resources/Sounds as &lt;name&gt;-1, &lt;name&gt;-2 and so on.</summary>
public enum Cue
{
    LinPunch, LinKick, LinCounter, LinLeap, LinSlam, DomeRise, DomeHit, DomeBurst,
    CelestiaShot, CelestiaHit, CelestiaHeal, CelestiaSanctuary, CelestiaCall, CelestiaReturn,
    LielleBlade, LielleDash, LiellePierce, LielleGone, LielleFall,
    Critical, Block, Evade, HeroFalls,
    FoeHit, FoeShot, FoeShotHit, GiantHit, FoeFalls, GiantFalls,
    CrushRise, CrushStopped, CrushLands,
    Victory, Defeat, Press, Reward, LevelUp, Joined,
    DrawWait, DrawGather, DrawCommon, DrawRare, DrawGreat, DrawCard,
    Tap, Tick, PageOpen, PageBack, HeroLift, HeroSet, NoPlace,
    EvaBlade, EvaDash, EvaParry, EvaWeak, EvaDoom, MorShot, MorHit, MorMark, MorAway, MorVolley, MorVeil, MorDark,
    WolfForm, WolfBite, WolfMaul, WolfSmoke, WolfRend, WolfHowl,
    AngelLeap, AngelSlam, AngelSpear, AngelBash, AngelCone, AngelSwap, AngelShot, AngelHit, AngelBeam, AngelRain, AngelHeaven, AngelFall,
    Opening, Embark, Wave, Boss, Danger, LastFoe, RoundWon,
    SevBlade, SevParry, SevCut, SevStance, SevSheathe, SevSever,
    IsvAxe, IsvShards, IsvHaul, IsvHauled, IsvRing, IsvTurn, IsvCrash,
    NashStar, NashCall, NashDark, NashDraws, NashBurst, NashNight, NashStarburst, NashDawn,
    SteelHit, SteelBlock, SteelFalls, SteelSign,
    RnhBlade, RnhStand, RnhWall, SuyBlade, SuyDraw, SuyCross
}

public static class Cues
{
    /// <summary>The switch for the ten sounds the owner has not heard yet (Design/sounds-list.md, "New in 1.26"). Off: these moments are silent. true: they sound like the others.</summary>
    public static bool TenNew = true;
    public static bool Silent(Cue cue) => !TenNew && cue is (Cue.LielleBlade or Cue.LielleDash or Cue.LiellePierce or Cue.LielleGone or Cue.LielleFall or Cue.GiantFalls or Cue.Defeat or Cue.Reward or Cue.LevelUp or Cue.Joined);

    /// <summary>variants: how many recordings are wanted; level: decibels against the loudest, 0; gap: seconds until the same one may come again; rank: 0 gives way first, 3 last; spread: how far the height may differ from one time to the next.</summary>
    public readonly struct Row { public readonly Cue cue; public readonly int variants, rank; public readonly float level, gap, spread, longest; public Row(Cue cue, int variants, float level, float gap, int rank, float spread, float longest) { this.cue = cue; this.variants = variants; this.level = level; this.gap = gap; this.rank = rank; this.spread = spread; this.longest = longest; } }

    //                                      recordings, level, gap, rank, spread, seconds at most
    public static readonly Row[] All =
    {
        new(Cue.LinPunch, 5, -9, .08f, 0, .05f, .35f), new(Cue.LinKick, 4, -7, .10f, 1, .05f, .45f), new(Cue.LinCounter, 3, -5, .20f, 2, .04f, .70f), new(Cue.LinLeap, 1, -5, .50f, 3, 0, 1.3f), new(Cue.LinSlam, 2, -1, .30f, 3, 0, 1.6f),
        new(Cue.DomeRise, 2, -7, .30f, 2, .03f, .70f), new(Cue.DomeHit, 4, -10, .10f, 1, .05f, .30f), new(Cue.DomeBurst, 2, -3, .30f, 3, .03f, 1.2f),
        new(Cue.CelestiaShot, 4, -15, .15f, 0, .04f, .35f), new(Cue.CelestiaHit, 4, -13, .10f, 0, .04f, .40f), new(Cue.CelestiaHeal, 3, -13, 1.0f, 2, .02f, 1.6f), new(Cue.CelestiaSanctuary, 2, -6, .30f, 3, 0, 1.4f), new(Cue.CelestiaCall, 1, -5, .50f, 3, 0, 1.6f), new(Cue.CelestiaReturn, 1, -4, .50f, 3, 0, 2.2f),
        new(Cue.LielleBlade, 5, -10, .08f, 0, .05f, .30f), new(Cue.LielleDash, 2, -9, .20f, 1, .04f, .50f), new(Cue.LiellePierce, 2, -6, .20f, 2, .03f, .70f), new(Cue.LielleGone, 1, -6, .50f, 3, 0, .60f), new(Cue.LielleFall, 2, -2, .30f, 3, 0, 1.4f),
        new(Cue.Critical, 3, -8, .14f, 1, .04f, .40f), new(Cue.Block, 3, -10, .12f, 1, .05f, .35f), new(Cue.Evade, 4, -13, .15f, 0, .06f, .35f), new(Cue.HeroFalls, 1, -5, .50f, 3, 0, 1.2f),
        new(Cue.FoeHit, 5, -12, .10f, 0, .06f, .35f), new(Cue.FoeShot, 3, -14, .20f, 0, .05f, .40f), new(Cue.FoeShotHit, 3, -12, .15f, 0, .05f, .35f), new(Cue.GiantHit, 3, -6, .20f, 2, .04f, .80f), new(Cue.FoeFalls, 4, -9, .15f, 1, .06f, 1.0f), new(Cue.GiantFalls, 1, -3, .50f, 3, 0, 2.0f),
        new(Cue.CrushRise, 1, -5, .50f, 3, 0, 2.6f), new(Cue.CrushStopped, 2, -2, .30f, 3, 0, 1.2f), new(Cue.CrushLands, 2, 0, .30f, 3, 0, 1.6f),
        new(Cue.Victory, 1, -5, 1, 3, 0, 12), new(Cue.Defeat, 1, -7, 1, 3, 0, 11), new(Cue.Press, 3, -11, .05f, 1, .02f, .10f), new(Cue.Reward, 2, -10, .20f, 2, 0, 1.2f), new(Cue.LevelUp, 1, -8, .30f, 2, 0, 1.6f), new(Cue.Joined, 1, -5, .50f, 3, 0, 2.6f),
        new(Cue.DrawWait, 2, -17, 4.5f, 1, 0, 4.0f), new(Cue.DrawGather, 1, -9, .50f, 3, 0, 1.2f), new(Cue.DrawCommon, 2, -10, .20f, 2, .01f, 1.4f), new(Cue.DrawRare, 1, -7, .30f, 2, 0, 2.2f), new(Cue.DrawGreat, 1, -3, .50f, 3, 0, 3.6f), new(Cue.DrawCard, 5, -14, .05f, 1, .01f, .40f),
        new(Cue.Tap, 3, -13, .04f, 1, .03f, .07f), new(Cue.Tick, 4, -15, .03f, 0, .02f, .04f), new(Cue.PageOpen, 2, -15, .10f, 1, .03f, .28f), new(Cue.PageBack, 1, -16, .10f, 1, .03f, .28f), new(Cue.HeroLift, 2, -16, .10f, 1, 0, .30f), new(Cue.HeroSet, 2, -11, .10f, 1, 0, .30f), new(Cue.NoPlace, 1, -13, .15f, 1, .02f, .22f),
        new(Cue.EvaBlade, 5, -10, .08f, 0, .05f, .35f), new(Cue.EvaDash, 3, -13, .15f, 1, .05f, .4f), new(Cue.EvaParry, 2, -6, .2f, 2, .03f, .7f), new(Cue.EvaWeak, 2, -5, .2f, 2, .03f, .7f),
        new(Cue.EvaDoom, 1, -4, .5f, 3, 0, 1.3f), new(Cue.MorShot, 4, -15, .15f, 0, .04f, .35f), new(Cue.MorHit, 4, -12, .1f, 0, .05f, .3f), new(Cue.MorMark, 2, -8, .2f, 2, .02f, .8f),
        new(Cue.MorAway, 2, -13, .3f, 1, .04f, .45f), new(Cue.MorVolley, 3, -6, .2f, 2, .02f, .9f), new(Cue.MorVeil, 1, -8, .5f, 2, 0, 1.8f), new(Cue.MorDark, 1, -5, .5f, 3, 0, 1.4f),
        new(Cue.WolfForm, 1, -2, .5f, 3, 0, 2.8f), new(Cue.WolfBite, 5, -9, .08f, 0, .05f, .35f), new(Cue.WolfMaul, 2, -5, .2f, 2, .03f, .7f), new(Cue.WolfSmoke, 2, -10, .2f, 2, .04f, .6f),
        new(Cue.WolfRend, 4, -7, .07f, 1, .06f, .3f), new(Cue.WolfHowl, 1, -5, .5f, 3, 0, 3), new(Cue.AngelLeap, 1, -5, .5f, 3, 0, 1.4f), new(Cue.AngelSlam, 2, -1, .3f, 3, 0, 1.8f),
        new(Cue.AngelSpear, 4, -10, .08f, 0, .05f, .35f), new(Cue.AngelBash, 2, -6, .2f, 2, .03f, .6f), new(Cue.AngelCone, 2, -8, .2f, 1, .04f, .6f), new(Cue.AngelSwap, 1, -10, .5f, 2, 0, 1),
        new(Cue.AngelShot, 4, -15, .15f, 0, .03f, .35f), new(Cue.AngelHit, 3, -12, .1f, 0, .04f, .4f), new(Cue.AngelBeam, 2, -7, .2f, 2, .02f, .9f), new(Cue.AngelRain, 2, -7, .3f, 2, .02f, 1.3f),
        new(Cue.AngelHeaven, 1, -3, .5f, 3, 0, 3), new(Cue.AngelFall, 2, -4, .3f, 3, 0, 2),
        new(Cue.Opening, 1, -8, 5, 2, 0, 3.2f), new(Cue.Embark, 1, -6, 1, 2, 0, 1.4f), new(Cue.Wave, 2, -9, 1, 2, 0, .8f), new(Cue.Boss, 1, -4, 2, 3, 0, 2.2f),
        new(Cue.Danger, 1, -8, 15, 2, 0, .9f), new(Cue.LastFoe, 1, -9, 3, 2, 0, .8f), new(Cue.RoundWon, 1, -8, 1, 2, 0, 1.2f),
        new(Cue.SevBlade, 3, -10, .08f, 0, .05f, .35f), new(Cue.SevParry, 2, -7, .2f, 2, .03f, .7f), new(Cue.SevCut, 1, -5, .3f, 2, .02f, .8f), new(Cue.SevStance, 1, -8, .5f, 2, 0, 1.4f), new(Cue.SevSheathe, 1, -7, .5f, 3, 0, .7f), new(Cue.SevSever, 1, -2, .5f, 3, 0, 1.6f),
        new(Cue.IsvAxe, 3, -9, .09f, 0, .05f, .4f), new(Cue.IsvShards, 2, -8, .15f, 1, .05f, .6f), new(Cue.IsvHaul, 1, -7, .5f, 2, .02f, .6f), new(Cue.IsvHauled, 1, -9, .5f, 2, .02f, .7f), new(Cue.IsvRing, 1, -6, .5f, 3, 0, .8f), new(Cue.IsvTurn, 2, -7, .2f, 2, .03f, .45f), new(Cue.IsvCrash, 1, -1, .5f, 3, 0, 1.8f),
        new(Cue.NashStar, 3, -10, .12f, 0, .05f, .5f), new(Cue.NashCall, 2, -15, .2f, 0, .04f, .5f), new(Cue.NashDark, 1, -7, .5f, 2, 0, .9f), new(Cue.NashDraws, 1, -9, .5f, 2, 0, 1.6f), new(Cue.NashBurst, 1, -4, .5f, 3, 0, 1.3f), new(Cue.NashNight, 1, -6, .5f, 3, 0, 1.6f), new(Cue.NashStarburst, 3, -6, .1f, 2, .05f, .6f), new(Cue.NashDawn, 1, -5, .5f, 3, 0, 1.6f), 
        new(Cue.SteelHit, 4, -11, .10f, 0, .06f, .35f), new(Cue.SteelBlock, 3, -10, .12f, 1, .05f, .4f), new(Cue.SteelFalls, 3, -9, .15f, 1, .05f, .8f), new(Cue.SteelSign, 1, -13, 1, 1, .02f, .7f),
        new(Cue.RnhBlade, 3, -9, .09f, 0, .05f, .4f), new(Cue.RnhStand, 1, -6, .5f, 2, 0, 1.2f), new(Cue.RnhWall, 1, -2, .5f, 3, 0, 1.6f), new(Cue.SuyBlade, 4, -11, .08f, 0, .05f, .3f), new(Cue.SuyDraw, 1, -7, .5f, 2, 0, 1f), new(Cue.SuyCross, 1, -4, .5f, 3, 0, 1.3f)
    };

    /// <summary>Sounds at once: few, so that each one is heard clearly.</summary>
    public const int Most = 6;
    /// <summary>A small sound that comes again and again gets quieter: 2 dB for each time it has just been heard, 6 dB at most. heat: how often lately, kept from one time to the next; since: seconds since the last one. Returns the loudness, 0..1. What has rank 2 or 3 is always heard in full.</summary>
    public static float Again(int rank, float since, ref float heat)
    {
        heat *= Mathf.Exp(-Mathf.Max(0, since) / .7f); float less = rank > 1 ? 0 : Mathf.Min(3, heat) * 2; heat += 1; return Mathf.Pow(10, -less / 20);
    }
    /// <summary>Tick and Reward that come again within half a second climb a step of the pentatonic each time, an octave at most; after a quiet they begin at the bottom again. since: seconds since the last one; step: kept from one time to the next. Returns the height, 1: as recorded.</summary>
    public static float Climb(Cue cue, float since, ref int step)
    {
        if (cue is not (Cue.Tick or Cue.Reward)) return 1;
        step = since < .5f ? Mathf.Min(step + 1, Steps.Length - 1) : 0; return Mathf.Pow(2, Steps[step] / 12f);
    }
    static readonly int[] Steps = { 0, 2, 4, 7, 9, 12 };

    /// <summary>What the course of the game is just now, as far as it is heard. title: the title is open; fight: the fight is on the screen; began: when the last round began; low: one bit for each living hero whose health is low (Voice.Low).</summary>
    public struct Course
    {
        public bool title, fight, ended, fighting, beaten; public int round, over, coming, left, low; public float began;
        public static Course Now(string page)
        {
            var now = new Course { title = page == "title", fight = page == "", ended = page == "end", fighting = Arena.Fighting, beaten = Hero.Beaten, round = Arena.Round, over = Arena.Over, coming = Arena.Coming, left = Foe.Left, began = Arena.Began };
            for (int i = 0; i < Hero.Team.Count; i++) { var h = Hero.Team[i]; if (h && h.Alive && h.Health < h.maxHealth * Voice.Low) now.low |= 1 << i; }
            return now;
        }
    }
    /// <summary>What has been told of it, kept from one time to the next.</summary>
    public struct Told { public bool opened, ended, fighting, many, last; public int round, low; public float began; }
    /// <summary>The sounds of the game's start and of the pace of a fight that are due now: the title appears (once); a battle is entered (the first round seen, or one begun again); a new round begins, or one with a giant; a hero's health becomes low; only one enemy is left and no more are coming (once a round); a round is won and the fight goes on. Nothing of a fight is heard while it is not on the screen.</summary>
    public static void Pace(in Course now, ref Told was, Action<Cue> play)
    {
        if (now.title && !was.opened) { was.opened = true; play(Cue.Opening); }
        if (now.ended && !was.ended && now.over != 0) play(now.over > 0 ? Cue.Victory : Cue.Defeat);          // the story plays its own (StoryRun)
        was.ended = now.ended;
        if (now.round > 0 && now.began != was.began)
        {
            if (now.fight) play(now.round % Amounts.GiantEvery == 0 ? Cue.Boss : now.round == 1 || now.round <= was.round || was.round == 0 ? Cue.Embark : Cue.Wave);
            was.began = now.began; was.round = now.round; was.many = was.last = false;
        }
        bool on = now.fighting && !now.beaten && now.round > 0 && now.fight;
        // A field that has been built anew has another round number, so it wins nothing.
        if (was.fighting && !now.fighting && !now.beaten && now.over == 0 && now.round > 0 && now.round == was.round && now.fight) play(Cue.RoundWon);
        was.fighting = now.fighting;
        if (!on) { was.low &= now.low; return; }          // healed between the rounds: the next time counts again
        if ((now.low & ~was.low) != 0) play(Cue.Danger); was.low = now.low;
        if (was.last) return;
        if (now.coming + now.left > 1) was.many = true; else if (was.many && now.coming == 0 && now.left == 1) { was.last = true; play(Cue.LastFoe); }
    }

    /// <summary>While one of the great sounds (rank 3) plays, the small ones and the surroundings step back to this loudness, so that it stands out.</summary>
    public const float Under = .6f;

    /// <summary>What a landed blow sounds like. None: whoever struck has made its sound already, or it is silent like burn, poison and bleed.</summary>
    public static Cue? Of(Fighter who, Fighter by, in Fighter.Strike s)
    {
        if (by == who || s.damage <= 0 || s.kind is Texts.Kind.Burn or Texts.Kind.Bleed) return null;
        if (by is Follower) return s.shot ? Cue.FoeShotHit : Cue.SteelHit;          // the golden soldiers of a captain
        if (by is Foe foe) return s.art == Fighter.Art.Crush ? null : s.shot ? Cue.FoeShotHit : foe.Heavyset ? Cue.GiantHit : foe.Soldier ? Cue.SteelHit : Cue.FoeHit;
        if (by is not Hero hero || s.name is "dragon" or "dome blast" or "giant fist") return null; if (s.name == "star sent back") return Cue.FoeShotHit;
        if (hero.half != Hero.Half.None) return Sister(hero, s);
        return hero.job switch
        {
            Job.Warrior => s.pose is "linkick" or "linlow" or "linside" or "linknee" ? Cue.LinKick : Cue.LinPunch,
            Job.Healer or Job.Priest => Cue.CelestiaHit,
            Job.Assassin => s.great ? Cue.LielleFall : s.single ? Cue.LiellePierce : Cue.LielleBlade,
            Job.Knight => s.name == "sever" ? null : s.basic && s.far == Hero.DrawnFar ? Cue.SevCut : Cue.SevBlade,
            Job.Frost => s.name is "ice shards" or "frost ring" ? null : Cue.IsvAxe,
            Job.Guard => Cue.RnhBlade,
            Job.Wanderer => Cue.SuyBlade,
            _ => null          // Solenne's stars sound by themselves (Moves)
        };
    }
    /// <summary>What a landed blow of Evamor sounds like. None: its move sounds by itself when it lands (Moves), also when it meets nobody.</summary>
    static Cue? Sister(Hero hero, in Fighter.Strike s)
    {
        if (s.name is "moonless night" or "descent" or "falling star" or "call her down" || s.pose == "cone") return null; if (s.name is "rain of light" or "arrow of light") return Cue.AngelHit; if (s.name == "black veil") return Cue.MorHit;
        if (s.pose is "behind" or "maul") return s.pose == "maul" ? Cue.WolfMaul : Cue.EvaWeak;
        return hero.Form switch { Form.Wolf => Cue.WolfBite, Form.Spear => Cue.AngelSpear, Form.Bow => Cue.AngelHit, _ => hero.Cutter ? Cue.EvaBlade : Cue.MorHit };
    }
    /// <summary>What a move of a hero sounds like and how many seconds after its beginning. hero: the class of who acts, none: one of Evamor's forms (Design/EVAMOR.md, "Names of the moves"), whatever class that form is.
    /// lands: seconds until the blow falls or the dash arrives. False: it has no sound of its own, only its blow has one.</summary>
    public static bool Moves(Job? hero, string move, float lands, Action<Cue, float> play)
    {
        void At(Cue cue, float when = 0) => play(cue, Mathf.Max(0, when));
        if (hero == Job.Knight)          // Amarante (HeroBlade.cs)
        {
            switch (move) { case "parry": At(Cue.SevParry); break; case "stance": At(Cue.SevStance); break; case "sheathe": At(Cue.SevSheathe); break; case "sever": At(Cue.SevSever); break; default: return false; }
            return true;
        }
        if (hero == Job.Frost)          // Isveig (HeroFrost.cs)
        {
            switch (move) { case "shards": At(Cue.IsvShards, lands); break; case "haul": At(Cue.IsvHaul); break; case "hauled": At(Cue.IsvHauled); break; case "ring": At(Cue.IsvRing); break; case "turn": At(Cue.IsvTurn); break; case "crash": At(Cue.IsvCrash, lands); break; default: return false; }
            return true;
        }
        if (hero == Job.Mage)          // Solenne (HeroNight.cs)
        {
            switch (move) { case "point" or "sweep": At(Cue.NashCall); break; case "star": At(Cue.NashStar); break; case "dark": At(Cue.NashDark); break; case "draws": At(Cue.NashDraws); break; case "bursts": At(Cue.NashBurst); break; case "burst": At(Cue.NashStarburst); break; case "dawn": At(Cue.NashDawn); break; default: return false; }
            return true;
        }
        if (hero == Job.Guard)          // Reinhart (HeroOath.cs)
        {
            switch (move) { case "stand": At(Cue.RnhStand, lands); break; case "wall": At(Cue.RnhWall, lands); break; default: return false; }
            return true;
        }
        if (hero == Job.Wanderer)          // Suyin (HeroGourd.cs)
        {
            switch (move) { case "draw": At(Cue.SuyDraw, lands - .25f); break; case "cross": At(Cue.SuyCross, lands); break; default: return false; }          // the gourd is heard before the sweep
            return true;
        }
        if (hero != null) return false;
        switch (move)
        {
            case "dash": At(Cue.EvaDash); break; case "parry": At(Cue.EvaParry); break; case "doom": At(Cue.EvaDoom, lands - .34f); break;          // its iron shuts .34 s after it begins
            case "marked": At(Cue.MorMark); break; case "away": At(Cue.MorAway); break; case "dark": At(Cue.MorDark, lands - .75f); break;          // drawn for .35 s, then the arrow flies for .4 s
            case "volley1": At(Cue.MorVolley, lands - .35f); At(Cue.MorVeil, lands); break; case "volley2" or "volley3": At(Cue.MorVolley, lands - .35f); break;          // the arrows fly for .35 s
            case "leap": At(Cue.AngelLeap); break; case "slam": At(Cue.AngelSlam, lands); break; case "bash": At(Cue.AngelBash, lands); break; case "cone": At(Cue.AngelCone, lands - .12f); break;          // the swing comes before the cut
            case "swap": At(Cue.AngelSwap); break; case "rain": At(Cue.AngelRain); break; case "beam": At(Cue.AngelBeam); break; case "heaven": At(Cue.AngelHeaven); break; case "spear": At(Cue.AngelFall, lands); break;
            case "smoke": At(Cue.WolfSmoke); break; case "rend": At(Cue.WolfRend, lands); break; case "howl": At(Cue.WolfHowl); break;
            case "rally": At(Cue.AngelLeap); break; case "shelter": At(Cue.AngelSwap, lands); break; case "taunt": At(Cue.AngelBash); break;          // the skill of the spear: she runs, the barrier opens, she calls the enemies
            default: return false;
        }
        return true;
    }
    /// <summary>What a change of form sounds like. The angel's own begins with a leap, which has its sound.</summary>
    public static Cue? Forms(Form old, Form now) => now == Form.Wolf ? Cue.WolfForm : now == Form.Sister && old > Form.Sister ? old == Form.Wolf ? Cue.WolfSmoke : Cue.AngelSwap : null;
    /// <summary>What a hero's ultimate begins with. Amarante's and Isveig's begin with a move of their own (Moves).</summary>
    public static Cue? Ultimate(Job job) => job switch { Job.Warrior => Cue.LinLeap, Job.Healer or Job.Priest => Cue.CelestiaCall, Job.Assassin => Cue.LielleGone, Job.Mage => Cue.NashNight, _ => null };

    /// <summary>The loudest point that may leave the game, 0..1: 1 dB below the top.</summary>
    public const float Limit = .89f;
    /// <summary>Keeps the sum of all sounds below Limit. What is quieter stays as it is; a louder moment is turned down at once and comes back softly, so nothing is cut off. held: the loudest point just now, kept from one call to the next; rate: samples a second of data.</summary>
    public static void Hold(float[] data, int channels, int rate, ref float held)
    {
        float back = Mathf.Exp(-1 / (.12f * rate));
        for (int i = 0; i + channels <= data.Length; i += channels)
        {
            float loud = 0; for (int c = 0; c < channels; c++) loud = Mathf.Max(loud, Mathf.Abs(data[i + c]));
            held = Mathf.Max(loud, held * back); if (held <= Limit) continue; float less = Limit / held; for (int c = 0; c < channels; c++) data[i + c] *= less;
        }
    }
}

/// <summary>The surroundings: which soft loops play where and how loud. The loops are made by Tools/surroundings.py; Surroundings.cs plays them.</summary>
public static class Beds
{
    public enum Place { Home, Talk, Fight }
    public static readonly string[] Names = { "Wind", "Birds", "Night", "Rain", "Storm", "Snow", "Brazier", "Court", "Lantern" };
    //                                   wind, birds, night, rain, storm, snow, brazier, court, lantern
    static readonly float[][] weathers =
    {
        new[] { .7f, .9f, 0, 0, 0, 0, .8f, 0, 0 },          // evening
        new[] { .25f, 0, 0, .8f, 0, 0, .4f, 0, 0 },         // rain
        new[] { .3f, 0, 0, 0, .9f, 0, .3f, 0, 0 },          // thunder
        new[] { 0, 0, 0, 0, 0, 1f, .8f, 0, 0 },             // snow
        new[] { .25f, 0, 1f, 0, 0, 0, 1f, 0, 0 },           // night
    };
    static readonly float[] home = { 0, 0, 0, 0, 0, 0, 0, 1f, 0 }, talk = { 0, 0, 0, 0, 0, 0, .5f, 0, 1f };
    /// <summary>0 to 1 for each loop in Names. weather: as in Weather.Names.</summary>
    public static float[] Mix(Place place, int weather) => place == Place.Home ? home : place == Place.Talk ? talk : weathers[Mathf.Clamp(weather, 0, weathers.Length - 1)];
    /// <summary>Where the player is, by the open page. under: what lies behind the other pages (menu, lists, settings): the home screen or the fight, kept from one time to the next.</summary>
    public static Place Where(string page, ref Place under)
    {
        if (page is "title" or "home") under = Place.Home; else if (page is "" or "play" or "pause" or "end") under = Place.Fight;
        else if (page == "scene") return Place.Talk; else if (page == "result") { under = Place.Home; return Place.Talk; }
        return under;
    }
}

/// <summary>The music: which piece plays where, and how loud. The pieces are made with Google Flow Music and brought in by Tools/flow_music.py; Music.cs plays them in the game.</summary>
public static class Songs
{
    public static readonly string[] Names = { "Title", "Home", "Battle", "Boss", "World1", "World2", "World3", "Tender", "Shatter" };
    public const int Title = 0, Home = 1, Battle = 2, Boss = 3, World1 = 4, Tender = 7, Shatter = 8;
    /// <summary>Loudness at the full volume. The fight stays well under its file, so that no blow is hidden (Tools/hear.py mask).</summary>
    public static readonly float[] Full = { .65f, .65f, .42f, .42f, .6f, .6f, .6f, .6f, .6f };
    /// <summary>Seconds until a piece is there, and until it is gone.</summary>
    public const float Comes = 1.5f, Goes = 2.5f;
    /// <summary>The battle piece between two rounds.</summary>
    public const float Resting = .6f;

    /// <summary>The story talk that is open or was open last: its chapter, and whether it follows the fight. The scene sets both.</summary>
    public static int Chapter; public static bool After;
    /// <summary>The worlds of the story: chapters 1 to 12, 13 to 21, and from 22 on (counted here from 0).</summary>
    public static int World(int chapter) => chapter < 12 ? 0 : chapter < 21 ? 1 : 2;
    /// <summary>The talk after this chapter's fight turns everything over: the last chapter of a world, and the last one there is so far.</summary>
    public static bool Turns(int chapter) => chapter is 11 or 20 or 29 || chapter == Amounts.Chapters - 1;

    /// <summary>The piece that belongs to this moment, -1: none. giant: a round with a giant is at work; over: the fight has ended and its last phrase plays. In a talk: the world's theme before the fight, the tender piece after it, and where the story turns over, the shattering one.</summary>
    public static int Playing(string page, Beds.Place place, bool giant, bool over, int chapter, bool after)
    {
        if (place == Beds.Place.Home) return page == "title" ? Title : Home;
        if (place == Beds.Place.Talk) return after || page == "result" ? Turns(chapter) ? Shatter : Tender : World1 + World(chapter);
        return over ? -1 : giant ? Boss : Battle;
    }
    /// <summary>0 to 1. playing: what Playing says; fighting: a round is at work.</summary>
    public static float Loud(int song, int playing, bool fighting) => song != playing ? 0 : song == Battle && !fighting ? Resting : 1;
}
