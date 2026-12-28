using UnityEngine;

/// <summary>The shell of Lin's Fire Dome as one smooth ball of fire up which round tongues climb (owner, 29 December 2026, with a picture: "lin can u do bomb like this? if not keep current"). Firedome.shader draws it: two draws, the half behind her and the half before her, instead of the three of the plates. Size, outline, times and rules are those of Fx.Shine.</summary>
public static class Storm
{
    /// <summary>The switch: false draws the plates of cooled lava as before; the owner may want them back, so they stay ("keep old dom if i want revert"). On since the films of 29 December 2026: whoever is inside is seen, also where two domes overlap, and the ball is closed all round (Teams/vfx.md).</summary>
    public static bool On = true;

    const int Around = 48, Down = 14;
    static Material far, near; static Mesh shell; static bool missing;

    /// <summary>How fast the bands run, in rounds of a fifth of the ball for each second: slower with the wear, a push from every blow, and at the calm end faster and faster.</summary>
    public static float Pace(float worn, float struck, float apart, bool burst) => Mathf.Lerp(.55f, .16f, worn) + .9f * struck + (apart > 0 && !burst ? 1.2f + 3.2f * apart : 0);

    /// <summary>Draws the shell for one picture; look holds everything the shader wants, as for the plates. False: it cannot, so the plates have to.</summary>
    public static bool Draw(Vector3 mid, float r, MaterialPropertyBlock look)
    {
        if (!On || missing) return false;
        if (!far)
        {
            var shader = Resources.Load<Shader>("Firedome"); if (!shader || !shader.isSupported) { missing = true; Debug.LogWarning("Firedome.shader is missing, the plates stay"); return false; }
            far = new Material(shader) { renderQueue = 2990 }; near = new Material(shader) { renderQueue = 3012 }; far.SetFloat("_Side", 1); near.SetFloat("_Side", 2); shell = Shell();
        }
        var place = Matrix4x4.TRS(mid, Quaternion.identity, Vector3.one * r);          // never turned: the slant of the bands belongs to the picture, only the bands run
        Graphics.DrawMesh(shell, place, far, 0, null, 0, look, false, false); Graphics.DrawMesh(shell, place, near, 0, null, 0, look, false, false); return true;
    }

    /// <summary>A ball of radius 1 down to the ground.</summary>
    static Mesh Shell()
    {
        float low = Mathf.Acos(-Fx.BallHigh / Fx.BallWide); var v = new Vector3[(Around + 1) * (Down + 1)]; var tri = new int[Around * Down * 6]; int t = 0;
        for (int i = 0; i <= Around; i++)
            for (int k = 0; k <= Down; k++)
            {
                float a = i * Mathf.PI * 2 / Around, b = low * k / Down; int q = i * (Down + 1) + k; v[q] = new Vector3(Mathf.Cos(a) * Mathf.Sin(b), Mathf.Cos(b), Mathf.Sin(a) * Mathf.Sin(b));
                if (i == Around || k == Down) continue; int n = q + Down + 1; tri[t++] = q; tri[t++] = n; tri[t++] = q + 1; tri[t++] = q + 1; tri[t++] = n; tri[t++] = n + 1;
            }
        return new Mesh { name = "Fire Dome", vertices = v, triangles = tri, bounds = new Bounds(Vector3.zero, Vector3.one * 3.5f) };
    }
}
