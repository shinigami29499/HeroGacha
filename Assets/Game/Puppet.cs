using System;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>A drawing that moves: all its layers out of one packed picture, one net over them, drawn at once. Tools/moving.py makes both files and has worked out how every point of the net moves,
/// as a sum of swings with 1 to N turns in a loop; so the end always fits the beginning. Nothing here knows what is drawn: a new hero needs only the two files.</summary>
public class Puppet
{
    enum Kind : byte { Whole, Sweep, Lid, Lash, Rest, Fire }          // Sweep: a light that runs round; Lid, Lash, Rest: the three parts of an eye that shuts; Fire: Puppet.shader works out the flames
    struct Spot { public float x, y, u, v, a, b; public byte red, green, blue, alpha; public Kind kind; public byte turns; public ushort group; }          // a, b: Sweep: where on the round and how wide; eye: the way down; Fire: how much later
    struct Bit { public int first; public float[] v; }                // a petal or a grain of dust, see drift() in moving.py
    /// <summary>One point as the shader gets it. tile: place in the packed picture (Fire: place in the flames), how much it covers what is behind (0 only adds light, 2 = Fire), how much later.</summary>
    public struct Point { public Vector3 at; public Color32 colour; public Vector4 tile; }

    public readonly float Seconds, Start; public readonly int Points; public readonly Vector4 Flame, Noise; public readonly ushort[] Order;          // Start: the moment that looks like the still drawing, 0 to 1
    readonly float wide, high, down, shut, up, size; readonly int most, steps; readonly float[] blinks, cover; readonly float[][] power; readonly Spot[] spots; readonly short[] swings; readonly Bit[] bits; readonly float[] turn, now;

    public Puppet(byte[] file)
    {
        using var r = new BinaryReader(new MemoryStream(file)); if (r.ReadInt32() != 0x31505550) throw new InvalidDataException("not made by moving.py");
        float[] Some(int n) { var a = new float[n]; for (int i = 0; i < n; i++) a[i] = r.ReadSingle(); return a; } Vector4 Four() { var a = Some(4); return new(a[0], a[1], a[2], a[3]); }
        wide = r.ReadSingle(); high = r.ReadSingle(); Seconds = r.ReadSingle(); Start = r.ReadSingle(); most = r.ReadInt32(); steps = r.ReadInt32(); int groups = r.ReadInt32();
        down = r.ReadSingle(); shut = r.ReadSingle(); up = r.ReadSingle(); blinks = Some((int)r.ReadSingle()); Flame = Four(); Noise = Four();
        cover = new float[groups]; power = new float[groups][]; now = new float[groups]; for (int i = 0; i < groups; i++) { cover[i] = r.ReadSingle(); power[i] = Some(steps); }
        Points = r.ReadInt32(); int corners = r.ReadInt32(), loose = r.ReadInt32(); size = r.ReadSingle(); spots = new Spot[Points]; swings = new short[Points * most * 4]; turn = new float[most * 2];
        for (int i = 0, k = 0; i < Points; i++)
        {
            spots[i] = new Spot { x = r.ReadSingle(), y = r.ReadSingle(), u = r.ReadSingle(), v = r.ReadSingle(), a = r.ReadSingle(), b = r.ReadSingle(), red = r.ReadByte(), green = r.ReadByte(), blue = r.ReadByte(), alpha = r.ReadByte(), kind = (Kind)r.ReadByte(), turns = r.ReadByte(), group = r.ReadUInt16() };
            for (int j = 0; j < most * 4; j++) swings[k++] = r.ReadInt16();
        }
        Order = new ushort[corners]; for (int i = 0; i < corners; i++) Order[i] = r.ReadUInt16(); bits = new Bit[loose]; for (int i = 0; i < loose; i++) bits[i] = new Bit { first = r.ReadInt32(), v = Some(25) };
    }

    /// <summary>The moments at which the eyes begin to shut, 0 to 1.</summary>
    public float[] Blinks => blinks;
    static float Step(float a, float b, float x) { x = Mathf.Clamp01((x - a) / (b - a)); return x * x * (3 - 2 * x); }
    /// <summary>How far the eyes are shut at this moment, 0 to 1.</summary>
    public float Shut(float u) { float c = 0; foreach (float b in blinks) { float t = u - b; if (t <= 0 || t >= down + shut + up) continue; c = t < down ? Step(0, down, t) : t < down + shut ? 1 : 1 - Step(0, up, t - down - shut); } return c; }

