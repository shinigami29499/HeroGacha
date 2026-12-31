"""Finds numbers that slipped past the one interface scale (Design/UI.md, "One interface scale"; Assets/Game/HudScale.cs).
Run: python -I Tools/ui_scale.py   Prints each place and exits with 1 if there is one."""
import glob, os, re, sys

RULES = [
    (r"\bWord\((?:[^()\"]|\"(?:\\.|[^\"\\])*\"|\((?:[^()]|\([^()]*\))*\))*?,\s*(?:\"(?:\\.|[^\"\\])*\"|[\w.\[\]]+|\w+(?:\.\w+)*\((?:[^()]|\([^()]*\))*\)),\s*\d+,", "a text size as a number: use TextNote ... TextLogo"),
    (r"\bsize: \d+", "a button's text size as a number: use a role"),
    (r"\bfloat (?:size|letters|big|small) = (?:Mathf\.Min\()?\d{2}[,;f ]|\bint size = \d", "a text size in a variable as a number"),
    (r"\bSized\(\d", "a text size as a number in Sized"),
    (r"Mathf\.Min\((\d+), \1 \*", "words fitted by hand: use Into(text, role, width)"),
    (r"\.fontSize = \d+", "a font size as a number"),
    (r"\.font = (?!thick \? heavy : plain)", "a font set outside Word"),
    (r"new (?:UnityEngine\.)?Color\(\.1f, \.1f, \.18f", "the shadow colour as numbers: use Shade"),
]

root = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "Assets", "Game")
found = 0
for path in sorted(glob.glob(os.path.join(root, "Hud*.cs"))):
    if path.endswith("HudScale.cs"):
        continue
    for number, line in enumerate(open(path, encoding="utf-8-sig"), 1):
        for rule, why in RULES:
            if re.search(rule, line):
                found += 1
                print(f"{os.path.basename(path)}:{number}: {why}")
print(f"{found} to mend" if found else "all screens use the shared scale")
sys.exit(1 if found else 0)
