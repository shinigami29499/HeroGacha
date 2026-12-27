using System;
using System.Collections;
using System.IO;
using UnityEngine;

/// <summary>Only for checks (Autopilot.Touch): the markers of Areas.cs. Measured in the finished picture while the game stands still: the rim of every shape and kind against its reach; the brightness from picture to picture through a whole life, in every weather; also the moment at which the surface touches the edge, draws, time and memory. Pictures areas0 to areas4, one for each weather.</summary>
public static class AreaCheck
{
    const float Off = .03f, Late = .05f, Jump = .02f, Slow = .3f;          // share of the reach; seconds; share of the brightness; milliseconds
    static string Say(bool ok) => ok ? "ok" : "WRONG";

    public static IEnumerator Run(StringWriter log, string folder, Func<Texture2D, float> mean, Func<int> draws)
    {
        bool auto = Hero.Auto, plain = Hero.Plain, paused = Fx.Paused; int sky = Weather.Kind; Hero.Auto = false; Hero.Plain = true; Weather.Set(0); for (float t = 0; t < 2; t += Time.deltaTime) { foreach (var f in Fighter.All) f.Leave(1); yield return null; }

        // The clock of the game: the surface has to touch the edge at the impact.
        int timed = Areas.Show(Areas.Kind.Attack, Areas.Sign.Fire, new Vector3(0, 0, .3f), 1, 1); if (timed == 0) { log.WriteLine("areas: WRONG, no marker. Is Area.shader there?"); Hero.Auto = auto; Hero.Plain = plain; Weather.Set(sky); yield break; }
        float from = Time.time, touch = -1; for (int i = 0; i < 400 && touch < 0; i++) { foreach (var f in Fighter.All) f.Leave(1); yield return new WaitForEndOfFrame(); if (Areas.State(timed).grown is >= 1 or < 0) touch = Time.time - from; }
        log.WriteLine($"areas: the surface touches the edge {(touch - 1) * 1000:0} ms after the impact {Say(Mathf.Abs(touch - 1) <= Late)}"); while (Areas.Live > 0) yield return null;

        // The skills themselves: right place and reach, and the surface touches the edge when the blow comes down.
        IEnumerator Watch(string name, Areas.Kind kind, Areas.Add add, float reach, Func<Vector3> place, Func<bool> struck, bool lasts, float core = 0)
        {
            float begun = Time.time, hit = -1, full = -1, off = 0, wide = 0, inner = 0; int id = 0; while (Time.time - begun < 4 && (hit < 0 || !lasts && full < 0))
            {
                foreach (var f in Fighter.All) f.Leave(1); yield return new WaitForEndOfFrame(); if (id == 0) id = Areas.Newest(kind, add); var (grown, there) = Areas.State(id); if (id > 0 && there >= 0) { var (at, r) = Areas.Where(id); wide = r; inner = Areas.Inner(id); if (full < 0) { var d = at - place(); d.y = 0; off = Mathf.Max(off, d.magnitude); } if (grown >= 1 && full < 0) full = Time.time; } if (hit < 0 && struck()) hit = Time.time;
            }
            bool ok = id > 0 && Mathf.Abs(inner - core) < .01f && Mathf.Abs(wide / reach - 1) <= Off && off < .12f && (lasts || hit > 0 && full > 0 && Mathf.Abs(full - hit) <= Late); log.WriteLine($"areas, {name}: {(id > 0 ? "seen" : "missing")}, reach {wide:0.00} of {reach:0.00} m{(core > 0 ? $", its inner area {inner:0.00} of {core:0.00} m" : "")}, {off * 100:0} cm off its place{(lasts ? "" : $", touches the edge {(full - hit) * 1000:0} ms after the blow")} {Say(ok)}"); while (Areas.Live > 0 && Time.time - begun < 9) { foreach (var f in Fighter.All) f.Leave(1); yield return null; }
        }
        // The pull before the slam: its own small mark, there before the first one leaves the floor.
        IEnumerator Seen_(string name, Areas.Add add, float reach, Func<Vector3> place)
        {
            int id = 0; for (float begun = Time.time; id == 0 && Time.time - begun < 1;) { foreach (var f in Fighter.All) f.Leave(1); yield return new WaitForEndOfFrame(); id = Areas.Newest(Areas.Kind.Attack, add); }
            bool early = true; foreach (var f in Fighter.All) early &= !f.Swept; var (at, r) = Areas.Where(id); var d = at - place(); d.y = 0; log.WriteLine($"areas, {name}: {(id > 0 ? "seen" : "missing")}, reach {r:0.00} of {reach:0.00} m, {d.magnitude * 100:0} cm off its place, before anybody is pulled up {Say(id > 0 && early && Mathf.Abs(r / reach - 1) <= Off && d.magnitude < .12f)}");
        }
        bool Free(Hero h) => h && h.Alive && !h.Casting && !h.Safe && !h.Stunned && !h.Firm && !h.Striking; Hero one = null, light = null;
        for (int i = 0; i < 300 && !one; i++) { foreach (var f in Fighter.All) f.Leave(1); one = Hero.Team.Find(h => Free(h) && h.job == Job.Warrior); yield return null; }
        if (one) { int slams = Hero.Slams; one.Show(5); yield return Seen_("the pull of Dragon Flame", Areas.Add.Pull, Glossary.Rule("PullWide"), () => one.Begin); yield return Watch("Dragon Flame", Areas.Kind.Attack, Areas.Add.Dragons, Glossary.Rule("CycloneWide"), () => one.Eye, () => Hero.Slams > slams, false, Hero.Inner); } else log.WriteLine("areas: nobody was free for Dragon Flame, not judged");
        for (int i = 0; i < 300 && !light; i++) { foreach (var f in Fighter.All) f.Leave(1); light = Hero.Team.Find(h => Free(h) && h.job == Job.Healer); yield return null; }
        if (light) { light.Pray(false); float began = Time.time; yield return Watch("Sanctuary", Areas.Kind.Help, Areas.Add.Petals, Celeste.SanctuaryTouch, () => Nearest(Areas.Where(Areas.Newest(Areas.Kind.Help, Areas.Add.Petals)).at), () => Time.time - began > 1, true); } else log.WriteLine("areas: nobody was free for Sanctuary, not judged");
        static Vector3 Nearest(Vector3 at) { var best = Vector3.one * 99; foreach (var h in Hero.Team) if (h.Sheltered && Flat(h.transform.position - at).sqrMagnitude < Flat(best - at).sqrMagnitude) best = h.transform.position; return best; }
        static Vector3 Flat(Vector3 v) { v.y = 0; return v; }
        int bolts = Weather.Hits + Weather.Burnt; Weather.Set(2); yield return null; var under = one ? one.transform.position : Vector3.zero; under.y = 0; Vector3 Struck() => Weather.Struck; Weather.Thunder(under); yield return Watch("lightning", Areas.Kind.Danger, Areas.Add.None, Weather.Reach, Struck, () => Weather.Hits + Weather.Burnt > bolts, false); Weather.Set(0);

        var cam = Camera.main; var end = new WaitForEndOfFrame(); var photo = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false); int w = photo.width, h = photo.height;
        for (int i = 0; i < 40; i++) { int n = 0; foreach (var f in Fighter.All.ToArray()) if (f is Ranked r) { r.Leave(1); r.Put(new Vector3(-6 + 12f * n++ / Mathf.Max(1, Fighter.All.Count - 1), 0, Fighter.Back - .1f)); } yield return null; }          // held there, else they walk back in
        Fx.Paused = true; Areas.Hand = 0; for (int i = 0; i < 120; i++) yield return null; yield return end; mean(photo); var empty = photo.GetRawTextureData<byte>().ToArray(); int before = draws();
        // What moves without a marker (fire burns on, also in the pause) says nothing about the rim: squares of 8 pixels that change, and those next to them, are not judged.
        int wide8 = w / 8 + 1, high8 = h / 8 + 1; var moves = new bool[wide8 * high8];
        for (int i = 0; i < 8; i++)
        {
            for (int k = 0; k < 6; k++) yield return null; yield return end; mean(photo); var seen = photo.GetRawTextureData<byte>();
            for (int q = 0; q < w * h; q++) if (Mathf.Abs(seen[q * 3] - empty[q * 3]) + Mathf.Abs(seen[q * 3 + 1] - empty[q * 3 + 1]) + Mathf.Abs(seen[q * 3 + 2] - empty[q * 3 + 2]) > 12) { int x = q % w / 8, y = q / w / 8; for (int a = Mathf.Max(0, x - 1); a <= x + 1 && a < wide8; a++) for (int b = Mathf.Max(0, y - 1); b <= y + 1 && b < high8; b++) moves[b * wide8 + a] = true; }
        }
        // One step of the clock of the markers. Areas reads Hand in LateUpdate; after the end of a picture it would be overwritten before that, so first into the next picture.
        IEnumerator Turn(float by) { yield return null; Areas.Hand = by; yield return null; Areas.Hand = 0; yield return null; }
        var spot = cam.ScreenPointToRay(new Vector3(w * .5f, h * .45f)); var mid = spot.GetPoint(-spot.origin.y / spot.direction.y); mid.y = 0;

