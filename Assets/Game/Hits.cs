using System;
using UnityEngine;

/// <summary>The sign of every blow that lands. Lin's fire: one round ball without points or sparks, and puffs of smoke (Pyre.Puffs). All others: a small bright core at the place of contact, a thin bow of pressure, tongues of flame that shoot off the way of the blow, sparks, a wisp of smoke; never left out. The rules call Land and Guard; what is where, how large and how long stands here, the drawing in Hitmarks and Hit.shader.
/// There are never more than Most, all made in advance. If all are in use, the smallest and oldest gives way. It is read by shape and movement and is not brighter than the fire around it, so it needs no limit like the stars of light (Fx.Solid).</summary>
public static class Hits
{
    /// <summary>Flinch: a usual blow. Stop: it stops the body for a moment. Strong: the last of a chain, critical, deadly, a shot sent back. Heavy: throws the body, counter, giants, lightning. Great: an ultimate. Block: stopped by arms or barrier, not a hit. The shader knows sizes and looks by their number (HitShape.hlsl). Stroke: what a critical blow of fist or foot shows on top of its sign: a flash and one broad curved stroke.</summary>
    public enum Size { Flinch, Stop, Strong, Heavy, Great, Block, Stroke }
    /// <summary>Cold: lightning and the arms of a hero that stop a blow. Unquiet: everything the enemies do, in the blue-green of the light they carry; nobody else has it, and they have no fire and no gold. Water: Lielle, the grey blue of her rapier (Slash.shader). Ice, Steel, Night: Isveig, Severine and Nashira; their signs are not drawn here but by Crafts.cs, which hears of them through Signed.</summary>
    public enum Look { Fire, Cold, Holy, Seal, Unquiet, Water, Herb, Ice, Steel, Night }
    /// <summary>What kind of blow: every one of a chain opens its flames in another way, the last one the widest.</summary>
    public enum Form { Straight, Swung, Knee, Kick, Last, Giant }

    public const int Most = 32;
    /// <summary>One sign. lit: how much fire the one who struck has (Hero.Flare). way: where the blow goes; wide: metres from the place of contact to the end of a long tongue, about.</summary>
    public class Mark { public bool on; public Size size; public Look look; public Form form; public Vector3 at, way; public float age, life, wide, own, lit; }
    public static readonly Mark[] All = new Mark[Most];
    static Hits() { for (int i = 0; i < Most; i++) All[i] = new Mark(); }

    /// <summary>For the checks: who was hit by whom with what, and the sign that was made. Gone: how many had to give way before their time.</summary>
    public static Action<Fighter, Fighter, Fighter.Strike, Mark> Made; public static int Gone;
    public static Action<Fighter, Mark> Signed;          // who was hit, for the signs of the three whose effects are their own
    /// <summary>The look of a hero who has effects of her own; Fire for everybody else.</summary>
    public static Look Own(Fighter f) => f is Hero { job: Job.Healer } ? Look.Herb : f is Hero { job: Job.Frost } ? Look.Ice : f is Hero { job: Job.Mage } ? Look.Night : f is Hero { job: Job.Knight or Job.Guard or Job.Wanderer, half: Hero.Half.None } ? Look.Steel : Look.Fire;
    public static int Live { get { int n = 0; foreach (var m in All) if (m.on) n++; return n; } }
    public static void Clear() { foreach (var m in All) m.on = false; }

    /// <summary>A usual blow covers about a third of the body, a strong or heavy one at most two thirds, only the giant fist and the slam more: the fighters have to stay readable in a crowd.</summary>
    static float Wide(Size s) => s switch { Size.Flinch => .42f, Size.Stop => .44f, Size.Strong => .48f, Size.Heavy => .50f, Size.Great => 1.00f, Size.Block => .46f, _ => .80f };
    static float Lasts(Size s) => s switch { Size.Flinch => .30f, Size.Stop => .34f, Size.Strong => .46f, Size.Heavy => .52f, Size.Great => .60f, Size.Block => .30f, _ => .36f };
    /// <summary>How much of a body one sign covers, 0..1 of its height. The sparks that fly on do not count.</summary>
    public static float Part(Mark m) => m.wide * Span / Tall;
    /// <summary>The drawn sign from end to end when it is largest, counted in Mark.wide (measured); height of a fighter as the camera sees it from above, in metres of the picture.</summary>
    const float Span = 1.10f, Tall = 1.16f;
    /// <summary>For Fx: the sign that was made last.</summary>
    public static Mark Newest { get; private set; }

    /// <summary>A blow has landed. impact: what it did; point: where fist, foot or shot are; away: from the one who struck to the one who is hit; tone: colour of the one who struck. Gives back the place of contact.</summary>
    public static Vector3 Land(Fighter who, Fighter by, in Fighter.Strike s, Fighter.Impact impact, Vector3 point, Vector3 away, Color tone)
    {
        var size = s.weight >= 3 ? Size.Great : s.heavy && !s.mild || by is Foe { Giant: true } ? Size.Heavy : s.heavy || s.critical || s.weight > 0 || impact == Fighter.Impact.Fall ? Size.Strong : impact == Fighter.Impact.Flinch ? Size.Flinch : Size.Stop;
        var look = s.kind switch { Texts.Kind.Burn => Look.Fire, Texts.Kind.Holy => Look.Holy, _ => by == who || by is Foe { Soldier: true } ? Look.Cold : Own(by) is var own && own != Look.Fire ? own : Of(tone) };          // by == who: lightning; and the steel of the soldiers
        var at = Contact(who, point, away); var form = Shape(s); 
        bool plain = size != Size.Great && form != Form.Giant && s.name != "giant fist" && s.kind == default; float lit = plain && by is Hero h ? h.Flare : 1, seen = Hero.Unwatched(by) ? .80f : 1;          // without stacks her blow is smaller and calmer
        var m = Put(size, look, at, away, form == Form.Giant ? 1.6f : (s.critical && size == Size.Strong ? 1.08f : 1) * Mathf.Lerp(.84f, 1, Mathf.Sqrt(lit)) * seen, form); m.lit = lit; Made?.Invoke(who, by, s, m); if (look >= Look.Ice) Signed?.Invoke(who, m); else if (plain && s.critical && s.hand && by is Hero) Stroke(who, look, at, away, m, s.freeze); return at;
    }

