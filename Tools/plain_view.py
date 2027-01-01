"""Pictures of the bases beside the figure of today: front, three quarters, and from the camera of the fight (44 degrees down), all at one scale.
blender -b --factory-startup -P Tools/plain_view.py -- <folder holding present/, female/, male/> <out.png>
Each folder is one of Tools/make_plain.py. The bodies are drawn as the fight shows them (proportions.load). The labels are set by a second run of this file outside Blender, which it starts itself."""
import math, os, subprocess, sys

here = os.path.dirname(os.path.abspath(__file__))
WHO = [("present", "Today's figure", "on screen now"), ("female", "Female base", "5.6 heads, 168"), ("male", "Male base", "5.8 heads, 174")]
VIEWS = [("front", 0, 0), ("quarter", -38, 6), ("game", -25, 44)]          # name, turn, degrees looked down
WIDE, HIGH, SCALE, MIDDLE = 760, 900, 2.10, .90
CLOSE, CLOSE_HIGH = .56, 560              # the row of heads: one scale for all, each centred the same way under its own crown

def label(frames, out):
    from PIL import Image, ImageDraw, ImageFont
    font = lambda n: ImageFont.truetype("C:/Windows/Fonts/segoeui.ttf", n)
    left, top = 170, 96
    sheet = Image.new("RGB", (left + WIDE * len(WHO), top + HIGH * len(VIEWS) + CLOSE_HIGH), (44, 50, 64)); d = ImageDraw.Draw(sheet)
    px = lambda z: HIGH / 2 - (z - MIDDLE) * HIGH / SCALE
    for row, (view, turn, down) in enumerate(VIEWS):
        y = top + row * HIGH
        if view == "front":
            for z in (0, .30, .60, .90, 1.20, 1.50, 1.68, 1.74):
                yy = y + px(z); d.line([(left - 6, yy), (sheet.width, yy)], fill=(82, 90, 108), width=1); d.text((left - 12, yy), "%d" % round(z * 100), font=font(17), fill=(170, 178, 196), anchor="rm")
        d.text((14, y + 24), {"front": "Front", "quarter": "Three quarters", "game": "Fight camera\n44 degrees down"}[view], font=font(22), fill=(235, 238, 245))
        for i, (who, _, _) in enumerate(WHO):
            im = Image.open(os.path.join(frames, f"{who}-{view}.png")).convert("RGBA"); sheet.paste(im, (left + i * WIDE, y), im)
    y = top + HIGH * len(VIEWS); d.text((14, y + 24), "Heads, one scale", font=font(22), fill=(235, 238, 245))
    for i, (who, _, _) in enumerate(WHO):
        im = Image.open(os.path.join(frames, f"{who}-head.png")).convert("RGBA"); sheet.paste(im, (left + i * WIDE, y), im)
    for i, (who, name, note) in enumerate(WHO):
        x = left + i * WIDE + WIDE // 2
        d.text((x, 30), name, font=font(32), fill=(255, 255, 255), anchor="mm"); d.text((x, 70), note, font=font(22), fill=(190, 198, 214), anchor="mm")
    sheet.save(out); print("SHEET", out)

def main():
    import bpy
    from mathutils import Vector
    sys.path.insert(0, here); argv = sys.argv; sys.argv = argv[:1] + ["--"]
    space = {"__name__": "proportions", "__file__": os.path.join(here, "proportions.py")}
    exec(compile(open(space["__file__"], encoding="utf-8").read(), "proportions.py", "exec"), space)
    sys.argv = argv
    root, out = [os.path.abspath(a) for a in argv[argv.index("--") + 1:][:2]]
    frames = os.path.join(root, "frames"); os.makedirs(frames, exist_ok=True)
    for who, _, _ in WHO:
        folder = os.path.join(root, who)
        rig, meshes, _, facts, _ = space["load"](folder)
        for line in open(os.path.join(folder, "materials.txt"), encoding="utf-8").read().split("\n"):
            name, file = line.split("=")
            for mat in [m for m in bpy.data.materials if m.name == name and file]:
                mat.use_nodes = True; node = mat.node_tree.nodes.new("ShaderNodeTexImage"); node.image = bpy.data.images.load(os.path.join(folder, file), check_existing=True); mat.node_tree.nodes.active = node
        rig.hide_render = True
        sc = bpy.context.scene; sc.render.engine = "BLENDER_WORKBENCH"; sh = sc.display.shading; sh.light = "FLAT"; sh.color_type = "TEXTURE"; sh.show_object_outline = True; sh.show_cavity = True; sh.cavity_type = "SCREEN"; sh.curvature_valley_factor = 2
        sc.view_settings.view_transform = "Standard"; sc.render.film_transparent = True; sc.render.resolution_x, sc.render.resolution_y = WIDE, HIGH
        cam = bpy.data.objects.new("cam", bpy.data.cameras.new("cam")); cam.data.type = "ORTHO"; cam.data.ortho_scale = SCALE; sc.collection.objects.link(cam); sc.camera = cam
        for view, turn, down in VIEWS:
            a, e = math.radians(turn), math.radians(down); d = Vector((math.sin(a) * math.cos(e), -math.cos(a) * math.cos(e), math.sin(e)))
            cam.location = Vector((0, 0, MIDDLE)) + d * 5; cam.rotation_euler = (-d).to_track_quat("-Z", "Y").to_euler()
            sc.render.filepath = os.path.join(frames, f"{who}-{view}.png"); bpy.ops.render.render(write_still=True)
        crown = float(facts["crown"]) if "crown" in facts else max((o.matrix_world @ v.co).z for o in meshes for v in o.data.vertices)
        cam.data.ortho_scale = CLOSE * WIDE / CLOSE_HIGH; sc.render.resolution_y = CLOSE_HIGH
        cam.location = Vector((0, -5, crown - .16)); cam.rotation_euler = Vector((0, 1, 0)).to_track_quat("-Z", "Y").to_euler()
        sc.render.filepath = os.path.join(frames, f"{who}-head.png"); bpy.ops.render.render(write_still=True)
    subprocess.run(["python", os.path.abspath(__file__), "--label", frames, out], check=True)

if "--label" in sys.argv: label(*sys.argv[sys.argv.index("--label") + 1:][:2])
else: main()
