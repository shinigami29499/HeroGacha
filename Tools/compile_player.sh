#!/bin/bash
# Compiles the game code the way the phone gets it: without the editor and without the checks (#if UNITY_EDITOR || DEVELOPMENT_BUILD). compile.sh sees only the editor's version, where every check is there.
# Writes only to Logs/compile. Needs the Library folder of the copy in which the releases are built (read only).
D=$(cd "$(dirname "$0")/.." && pwd -W 2>/dev/null || pwd); R=${BUILD:-E:/Project/HeroGacha-Build}; U="C:/Program Files/Unity/Hub/Editor/6000.6.7f1/Editor/Data/DotNetSdk"; O="$D/Logs/compile"; mkdir -p "$O"
tr -d '\r' < $R/Library/Bee/artifacts/1300b0aP.dag/Assembly-CSharp.rsp | grep -v '^-out\|^-refout\|^"Assets\|^/additionalfile\|^-analyzer' > "$O/p.rsp"
for f in "$D"/Assets/Game/*.cs "$D"/Assets/UI/*.cs; do echo "\"$f\""; done >> "$O/p.rsp"; echo "-out:\"$O/Player.dll\"" >> "$O/p.rsp"
cd $R && "$U/dotnet.exe" "$U/sdk/8.0.318/Roslyn/bincore/csc.dll" -noconfig "@$O/p.rsp" 2>&1 | grep "error" | sort -u | head -20 | cut -c1-260; [ "${PIPESTATUS[0]}" = 0 ] && echo "the player's version compiles"