    /// <summary>A critical blow from close by (owner, 29 December 2026: "addd some animation for critical hit on mele as well"): from the moment it lands a short flash in the colours of the hero, strongest while the two stand still, a broad stroke with round ends along the way of the blow, dust that rolls out over the floor. More than a usual hit, less than an ultimate. Never more than three strokes at once.</summary>
    static void Stroke(Fighter who, Look look, Vector3 at, Vector3 away, Mark sign, float still)          // still: seconds the blow stands still; the stroke is at its strongest then and goes with it
    {
        int live = 0; foreach (var x in All) if (x.on && x.size == Size.Stroke) live++; if (live >= 3) return;
        Put(Size.Stroke, look, at, away, who is Foe { Giant: true } ? 1.25f : 1).life = .24f + Mathf.Clamp(still, .08f, .26f); Newest = sign; Fx.Rolled(who.transform.position);
    }

    /// <summary>A blow or shot was stopped at this place. out_: from the defender to the one who struck.</summary>
    public static void Guard(Vector3 at, Vector3 out_, bool cold, bool theirs = false) => Put(Size.Block, theirs ? Look.Unquiet : cold ? Look.Cold : Look.Fire, at, out_, cold ? 1 : 1.3f);

    /// <summary>A heavy attack is broken: the largest sign there is, in the colour of its ring, straight up out of the enemy who made it. It is gone after BreakTime seconds, also in the slow motion.</summary>
    public static void Break(Fighter who) => Put(Size.Great, Look.Seal, who.Middle, Vector3.up, 1.1f, Form.Giant).life = BreakTime;
    public const float BreakTime = .28f;

    /// <summary>A body that flies into a friend knocks it over: the sign stands between both, in the colour of the other side.</summary>
    public static void Knock(Fighter who, Vector3 way) => Put(Size.Stop, who is Hero ? Look.Unquiet : Look.Fire, Contact(who, who.Middle - way * Skin, way), way, 1);


    static Form Shape(in Fighter.Strike s) => s.weight >= 3 || s.Last ? Form.Last : s.pose == "liver" || s.basic && s.pose == "backhook" ? Form.Swung : s.name switch { "hit9" or "hit4" => Form.Swung, "hit7" => Form.Knee, "hit8" or "hit6" => Form.Kick, "hit5" => Form.Last, "giant fist" when !s.mild => Form.Giant, _ => Form.Straight };

    static Look Of(Color tone) => tone.g > tone.r ? tone.b > tone.g * 1.3f ? Look.Water : Look.Unquiet : tone.g > tone.r * .55f ? Look.Holy : Look.Fire;

    /// <summary>The place on the body that is hit. The fist may still be on its way, and one fist hits several bodies: so the place never lies away from the body, and always on the side the blow comes from.</summary>
    static Vector3 Contact(Fighter who, Vector3 point, Vector3 away)
    {
        float tall = who.transform.lossyScale.y; var mid = who.Middle; var off = point - mid; float up = Mathf.Clamp(off.y, -.40f * tall, .50f * tall); off.y = 0;
        float along = Vector3.Dot(off, away); var side = Vector3.ClampMagnitude(off - away * along, .14f * tall); var at = mid + away * Mathf.Clamp(along, -Skin * tall, -.10f * tall) + side + Vector3.up * up;
        var core = who.Trunk(at); return core + Vector3.ClampMagnitude(at - core, .32f * tall);          // a body that bends, falls or lies is not where an upright one would be
    }
    public const float Skin = .26f;                   // metres from the middle of a body to its front

    static Mark Put(Size size, Look look, Vector3 at, Vector3 way, float more, Form form = Form.Straight)
    {
        Mark m = null; float worst = -99; foreach (var x in All) { if (!x.on) { m = x; break; } float v = x.age / x.life - 2 * Rank(x.size); if (v > worst) { worst = v; m = x; } }
        if (m.on) Gone++; m.on = true; m.size = size; m.look = look; m.form = form; m.at = at; m.way = way; m.wide = Wide(size) * more; m.life = Lasts(size); m.age = 0; m.own = UnityEngine.Random.Range(0, 60f); return Newest = m;
    }
    /// <summary>Only for checks: seconds from one picture to the next for the signs alone, while everything else stands still; below 0 usual.</summary>
    public static float Hand = -1;
    static int Rank(Size s) => s is Size.Block or Size.Stroke ? 2 : 1 + (int)s;

    /// <summary>Once a picture. dt: slowed down with the game, but never quicker than real time, so that a hit can also be read at double speed. real: not slowed down, for the star of a broken attack.</summary>
    public static void Step(float dt, float real) { foreach (var m in All) if (m.on && (m.age += m.look == Look.Seal ? real : dt) >= m.life) m.on = false; }
}
