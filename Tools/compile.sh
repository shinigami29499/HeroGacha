#!/bin/bash
# Compiles the game code against Unity's own dlls without opening Unity; writes only to Logs/compile. Needs the Library folder of the main checkout (read only).
D=$(cd "$(dirname "$0")/.." && pwd -W 2>/dev/null || pwd); R=${MAIN:-E:/Project/HeroGacha}; U="C:/Program Files/Unity/Hub/Editor/6000.6.7f1/Editor/Data/DotNetSdk"; O="$D/Logs/compile"; mkdir -p "$O"
tr -d '\r' < $R/Library/Bee/artifacts/1900b0aE.dag/Assembly-CSharp.rsp | grep -v '^-out\|^-refout\|^"Assets\|^/additionalfile\|^-analyzer' > "$O/a.rsp"
for f in "$D"/Assets/Game/*.cs "$D"/Assets/UI/*.cs; do echo "\"$f\""; done >> "$O/a.rsp"; echo "-out:\"$O/Assembly-CSharp.dll\"" >> "$O/a.rsp"
cd $R && "$U/dotnet.exe" "$U/sdk/8.0.318/Roslyn/bincore/csc.dll" -noconfig "@$O/a.rsp" 2>&1 | grep "error" | sort -u | head -20 | cut -c1-260; [ "${PIPESTATUS[0]}" = 0 ] && echo "compiles"
# The editor code against the game code of this folder.
B=$R/Library/Bee/artifacts/1900b0aE.dag; tr -d '\r' < $B/Assembly-CSharp-Editor.rsp | grep -v '^-out\|^-refout\|^"Assets\|^/additionalfile\|^-analyzer' | sed "s#\"Library/Bee/artifacts/1900b0aE.dag/Assembly-CSharp.ref.dll\"#\"$O/Assembly-CSharp.dll\"#" > "$O/e.rsp"
for f in "$D"/Assets/Editor/*.cs; do echo "\"$f\""; done >> "$O/e.rsp"; echo "-out:\"$O/Assembly-CSharp-Editor.dll\"" >> "$O/e.rsp"
cd $R && "$U/dotnet.exe" "$U/sdk/8.0.318/Roslyn/bincore/csc.dll" -noconfig "@$O/e.rsp" 2>&1 | grep "error" | sort -u | head -20 | cut -c1-260; [ "${PIPESTATUS[0]}" = 0 ] && echo "editor code compiles"
