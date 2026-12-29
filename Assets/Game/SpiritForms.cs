using UnityEngine;

/// <summary>Evamor's second design (the owner's words: Teams/confirmed/twins.md): what the two sisters, the wolf and the angel do, in the same water-light and black smoke as SpiritArt.cs, in the same mesh. White is Eva and the angel she becomes, black is Mor and the wolf. Looks only: every call here is one line for the rules, ends by itself and draws no dice of the fight.</summary>
public static partial class SpiritArt
{
    static float wait;
    /// <summary>What is called inside begins only so many seconds from now, by the clock of the game.</summary>
    public static void After(float seconds, System.Action calls) { wait = Mathf.Max(0, seconds); try { calls(); } finally { wait = 0; } }

    // ---- both sisters

    /// <summary>A part of what heals or hurts one goes over to the other: a thin stream runs from her to her sister.</summary>
    public static void Share(Transform from, Transform to, bool white) { var w = Begin(Act.Share, .62f, from); w.other = to; w.white = white; w.at = Fighter.Spot_(from); w.from = Fighter.Spot_(to); }
    /// <summary>Life stolen by a blow: it leaves the enemy there and goes into her.</summary>
    public static void Drink(Vector3 from, Transform to, bool white) { var w = Begin(Act.Drink, .55f, to); w.white = white; w.from = from; w.at = Fighter.Spot_(to); }
    /// <summary>A dash nobody can hit: she is water or smoke from here to there. Her body is not to be seen for these seconds (Veiled).</summary>
    public static void Slip(Vector3 from, Vector3 to, bool white, float seconds = .22f) { var w = Begin(Act.Slip, seconds + .50f, null, to); w.from = from; w.white = white; w.size = Mathf.Max(.05f, seconds); }
    /// <summary>Faster and stronger for a moment, after a dash.</summary>
    public static void Haste(Transform who, bool white, float seconds) { var w = Begin(Act.Haste, seconds, who); w.white = white; }
    /// <summary>One form becomes another inside a shell of light or smoke. It is closed Swaps seconds after the call: then the bodies are changed. wide and high: metres, for the body that is larger.</summary>
    public static void Turn(Transform who, bool white, float wide = .75f, float high = 1.7f) { var w = Begin(Act.Turn, Turns, who, Fighter.Spot_(who)); w.white = white; w.wide = wide; w.size = high; }
    public const float Turns = 1.05f, Swaps = .42f;

    /// <summary>She calls an ultimate: a sun of clear light or a black moon stands behind her for a moment.</summary>
    public static void Great(Transform who, bool white, float size = 1) { var w = Begin(Act.Great, 1.05f, who, Fighter.Spot_(who)); w.white = white; w.size = size; }

    // ---- Mor, the bow

    /// <summary>The mark of her passive on an enemy, for so long.</summary>
    public static void Mark(Transform foe, float seconds) => Begin(Act.Mark, seconds, foe);
    /// <summary>Her skill: one dark arrow flies there and marks the place until the angel comes down, falls seconds after it was shot.</summary>
    public static void Herald(Vector3 from, Vector3 at, float wide, float falls) { var w = Begin(Act.Herald, falls + .5f, null, at); w.from = from; w.wide = wide; w.size = falls; }

    // ---- Eva, the two swords

    /// <summary>A blow is parried: both blades cross before it. way: to whoever struck.</summary>
    public static void Parry(Vector3 at, Vector3 way) { var w = Begin(Act.Parry, .50f, null, at); w.from = way.normalized; }
    /// <summary>The blow from behind that finds the weak point. way: where it goes.</summary>
    public static void Weak(Vector3 at, Vector3 way) { var w = Begin(Act.Weak, .55f, null, at); w.from = way.normalized; }
    /// <summary>Marked for death and held where it stands.</summary>
    public static void Doom(Transform foe, float seconds) => Begin(Act.Doom, seconds, foe);
    /// <summary>One volley of black arrows. falls: seconds until it lands.</summary>
    public static void Volley(Vector3 from, Vector3 at, float wide, float falls) { var w = Begin(Act.Volley, falls + .85f, null, at); w.from = from; w.wide = wide; w.size = falls; }
    /// <summary>Black smoke lies on the ground and stands around the place like a veil, for so long.</summary>
    public static void Veil(Vector3 at, float wide, float seconds) => Begin(Act.Veil, seconds, null, at).wide = wide;

    // ---- the wolf

    /// <summary>Three claws. way: where the blow goes; more than one side: turn it with way.</summary>
    public static void Claw(Vector3 at, Vector3 way, float size = 1) { var w = Begin(Act.Claw, .42f, null, at); w.from = way.normalized; w.wide = size; }
    /// <summary>It is gone into smoke here, or comes together out of smoke there.</summary>
    public static void Vanish(Vector3 at, bool comes) => Begin(Act.Vanish, comes ? .60f : .70f, null, at).white = comes;
    /// <summary>One strike of the ultimate: through this enemy from there to there, and the wound breaks open.</summary>
    public static void Rip(Vector3 from, Vector3 to) { var w = Begin(Act.Rip, .60f, null, to); w.from = from; }

    /// <summary>The howl: black smoke runs out from it in three rings.</summary>
    public static void Howl(Transform who, float wide) { var w = Begin(Act.Howl, 1.35f, who, Fighter.Spot_(who)); w.wide = wide; }

    // ---- the angel

