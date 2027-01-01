"""The proportion standard as numbers, in metres (one unit of the standard is 1 cm). Design/MODEL_RULES.md, "Proportion standard", is the source.
Read by Tools/hero_base.py (which builds to it) and Tools/proportions.py (which checks it), so that the two cannot drift apart."""

HEAD = .30                      # chin to crown, without hair or accessories; one head and face for men and women
HEAD_TOL = .01
NECK = .08                      # neck joint to chin (settled 1 January 2027)
NECK_TOL = .01                  # our own: the standard names no tolerance for the neck
BODY = {                        # height: floor to crown; legs: floor to hip joint; torso: hip joint to neck joint
    "female": dict(height=1.68, legs=.81, torso=.49, heads=5.6),
    "male": dict(height=1.74, legs=.84, torso=.52, heads=5.8),
}
HEIGHT_TOL, LEGS_TOL, TORSO_TOL, HEADS_TOL = .03, .03, .02, .1
FLOOR_TOL = .005                # soles at Z = 0
JAW_MOST = .01                  # a man's jaw and chin may differ from the woman's by this much at most, anywhere; from the mouth up nothing differs
FACE_SAME = .0005               # what still counts as "the same" from the mouth up (rounding of the file)
