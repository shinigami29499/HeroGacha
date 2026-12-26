using System;
using UnityEngine;

/// <summary>The sign of every blow that lands: one drawn burst of curling flame at the place of contact, never left out. The rules call Land, Guard and Drip; what is where, how large and how long stands here, the drawing in Hitmarks and Hit.shader.
/// There are never more than Most, all made in advance. If all are in use, the smallest and oldest gives way. It is read by shape and movement and is not brighter than the fire around it, so it needs no limit like the stars of light (Fx.Solid).</summary>
public static class Hits
{
    /// <summary>Flinch: a usual blow. Stop: it stops the body for a moment. Strong: the last of a chain, critical, deadly, a shot sent back. Heavy: throws the body, counter, giants, lightning. Great: an ultimate. Block: stopped by arms or barrier, not a hit. Drop: poison at work, not a hit.</summary>
    public enum Size { Flinch, Stop, Strong, Heavy, Great, Block, Drop }
    public enum Look { Fire, Cold, Holy, Venom }

    public const int Most = 32;
    /// <summary>One sign. way: where the blow goes; wide: metres from the place of contact to the end of a long tongue, about.</summary>
    public class Mark { public bool on; public Size size; public Look look; public Vector3 at, way; public float age, life, wide, own; }
    public static readonly Mark[] All = new Mark[Most];
    static Hits() { for (int i = 0; i < Most; i++) All[i] = new Mark(); }

    /// <summary>For the checks: who was hit by whom with what, and the sign that was made. Gone: how many had to give way before their time.</summary>
    public static Action<Fighter, Fighter, Fighter.Strike, Mark> Made; public static int Gone;
    public static int Live { get { int n = 0; foreach (var m in All) if (m.on) n++; return n; } }
    public static void Clear() { foreach (var m in All) m.on = false; }

    static float Wide(Size s) => s switch { Size.Flinch => .38f, Size.Stop => .44f, Size.Strong => .64f, Size.Heavy => .84f, Size.Great => 1.05f, Size.Block => .58f, _ => .15f };
    static float Lasts(Size s) => s switch { Size.Flinch => .24f, Size.Stop => .28f, Size.Strong => .40f, Size.Heavy => .50f, Size.Great => .56f, Size.Block => .30f, _ => .60f };

    /// <summary>A blow has landed. impact: what it did; point: where fist, foot or shot are; away: from the one who struck to the one who is hit; tone: colour of the one who struck. Gives back the place of contact.</summary>
    public static Vector3 Land(Fighter who, Fighter by, in Fighter.Strike s, Fighter.Impact impact, Vector3 point, Vector3 away, Color tone)
    {
        var size = s.weight >= 3 ? Size.Great : s.heavy && !s.mild || by is Foe { Giant: true } ? Size.Heavy : s.heavy || s.critical || s.weight > 0 || impact == Fighter.Impact.Fall ? Size.Strong : impact == Fighter.Impact.Flinch ? Size.Flinch : Size.Stop;
        var look = s.kind switch { Texts.Kind.Poison => Look.Venom, Texts.Kind.Burn => Look.Fire, Texts.Kind.Holy => Look.Holy, _ => by == who ? Look.Cold : Of(tone) };          // by == who: lightning
        var at = Contact(who, point, away); var m = Put(size, look, at, away, s.critical && size >= Size.Strong ? 1.12f : 1); Made?.Invoke(who, by, s, m); return at;
    }

    /// <summary>A blow or shot was stopped at this place. out_: from the defender to the one who struck.</summary>
    public static void Guard(Vector3 at, Vector3 out_, bool cold) => Put(Size.Block, cold ? Look.Cold : Look.Fire, at, out_, cold ? 1 : 1.3f);

    /// <summary>A body that flies into a friend knocks it over: the sign stands between both, in the colour of the other side.</summary>
    public static void Knock(Fighter who, Vector3 way) => Put(Size.Stop, who is Hero ? Look.Cold : Look.Fire, Contact(who, who.Middle - way * Skin, way), way, 1);

    /// <summary>Poison at work: a small dark drop rises from the body. Called again and again.</summary>
    public static void Drip(Fighter who) => Put(Size.Drop, Look.Venom, who.Middle + new Vector3(UnityEngine.Random.Range(-.22f, .22f), UnityEngine.Random.Range(-.1f, .35f), 0), Vector3.up, UnityEngine.Random.Range(.8f, 1.2f));

    static Look Of(Color tone) => tone.g > tone.r ? Look.Cold : tone.g > tone.r * .55f ? Look.Holy : Look.Fire;

    /// <summary>The place on the body that is hit. The fist may still be on its way, and one fist hits several bodies: so the place never lies away from the body, and always on the side the blow comes from.</summary>
    static Vector3 Contact(Fighter who, Vector3 point, Vector3 away)
    {
        float tall = who.transform.lossyScale.y; var mid = who.Middle; var off = point - mid; float up = Mathf.Clamp(off.y, -.40f * tall, .50f * tall); off.y = 0;
        float along = Vector3.Dot(off, away); var side = Vector3.ClampMagnitude(off - away * along, .14f * tall); var at = mid + away * Mathf.Clamp(along, -Skin * tall, -.10f * tall) + side + Vector3.up * up;
        var core = who.Trunk(at); return core + Vector3.ClampMagnitude(at - core, .32f * tall);          // a body that bends, falls or lies is not where an upright one would be
    }
    public const float Skin = .26f;                   // metres from the middle of a body to its front

    static Mark Put(Size size, Look look, Vector3 at, Vector3 way, float more)
    {
        Mark m = null; float worst = -99; foreach (var x in All) { if (!x.on) { m = x; break; } float v = x.age / x.life - 2 * Rank(x.size); if (v > worst) { worst = v; m = x; } }
        if (m.on && m.size != Size.Drop) Gone++; m.on = true; m.size = size; m.look = look; m.at = at; m.way = way; m.wide = Wide(size) * more; m.life = Lasts(size); m.age = 0; m.own = UnityEngine.Random.Range(0, 60f); return m;
    }
    /// <summary>Only for checks: seconds from one picture to the next for the signs alone, while everything else stands still; below 0 usual.</summary>
    public static float Hand = -1;
    static int Rank(Size s) => s == Size.Drop ? 0 : s == Size.Block ? 2 : 1 + (int)s;

    /// <summary>Once a picture. dt: slowed down with the game, but never quicker than real time, so that a hit can also be read at double speed.</summary>
    public static void Step(float dt) { foreach (var m in All) if (m.on && (m.age += dt) >= m.life) m.on = false; }
}
