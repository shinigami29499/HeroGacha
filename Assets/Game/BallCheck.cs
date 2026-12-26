using System;
using System.Collections;
using System.IO;
using System.Linq;
using UnityEngine;

/// <summary>Only for checks (Autopilot.Touch): the Fire Dome has to be a perfect ball in every view. Everything stands still, the ball alone is drawn at the left edge, in the middle and at the right edge of the picture, from near and from far, while it rises, stands, is struck and goes out. Its outline is measured in the finished picture: height against width. Pictures ball0 to ball2. About 20 s.</summary>
public static class BallCheck
{
    const float Allowed = .02f; static string Say(bool ok) => ok ? "ok" : "WRONG";

    public static IEnumerator Run(StringWriter log, string folder, Func<Texture2D, float> mean)
    {
        bool auto = Hero.Auto, plain = Hero.Plain, paused = Fx.Paused; int sky = Weather.Kind; Hero.Auto = false; Hero.Plain = true; Weather.Set(0); for (float t = 0; t < 2; t += Time.deltaTime) { foreach (var f in Fighter.All) f.Leave(1); yield return null; }
        var cam = Camera.main; var end = new WaitForEndOfFrame(); var photo = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false); var look = new MaterialPropertyBlock(); int w = photo.width, h = photo.height; var moves = new bool[w * h]; string[] names = { "left", "middle", "right" };
        for (int far = 0; far < 2; far++)
        {
            Fx.Paused = false; FollowCam.Wide = far == 1 ? 99 : 0; for (int i = 0; i < 90; i++) yield return null;
            // Everybody goes to the back, so that nobody hides a part of the outline.
            int n = 0; foreach (var f in Fighter.All.ToArray()) if (f is Ranked r) r.Put(new Vector3(-6 + 12f * n++ / Mathf.Max(1, Fighter.All.Count - 1), 0, Fighter.Back - .1f)); Fx.Paused = true; for (int i = 0; i < 180; i++) yield return null;
            yield return end; mean(photo); var empty = photo.GetRawTextureData<byte>().ToArray(); yield return HitCheck.Restless(empty, mean, photo, moves);
            float size = (cam.WorldToScreenPoint(cam.transform.position + cam.transform.forward * 12 + cam.transform.up * Fx.BallWide) - cam.WorldToScreenPoint(cam.transform.position + cam.transform.forward * 12)).magnitude * 1.12f;          // half the ball on the screen, a little more than it will be
            for (int place = 0; place < 3; place++)
            {
                var spot = new Vector3(place == 0 ? size + 6 : place == 1 ? w * .5f : w - size - 6, h * .52f, 0); var ray = cam.ScreenPointToRay(spot); var at = ray.GetPoint((Fx.BallHigh - ray.origin.y) / ray.direction.y); at.y = 0; string all = ""; float worst = 0; bool whole = true;
                foreach (var (name, up, apart, struck) in new[] { ("rising", .2f, 0f, 0f), ("half", .5f, 0f, 0f), ("up", 1f, 0f, 0f), ("struck", 1f, 0f, 1f), ("going", 1f, .3f, 0f), ("last", 1f, .6f, 0f) })
                {
                    for (int i = 0; i < 2; i++) { yield return null; Fx.Ball(at, 30, 5, up, apart, struck, at + new Vector3(.9f, .8f, -.2f), look); } yield return end; mean(photo); var now = photo.GetRawTextureData<byte>(); if (far == 0 && name == "up") File.WriteAllBytes($"{folder}/ball{place}.png", photo.EncodeToPNG());
                    int wide = Side(now, empty, true), high = Side(now, empty, false); float off = wide > 0 ? Mathf.Abs(high / (float)wide - 1) : 1; worst = Mathf.Max(worst, off); whole &= wide > size * 1.4f; all += $" {name} {wide}x{high}";
                }
                log.WriteLine($"ball, {(far == 0 ? "near" : "far")}, {names[place]}:{all}; height and width at most {worst * 100:0.0} % apart {Say(worst <= Allowed && whole)}"); for (int i = 0; i < 3; i++) yield return null;
            }

            // From the first to the last row or column in which something is new. Bloom around it is too weak to count.
            int Side(Unity.Collections.NativeArray<byte> now, byte[] was, bool across)
            {
                int first = -1, last = -1; for (int a = 0; a < (across ? w : h); a++) { int many = 0; for (int b = 0; b < (across ? h : w) && many < 3; b++) { int p = across ? b * w + a : a * w + b, i = p * 3; if (!moves[p] && Mathf.Abs(now[i] - was[i]) + Mathf.Abs(now[i + 1] - was[i + 1]) + Mathf.Abs(now[i + 2] - was[i + 2]) > 110) many++; } if (many >= 3) { if (first < 0) first = a; last = a; } }
                return first < 0 ? 0 : last - first + 1;
            }
        }
        UnityEngine.Object.Destroy(photo); FollowCam.Wide = 0; Fx.Paused = paused; Hero.Auto = auto; Hero.Plain = plain; Weather.Set(sky); for (int i = 0; i < 10; i++) yield return null;
    }
}
