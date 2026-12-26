using System.Linq;
using UnityEditor;
using UnityEngine;

/// <summary>Measures which way the feet push while running, against where the body is sent. Used by the setup, so that she runs exactly where she goes.</summary>
public static class Stride
{
    /// <summary>Degrees the recorded run points away from straight ahead (feet on the floor), and the middle turn of the hips.</summary>
    public static (float feet, float hips) Measure(GameObject hero, AnimationClip clip)
    {
        var go = Object.Instantiate(hero, Vector3.zero, Quaternion.identity);
        try
        {
            var body = go.GetComponent<Animator>(); Transform B(HumanBodyBones b) => body.GetBoneTransform(b);
            var toes = new[] { B(HumanBodyBones.LeftToes), B(HumanBodyBones.RightToes) }; const int n = 90; var at = new Vector3[2, n + 1]; var wide = Vector3.zero;
            AnimationMode.StartAnimationMode();
            for (int i = 0; i <= n; i++)
            {
                AnimationMode.BeginSampling(); AnimationMode.SampleAnimationClip(go, clip, clip.length * i / n); AnimationMode.EndSampling();
                for (int s = 0; s < 2; s++) at[s, i] = toes[s].position; if (i < n) wide += B(HumanBodyBones.RightUpperLeg).position - B(HumanBodyBones.LeftUpperLeg).position;
            }
            float low = at.Cast<Vector3>().Min(p => p.y); var back = Vector3.zero;
            for (int s = 0; s < 2; s++) for (int i = 0; i < n; i++) if (at[s, i].y < low + .04f && at[s, i + 1].y < low + .04f) back += at[s, i] - at[s, i + 1];
            back.y = wide.y = 0;
            return (Vector3.SignedAngle(Vector3.forward, back, Vector3.up), Vector3.SignedAngle(Vector3.forward, Vector3.Cross(wide, Vector3.up), Vector3.up));
        }
        finally { AnimationMode.StopAnimationMode(); Object.DestroyImmediate(go); }
    }
}