    /// <summary>The spear from heaven. core: metres around its point where it hits hardest; it lands falls seconds after the call.</summary>
    public static void Spear(Vector3 at, float core, float wide, float falls) { var w = Begin(Act.Spear, falls + 1.45f, null, at); w.from.x = core; w.wide = wide; w.size = Mathf.Max(.2f, falls); }
    /// <summary>She rises into the sky from here.</summary>
    public static void Soar(Vector3 at) => Begin(Act.Soar, .95f, null, at);
    /// <summary>She comes down there: light gathers on the place first and the blow falls after so many seconds.</summary>
    public static void Descend(Vector3 at, float wide, float falls) { var w = Begin(Act.Descend, falls + 1.25f, null, at); w.wide = wide; w.size = Mathf.Max(.05f, falls); }
    /// <summary>The shield meets an enemy.</summary>
    public static void Bash(Vector3 at, Vector3 way) { var w = Begin(Act.Bash, .50f, null, at); w.from = way.normalized; }
    /// <summary>The spear sweeps a piece of a circle. degrees: from edge to edge.</summary>
    public static void Cone(Vector3 at, Vector3 way, float reach, float degrees) { var w = Begin(Act.Cone, .60f, null, at); way.y = 0; w.from = way.normalized; w.wide = reach; w.size = degrees * Mathf.Deg2Rad; }
    /// <summary>The arrow of light that goes through everybody on its line.</summary>
    public static void Ray(Vector3 from, Vector3 to, float wide, float flies) { var w = Begin(Act.Ray, flies + .48f, null, to); w.from = from; w.wide = wide; w.size = Mathf.Max(.05f, flies); }
    /// <summary>One volley of arrows of light out of the sky. falls: seconds until it lands.</summary>
    public static void Rain(Vector3 from, Vector3 at, float wide, float falls) { var w = Begin(Act.Rain, falls + .85f, null, at); w.from = from; w.wide = wide; w.size = falls; w.white = true; }
    /// <summary>The power of heaven on one of the team: nothing hurts her while a ring of light stands over her head.</summary>
    public static void Heaven(Transform who, float seconds) => Begin(Act.Heaven, seconds, who);

    // ---- shapes

