using UnityEngine;

/// <summary>How much of her fire Lin shows. It belongs to the stacks of Rising Flame (owner, 27 December 2026): none without stacks, all of it with the most she can have. Her skills keep their own fire. The drawing is in Flames, Fx and Hits.</summary>
public partial class Hero
{
    float lit; const float Kindles = 5, Dies = 2.5f;          // lit: follows the stacks softly; shares a second it grows, and goes out: all of it in 0.4 s
    /// <summary>0 bare hands .. 1 the full fire. Everybody but the warrior always has his own. A skill or a counter burns fully.</summary>
    public float Flare => job != Job.Warrior || casting || answering || Blessed ? 1 : lit;
    /// <summary>The same without the skills: only what the stacks give.</summary>
    public float Lit => job != Job.Warrior ? 1 : Blessed ? Mathf.Max(lit, .4f) : lit;

    /// <summary>Every picture.</summary>
    void Smoulder(float dt) { float want = Alive ? Stacks / (float)Most : 0; lit = Mathf.MoveTowards(lit, want, dt * (want < lit ? Dies : Kindles)); if (flames) { flames.Lit = Lit; flames.Full = casting || answering; flames.Ruled = job == Job.Warrior; flames.Part = this == One ? 1 : .8f; } }

    /// <summary>Only for checks: so many stacks now; what burns on her: the hotter fist, the hotter foot, burning steps so far.</summary>
    public void Stack(int n) { for (int i = 0; i < Most; i++) ends[i] = i < n ? Time.time + Fresh : 0; }
    public float Treading => flames ? flames.Tread : 0;
    public (float fists, float feet, int steps) Burning => flames ? (flames.Heat(0), flames.Heat(2), flames.Steps) : default;
}