    /// <summary>Works out all points for this moment of the loop, 0 to 1. The card reaches from 0 to 1 in both directions, y upwards.</summary>
    public void Pose(float u, Point[] into)
    {
        const float Tau = Mathf.PI * 2; for (int k = 0; k < most; k++) { turn[2 * k] = Mathf.Cos(Tau * (k + 1) * u) * size; turn[2 * k + 1] = Mathf.Sin(Tau * (k + 1) * u) * size; }
        float at = u * steps, part = at - Mathf.Floor(at); int one = (int)at % steps, two = (one + 1) % steps; for (int i = 0; i < now.Length; i++) now[i] = Mathf.Lerp(power[i][one], power[i][two], part);
        float c = Shut(u), lid = Mathf.Min(1, c * 12), lash = lid * Step(.04f, .34f, c), rest = Step(.72f, 1, c), sx = 1 / wide, sy = 1 / high; int row = most * 4;
        for (int i = 0; i < spots.Length; i++)
        {
            ref readonly var s = ref spots[i]; float x = s.x, y = s.y, a = s.alpha * now[s.group], z = cover[s.group], later = 0; for (int k = 0, j = i * row; k < s.turns; k++, j += 4) { float p = turn[2 * k], q = turn[2 * k + 1]; x += swings[j] * p + swings[j + 2] * q; y += swings[j + 1] * p + swings[j + 3] * q; }
            switch (s.kind)
            {
                case Kind.Sweep: float d = s.a - u; d = (d - Mathf.Round(d)) / s.b; a *= Mathf.Exp(-d * d); break;
                case Kind.Lid: a *= lid; x += s.a * c; y += s.b * c; break; case Kind.Lash: a *= lash; x += s.a * c; y += s.b * c; break; case Kind.Rest: a *= rest; break;
                case Kind.Fire: z = 2; later = s.a; break;
            }
            into[i].at = new Vector3(x * sx, 1 - y * sy, 0); into[i].colour = new Color32(s.red, s.green, s.blue, (byte)(Mathf.Clamp(a, 0, 255) + .5f)); into[i].tile = new Vector4(s.u, s.v, z, later);
        }
        foreach (var b in bits)
        {
            var v = b.v; float q = u * v[5] + v[4]; q -= Mathf.Floor(q); float swing = Mathf.Sin(Tau * v[8] * u + v[9]), x = v[0] + v[2] * q + v[7] * swing, y = v[1] + v[3] * q, big = v[6] * (1 - v[12] * q), flat = v[13] > 0 ? .55f + .45f * Mathf.Abs(Mathf.Cos(v[22] * u + v[9])) : 1, angle = v[10] + v[11] * swing, a = v[14] * Mathf.Pow(Mathf.Sin(Mathf.PI * q), v[15]);
            if (v[18] > 0) { float dx = (x - v[16]) / v[18], dy = (y - v[17]) / v[19]; a *= Step(v[20], v[21], Mathf.Sqrt(dx * dx + dy * dy)); }
            float cs = Mathf.Cos(angle), sn = Mathf.Sin(angle), w = big * v[23], h = big * v[24] * flat; var dye = new Color32(255, 255, 255, (byte)(Mathf.Clamp01(a) * 255 + .5f));
            for (int i = 0; i < 4; i++) { float p = i is 1 or 2 ? w : -w, r = i > 1 ? h : -h; ref var t = ref into[b.first + i]; t.at = new Vector3((x + p * cs - r * sn) * sx, 1 - (y + p * sn + r * cs) * sy, 0); t.colour = dye; }
        }
    }
}

/// <summary>Draws a Puppet into a picture of its own. The picture holds the colours as painted (not linear), for so the layers were painted over each other; Slab.painted turns them for the screen.</summary>
public class Stage
{
    static readonly VertexAttributeDescriptor[] Form = { new(VertexAttribute.Position), new(VertexAttribute.Color, VertexAttributeFormat.UNorm8, 4), new(VertexAttribute.TexCoord0, VertexAttributeFormat.Float32, 4) };
    public readonly Puppet Who; public RenderTexture Into; readonly Mesh mesh; readonly Material look; readonly Puppet.Point[] points; readonly CommandBuffer orders;
    /// <summary>window: the part of the card that is seen, 0 to 1, y upwards; only this is drawn. wide, high: the picture for it.</summary>
    public Stage(Puppet who, Texture layers, Shader shader, int wide, int high, Rect window)
    {
        Who = who; Into = new RenderTexture(wide, high, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear) { name = "Film", useMipMap = false }; look = new Material(shader) { mainTexture = layers, hideFlags = HideFlags.DontSave }; look.SetVector("_Flame", who.Flame); look.SetVector("_Noise", who.Noise); look.SetVector("_Window", new Vector4(window.x, window.y, window.width, window.height));
        points = new Puppet.Point[who.Points]; mesh = new Mesh { hideFlags = HideFlags.DontSave, name = "Puppet" }; mesh.MarkDynamic(); mesh.SetVertexBufferParams(points.Length, Form); mesh.SetIndexBufferParams(who.Order.Length, IndexFormat.UInt16); mesh.SetIndexBufferData(who.Order, 0, 0, who.Order.Length);
        // Unity is told not to look at the points, so it has to be told how many there are and how far they reach; otherwise it takes the net for empty.
        var all = new Bounds(Vector3.zero, Vector3.one * 1e4f); mesh.subMeshCount = 1; mesh.SetSubMesh(0, new SubMeshDescriptor(0, who.Order.Length) { firstVertex = 0, baseVertex = 0, vertexCount = points.Length, bounds = all }, MeshUpdateFlags.DontRecalculateBounds | MeshUpdateFlags.DontValidateIndices); mesh.bounds = all;
        // A list of orders of its own depends on no camera and on nothing that URP has left behind. The shader places the points by itself.
        orders = new CommandBuffer { name = "Puppet" }; orders.SetRenderTarget(Into); orders.ClearRenderTarget(false, true, Color.black); orders.DrawMesh(mesh, Matrix4x4.identity, look, 0, 0);
    }
    public void Draw(float u)
    {
        Who.Pose(u, points); mesh.SetVertexBufferData(points, 0, 0, points.Length, 0, MeshUpdateFlags.DontRecalculateBounds | MeshUpdateFlags.DontValidateIndices); look.SetFloat("_Moment", u);
        var old = RenderTexture.active; Graphics.ExecuteCommandBuffer(orders); RenderTexture.active = old;
    }
    /// <summary>Gives back all but the picture, which may still be seen.</summary>
    public void Close() { orders.Release(); UnityEngine.Object.Destroy(mesh); UnityEngine.Object.Destroy(look); }
}
