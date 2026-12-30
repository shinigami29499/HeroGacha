using System.Collections.Generic;
using UnityEngine;

/// <summary>The other bodies of Evamor: the angel for Eva, the dark wolf for Mor (Resources/Angel and Wolf). The rules always run on the sister herself; while she has another form, her own skin is not drawn and the other body stands in her place. They change in the moment when the shell of light or smoke is closed (SpiritArt.Swaps).
/// The wolf moves by its own code (WolfBody.cs). The angel has Eva's skeleton: every bone of it lies where Eva's bone of the same name lies, so all poses are hers; what it has more (wings) moves by itself. As long as a model is missing, the sister keeps her own skin and only her poses and weapons change.</summary>
[DefaultExecutionOrder(55)]          // after Fighter, before the wolf, hair and cloth
public class FormBody : MonoBehaviour
{
    const float Comes = .9f;          // seconds until somebody who falls lies on the floor
    const float Lent = .38f;          // seconds after the call of her sister the angel is there, when nobody sees her any more
    Hero hero; GameObject model; WolfBody wolf; readonly List<GameObject> skin = new(); readonly List<(Transform from, Transform to)> bones = new(); bool other; Form last; bool lent; float changes = -1, falls = -1; bool closes;

    readonly List<(Transform bone, Quaternion rest, float side, int far)> wings = new();          // the angel's: chain Wing_L_0..3 and its mirror, their feathers hang on them
    const float Beat = 2.8f, Opens = 7, Follows = 3;          // seconds for one beat; degrees the wing swings at the shoulder, and each joint further out, which comes a little later

    /// <summary>The wolf is drawn now.</summary>
    public bool Beast => other && wolf; public WolfBody Wolf => wolf;

    /// <summary>To be called while she wakes and stands in her rest pose. Null: her other body is not made yet.</summary>
    // Owner, 30 December 2026: "The woft model look slim and weak". It is drawn larger than it was built; WolfBody measures its steps and reach by this size.
    public const float WolfSize = 1.2f;
    public static FormBody Make(Hero hero, System.Action<GameObject> joins)
    {
        bool eva = hero.half == Hero.Half.Eva; var from = Resources.Load<GameObject>(eva ? "Angel" : "Wolf"); if (!from) return null;
        var model = Instantiate(from, hero.transform); model.transform.localPosition = Vector3.zero; model.transform.localRotation = Quaternion.identity; if (!eva) model.transform.localScale = Vector3.one * WolfSize / hero.transform.lossyScale.x; return Make(hero, model, joins);
    }
    /// <summary>The same with a model that stands there already.</summary>
    public static FormBody Make(Hero hero, GameObject model, System.Action<GameObject> joins)
    {
        var b = hero.gameObject.AddComponent<FormBody>(); b.hero = hero; b.model = model; b.last = hero.Form; foreach (var s in hero.GetComponentsInChildren<SkinnedMeshRenderer>()) if (!s.transform.IsChildOf(model.transform)) b.skin.Add(s.gameObject);
        if (hero.half == Hero.Half.Mor) b.wolf = WolfBody.Wear(hero, model);
        else
        {
            var hers = new Dictionary<string, Transform>(); foreach (var t in hero.GetComponentsInChildren<Transform>(true)) if (!t.IsChildOf(model.transform)) hers[t.name] = t;
            foreach (var t in model.GetComponentsInChildren<Transform>(true)) if (t != model.transform && hers.TryGetValue(t.name, out var h) && (t.name.StartsWith("J_Bip_") || t.name.StartsWith("Fix_"))) b.bones.Add((h, t));
            foreach (var t in model.GetComponentsInChildren<Transform>(true)) if (t.name.Length == 8 && t.name.StartsWith("Wing_")) b.wings.Add((t, t.localRotation, t.name[5] == 'L' ? 1 : -1, t.name[7] - '0'));
            b.wings.Sort((x, y) => x.far - y.far);          // the inner joint first: the outer ones are turned on top of it
        }
        joins?.Invoke(model); model.SetActive(false); Hero.Acted += b.Acts; return b;
    }
    void OnDestroy() => Hero.Acted -= Acts;

    void Acts(Hero who)
    {
        if (who != hero || !wolf) return; switch (who.Act)
        {
            case "rend": wolf.Appear(); wolf.Act("rend", who.ActFor / WolfBody.Draws); break;
            case "howl": wolf.Act("howl", who.ActFor / WolfBody.Draws); break;
            case "smoke": wolf.Act("smoke", who.ActFor * 1.6f); break;
        }
    }

    void LateUpdate()
    {
        if (!hero || !model) return; bool wants = hero.Alive && (wolf ? hero.Form == Form.Wolf : hero.Form >= Form.Spear || hero.Borrowed);
        // Who falls in her other form comes to lie in it; then the light closes over her once more, and the sister lies there.
        if (hero.Alive) { falls = -1; closes = false; } else if (falls < 0) { falls = Time.time + Comes; if (closes = other && last == hero.Form) changes = falls + SpiritArt.Swaps; }
        if (closes && Time.time >= falls) { closes = false; SpiritShow.Formed(hero, false, false); }
        if (last != hero.Form || lent != hero.Borrowed) { bool real = last != hero.Form; last = hero.Form; lent = hero.Borrowed; if (wants != other) changes = Time.time + (real || !lent ? SpiritArt.Swaps : Lent); }
        if (wants == other) changes = -1; else if (changes < 0 || Time.time >= changes) Change(wants);
        // The two ways of drawing Lin (Fighter.Fine) switch skins on and off too: hers stays off as long as the other one is there.
        if (!other) return; foreach (var s in skin) if (s.activeSelf) s.SetActive(false);
        foreach (var (from, to) in bones) { to.localPosition = from.localPosition; to.localRotation = from.localRotation; to.localScale = from.localScale; }
        // Her wings beat slowly, forward and back; they lie still when she does.
        foreach (var (bone, rest, side, far) in wings) { bone.localRotation = rest; if (hero.Alive) bone.rotation = Quaternion.AngleAxis(side * (far == 0 ? Opens : Follows) * Mathf.Sin(Time.time * 2 * Mathf.PI / Beat - far * .7f), model.transform.rotation * Vector3.up) * bone.rotation; }
    }
    void Change(bool to) { other = to; changes = -1; model.SetActive(to); foreach (var s in skin) s.SetActive(!to); if (to && wolf) wolf.Appear(); }
}
