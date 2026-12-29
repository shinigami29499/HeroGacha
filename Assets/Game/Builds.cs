using UnityEngine;

/// <summary>How a body is built in the fight, in parts of the grown one: every number says how large a part is there (Joints.cs sets them). There may be more than one build at a time, so that the heroes can change one after the other: a body names its own in Joints.number, which the importer reads from the line "build 2" of its bones.txt (Vrm.cs).
/// The same numbers stand where the bodies are made: Tools/make_red.py, Tools/hero_base.py and Tools/make_celeste.py (SIZES).</summary>
public class Builds
{
    public float hips = .94f, spine = .80f, chest = .86f, upperChest = .90f, neck = .79f, head = 1.28f, shoulder = .88f, upperArm = .83f, lowerArm = .83f, hand = 1.02f, upperLeg = .76f, lowerLeg = .76f, foot = .93f;
    /// <summary>What hangs on them: Lin's braid, long hair, tassels, halo, staff, the panels of a robe or a closed robe, a cape.</summary>
    public float braid = .98f, hair = .90f, tassel = .85f, halo = 1.12f, staff = .80f, robe = .805f, cape = .85f;

    /// <summary>1: small chest, short limbs, large head, fists and boots; a little less chibi since 27 December 2026. 2: five and a half heads, longer legs, smaller hands and feet (owner, 29 December 2026); the numbers of FORM 2 in Tools/hero_base.py.</summary>
    static readonly Builds[] all = { new(), new() { hips = .95f, spine = .86f, chest = .89f, upperChest = .92f, neck = .92f, head = 1.08f, shoulder = 1.06f, upperArm = .90f, lowerArm = .90f, hand = .90f, upperLeg = .90f, lowerLeg = .90f, foot = .88f } };
    /// <summary>For the checks: every body is taken for one of this build. 0: each its own.</summary>
    public static int Try;

    public static Builds Of(Component body) => all[Mathf.Clamp((Try > 0 ? Try : body.GetComponent<Joints>() is { } j && j ? j.number : 1) - 1, 0, all.Length - 1)];
}
