using System.Collections.Generic;
using UnityEngine;

/// <summary>A hero who only stands there, for the pages of the menu: the body of the fight in its size and clothes, breathing in its stance. It is no fighter: it is in no list, has no health, nobody can aim at it, and it makes no sound and no light. It has its own clock, so it also moves while the game is paused.
/// Use: Exhibit.Make(job, at), and Destroy(gameObject) when the page closes, which leaves nothing behind. The body looks along +x and turns its front to a camera that looks along +z, as in the fight. It throws its shadow on the floor at height 0, so it has to stand there.</summary>
public class Exhibit : MonoBehaviour
{
    /// <summary>The class shown.</summary>
    public Job Job { get; private set; }
    /// <summary>The camera that looks at it: Celestia keeps the staff out of her face as this camera sees it. None: the main camera.</summary>
    public Camera Eye;
    /// <summary>Pictures a second at most.</summary>
    public const float Rate = 30;

    /// <summary>One hero at this place of the world. Evamor is one object with both sisters under it. Null while no fight is loaded, because the bodies come from there.</summary>
    public static Exhibit Make(Job job, Vector3 at, Hero.Half half = Hero.Half.None)          // half: only this sister of Evamor
    {
        var root = new GameObject("Exhibit " + job); root.SetActive(false); root.transform.position = at; var e = root.AddComponent<Exhibit>(); e.Job = job;
        bool two = job == Job.Supporter && half == Hero.Half.None && Hero.OwnBodies; bool made = two ? e.Add(job, Hero.Half.Eva, new Vector3(.36f, 0, -.10f)) && e.Add(job, Hero.Half.Mor, new Vector3(-.36f, 0, .20f)) : e.Add(job, half, Vector3.zero);
        if (!made) { DestroyImmediate(root); return null; }
        root.SetActive(true); return e;
    }

    /// <summary>A short gesture, for the moment a hero is set down: Lielle's finger at her lips, Celestia's raised staff, a cheer from everybody else.</summary>
    public void Cheer() { foreach (var f in figures) f.Cheer(); }

    readonly List<Figure> figures = new();
    /// <summary>The body is made below a sleeping parent. So nothing on it has woken yet, and the fighter can be taken off before he ever enters the lists.</summary>
    bool Add(Job job, Hero.Half half, Vector3 aside)
    {
        var from = Arena.Model(job, half); if (!from) return false; var hero = Instantiate(from, transform.position + aside, Quaternion.LookRotation(Vector3.right), transform); var go = hero.gameObject; go.name = half == Hero.Half.None ? job.ToString() : half.ToString();
        DestroyImmediate(hero); if (go.TryGetComponent(out CharacterController walker)) DestroyImmediate(walker);
        var f = go.AddComponent<Figure>(); f.job = job; f.home = figures.Count * 1.7f + (int)job * .9f; f.all = this; figures.Add(f); go.SetActive(true); return true;
    }

    /// <summary>One body.</summary>
    class Figure : MonoBehaviour
    {
        public Job job; public float home; public Exhibit all;          // home: seconds its breath is ahead of the others
        const float Up = .22f, Held = 1.1f, Down = .45f;          // seconds of the gesture: into it, in it, out of it
        Animator body; Poser poser; Joints joints; HealerBody hers; Transform neck, head; Quaternion headRest; Cloth cloth; Sway sway; Dangle hangs; Mood mood; Renderer[] skins; Material[] own;
        (Transform bone, Vector3 at, Quaternion turn)[] stands; int born; float clock, wait, cheer = -1; Pose calm = new(); readonly Pose shown = new();

        public void Cheer() => cheer = cheer > Up && cheer < Up + Held ? Up : cheer >= 0 && cheer <= Up ? cheer : 0;

        void Awake()
        {
            body = GetComponent<Animator>(); body.enabled = false; body.applyRootMotion = false; neck = body.GetBoneTransform(HumanBodyBones.Neck); head = body.GetBoneTransform(HumanBodyBones.Head); headRest = Quaternion.Inverse(transform.rotation) * head.rotation;
            poser = new Poser(body); joints = GetComponent<Joints>(); if (!joints) joints = gameObject.AddComponent<Joints>(); joints.Wake();
            if (HealerBody.Fits(this)) { hers = new HealerBody(body, poser) { Step_ = 0, Eye = all.Eye }; poser.Staff = true; }
            poser.Bare = job == Job.Warrior; poser.Size(true); if (hers != null) joints.Settle(body); else if (job == Job.Healer) HolyDress.Wear(this);
            skins = GetComponentsInChildren<SkinnedMeshRenderer>(true); own = Fighter.Copies(skins, out _);
            foreach (var r in skins) if (r is SkinnedMeshRenderer { sharedMesh: { } m } s) { s.forceMeshLod = (short)Mathf.Min(2, m.lodCount - 1); r.enabled = false; }          // as light as everybody but the leader in the fight; hidden until it stands
            Fighter.Round(skins, true); if (poser.Blade != null) poser.Blade.Step = 0; if (poser.Axes != null) poser.Axes.Step = 0;
            if (cloth = GetComponent<Cloth>()) cloth.Own = 0; if (sway = GetComponent<Sway>()) sway.Own = 0; if (hangs = GetComponent<Dangle>()) hangs.Own = 0; if (mood = GetComponent<Mood>()) mood.Own = 0;
            born = Time.frameCount; clock = home;
        }
        void OnDestroy() { if (own != null) foreach (var m in own) Destroy(m); }