        // The rim: from outside inwards, the first place where the picture has changed. rays: how many found it; sides: in how many quarters of the circle.
        // A single ray can meet the edge of a body or an inner part of the edge instead, so the worst eighth of the rays is not judged: a wrong reach moves all of them, a wrong place a whole side.
        // out: the worst single rays, ray number and share (below 0: found inside the reach), so the log shows what was left out.
        const float reach = 1.6f, wide = .6f, angle = 70; var way = Vector3.right;
        (int rays, int sides, float most, string outer) Rim(int shape, Vector3 at)
        {
            var now = photo.GetRawTextureData<byte>(); var off = new System.Collections.Generic.List<(float by, int ray)>(); int rays = 0, sides = 0, count = shape == 0 ? 48 : 24;
            for (int i = 0; i < count; i++)
            {
                float a = shape == 0 ? i * 360f / count : shape == 1 ? Mathf.Lerp(-angle * .5f + 6, angle * .5f - 6, i / 23f) : Mathf.Lerp(-wide + .15f, wide - .15f, i / 23f); var start = at; var dir = way;
                if (shape == 2) start += Vector3.forward * a; else dir = new Vector3(Mathf.Cos(a * Mathf.Deg2Rad), 0, Mathf.Sin(a * Mathf.Deg2Rad));
                float found = -1; for (float r = reach * 1.12f; r > reach * .85f && found < 0; r -= .002f) { var p = cam.WorldToScreenPoint(start + dir * r); int x = (int)p.x, y = (int)p.y; if (x < 0 || y < 0 || x >= w || y >= h || moves[y / 8 * wide8 + x / 8]) break; int q = (y * w + x) * 3; if (Mathf.Abs(now[q] - empty[q]) + Mathf.Abs(now[q + 1] - empty[q + 1]) + Mathf.Abs(now[q + 2] - empty[q + 2]) > 24) found = r; }
                if (found < 0) continue; rays++; sides |= 1 << i * 4 / count; off.Add((found / reach - 1, i));
            }
            off.Sort((a, b) => Mathf.Abs(b.by).CompareTo(Mathf.Abs(a.by))); int left = off.Count / 8; float most = off.Count > 0 ? Mathf.Abs(off[left].by) : 0; string outer = ""; foreach (var (by, ray) in off) if (Mathf.Abs(by) > Off) outer += $" {ray}:{by * 100:0.0}";
            return (rays, (sides & 1) + (sides >> 1 & 1) + (sides >> 2 & 1) + (sides >> 3 & 1), most, outer);
        }
        // Where the least covers it (figures, cards, fire). Chosen only by how much of a circle is seen, never by how well it fits.
        var free = mid; int best = -1;
        for (int i = 0; i < 15; i++)
        {
            var ray = cam.ScreenPointToRay(new Vector3(w * (.3f + .1f * (i % 5)), h * (.38f + .07f * (i / 5)))); var at = ray.GetPoint(-ray.origin.y / ray.direction.y); at.y = 0; if (cam.WorldToScreenPoint(at + Vector3.back * reach * 1.12f).y < h * .28f) continue; int id = Areas.Show(Areas.Kind.Danger, Areas.Sign.None, at, reach, 10);          // the near rim must stay above the cards of the heroes, which would hide the edge and show the inside
            yield return Turn(9); yield return end; mean(photo); int rays = Rim(0, at).rays; if (rays > best) { best = rays; free = at; } Areas.Drop(id); yield return Turn(1);
        }
        float worst = 0; int judged = 0, drawn = 0; string all = "";
        for (int kind = 0; kind < 3; kind++)
            for (int shape = 0; shape < 3; shape++)
            {
                var k = (Areas.Kind)kind; int id = shape == 0 ? Areas.Show(k, Areas.Sign.None, free, reach, 10) : shape == 1 ? Areas.Fan(k, Areas.Sign.None, free, way, reach, angle, 10) : Areas.Line(k, Areas.Sign.None, free, way, reach, wide, 10);
                yield return Turn(9); drawn = Mathf.Max(drawn, draws() - before); yield return end; mean(photo); var (rays, sides, most, outer) = Rim(shape, free);
                worst = Mathf.Max(worst, most); judged += rays; all += $" {k} {(Areas.Shape)shape} {most * 100:0.0} % ({rays} rays{(shape == 0 ? $" on {sides} of 4 sides" : "")}{(outer.Length > 0 ? ", single rays" + outer : "")})"; if (rays < 12 || shape == 0 && sides < 3) { worst = 1; all += " too few"; } Areas.Drop(id); yield return Turn(1);
            }
        log.WriteLine($"areas: rim against the reach:{all}; at most {worst * 100:0.0} % {Say(worst <= Off && judged > 100)}; {drawn} more draws {Say(drawn <= 2)}");

