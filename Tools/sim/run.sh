#!/bin/bash
# The fight without Unity: the real game code from Assets/Game with a small stand-in for Unity (Unity.cs, Game.cs). See README.md.
# Usage: run.sh build | run.sh <mode> <arguments>
D=$(cd "$(dirname "$0")" && pwd -W 2>/dev/null || pwd); G="$D/../../Assets/Game"; O="$D/../../Logs/sim"; mkdir -p "$O"
if [ "$1" = build ]; then
  "${PYTHON:-D:/AnimeArt/env/Scripts/python.exe}" "$D/sizes.py" </dev/null || exit 1
  sed 's/    public float Off(int i)/    public (float a,float b,float c,float d,float e) Dbg(int i){var f=feet[i];var hip=f.bone.up.up.position;return (sole[i],Crater.Ground(f.spot),bent,(f.ankle+Crater.Shift(f.spot)-hip).magnitude,leg);}\n&/' "$G/Poses.cs" > "$O/PosesD.cs"
  dotnet build "$D/sim.csproj" -c Release -o "$O/out" --nologo </dev/null 2>&1 | grep "error\|Elapsed" | sort -u | cut -c1-260 | head -20
else
  W="$O/run_$$"; mkdir -p "$W"; cd "$W" && "$O/out/sim.exe" "$@"; cd "$O"; rm -r "$W"
fi