        void LateUpdate()
        {
            if (Time.frameCount <= born + 1) return;          // cloth and hair measure themselves first, on the body as it was made
            float dt = 0; wait += Time.unscaledDeltaTime; bool first = stands == null; if (first) Record();
            if (first || wait >= .9f / Rate) { dt = Mathf.Min(wait, .1f); wait = 0; }
            if (cloth) cloth.Own = dt; if (sway) sway.Own = dt; if (hangs) hangs.Own = dt; if (mood) mood.Own = dt; if (dt <= 0) return;
            clock += dt; if (cheer >= 0 && (cheer += dt) > Up + Held + Down) cheer = -1; Lay(dt); Wear();
            if (first) foreach (var r in skins) r.enabled = true;
        }

        /// <summary>Hands and shoulders as the recording of standing has them. Once: nothing plays here, every picture starts from this one.</summary>
        void Record()
        {
            joints.Build(true); body.enabled = true; body.SetBool("Swap", true); body.Play("idle", 0, 0); body.Update(0); body.enabled = false;
            var list = new List<(Transform, Vector3, Quaternion)>(); for (var b = HumanBodyBones.Hips; b < HumanBodyBones.LastBone; b++) if (body.GetBoneTransform(b) is { } t && t) list.Add((t, t.localPosition, t.localRotation)); stands = list.ToArray();
        }

        /// <summary>The pose of this moment, in the order of Fighter: body, head, joints, then what she holds.</summary>
        void Lay(float dt)
        {
            foreach (var (bone, at, turn) in stands) bone.SetLocalPositionAndRotation(at, turn);
            bool katana = poser.Blade is { Katana: true }, blade = poser.Blade != null && !katana, axes = poser.Axes != null, night = poser.Night != null; float t = clock, glad = cheer < 0 ? 0 : cheer < Up ? cheer / Up : cheer < Up + Held ? 1 : 1 - (cheer - Up - Held) / Down; glad = Mathf.SmoothStep(0, 1, glad); float breath = .5f + .5f * Mathf.Sin(t * 2.6f);
            if (hers != null) calm = HealerMoves.Stand(t); else if (poser.Spirit != null) EvamorMoves.Stands(!poser.Spirit.Archer, breath, calm); else if (blade) Pose.Mix(LielleMoves.Stance.At(true), LielleMoves.Low.At(true), breath, calm); else if (katana) Pose.Mix(SeverineMoves.Stance.At(true), SeverineMoves.Low.At(true), breath, calm); else if (axes) Pose.Mix(IsveigMoves.Stance, IsveigMoves.Low, breath, calm); else if (night) Pose.Mix(NashiraMoves.Stance, NashiraMoves.Low, .5f + .5f * Mathf.Sin(t * 1.5f), calm); else if (job == Job.Warrior) Poses.Bounce(t * .8f, calm); else Pose.Mix(Poses.Guard, Poses.Sink, breath, calm);
            var p = calm; if (glad > 0) p = Pose.Mix(calm, hers != null ? HealerMoves.Calm["lift"] : poser.Spirit != null ? poser.Spirit.Archer ? EvamorMoves.MorWon : EvamorMoves.EvaWon : blade ? LielleMoves.Won.At(true) : katana ? SeverineMoves.Won.At(true) : axes ? IsveigMoves.Won : night ? NashiraMoves.Won : Poses.Salute(t, new Pose()), hers != null ? glad * .75f : glad, shown);
            if (blade || katana) poser.Blade.Step = dt; if (axes) poser.Axes.Step = dt; if (poser.Spirit != null) { poser.Spirit.Step = dt; poser.Spirit.Shown = glad < .1f; poser.Spirit.Near = all.Eye ? -all.Eye.transform.forward : Vector3.back; } if (hers != null) { hers.Step_ = dt; hers.Clock = t; hers.Eye = all.Eye; }
            poser.Apply(p, 1, 0); if (hers != null) hers.Lay(p); else Look(t, glad, blade);
            joints.Fit(); hers?.Keep(); poser.Blade?.Keep(); poser.Axes?.Keep(); poser.Night?.Keep(); poser.Spirit?.Keep(true); if (mood) mood.Shown = glad > .3f ? Fighter.Mind.Joy : Fighter.Mind.Calm;
        }

        /// <summary>The face half towards us and level, with the same small motion as in the fight.</summary>
        void Look(float t, float glad, bool blade)
        {
            var nod = Fighter.Gaze(new Vector3(2 + 1.6f * Mathf.Sin(t * 2.1f), 52 + 3 * Mathf.Sin(t * .9f), 1.2f * Mathf.Sin(t * 1.3f))); nod = Vector3.Lerp(nod, Fighter.Gaze(blade ? new Vector3(-18, 88, -6) : new Vector3(-3, 66, 2)), glad);
            var aim = Quaternion.LookRotation(Quaternion.AngleAxis(nod.y, Vector3.up) * transform.forward) * Quaternion.Euler(nod.x, 0, nod.z) * headRest;
            if (neck) neck.rotation = Quaternion.Slerp(Quaternion.identity, aim * Quaternion.Inverse(head.rotation), .4f) * neck.rotation; head.rotation = aim;
        }

        /// <summary>Plain daylight, whatever the weather on the field is.</summary>
        void Wear() { var at = transform.position; Fighter.Dress(own, new Vector4(at.x, at.z, 0, 0), 0, new Vector4(.5f, .62f, -.6f, 1), Vector4.zero, new Vector4(-.42f, .55f, 1, 0)); }
    }
}