        // A whole life of three at once, in steps of a picture, in every weather.
        for (int kind = 0; kind < Weather.Names.Length; kind++)
        {
            Weather.Set(kind); for (int i = 0; i < 4; i++) yield return null; Areas.Show(Areas.Kind.Attack, Areas.Sign.Fire, mid + Vector3.left * .3f, 3.4f, 1); Areas.Show(Areas.Kind.Danger, Areas.Sign.Bolt, mid + Vector3.right * 2, 1.9f, .8f); Areas.Last(Areas.Kind.Help, Areas.Sign.Light, mid + Vector3.left * 2.4f, 1.6f, 1.1f);
            float last = -1, jump = 0; int step = 0, at = 0; Areas.Hand = 1 / 30f; while (Areas.Live > 0 && step < 90) { yield return end; float m = mean(photo); if (last > 0 && Mathf.Abs(m / last - 1) > jump) { jump = Mathf.Abs(m / last - 1); at = step; } last = m; if (++step == 18) File.WriteAllBytes($"{folder}/areas{kind}.png", photo.EncodeToPNG()); yield return null; }
            log.WriteLine($"areas, {Weather.Names[kind]}: brightness changes at most {jump * 100:0.0} % from picture to picture (picture {at} of {step}) {Say(jump <= Jump && step is > 20 and < 90)}"); Areas.Hand = 0;
        }
        var (ms, bytes) = Areas.Cost(300); log.WriteLine($"areas: {Areas.Most} at once {ms:0.000} ms a picture {Say(ms < Slow)}, memory left behind by 300 pictures {bytes} bytes {Say(bytes < 65536)}");
        Areas.Hand = -1; UnityEngine.Object.Destroy(photo); Fx.Paused = paused; Hero.Auto = auto; Hero.Plain = plain; Weather.Set(sky); for (int i = 0; i < 10; i++) yield return null;
    }
}