    /// <summary>A crescent, the way of a blade. u and v: the plane it lies in; from, to: radians; far: metres from its middle to its outer edge. done: how far the blade has come .. gone: how far the end behind it has run after.</summary>
    static void Crescent(Vector3 mid, Vector3 u, Vector3 v, float from, float to, float far, float wide, bool dark, float done, float gone, float own)
    {
        const int Long = 20; if (gone >= 1 || done <= 0 || !Spirits.Fits(Long * 2 + 2)) return;
        for (int k = 0; k <= Long; k++) { float x = k / (float)Long, a = Mathf.Lerp(from, Mathf.Lerp(from, to, done), x); var r = u * Mathf.Cos(a) + v * Mathf.Sin(a); Spirits.Pair(mid + r * (far - wide), mid + r * far, x, dark ? Spirits.Kind.Gash : Spirits.Kind.Cut, clock, gone, own, Mathf.Abs(to - from) * done * far / wide, 0, k > 0); }
    }
    /// <summary>A beam between two places: thin and bright inside, soft outside. lit: 0 whole length alike .. 1 it fades out towards b.</summary>
    static void Shaft(Vector3 a, Vector3 b, float wide, float gone, float own, float fades = 0, float runs = 1) { if (gone >= 1 || !Spirits.Fits(4)) return; var side = Spirits.Across(b - a, near, Vector3.right) * wide; float more = (b - a).magnitude; Spirits.Pair(a - side, a + side, 0, Spirits.Kind.Shaft, clock, gone, own, more * runs, fades, false); Spirits.Pair(b - side, b + side, 1, Spirits.Kind.Shaft, clock, gone, own, more * runs, fades, true); }
    /// <summary>A shell that closes over a body, on the side of the camera: light or smoke. shut: 0 open .. 1 nothing is seen through it.</summary>
    static void Shell(Vector3 foot, float wide, float high, bool dark, float shut, float gone, float own) { if (gone >= 1 || shut <= 0 || !Spirits.Fits(4)) return; foot += near * .62f - Vector3.up * .34f; high += .24f; var side = Spirits.Across(Vector3.up, near, Vector3.right) * wide; var top = foot + Vector3.up * high; Spirits.Pair(foot - side, foot + side, 0, Spirits.Kind.Shell, clock, gone, own, dark ? 1 : 0, shut, false); Spirits.Pair(top - side, top + side, 1, Spirits.Kind.Shell, clock, gone, own, dark ? 1 : 0, shut, true); }
    /// <summary>A low curtain of smoke that stands on a circle and is blown about.</summary>
    static void Curtain(Vector3 foot, float far, float high, float gone, float own)
    {
        const int Long = 40; if (gone >= 1 || !Spirits.Fits(Long * 2 + 2)) return; foot.y += .02f; var up = (Vector3.up - near * (near.y * .55f)).normalized * high;
        for (int k = 0; k <= Long; k++) { float x = k / (float)Long, a = x * Mathf.PI * 2; var r = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)); Spirits.Pair(foot + r * far, foot + r * (far * .97f) + up * (1 + .14f * Mathf.Sin(a * 3 + clock * .8f + own)), x, Spirits.Kind.Curtain, clock, gone, own, far * 6.2832f / high, 0, k > 0); }
    }
    /// <summary>A round patch on the floor. bright: light, else smoke; extra: how much it has just been struck; dense: 0 .. 1, how little of the floor is seen through the smoke.</summary>
    static void Patch(Vector3 at, float r, bool bright, float gone, float own, float extra = 0, float dense = 0) { if (gone >= 1 || !Spirits.Fits(4)) return; r *= 1.06f; at.y = .07f; var kind = bright ? Spirits.Kind.Dawn : Spirits.Kind.Pool; Spirits.Pair(at + new Vector3(-r, 0, -r), at + new Vector3(-r, 0, r), -1, kind, clock, gone, own, dense, extra, false); Spirits.Pair(at + new Vector3(r, 0, -r), at + new Vector3(r, 0, r), 1, kind, clock, gone, own, dense, extra, true); }
    /// <summary>Feathers of light that come loose around a place and sink in slow turns.</summary>
    static void Feathers(Vector3 at, int n, float far, float high, float t, float life, float own, float size)
    {
        for (int i = 0; i < n; i++) { float l = life * (.6f + .4f * Any(own, i)), s = t - .18f * Any(i, own + 2); if (s < 0 || s > l) continue; float x = s / l, a = i * 2.39996f + own, r = far * (.35f + .65f * Any(i + 3, own)) * Out(x * 1.8f); var p = at + new Vector3(Mathf.Cos(a) * r + .10f * Mathf.Sin(s * 5 + i), high * (.35f + .65f * Any(own, i + 5)) * (1 - x * x) + .05f, Mathf.Sin(a) * r); Tile(p, size * (.7f + .5f * Any(i, own + 8)), Spirits.Kind.Feather, Mathf.Max(1 - s * 6, S(.65f, 1, x)), own + i, s * 2.2f + i * 1.7f); }
    }
    /// <summary>A stream between two places that bows to one side. head, tail: 0 .. 1 along it.</summary>
    static void Bowed(Vector3 a, Vector3 b, float bow, float tail, float head, float wide, bool dark, float gone, float own, float thin = 1) { const int Long = 18; if (head - tail < .02f) return; var side = Spirits.Across(b - a, near, Vector3.up); for (int k = 0; k < Long; k++) { float x = Mathf.Lerp(tail, head, k / (Long - 1f)); way[k] = Vector3.Lerp(a, b, x) + (side * bow + Vector3.up * (Mathf.Abs(bow) * .6f)) * Mathf.Sin(x * Mathf.PI); } Stream(Long, wide, dark, gone, own, thin); }
    static Vector3 Middle_(Transform t) => Fighter.Spot_(t) + Vector3.up * .72f;
    static bool Stands_(Transform t) => t && (!t.TryGetComponent(out Fighter f) || f.Alive);
    /// <summary>Whoever carries this has fallen: it ends in a moment instead of standing in the air.</summary>
    static void Loses(One w, float ends = .25f) { if (Stands_(w.who) || w.broke) return; w.broke = true; w.life = Mathf.Min(w.life, w.age + ends); }

    /// <summary>The spear itself: its point and the way it points. long and wide: metres.</summary>
    static void Lance(Vector3 tip, Vector3 way_, float long_, float wide, float gone, float own) { if (gone >= 1 || !Spirits.Fits(4)) return; var side = Spirits.Across(way_, near, Vector3.right) * wide; var end = tip - way_ * long_; Spirits.Pair(tip - side, tip + side, 0, Spirits.Kind.Lance, clock, gone, own, long_, 0, false); Spirits.Pair(end - side, end + side, 1, Spirits.Kind.Lance, clock, gone, own, long_, 0, true); }

    // ---- every picture

    static void More(One w)
    {
        switch (w.act)
        {
            case Act.Share: Shares(w); break; case Act.Drink: Drinks(w); break; case Act.Slip: Slips(w); break; case Act.Haste: Hastes(w); break; case Act.Turn: Turning(w); break; case Act.Mark: Marked(w); break; case Act.Herald: Heralds(w); break; case Act.Parry: Parries(w); break; case Act.Weak: Weakly(w); break; case Act.Doom: Doomed(w); break;
            case Act.Volley: case Act.Rain: Rains(w); break; case Act.Veil: Veils(w); break; case Act.Claw: Claws(w); break; case Act.Vanish: Vanishes(w); break; case Act.Rip: Rips(w); break; case Act.Soar: Soars(w); break; case Act.Descend: Descends(w); break; case Act.Bash: Bashes(w); break; case Act.Cone: Cones(w); break; case Act.Ray: Rays(w); break; case Act.Heaven: Heavens(w); break; case Act.Great: Greatly(w); break; case Act.Howl: Howls(w); break; case Act.Spear: Spears(w); break;
        }
    }

    static void Shares(One w)
    {
        if (w.who) w.at = Fighter.Spot_(w.who); if (w.other) w.from = Fighter.Spot_(w.other); float t = w.age / w.life; Vector3 a = w.at + Vector3.up * .75f, b = w.from + Vector3.up * .75f; for (int i = 0; i < 2; i++) Bowed(a, b, i == 0 ? .22f : -.14f, S(.35f, 1, t), Out(t * 1.7f), .075f, !w.white, S(.75f, 1, t), w.own + i * 4);
        float in_ = w.age - w.life * .45f; if (in_ > 0) Flies(b, 5, w.white ? 1 : 2, .7f, 1.3f, in_, .4f, w.own, .04f);
    }

    static void Drinks(One w)
    {
        if (w.who) w.at = Fighter.Spot_(w.who); float t = w.age / w.life; var b = w.at + Vector3.up * .70f; for (int i = 0; i < 3; i++) Bowed(w.from + new Vector3(0, .12f * (i - 1), 0), b, (i - 1) * .30f + .08f, S(.30f, .95f, t - i * .04f), Out((t - i * .06f) * 1.6f), .055f, !w.white, S(.75f, 1, t), w.own + i * 3);
    }

    static void Slips(One w)
    {
        float t = w.age, go = w.size, run = Mathf.Clamp01(t / go), after = Mathf.Max(0, t - go), gone = S(.05f, .48f, after); bool dark = !w.white; Vector3 a = w.from + Vector3.up * .55f, b = w.at + Vector3.up * .55f, side = Vector3.Cross(Vector3.up, (b - a).normalized);
        for (int i = 0; i < 4; i++) { float o = i - 1.5f; Vector3 off = Vector3.up * (.24f * o) + side * (.10f * Mathf.Sin(o * 2 + w.own)); Bowed(a + off, b + off * .5f, .10f * o, Mathf.SmoothStep(0, 1, run - .35f + after * 1.9f), Mathf.SmoothStep(0, 1, run + .05f * i), .20f - .02f * i, dark, gone, w.own + i * 5); }
        if (t < .45f) Tongues(w.from + Vector3.up * .45f, 6, .55f, .17f, dark, false, t / .45f, w.own); if (after > 0) { Tongues(w.at + Vector3.up * .45f, 6, .60f, .17f, dark, false, after / .5f, w.own + 9); Flies(w.at + Vector3.up * .5f, 9, dark ? 2 : 1, 1.8f, 1.8f, after, .5f, w.own, .05f); }
    }

    static void Hastes(One w)
    {
        Loses(w); if (w.who) w.at = Fighter.Spot_(w.who); float t = w.age, gone = Mathf.Max(1 - S(0, .18f, t), S(w.life - .3f, w.life, t)); const int Long = 14;
        for (int i = 0; i < 3; i++) { float turn = t * 7.5f + i * 2.094f, h = .25f + .42f * i; for (int k = 0; k < Long; k++) { float x = k / (Long - 1f), a = turn + x * 2.3f; way[k] = w.at + new Vector3(Mathf.Cos(a) * .44f, h + .16f * x + .04f * Mathf.Sin(t * 6 + i), Mathf.Sin(a) * .44f); } Stream(Long, .070f, !w.white, gone, w.own + i * 3, .3f); }
    }

    static void Turning(One w)
    {
        if (w.who && w.age < Swaps && !w.broke) { var to = Fighter.Spot_(w.who); if ((to - w.at).magnitude > .8f) w.broke = true; else w.at = to; }          // whoever leaps out of it leaves it behind
        float t = w.age, shut = S(0, Swaps * .85f, t), open = S(Swaps + .10f, Turns, t), head = Out(t / (Swaps * 1.2f)); bool dark = !w.white; const int Long = 26;
        Shell(w.at, w.wide * (1 + .35f * open), w.size * (1 + .15f * open), dark, shut, open, w.own);
        for (int side = 0; side < 3; side++) { for (int k = 0; k < Long; k++) { float s = Mathf.Lerp(S(Swaps, Turns, t), head, k / (Long - 1f)), a = w.own + side * 2.094f + s * 8 + t * 3, r = w.wide * (1.05f - .35f * s) * (1 + .4f * open); way[k] = w.at + new Vector3(Mathf.Cos(a) * r, .05f + w.size * 1.02f * s, Mathf.Sin(a) * r); } Stream(Long, .15f, dark, S(.45f, 1, open), w.own + side * 3); }
        float o = t - Swaps; if (o <= 0) return; if (dark) { Tongues(w.at + Vector3.up * w.size * .4f, 8, w.wide * 1.7f, .26f, true, false, o / (Turns - Swaps), w.own); Flies(w.at + Vector3.up * .5f, 12, 2, 2.2f, 2.4f, o, .6f, w.own, .055f); } else { Feathers(w.at, 12, w.wide * 2.0f, w.size * 1.1f, o, .62f, w.own, .11f); Flies(w.at + Vector3.up * .8f, 10, 1, 2.0f, 2.2f, o, .6f, w.own, .055f); }
        Hoop(w.at + Vector3.up * .08f, Vector3.up, w.wide * (.8f + 1.1f * Out(o / .5f)), .17f, dark, S(.1f, .55f, o), w.own + 4, .4f);
    }

    static void Greatly(One w)
    {
        if (w.who) w.at = Fighter.Spot_(w.who); float t = w.age, come = S(0, .26f, t), gone = Mathf.Max(1 - come, S(.62f, w.life, t)); var mid = w.at + Vector3.up * (.95f * w.size) - near * .45f; Tile(mid, (1.30f + .22f * Out(t / w.life)) * w.size, Spirits.Kind.Moon, gone, w.own, w.white ? 0 : 1); Hoop(w.at + Vector3.up * .07f, Vector3.up, (.35f + 1.05f * Out(t / .6f)) * w.size, w.white ? .08f : .17f, !w.white, S(.20f, .75f, t), w.own + 3, w.white ? 0 : .4f);
        if (w.white) Feathers(w.at, 8, 1.1f * w.size, 1.6f * w.size, t, .95f, w.own, .10f); else { Tongues(w.at + Vector3.up * .1f, 7, 1.5f * w.size, .22f, true, true, Mathf.Clamp01(t / .9f), w.own); Flies(w.at + Vector3.up * .3f, 14, 2, 1.5f, 2.6f, t, .9f, w.own, .055f); }
    }

    static void Marked(One w)
    {
        Loses(w); if (w.who) w.at = Fighter.Spot_(w.who); float t = w.age, gone = Mathf.Max(1 - S(0, .20f, t), S(w.life - .25f, w.life, t)), draw = 1 - S(0, .28f, t); var mid = w.at + Vector3.up * .62f;          // it closes around the body from outside, and stays as a loose turning ring; the arrow stays in it, and a small black moon stands above
        Hoop(mid, new Vector3(.24f * Mathf.Sin(t * 1.7f), 1, .24f * Mathf.Cos(t * 1.7f)).normalized, .52f + .5f * draw, .17f, true, gone, w.own, .15f + .25f * draw); var into = new Vector3(Any(w.own, 3) < .5f ? .60f : -.60f, -.72f, .10f).normalized; Spirits.Stick(mid + Vector3.up * .15f + into * .10f, into, 1.05f, 1.9f, gone, w.own); Tile(w.at + Vector3.up * (1.72f + .03f * Mathf.Sin(t * 3)), .17f, Spirits.Kind.Moon, gone, w.own, 1);
    }

    static void Heralds(One w)
    {
        float t = w.age, fly = Mathf.Min(.24f, w.size * .5f), there = t - fly; var way_ = (w.at + Vector3.up * .05f - w.from).normalized; if (there < 0) { Spirits.Fly(Vector3.Lerp(w.from, w.at + Vector3.up * .05f, t / fly), way_, 1.5f, w.own); return; }
        float gone = Mathf.Max(1 - S(0, .20f, there), S(w.size, w.life, t)), run = Mathf.Clamp01(there / Mathf.Max(.1f, w.size - fly)); Patch(w.at, w.wide, false, gone, w.own, 0, .45f); Spirits.Stick(w.at, way_, 1.15f, 2.1f, S(w.size - .1f, w.size + .2f, t), w.own);
        Hoop(w.at + Vector3.up * .08f, Vector3.up, w.wide * Mathf.Lerp(1, .30f, run), .17f, true, gone, w.own + 3, .3f * run); if (there < .5f) Tongues(w.at + Vector3.up * .1f, 7, w.wide * .7f, .20f, true, true, there / .5f, w.own);          // it draws together: there she comes down
    }

    static void Parries(One w)
    {
        float t = w.age / w.life, o = Out(t * 2.6f), gone = S(.28f, 1, t); Vector3 u = Spirits.Across(Vector3.up, near, Vector3.right), v = Vector3.Cross(u, near).normalized; if (v.y < 0) v = -v; if (Vector3.Dot(u, w.from) < 0) u = -u; 
        for (int i = -1; i <= 1; i += 2) { Vector3 a = (u * .80f + v * (.60f * i)).normalized, b = (v * .80f - u * (.60f * i)).normalized * i; Crescent(w.at - a * .66f, a, b, -1.0f, 1.0f, .86f, .24f, false, o, gone, w.own + i * 3); } Tile(w.at, .34f * Mathf.Sin(Mathf.PI * Mathf.Clamp01(t * 1.6f + .12f)), Spirits.Kind.Star, 0, w.own); Hoop(w.at, (near + w.from * .6f).normalized, .10f + .34f * Out(t * 1.6f), .07f, false, S(.2f, .8f, t), w.own + 2, .1f);
        Flies(w.at, 14, 1, 2.8f, 2.2f, w.age, .5f, w.own, .05f);
    }

    static void Weakly(One w)
    {
        float t = w.age / w.life, o = Out(t * 2.8f), gone = S(.30f, 1, t); Vector3 d = w.from, v = Vector3.ProjectOnPlane(Vector3.Cross(near, d), d).normalized; if (v.y < 0) v = -v;          // two long cuts that meet in one point, and the light runs on through
        for (int i = -1; i <= 1; i += 2) { var c = (d * .9f + v * (.42f * i)).normalized; Bowed(w.at - c * .85f, w.at + c * .75f, .10f * i, S(.35f, 1, t), o, .13f, false, gone, w.own + i * 3); } Shaft(w.at - d * .25f, w.at + d * (1.35f * o), .15f * (1 - .5f * t), gone, w.own, 1);
        Tile(w.at, .42f * Mathf.Sin(Mathf.PI * Mathf.Clamp01(t * 1.4f + .10f)), Spirits.Kind.Star, 0, w.own); Hoop(w.at, (d + near * .8f).normalized, .15f + .45f * Out(t * 1.5f), .10f, false, S(.2f, .85f, t), w.own + 2, .2f); Flies(w.at + d * .2f, 16, 1, 3.0f, 2.4f, w.age, .55f, w.own, .055f);
    }

    static void Doomed(One w)
    {
        Loses(w, .3f); if (w.who) w.at = Fighter.Spot_(w.who); float t = w.age, shut = S(0, .30f, t), gone = Mathf.Max(1 - shut, S(w.life - .3f, w.life, t)); const int Long = 20;          // six bands come up out of the floor around it and hold it
        for (int i = 0; i < 6; i++) { float a0 = i * 1.0472f + w.own, sway = .05f * Mathf.Sin(t * 3 + i * 2); for (int k = 0; k < Long; k++) { float x = k / (Long - 1f) * Mathf.Lerp(.15f, 1, shut), r = Mathf.Lerp(1.05f, .30f, Mathf.Pow(x, .55f)) + sway * x, a = a0 + x * 1.5f; way[k] = w.at + new Vector3(Mathf.Cos(a) * r, .04f + (.62f + .13f * (i % 3)) * x, Mathf.Sin(a) * r); } Stream(Long, .15f, true, gone, w.own + i * 3, .55f); }
        Hoop(w.at + Vector3.up * .06f, Vector3.up, 1.08f + .5f * (1 - shut), .19f, true, gone, w.own, .3f); Hoop(w.at + Vector3.up * .72f, new Vector3(.10f, 1, .06f).normalized, .36f + .4f * (1 - shut), .13f, true, gone, w.own + 7, .5f);
        var top = w.at + Vector3.up * 1.72f; float beat = .5f + .5f * Mathf.Sin(t * 4.2f); Tile(top, .30f + .03f * beat, Spirits.Kind.Moon, gone, w.own, 1); Patch(w.at, 1.05f, false, gone, w.own, 0, .8f);          // the black moon over the one who is meant
    }

    /// <summary>One volley: arrows of smoke or of light, one after another within a moment, each with its own small mark where it lands.</summary>
    static void Rains(One w)
    {
        const int Arrows = 13; const float Drop = .20f; float t = w.age, falls = w.size; bool white = w.white; if (t < .28f) for (int i = -1; i <= 1; i++) { var up = new Vector3(.10f * i, 1, .1f).normalized; if (white) Shaft(w.from + up * (13 * t), w.from + up * (13 * t + .9f), .07f, 0, w.own + i, 1); else Spirits.Fly(w.from + up * (13 * t), up, 1.1f, w.own + i); }
        var down = new Vector3(white ? -.10f : .24f, -1, .10f).normalized; if (white) Patch(w.at, w.wide, true, Mathf.Max(1 - S(0, falls * .8f, t), S(falls + .25f, w.life, t)), w.own, Mathf.Clamp01(1 - Mathf.Abs(t - falls) * 4));
        for (int i = 0; i < Arrows; i++)
        {
            float a = i * 2.39996f + w.own, r = w.wide * .88f * Mathf.Sqrt((i + .5f) / Arrows), land = falls + .16f * (Any(i, w.own) - .5f), h = land - t; if (h > Drop) continue; var foot = w.at + new Vector3(Mathf.Cos(a) * r, 0, Mathf.Sin(a) * r); foot.y = .02f; float since = -h;
            if (h > 0) { var p = foot - down * (h / Drop * 4.4f); if (white) Shaft(p, p - down * 1.7f, .10f, 0, w.own + i, 1); else Spirits.Fly(p, down, 1.6f, w.own + i); continue; }
            if (white) { float g = S(.05f, .55f, since); Shaft(foot, foot - down * (1.8f - .5f * g), .12f * (1 - .4f * g), g, w.own + i, 1); } else { float g = S(.20f, .70f, since); if (g < 1) Spirits.Stick(foot, down, 1.2f, 1.8f, g, w.own + i); }
            float q = since / .45f; if (q < 1) Hoop(foot + Vector3.up * .03f, Vector3.up, .12f + (white ? .22f : .40f) * Out(q), white ? .06f : .12f, !white, S(.2f, 1, q), w.own + i, .3f);
        }
        float s = t - falls; if (s > 0) { Hoop(w.at + Vector3.up * .08f, Vector3.up, w.wide * (.35f + .65f * Out(s / .45f)), .24f, !white, S(.12f, .55f, s), w.own + 4, .5f * (1 - Out(s / .45f))); if (white) Feathers(w.at, 9, w.wide * .8f, .9f, s, .75f, w.own, .10f); else Flies(w.at + Vector3.up * .1f, 12, 2, 2.2f, 2.0f, s, .6f, w.own, .05f); }
    }

    static void Veils(One w)
    {
        float t = w.age, gone = Mathf.Max(1 - S(0, .55f, t), S(w.life - .7f, w.life, t)); Patch(w.at, w.wide, false, gone, w.own, 0, 1); for (int i = 0; i < 3; i++) Curtain(w.at, w.wide * (.97f - .30f * i), .85f - .14f * i, Mathf.Max(gone, .06f * i), w.own + i * 6); const int Long = 16;          // and long breaths of smoke that creep over the ground inside
        for (int i = 0; i < 6; i++) { float s = t * .22f + i / 6f; s -= Mathf.Floor(s); float a0 = w.own + i * 2.39996f, r = w.wide * (.25f + .55f * Any(i, w.own)); for (int k = 0; k < Long; k++) { float x = k / (Long - 1f), a = a0 + (s * 2.4f + x * 1.1f) * (i % 2 == 0 ? 1 : -1); way[k] = w.at + new Vector3(Mathf.Cos(a) * r, .12f + .10f * Mathf.Sin(x * 3.1f), Mathf.Sin(a) * r); } Stream(Long, .30f, true, Mathf.Max(gone, 1 - Mathf.Sin(s * Mathf.PI)), w.own + i * 3, 1); }
    }

    static void Claws(One w)
    {
        float t = w.age / w.life, z = w.wide; Vector3 d = w.from, u = Vector3.ProjectOnPlane(d, near); u = u.sqrMagnitude > 1e-4f ? u.normalized : Vector3.right; var v = Vector3.Cross(near, u).normalized; if (v.y < 0) v = -v; for (int i = 0; i < 3; i++) { float o = Out((t - i * .05f) * 2.8f), y = (i - 1) * .26f * z; Crescent(w.at + v * (y - .62f * z) - u * (.10f * z), u, v, 2.45f, .45f, (.95f + .08f * (i == 1 ? 1 : 0)) * z, .30f * z, true, o, S(.30f, 1, t - i * .04f), w.own + i * 4); }
        Flies(w.at + u * (.2f * z), 9, 2, 2.4f * z, 1.8f, w.age - .05f, .42f, w.own, .036f * z); Flies(w.at + u * (.25f * z), 5, 3, 1.8f * z, 1.6f, w.age - .05f, .42f, w.own + 3, .045f * z);
    }

    static void Vanishes(One w)
    {
        float t = w.age / w.life; var mid = w.at + Vector3.up * .55f; if (!w.white) { Shell(w.at, .80f * (1 + .5f * t), 1.6f, true, S(0, .10f, t), S(.10f, .80f, t), w.own); Tongues(mid, 9, 1.25f, .27f, true, false, t, w.own); Tongues(w.at + Vector3.up * .1f, 6, 1.2f, .22f, true, true, t, w.own + 5); Flies(mid, 10, 2, 1.6f, 2.2f, w.age, .6f, w.own, .05f); return; }
        // It comes together: the tongues run backwards, into the body.
        float back = 1 - S(0, .45f, t); const int Long = 14; if (back > 0) for (int i = 0; i < 9; i++) { float a0 = i * .698f + w.own, far = 1.7f * back; for (int k = 0; k < Long; k++) { float x = k / (Long - 1f), r = far * (1 - x * .75f), a = a0 + (1 - x) * .9f; way[k] = mid + new Vector3(Mathf.Cos(a) * r, .55f * Mathf.Sin(i * 1.7f) * (1 - x) * back, Mathf.Sin(a) * r); } Stream(Long, .24f, true, 1 - S(0, .12f, t), w.own + i * 3); }
        Shell(w.at, .80f, 1.6f, true, S(.12f, .42f, t), S(.50f, 1, t), w.own); float o = (t - .45f) / .55f; if (o > 0) { Hoop(w.at + Vector3.up * .08f, Vector3.up, .4f + 1.0f * Out(o), .20f, true, S(.2f, 1, o), w.own + 2, .4f); Flies(mid, 10, 2, 2.4f, 1.8f, o * .33f, .33f, w.own, .055f); }
    }

    static void Rips(One w)
    {
        float t = w.age / w.life; var d = w.at - w.from; float far = d.magnitude; if (far < .01f) return; d /= far; Vector3 a = w.from + Vector3.up * .55f, b = w.at + Vector3.up * .55f, mid = (a + b) * .5f; for (int i = 0; i < 3; i++) Bowed(a + Vector3.up * (.18f * (i - 1)), b + Vector3.up * (.18f * (i - 1)), .16f * (i - 1), S(.12f, .80f, t), Out(t * 3.6f), .17f, true, S(.40f, 1, t), w.own + i * 3);
        var u = Vector3.ProjectOnPlane(d, near).normalized; var v = Vector3.Cross(near, u).normalized; if (v.y < 0) v = -v; Crescent(mid - v * .62f, u, v, 2.55f, .55f, 1.20f, .46f, true, Out((t - .08f) * 3), S(.35f, 1, t), w.own + 7); float s = w.age - .10f; Flies(mid, 11, 2, 3.0f, 2.4f, s, .5f, w.own, .042f); Flies(mid, 12, 3, 2.4f, 2.2f, s, .5f, w.own + 3, .060f);
    }

    static void Howls(One w)
    {
        if (w.who) w.at = Fighter.Spot_(w.who); float t = w.age; for (int i = 0; i < 3; i++) { float s = t - .20f * i, x = s / .75f; if (x <= 0 || x >= 1) continue; float r = .4f + (w.wide - .4f) * Out(x); Curtain(w.at, r, 1.25f * (1 - .40f * x), S(.45f, 1, x), w.own + i * 5); Curtain(w.at, r * .86f, .80f * (1 - .40f * x), Mathf.Max(.25f, S(.35f, 1, x)), w.own + i * 5 + 2); if (i == 0) Hoop(w.at + Vector3.up * .10f, Vector3.up, r, .26f, true, S(.35f, 1, x), w.own + i, .5f * (1 - x)); }
        Patch(w.at, .4f + (w.wide - .4f) * Out(t / .9f), false, S(.45f, 1.2f, t), w.own, 0, .55f); Flies(w.at + Vector3.up * .5f, 22, 2, 3.6f, 2.8f, t, 1.0f, w.own, .065f);
    }

    static void Spears(One w)
    {
        float t = w.age, falls = w.size, since = t - falls, core = w.from.x; var way_ = new Vector3(.16f, -1, .10f).normalized; const float Drop = .16f, Long_ = 3.4f; Patch(w.at, w.wide, true, Mathf.Max(1 - S(0, falls * .8f, t), S(falls + .55f, w.life, t)), w.own, since > 0 ? Mathf.Clamp01(1 - since * 2) : 0); Hoop(w.at + Vector3.up * .08f, Vector3.up, core * (since < 0 ? Mathf.Lerp(1.9f, 1, t / falls) : 1), .15f, false, Mathf.Max(1 - S(0, falls * .5f, t), S(falls + .1f, falls + .6f, t)), w.own + 3, .3f);
        if (since < -Drop) { float r = Mathf.Clamp01(t / (falls - Drop)); var high = w.at - way_ * 4.2f; Lance(high, way_, Long_ * .8f, .55f * r, 1 - S(0, .8f, r), w.own); Shaft(w.at, high, .13f, 1 - S(.2f, 1, r), w.own, .3f, -1); return; }          // it gathers in the air above the place
        float d = S(-Drop, 0, since); var tip = Vector3.Lerp(w.at - way_ * 4.2f, w.at + way_ * .25f, d); Shaft(tip, tip - way_ * 7, .65f * (1 - .5f * S(0, .5f, since)), S(.02f, .55f, since), w.own + 1, .9f, -1.6f); Lance(tip, way_, Long_, .58f, S(.45f, 1.15f, since), w.own);
        if (since <= 0) return; float o = Out(since / .5f); Wave(w.at, .25f + (w.wide - .25f) * o, 1.25f * (1 - .5f * o), S(.20f, .68f, since), w.own); if (since > .07f) Wave(w.at, .2f + (core * 1.2f - .2f) * Out((since - .07f) / .4f), 1.5f * (1 - .5f * S(.05f, .6f, since)), S(.25f, .70f, since), w.own + 6); const int Long = 12;
        for (int i = 0; i < 11; i++) { float a = i * .571f + w.own, l = w.wide * (.8f + .25f * Any(i, w.own)); var r = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)); var s = new Vector3(-r.z, 0, r.x); for (int k = 0; k < Long; k++) { float x = Mathf.Lerp(S(.15f, .8f, since), Out(since / .30f), k / (Long - 1f)); way[k] = w.at + r * (l * x) + s * (.12f * Mathf.Sin(x * 8 + i * 2)) + Vector3.up * .07f; } Stream(Long, .14f, false, S(.35f, .85f, since), w.own + i * 3, 1); }
        Feathers(w.at, 16, w.wide * .8f, 2.0f, since - .2f, 1.1f, w.own, .12f); Flies(w.at + Vector3.up * .3f, 26, 1, 5.0f, 4.2f, since, .9f, w.own, .075f);
    }

    static void Soars(One w)
    {
        float t = w.age, up = t / .42f, o = Out(t / .5f); Shaft(w.at, w.at + Vector3.up * 6.5f, .55f * (1 - .5f * S(.2f, .9f, t)), Mathf.Max(1 - S(0, .12f, t), S(.30f, .90f, t)), w.own, 1); const int Long = 18;
        for (int i = 0; i < 3; i++) { float head = Out(up) * 5.5f, tail = S(.15f, .8f, t) * 5.5f; for (int k = 0; k < Long; k++) { float y = Mathf.Lerp(tail, head, k / (Long - 1f)), a = i * 2.094f + y * 1.5f + t * 4; way[k] = w.at + new Vector3(Mathf.Cos(a) * .42f, .1f + y, Mathf.Sin(a) * .42f); } Stream(Long, .16f, false, S(.45f, .92f, t), w.own + i * 3); }
        Wave(w.at, .3f + 1.5f * o, .55f * (1 - .4f * o), S(.18f, .55f, t), w.own); Feathers(w.at, 14, 1.5f, 1.9f, t - .05f, .85f, w.own, .12f); Flies(w.at + Vector3.up * .3f, 14, 1, 2.6f, 3.0f, t, .7f, w.own, .06f);
    }

    static void Descends(One w)
    {
        float t = w.age, falls = w.size, since = t - falls; var sky = w.at + Vector3.up * 7.5f; Patch(w.at, w.wide, true, Mathf.Max(1 - S(0, falls * .9f, t), S(falls + .45f, w.life, t)), w.own, since > 0 ? Mathf.Clamp01(1 - since * 2.4f) : 0); if (since < 0) { float r = Mathf.Clamp01(t / falls); Shaft(w.at, sky, .14f + .20f * r, 1 - S(0, .7f, r), w.own, .9f, -1); Hoop(w.at + Vector3.up * .08f, Vector3.up, w.wide * Mathf.Lerp(1, .55f, r), .15f, false, 1 - S(0, .4f, r), w.own + 3, .2f * r); }
        if (t > falls - .14f) { float d = S(falls - .14f, falls, t); Shaft(Vector3.Lerp(sky, w.at, d), sky, .85f * (1 - .55f * S(0, .5f, since)), S(.02f, .60f, since), w.own + 1, .8f, -1.4f); }
        if (since <= 0) return; float o = Out(since / .55f); Wave(w.at, .3f + (w.wide - .3f) * o, 1.15f * (1 - .5f * o), S(.22f, .72f, since), w.own); if (since > .08f) Wave(w.at, .2f + (w.wide * .70f - .2f) * Out((since - .08f) / .6f), .70f * (1 - .4f * S(.1f, .7f, since)), S(.36f, .85f, since), w.own + 6);
        const int Long = 12; for (int i = 0; i < 9; i++) { float a = i * .698f + w.own, l = w.wide * (.75f + .25f * Any(i, w.own)); var r = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)); var s = new Vector3(-r.z, 0, r.x); for (int k = 0; k < Long; k++) { float x = Mathf.Lerp(S(.15f, .8f, since), Out(since / .35f), k / (Long - 1f)); way[k] = w.at + r * (l * x) + s * (.10f * Mathf.Sin(x * 7 + i * 2)) + Vector3.up * .07f; } Stream(Long, .13f, false, S(.35f, .85f, since), w.own + i * 3, 1); }          // rays of light over the ground
        Feathers(w.at, 18, w.wide * .85f, 2.2f, since, 1.2f, w.own, .13f); Flies(w.at + Vector3.up * .3f, 24, 1, 4.6f, 3.8f, since, .9f, w.own, .07f);
    }

    static void Bashes(One w)
    {
        float t = w.age / w.life; var n = (w.from + near * .5f).normalized; for (int i = 0; i < 2; i++) Hoop(w.at + w.from * (.12f + .35f * Out(t * 1.8f) * i), n, .28f + (.42f + .18f * i) * Out(t * 1.7f - .15f * i), .13f, false, S(.22f, .90f, t), w.own + i * 4, .16f * (1 - t)); Tile(w.at, .36f * Mathf.Sin(Mathf.PI * Mathf.Clamp01(t * 1.5f + .10f)), Spirits.Kind.Star, 0, w.own); Flies(w.at, 14, 1, 3.0f, 2.2f, w.age, .5f, w.own, .055f);
    }

    static void Cones(One w)
    {
        float t = w.age / w.life, o = Out(t * 2.2f), gone = S(.28f, 1, t), half = w.size * .5f; var side = Vector3.Cross(Vector3.up, w.from); var foot = w.at; foot.y = .07f; const int Long = 24;
        if (Spirits.Fits(Long * 2 + 2)) for (int k = 0; k <= Long; k++) { float x = k / (float)Long, a = Mathf.Lerp(-half, half, x); var r = w.from * Mathf.Cos(a) + side * Mathf.Sin(a); Spirits.Pair(foot + r * .30f, foot + r * w.wide, x, Spirits.Kind.Fan, clock, gone, w.own, o, w.size * w.wide, k > 0); }
        // The head of the spear, once from one edge to the other, and the wave it drives before it.
        Crescent(w.at + Vector3.up * .45f, w.from, side, -half, half, w.wide * (.62f + .30f * o), w.wide * .30f, false, Out(t * 2.8f), S(.25f, .85f, t), w.own + 2); Flies(w.at + w.from * (w.wide * .55f) + Vector3.up * .3f, 14, 1, 2.6f, 2.0f, w.age - .06f, .5f, w.own, .055f);
    }

    static void Rays(One w)
    {
        float t = w.age, fly = w.size, d = Mathf.Clamp01(t / fly), gone = S(fly, fly + .46f, t); var tip = Vector3.Lerp(w.from, w.at, d); var way_ = (w.at - w.from).normalized; Shaft(tip, w.from, w.wide * 1.5f * (1 - .4f * S(fly * .8f, fly + .36f, t)), gone, w.own, .55f, 2); if (d < 1) Tile(tip, .30f, Spirits.Kind.Star, 0, w.own); float far = (w.at - w.from).magnitude;
        for (int i = 0; i < 2; i++) { const int Long = 30; float tail = S(fly * .8f, fly + .36f, t), head = d; if (head - tail < .02f) continue; var a0 = Spirits.Across(way_, near, Vector3.up); var b0 = Vector3.Cross(way_, a0); for (int k = 0; k < Long; k++) { float x = Mathf.Lerp(tail, head, k / (Long - 1f)), a = x * far * 2.4f + i * Mathf.PI - t * 6; way[k] = Vector3.Lerp(w.from, w.at, x) + (a0 * Mathf.Cos(a) + b0 * Mathf.Sin(a)) * (w.wide * .75f); } Stream(Long, .085f, false, gone, w.own + i * 3, .5f); }
        for (int i = 1; i < 4; i++) { float at = i / 4f, s = t - fly * at; if (s > 0 && s < .4f) Hoop(Vector3.Lerp(w.from, w.at, at), (way_ + near * .7f).normalized, w.wide * (.5f + 1.3f * Out(s / .4f)), .085f, false, S(.08f, .4f, s), w.own + i, .2f); }
    }

    static void Heavens(One w)
    {
        Loses(w); if (w.who) w.at = Fighter.Spot_(w.who); float t = w.age, ends = S(w.life - .4f, w.life, t), come = S(0, .35f, t), gone = Mathf.Max(1 - come, ends); Shaft(w.at, w.at + Vector3.up * 5.5f, .55f, Mathf.Max(1 - S(0, .2f, t), S(.35f, 1.0f, t)), w.own, 1, -1);          // the light falls on her once ..
        var head = w.at + Vector3.up * (1.62f + .6f * (1 - come) + .03f * Mathf.Sin(t * 2.2f)); Hoop(head, new Vector3(.10f, 1, -.22f).normalized, .27f, .075f, false, gone, w.own, .30f); Patch(w.at, .72f, true, gone, w.own + 3);          // .. and stays as a ring over her head and one at her feet
        const int Long = 16; for (int i = 0; i < 2; i++) { for (int k = 0; k < Long; k++) { float x = k / (Long - 1f), a = t * 1.8f + i * Mathf.PI + x * 1.9f; way[k] = w.at + new Vector3(Mathf.Cos(a) * .52f, .12f + 1.35f * x, Mathf.Sin(a) * .52f); } Stream(Long, .095f, false, Mathf.Max(gone, .15f), w.own + i * 3, 1); }
        if (t < 1.3f) Feathers(w.at, 7, .75f, 1.8f, t, 1.2f, w.own, .10f);
    }
}
