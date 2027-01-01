"""The plain female and male base in the proportion standard: our VRoid head, face, neck and hands on the common skeleton, with a plain closed suit and boots. Built the way every hero is built, so that what Tools/proportions.py measures here holds for a hero too.
blender -b --factory-startup --python-exit-code 1 -P Tools/make_plain.py -- hero.vrm <out folder> female|male|present
"present" is the female figure in the proportions the heroes have today (FORM 2 without the standard), for pictures that compare; it is no base.
Then: Tools/proportions.py measures the folder, Tools/plain_view.py draws the pictures."""
import os, sys
here = os.path.dirname(os.path.abspath(__file__))
WHO = sys.argv[sys.argv.index("--") + 3]; assert WHO in ("female", "male", "present")
sys.argv, rest = sys.argv[:sys.argv.index("--") + 3], sys.argv                     # hero_base.py takes a third word as the folder for pictures
MARK = "Plain"; FORM = 2; STANDARD = None if WHO == "present" else WHO
exec(compile(open(os.path.join(here, "hero_base.py"), encoding="utf-8").read(), "hero_base.py", "exec"))

COLOURS = {"skin": "fae7dc", "suit": "8b95a8", "boot": "4a5064", "sole": "33374a"}; NAMES = list(COLOURS)
parts("plain_parts.py")

def kept(c, name):
    """Of the VRoid body the head, the neck and the hands stay; the scalp is skin, since a head is measured without hair."""
    if ("Body_00_SKIN" in name or "HairBack" in name) and (c.z > 1.40 and abs(c.x) < .14 or abs(c.x) > HANDS or 1.368 < c.z and abs(c.x) < .060): return "SKIN", "skin"
HANDS = .570

skeleton(lambda: None); cut(kept); fight_build(); both(); smaller_head(); round_chin(); soft_profile()
save(lambda g: np.clip(np.where(g < .5, np.array([.30, .45, .62]) * (.35 + .65 * g / .5), np.array([.30, .45, .62]) + (g - .5) / .5 * np.array([.45, .40, .30])), 0, 1))
