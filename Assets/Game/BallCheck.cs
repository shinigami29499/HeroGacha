using System;
using System.Collections;
using System.IO;
using System.Linq;
using UnityEngine;

/// <summary>Only for checks (Autopilot.Touch): the Fire Dome has to be a perfect ball, cut off by the ground, in every view. Everything stands still, the dome alone is drawn at the left edge, in the middle and at the right edge of the picture, from near and from far, while it rises, stands and is struck (at the end its plates fly apart). The fire of the new shell climbs up from the ground, so while that one rises only its width counts (Storm.On). Its outline is measured in the finished picture: height against width; upwards it is as high as its radius, downwards as far as the front of its circle on the ground. Pictures ball0 to ball2. About 20 s.</summary>
public static class BallCheck
{
    const float Allowed = .03f; static string Say(bool ok) => ok ? "ok" : "WRONG";

    public static IEnumerator Run(StringWriter log, string folder, Func<Texture2D, float> mean)
    {
        bool auto = Hero.Auto, plain = Hero.Plain, paused = Fx.Paused; int sky = Weather.Kind; Hero.Auto = false; Hero.Plain = true; Fx.Unstarred = true; Weather.Set(0); for (float t = 0; t < 2; t += Time.deltaTime) { foreach (var f in Fighter.All) f.Leave(1); yield return null; }          // the stars over the stunned turn on while the game stands still, and would count as part of the ball
        var cam = Camera.main; var end = new WaitForEndOfFrame(); var photo = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false); var look = new MaterialPropertyBlock(); int w = photo.width, h = photo.height; var moves = new bool[w * h]; string[] names = { "left", "middle", "right" };
        for (int far = 0; far < 2; far++)
        {
            Fx.Paused = false; FollowCam.Wide = far == 1 ? 99 : 0; for (int i = 0; i < 90; i++) yield return null;
            // Nobody acts any more, so that shots and leaps are over before the picture is taken.
            float next = 0; for (float t = 0; t < 4.5f; t += Time.deltaTime) { bool again = t >= next; if (again) next += .5f; foreach (var f in Fighter.All.ToArray()) { f.Leave(1); if (again && f.Alive && !f.Safe) f.Fresh().Stagger(Vector3.zero, .9f); } yield return null; }
            // Everybody goes to the back, so that nobody hides a part of the outline.
            int n = 0; foreach (var f in Fighter.All.ToArray()) if (f is Ranked r) r.Put(new Vector3(-6 + 12f * n++ / Mathf.Max(1, Fighter.All.Count - 1), 0, Fighter.Back - .1f)); Fx.Paused = true; for (int i = 0; i < 180; i++) yield return null;
            yield return end; mean(photo); var empty = photo.GetRawTextureData<byte>().ToArray(); yield return HitCheck.Restless(empty, mean, photo, moves);
            float cut = Fx.BallHigh / Fx.BallWide, tall = 1 + cut * cam.transform.up.y - Mathf.Sqrt(1 - cut * cut) * cam.transform.forward.y, size = (cam.WorldToScreenPoint(cam.transform.position + cam.transform.forward * 12 + cam.transform.up * Fx.BallWide) - cam.WorldToScreenPoint(cam.transform.position + cam.transform.forward * 12)).magnitude * 1.12f;          // half the ball on the screen, a little more than it will be
            for (int place = 0; place < 3; place++)
            {
                var spot = new Vector3(place == 0 ? size + 6 : place == 1 ? w * .5f : w - size - 6, h * .52f, 0); var ray = cam.ScreenPointToRay(spot); var at = ray.GetPoint(-ray.origin.y / ray.direction.y); string all = ""; float worst = 0; bool whole = true; yield return null; yield return end; mean(photo); empty = photo.GetRawTextureData<byte>().ToArray();
                foreach (var (name, up, struck, worn) in new[] { ("rising", .2f, 0f, 0f), ("half", .5f, 0f, 0f), ("up", 1f, 0f, 0f), ("struck", 1f, 1f, 0f), ("worn", 1f, 0f, 1f) })
                {
                    for (int i = 0; i < 2; i++) { yield return null; Fx.Smooth = true; Fx.Ball(at, 30, 5, up, 0, struck, at + new Vector3(.9f, .7f, -.2f), look, false, worn); Fx.Smooth = false; } yield return end; mean(photo); var now = photo.GetRawTextureData<byte>(); if (far == 0 && name == "up") File.WriteAllBytes($"{folder}/ball{place}.png", photo.EncodeToPNG());
                    int wide = Side(now, empty, true, spot, size * 1.35f), high = Side(now, empty, false, spot, size * 1.35f); float off = wide > 0 ? Mathf.Abs(high / (wide * .5f * tall) - 1) : 1; if (!Storm.On || up >= 1) worst = Mathf.Max(worst, off); whole &= wide > size * 1.4f; all += $" {name} {wide}x{high}";
                }
                log.WriteLine($"ball, {(far == 0 ? "near" : "far")}, {names[place]}:{all}; height at most {worst * 100:0.0} % off that of a true ball {Say(worst <= Allowed && whole)}"); for (int i = 0; i < 3; i++) yield return null;
            }

            // From the middle of the ball outwards to the last row or column in which something is new; behind a gap it is something else. Bloom around it is too weak to count.
            int Side(Unity.Collections.NativeArray<byte> now, byte[] was, bool across, Vector3 mid, float near)
            {
                int x0 = Mathf.Max(0, (int)(mid.x - near)), x1 = Mathf.Min(w, (int)(mid.x + near)), y0 = Mathf.Max(0, (int)(mid.y - near)), y1 = Mathf.Min(h, (int)(mid.y + near)), from = across ? x0 : y0, to = across ? x1 : y1, start = (int)(across ? mid.x : mid.y), first = start, last = start, gap = (int)(near * .06f); bool New(int a) { int many = 0; for (int b = across ? y0 : x0; b < (across ? y1 : x1) && many < 3; b++) { int p = across ? b * w + a : a * w + b, i = p * 3; if (!moves[p] && Mathf.Abs(now[i] - was[i]) + Mathf.Abs(now[i + 1] - was[i + 1]) + Mathf.Abs(now[i + 2] - was[i + 2]) > 110) many++; } return many >= 3; }
                for (int a = start; a < to && a - last <= gap; a++) if (New(a)) last = a; for (int a = start; a >= from && first - a <= gap; a--) if (New(a)) first = a; return last - first + 1;
            }
        }
        UnityEngine.Object.Destroy(photo); FollowCam.Wide = 0; Fx.Paused = paused; Fx.Unstarred = false; Hero.Auto = auto; Hero.Plain = plain; Weather.Set(sky); for (int i = 0; i < 10; i++) yield return null;
    }
}
