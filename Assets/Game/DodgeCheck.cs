#if UNITY_EDITOR || DEVELOPMENT_BUILD          // the checks do not go into the game
using System;
using System.Collections;
using System.IO;
using UnityEngine;

/// <summary>Only for checks (Autopilot.Touch): the two ways a hero dodges. Way, time, where it ends, whether standing feet slide, how close the attacker is passed, the after-images, and three pictures of each.</summary>
public static class DodgeCheck
{
    static readonly WaitForEndOfFrame End = new();
    static string Say(bool ok) => ok ? "ok" : "WRONG"; static Vector3 Flat(Vector3 v) { v.y = 0; return v; }

    public static IEnumerator Run(StringWriter log, Action<string> picture, Func<IEnumerator> busy)
    {
        bool auto = Hero.Auto; Hero.Auto = false; int sky = Weather.Kind; Weather.Set(0);
        for (int n = 0; n < 3; n++)          // friends stand behind the attacker, so she steps aside; nobody, so she slips behind; another enemy there, so she steps aside again
        {
            string kind = n switch { 0 => "side step", 1 => "slip behind", _ => "enemy behind the attacker" }; string said = "not judged";
            for (int tries = 0; tries < 10 && said == "not judged"; tries++)
            {
                yield return busy(); Hero hero = null; Foe foe = null; for (int i = 0; i < 240 && !(hero && foe); i++) { hero = Hero.Team.Find(h => h.job == Job.Warrior && h.Alive && !h.Casting && !h.Guarding && !h.Safe && !h.Stunned && !h.Carried); foe = null; foreach (var f in Fighter.All) if (f is Foe { Alive: true, Safe: false, Carried: false, Giant: false, Thrower: false } x) foe = x; if (!(hero && foe)) yield return null; } if (!hero || !foe) continue;
                Foe other = null; foreach (var f in Fighter.All) if (f is Foe { Alive: true, Safe: false } x && x != foe) other = x; if (n == 2 && !other) continue;
                var mid = new Vector3(Mathf.Clamp(hero.transform.position.x, -7, 7), 0, .3f); var there = mid + Vector3.right * 1.05f;
                void Room() { foreach (var f in Fighter.All) if (f is Ranked { Alive: true } r && r != hero && r != foe && (r != other || n != 2) && Flat(r.transform.position - mid) is var d && Mathf.Abs(d.x) < 3) r.Put(new Vector3(mid.x + (d.x < 0 ? -3.2f : 3.4f), 0, r.transform.position.z)); }
                Room(); hero.Put(mid); foe.Put(there); for (int i = 0; i < 6; i++) { Room(); yield return null; if (!hero.Safe) hero.Put(mid); foe.Put(there); foe.Leave(1); hero.Leave(1); }
                if (!hero.Alive || hero.Stunned || hero.Safe || hero.Guarding || hero.Casting) continue;
                if (n == 2) other.Put(there + Vector3.right * .8f); if (n == 0) foreach (var h in Fighter.All) if (h is Ranked r && r.Alive && r != hero && r != foe) { r.Put(there + Vector3.right * .8f); break; }          // without somebody there she would slip behind

                Weather.Set(0); int ghosts = Ghosts.Left, answers = Hero.Counters, most = 0, shot = 0; var origin = Flat(foe.transform.position); var to = (origin - Flat(hero.transform.position)).normalized; hero.Elude(foe); bool behind = hero.Behind; float planned = hero.EvadeWay, time = 0, way = 0, slide = 0, near = 9, jump = 0; var at = Flat(hero.transform.position); var stood = new Vector3[2]; var down = new bool[2]; bool whole = true; var body = hero.GetComponent<Animator>();
                float sofar = 0; while (hero.Evades)
                {
                    if (n < 2 && shot < 3 && hero.Evaded > .16f + .29f * shot) picture("dodge" + (n * 3 + shot++));
                    yield return End; if (!hero || !hero.Alive || hero.Stunned || hero.Evades && hero.Evaded < sofar) { whole = false; break; } sofar = hero.Evaded; time += Time.deltaTime; var now = Flat(hero.transform.position); float step = (now - at).magnitude; way += step; jump = Mathf.Max(jump, step); at = now; near = Mathf.Min(near, Flat(foe.transform.position - now).magnitude); most = Mathf.Max(most, Ghosts.Seen);
                    // Measured when the picture is finished: right after Update the body has moved already, but its legs still stand as in the picture before.
                    for (int k = 0; k < 2; k++) { var bone = body.GetBoneTransform(k == 0 ? HumanBodyBones.LeftToes : HumanBodyBones.RightToes); if (!bone) continue; var p = Flat(bone.position); hero.Tread(k, out float up); if (hero.Shift == Vector3.zero && down[k] && up <= 0 && hero.Evades && time > .08f) slide = Mathf.Max(slide, (p - stood[k]).magnitude / Mathf.Max(1, Time.deltaTime * 60)); down[k] = up <= 0; stood[k] = p; }
                }
                bool should = n == 1; if (!whole || tries < 9 && (behind != should || (Flat(foe.transform.position) - origin).magnitude > .3f && near < .5f || Flat(foe.transform.position - at).magnitude > Hero.PointFar - .2f)) continue;          // somebody came in between, the attacker was pushed after her, or she dodged a second time at once: once more
                var gap = Flat(foe.transform.position - at); bool back = Vector3.Dot(origin - at, to) < 0, faces = Vector3.Dot(hero.Aim, gap) > 0; for (int i = 0; i < 12; i++) { yield return null; most = Mathf.Max(most, Ghosts.Seen); } for (int i = 0; i < 40; i++) yield return null;
                int wanted = should ? 6 : 4, drawn = Ghosts.Left - ghosts;
                said = $"{way:0.00} m in {time:0.00} s {Say(time is > .33f and < .54f && Mathf.Abs(way - planned) < .1f)}, ends {(back ? "behind" : "beside")} the attacker {Say(behind == should && back == should)}, {gap.magnitude:0.00} m away, facing it {Say(faces)}, nearest {near:0.00} m {Say(near > .35f)}, fastest {jump * 100:0} cm a picture, standing feet slide at most {slide * 100:0.0} cm {Say(slide < .04f)}, after-images {drawn} {Say(drawn >= wanted)}, {most} at once, answers with the fist {(gap.magnitude > Hero.PointFar - .2f ? "not judged, he was pushed out of her reach" : Say(Hero.Counters > answers))}";
            }
            log.WriteLine($"dodge, {kind}: {said}");
        }
        for (int i = 0; i < 150 && (i < 40 || Ghosts.Seen > 0); i++) yield return null; log.WriteLine($"dodge, after-images left at the end: {Ghosts.Seen} {Say(Ghosts.Seen == 0)}"); Weather.Set(sky); Hero.Auto = auto;
    }
}
#endif
