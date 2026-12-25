using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

/// <summary>Reads the feet of the recorded skeletons themselves, to compare with the hero. Written to Logs/feetsource.txt.</summary>
public static class FeetSource
{
    /// <summary>For the command line: all checks of the feet.</summary>
    public static void Check()
    {
        Setup.Build();
        Read();
        Feet.Film();
    }

    static string D(Transform f, Transform t)
    {
        var d = t.position - f.position;
        return $"h {f.position.y:0.000} toe {t.position.y:0.000} down {Mathf.Atan2(-d.y, new Vector2(d.x, d.z).magnitude) * Mathf.Rad2Deg:0} out {Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg:0}";
    }

    static string Both(Animator a) => "L " + D(a.GetBoneTransform(HumanBodyBones.LeftFoot), a.GetBoneTransform(HumanBodyBones.LeftToes)) + " | R " + D(a.GetBoneTransform(HumanBodyBones.RightFoot), a.GetBoneTransform(HumanBodyBones.RightToes));

    /// <summary>Puts the body in the pose its avatar was made with.</summary>
    static void Rest(Animator a)
    {
        var all = a.GetComponentsInChildren<Transform>();
        foreach (var s in a.avatar.humanDescription.skeleton)
        {
            var t = all.FirstOrDefault(x => x.name == s.name);
            if (t && t != a.transform) { t.localPosition = s.position; t.localRotation = s.rotation; }
        }
    }

    public static void Read()
    {
        var log = new StringBuilder();
        foreach (var path in Directory.GetFiles("Assets/Moves", "*.fbx").Select(p => p.Replace('\\', '/')))
        {
            var go = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(path));
            try
            {
                var a = go.GetComponent<Animator>();
                if (!a) { a = go.AddComponent<Animator>(); a.avatar = ((ModelImporter)AssetImporter.GetAtPath(path)).sourceAvatar; }
                log.AppendLine($"{Path.GetFileName(path)} valid {a.avatar.isValid} scale {a.humanScale:0.000} bottoms {a.leftFeetBottomHeight:0.000}");
                log.AppendLine("  file   " + Both(a));
                Rest(a);
                log.AppendLine("  avatar " + Both(a));
                if (!path.Contains("Run") && !path.Contains("Idle")) continue;
                var clip = AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>().First(c => !c.name.StartsWith("__preview"));
                AnimationMode.StartAnimationMode();
                for (int i = 0; i < 8; i++)
                {
                    AnimationMode.BeginSampling(); AnimationMode.SampleAnimationClip(go, clip, clip.length * i / 8); AnimationMode.EndSampling();
                    log.AppendLine($"  {i} " + Both(a));
                }
            }
            finally { if (AnimationMode.InAnimationMode()) AnimationMode.StopAnimationMode(); Object.DestroyImmediate(go); }
        }
        var hero = Object.Instantiate(Object.FindObjectsByType<Hero>(FindObjectsInactive.Include, FindObjectsSortMode.None).First().gameObject, Vector3.zero, Quaternion.identity);
        var h = hero.GetComponent<Animator>();
        log.AppendLine("hero file   " + Both(h));
        Rest(h);
        log.AppendLine("hero avatar " + Both(h));
        foreach (var r in hero.GetComponentsInChildren<Renderer>(true)) log.AppendLine($"part {r.GetType().Name} {r.name} under {r.transform.parent.name}");
        Object.DestroyImmediate(hero);
        File.WriteAllText("Logs/feetsource.txt", log.ToString());
    }
}
