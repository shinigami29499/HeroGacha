#!/bin/bash
# The fight without Unity: the real game code from Assets/Game with a small stand-in for Unity (Unity.cs, Game.cs). See README.md.
# Usage: run.sh build | run.sh <mode> <arguments>
D=$(cd "$(dirname "$0")" && pwd -W 2>/dev/null || pwd); G="$D/../../Assets/Game"; O="$D/../../Logs/sim"; mkdir -p "$O"
if [ "$1" = build ]; then
  "${PYTHON:-D:/AnimeArt/env/Scripts/python.exe}" "$D/sizes.py" </dev/null || exit 1
  sed 's/    public float Off(int i)/    public (float a,float b,float c,float d,float e) Dbg(int i){var f=feet[i];var hip=f.bone.up.up.position;return (sole[i],Crater.Ground(f.spot),bent,(f.ankle+Crater.Shift(f.spot)-hip).magnitude,leg);}\n public string Dbg2(int i){var f=feet[i];var p=f.bone.position;var w=f.ankle+Crater.Shift(f.spot);var r=root.position;return $"bone {p.x-r.x:0.00} {p.y:0.00} {p.z-r.z:0.00} want {w.x-r.x:0.00} {w.y:0.00} {w.z-r.z:0.00} spot {f.spot.x-r.x:0.00} {f.spot.z-r.z:0.00} root {r.x:0.00} {r.z:0.00} fwd {root.forward.x:0.00} age {Time.frameCount-applied}";}\n&/' "$G/Poses.cs" > "$O/PosesD.cs"
  sed 's/partial class Cloth/partial class RealCloth/;s/\bYaw(/PlainCloth.Yaw(/g' "$G/HealerCloth.cs" > "$O/HealerClothD.cs"
  sed -e 's/partial class Cloth/partial class PlainCloth/' -e '/g.Key == "Cape"/d' -e 's/if (hers != null) Drape(carry, flip, dt);//' -e 's/hers != null/Robed/' -e 's/GetComponentsInChildren<Transform>()/Bits/' -e 's/transform.localToWorldMatrix \* before.inverse/Matrix4x4.Between(before, transform.localToWorldMatrix)/' -e 's/before.GetColumn(2)/fwd/' "$G/Cloth.cs" > "$O/PlainClothD.cs"
  sed -e 's/partial class Sway/partial class RealSway/' -e 's/transform.localToWorldMatrix \* before.inverse/Matrix4x4.Between(before, transform.localToWorldMatrix)/' -e 's/before.GetColumn(2)/fwd/' -e 's/before.m03/wasX/' -e 's/head\.up/(head.rotation * Vector3.up)/g' -e 's/robe.Cape is/cape_?.Cape is/' -e 's/Cloth cloak;/PlainCloth cloak;/' -e 's/{ cloak = cloth; break; }/{ }/' -e 's/if (cloak \&\& /if (cloak != null \&\& /' "$G/Sway.cs" > "$O/SwayD.cs"
  dotnet build "$D/sim.csproj" -c Release -o "$O/out" --nologo </dev/null 2>&1 | grep "error\|Elapsed" | sort -u | cut -c1-260 | head -20
else
  W="$O/run_$$"; mkdir -p "$W"; cd "$W" && "$O/out/sim.exe" "$@"; cd "$O"; rm -r "$W"
fi
