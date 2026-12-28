# Celeste's body into the game (after the owner's yes to the film)

State on 27 December 2026: the moves run in Blender (`Tools/celeste_film.py`). The C# side is written and compiles against Unity's libraries. Nothing has run in Unity, and nothing calls `HealerBody` or `HealerMoves` yet.

## What is where

| In Blender | In the game |
|---|---|
| `Sheet` in `play_moves.py` | `HealerCloth.cs` (part of `Cloth`; chosen when the model has `Cloth_Cape_*` bones) |
| `Strand`, her rules | `Sway.cs` (same condition) |
| Key poses, `act`, `Walk` | `HealerMoves.cs`, new fields of `Pose` in `Poses.cs` |
| Level head, staff, both hands, robe hold | `HealerBody.cs` |

Lin has no cape bones, so Lin's cloth and hair run the same code as before.

## Order of the work

1. Export: `blender -b --factory-startup -P Tools/make_celeste.py -- hero.vrm Assets/Celeste`, then `python Tools/paint_eyes.py` and `python Tools/paint_face.py celeste`.
2. `Setup.cs` (main session): build her prefab from `Assets/Celeste` like Lin's, with `Sway`, `Cloth`, `Mood`.
3. `Joints.cs`: in the fight build she also needs these sizes, the same as in `make_celeste.py`: `Cloth_Front_c_0` and `Cloth_Back_c_0` .805, `Cloth_Cape_c_0` .85, `Hair_tail_k_0` .90, `Halo` 1.12, `Staff` .80, `Tassel_tail_k_0` .85.
4. `Fighter.cs`: the lines below.
5. `Hero.cs`: give her the own prefab and remove `HolyDress.Wear`; then delete `HolyDress.cs`, `Resources/celeste.png` and `Tools/celeste_dress.py`.
6. Check in Unity: cloth, grip (`HealerBody.Gap`), the side she faces west, lying, cost per picture.

## Lines for Fighter.cs

Fields:

```csharp
HealerBody hers; readonly HealerMoves.Walk gliding = new(); float acting; MoveSet.Move acted;
```

In `Awake`, after `joints.Wake()` and while she still stands in the rest pose (before `poser.Size(true)`):

```csharp
foreach (var t in GetComponentsInChildren<Transform>()) if (t.name.StartsWith("Cloth_Cape_")) { hers = new HealerBody(body, poser); break; }
```

`Runs` starts with `hers == null &&`: she never runs.

First line of `Stage`, after `float dt = ...; beat += dt; ...`:

```csharp
if (hers != null && Alive && !flying) { Glide(hips, dt); return; }
```

New method:

```csharp
/// <summary>The healer: her own stance, moves and walk (HealerMoves.cs).</summary>
void Glide(Transform hips, float dt)
{
    var calm = HealerMoves.Stand(beat); var goal = calm;
    if (move != null)
    {
        if (move != acted) { acted = move; acting = 0; } else if (freeze <= 0) acting += dt;
        goal = HealerMoves.Acts[Act].At(acting, calm, calm);
    }
    else
    {
        acted = null;
        if (stun > 0) goal = HealerMoves.Calm[Dizzy ? "lean" : "shrink"];
    }
    var v = poser.Along(Going) * poser.Leg;
    var next = gliding.Step(goal, stun > 0 ? Vector2.zero : new Vector2(v.x, v.z), poser.Leg, dt);
    pose = move != null ? next : Pose.Mix(pose, next, 1 - Mathf.Exp(-14 * dt)); posed = 1;
    hips.position += Shift; poser.Apply(pose, 1, lift); hers.Lay(pose);
}
```

`Act` is `"ranged"`, `"heal"` (every third attack) or `"push"` (close combat). `HolyHero.cs` knows which.

## Open, to decide with "holy"

- The light leaves at `wind`: ranged .38 s, push .34 s, heal .45 s after the start. The move's own hit time has to be set to the same moment.
- The light should leave from the head of the staff: `Staff` bone position plus .62 m along the shaft.
- Walking speed: see the report; `Kit.pace` and `Fighter.Stride` belong to the rules.
- Falling, lying and rising still use the game's recordings; her keyed fall (`kneel`, `tip`, `lie`) needs the knock-down code to call it.
- Sad and closed eyes when hit or down: `Mood.cs`.
