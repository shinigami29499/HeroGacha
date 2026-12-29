using System.Collections.Generic;
using UnityEngine;

/// <summary>The light behind the heroes: a ring of small quiet flames on the floor with a warm pool of light between them, as many flames as there are lights left, so that one can count them. Chapter 6: each enemy who gets through puts one out. Chapter 8: each blow nobody stopped tears one off, and it flies into the Lantern Eater.
/// Looks only; the rules are the fight lead's (Trial.cs). All of it goes into the one mesh of the live fire (Pyre.cs), so it costs no draw of its own.</summary>
[DefaultExecutionOrder(400)]
public class Lanterns : MonoBehaviour
{
    class Flight { public Vector3 from, last; public Transform into; public float age, high, own; public readonly Vector3[] way = new Vector3[10]; public int kept; }
    const int Most = 8; const float Ring = .62f, Tall = .32f, Goes = .45f, Flies = .80f, Swells = .30f;          // metres; seconds a flame takes to go out, a light to fly, and it glows inside the body
    static readonly float[] burns = new float[Most]; static readonly List<Flight> flights = new();
    static Lanterns one; static Vector3 place; static int left_, of_, asked = -9; static float pool;

    static bool Wake() { if (!Pyre.Wake()) return false; if (!one) one = new GameObject("Lanterns").AddComponent<Lanterns>(); return true; }
    void Awake() { flights.Clear(); asked = -9; pool = 0; System.Array.Clear(burns, 0, Most); }
    void OnDestroy() { if (one == this) one = null; }

    /// <summary>To be asked for in every picture as long as the light is there. at: its middle on the floor; left: flames that still burn; of: all of them, 8 at most.</summary>
    public static void Keep(Vector3 at, int left, int of) { if (!Wake()) return; at.y = 0; place = at; of_ = Mathf.Clamp(of, 1, Most); left_ = Mathf.Clamp(left, 0, of_); asked = Time.frameCount; }

    /// <summary>The place of the flame that goes next when so many are left.</summary>
    public static Vector3 Flame(int left) => place + Spot(Mathf.Clamp(left, 0, Most - 1));

    /// <summary>A light leaves this place and flies in a high bow into a body, where it glows up once.</summary>
    public static void Swallow(Vector3 from, Transform into)
    {
        if (!into || !Wake()) return; if (flights.Count >= Most) flights.RemoveAt(0);
        flights.Add(new Flight { from = from + Vector3.up * .2f, last = into.position, into = into, high = 1.5f, own = Random.Range(0, 50f) });
    }

    static Vector3 Spot(int i) { float a = 1.5708f + i * 6.2832f / Mathf.Max(1, of_); return new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)) * Ring; }

    void LateUpdate()
    {
        float dt = Time.deltaTime; if (asked >= Time.frameCount - 1) Stand(dt);
        for (int i = flights.Count - 1; i >= 0; i--) if (!Fly(flights[i], dt)) flights.RemoveAt(i);
    }

    static readonly int lamp = Glows.New(1);
    static void Stand(float dt)
    {
        float share = left_ / (float)of_, time = Time.time; pool = Mathf.MoveTowards(pool, share, dt * 1.2f);
        // The pool gets dimmer and smaller with every light that is lost.
        float wide = 2 * Ring * Mathf.Lerp(1.3f, 2.2f, pool), breath = 1 + .05f * Mathf.Sin(time * 1.9f); Pyre.Floor(place, wide, wide, .75f * pool * breath); Glows.Put(lamp, place + Vector3.up * .5f, wide * .55f, new Color(1, .56f, .18f), .8f * pool * breath);
        for (int i = 0; i < of_; i++)
        {
            bool on = i < left_; float was = burns[i]; burns[i] = Mathf.MoveTowards(was, on ? 1 : 0, dt / Goes); var foot = place + Spot(i);
            if (!on && was >= 1) Pyre.Smoke(foot + Vector3.up * .22f, Vector3.up * .40f, .34f, 1.3f, .1f);          // it has just gone out: one wisp of smoke
            float k = burns[i]; if (k <= .01f) continue; float own = i * 5.3f + 1.7f;
            // The last one flutters: one more and it is over.
            float uneasy = left_ == 1 ? .30f : .07f, high = Tall * (.35f + .65f * k) * (1 + uneasy * Mathf.Sin(time * 7 + own) + uneasy * .6f * Mathf.Sin(time * 12.3f + own * 2)); var lean = Vector3.right * (.03f * Mathf.Sin(time * 2.1f + own));
            Pyre.Glow(foot + Vector3.up * .14f, .75f * k, .34f * k, .05f); Pyre.Lick(foot, foot + Vector3.up * high + lean, .085f * (.4f + .6f * k), own, 0, k, .55f);
        }
    }

    static bool Fly(Flight f, float dt)
    {
        f.age += dt; if (f.into) f.last = f.into.position + Vector3.up * (.62f * f.into.lossyScale.y);          // the middle of the body, also while it walks on
        if (f.age >= Flies)
        {
            float u = (f.age - Flies) / Swells; if (u >= 1) return false; float size = f.into ? f.into.lossyScale.y : 1;
            Pyre.Glow(f.last, (.9f + 1.1f * u) * size, .95f * (1 - u) * (1 - u), -.45f * size); return true;
        }
        // Torn off slowly, then faster and faster.
        float t = f.age / Flies, go = t * t * (1.6f - .6f * t); var at = Vector3.Lerp(f.from, f.last, go) + Vector3.up * (f.high * 4 * go * (1 - go));
        for (int i = f.way.Length - 1; i > 0; i--) f.way[i] = f.way[i - 1]; f.way[0] = at; f.kept = Mathf.Min(f.kept + 1, f.way.Length);
        if (f.kept > 2) Pyre.Ribbon(f.way, f.kept, .085f, f.own, 0, .95f);
        Pyre.Glow(at, .80f, .70f, -.1f); Pyre.Glow(at, .26f, 1, -.15f); return true;
    }
}
