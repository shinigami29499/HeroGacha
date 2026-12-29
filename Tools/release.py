"""Ships a build to the phones. Only the main session runs it, on the tested and committed state of main:
    python Tools/release.py "What is new" ["another line" ...]
                                            The version is the next one (1.24, then 1.25). With --point in front it is a part of the last one (1.25, then 1.25.1).
                                            An argument like "## Heroes" is the heading of the lines behind it and does not count as a line.
    python Tools/release.py --check         looks whether everything is there, also the download address from outside; builds nothing
    python Tools/release.py --windows       the Windows program of the last version again (a release makes it by itself, after the phones have theirs)
    python Tools/release.py --deliver "What is new" ...     the file of the last build, signed but not handed out; needs no Unity.
                                            It commits in the checkout this script lies in, so it also works from another branch.
It builds that commit in a second, clean copy of the project, signs it, checks it, puts it into the owner's Google Drive and into the folder of the download server, from where the phones update themselves.
If anything fails, the version stays. How it all fits together: RELEASE.md."""
import ctypes, hashlib, json, os, re, shutil, subprocess, sys, tempfile, time, urllib.error, urllib.request, zipfile
import patch          # Tools/patch.py: the small updates; it needs numpy, which D:/AnimeArt/env/Scripts/python.exe has

MAIN, COPY, PLACE, DRIVE = "E:/Project/HeroGacha", "E:/Project/HeroGacha-Build", "E:/Project/HeroGacha-Releases", "I:/My Drive/HeroGacha"
# The same key as ShinigaCim: the test key of this PC. Its password is known to everybody ("android"), the file itself is what counts. Phones only take updates made with it, so a changed one is noticed here.
KEY, FINGERPRINT = os.path.expanduser("~/.android/debug.keystore").replace("\\", "/"), "46f355ab8d09850619b06e23c9f5cee413a681b47dcb6cc4792b419aadb2a5cc"
# The https address of the note, with its long key: the phones ask it, and Tools/server.py hands out PLACE there (RELEASE.md, "The download server"). Without the file nothing but the drive is written and the game asks nobody.
LINK = "E:/Secrets/HeroGacha/link.txt"
NOTES, TOLD = "Assets/Game/Resources/notes.txt", 12
EDITOR = "C:/Program Files/Unity/Hub/Editor/6000.6.7f1/Editor"
ANDROID = EDITOR + "/Data/PlaybackEngines/AndroidPlayer"
TOOLS, JAVA = "E:/JDK-SDK/Android/SDK/build-tools/36.0.0", "E:/JDK-SDK/Java/jdk-17/bin/java.exe"
HERE = os.path.dirname(os.path.dirname(os.path.abspath(__file__))).replace("\\", "/")
WAITS, COPIES = (0, 2, 4, 8, 16, 30), 3          # seconds before each look at a copy in the drive, a minute in all; so often it is copied
PACKAGE, KEEP, FREE_GB, MINUTES = "com.herogacha.game", 5, 6, 90
FROM, WORTH_IT = 3, 0.7          # small updates are made from so many older versions, and offered only if below this share of the whole file
PATCHABLE = 34                    # the first build whose app can apply a small update; older ones always load the whole file
# What the open window writes by itself. The scene and the stage are built anew in the copy; the assistant in Packages must stay out.
UNITYS = re.compile(r"^(Assets/Scenes/|Assets/Stage/Arena\.asset|ProjectSettings/|Packages/)|\.meta$")
OURS = re.compile(r"^HeroGacha-1\.([1-9]\d{0,5})(?:\.[1-9]\d?)?\.apk$")          # "HeroGacha-1.12.apk", "HeroGacha-1.25.1.apk"
FOLDER = re.compile(r"^1\.([1-9]\d{0,5})(?:\.[1-9]\d?)? \([\d-]+\)$")          # "1.12 (2026-12-27)"


class Stop(Exception):
    pass


def need(good, why):
    if not good:
        raise Stop(why)


def run(*command, cwd=None):
    r = subprocess.run(command, cwd=cwd, capture_output=True, text=True, encoding="utf-8", errors="replace")
    need(r.returncode == 0, f"{os.path.basename(command[0])} {command[1] if len(command) > 1 else ''}: {(r.stderr or r.stdout).strip()[-1500:]}")
    return r.stdout


def git(*rest, at=MAIN):
    return run("git", "-C", at, *rest).strip()


def link():
    if not os.path.exists(LINK):
        return ""
    with open(LINK, encoding="utf-8") as f:
        text = f.read().strip()
    return text if text.startswith("https://") else ""


def told(text):
    """The patch notes, newest first. Notes.cs and Updates.java know the same form: "# 12 1.12 2026-12-27" (the oldest without the date), then one line per change with "- ", above a group maybe "## Heroes".
    A heading stays among the lines, with its "## "."""
    out = []
    for l in text.splitlines():
        if m := re.match(r"# (\d+) (\S+)(?: (\S+))?$", l):
            out.append({"build": int(m[1]), "name": m[2], **({"date": m[3]} if m[3] else {}), "lines": []})
        elif l.startswith(("- ", "## ")) and out:
            out[-1]["lines"].append(l.removeprefix("- "))
    return out


def heading(line):
    return line.startswith("## ")


def listed(news):
    """The lines as they stand in notes.txt."""
    return "".join(f"{l}\n" if heading(l) else f"- {l}\n" for l in news)


def with_notes(folder, version, news, date=None):
    with open(f"{folder}/{NOTES}", encoding="utf-8") as f:
        old = f.read()
    return f"# {version['build']} {version['name']} {date or time.strftime('%Y-%m-%d')}\n" + listed(news) + ("\n" + old if old.strip() else "")


def free_memory():
    class Status(ctypes.Structure):
        _fields_ = [("length", ctypes.c_ulong), ("load", ctypes.c_ulong)] + [(n, ctypes.c_ulonglong) for n in "total free page page_free virtual virtual_free extended".split()]
    s = Status(length=ctypes.sizeof(Status))
    ctypes.windll.kernel32.GlobalMemoryStatusEx(ctypes.byref(s))
    return s.free / 2**30


def missing():
    """Everything that is not ready yet, in words."""
    out = []
    for path, what in [(ANDROID + "/Variations", "Android Build Support of Unity"), (ANDROID + "/OpenJDK/bin", "OpenJDK of Unity"), (ANDROID + "/NDK/source.properties", "NDK of Unity"),
                       (ANDROID + "/SDK/platform-tools", "Android SDK of Unity"), (TOOLS + "/lib/apksigner.jar", "apksigner"), (JAVA, "Java"), (KEY, "the key of this PC")]:
        if not os.path.exists(path):
            out.append(f"missing: {what}: {path}")
    if not os.path.isdir(os.path.dirname(DRIVE)):
        out.append(f"the Google Drive is not there: {DRIVE}")
    elif shutil.disk_usage(os.path.dirname(DRIVE)).free < 2**30:
        out.append("less than 1 GB free in the Google Drive")
    if free_memory() < FREE_GB:
        out.append(f"only {free_memory():.1f} GB of memory free, {FREE_GB} are needed: no test in the Unity window meanwhile, close what is not needed")
    if shutil.disk_usage("E:/").free < 25 * 2**30:
        out.append("less than 25 GB free on E:")
    changed = [l.split(maxsplit=1)[1] for l in git("status", "--porcelain", "--untracked-files=no").splitlines()]
    ours = [f for f in changed if not UNITYS.search(f)]
    if ours:
        out.append("not committed in the main folder, so it would not be in the build: " + ", ".join(ours[:8]))
    elif changed:
        print("Not in the build, because Unity changed it in the main folder and nobody committed it: " + ", ".join(changed))
    if git("rev-parse", "--abbrev-ref", "HEAD") != "main":
        out.append("the main folder is not on main")
    return out


def last_note(place=PLACE):
    try:
        with open(place + "/android.json", encoding="utf-8") as f:
            return json.load(f)
    except (OSError, ValueError):
        return {}


def newest():
    """The highest build that was ever handed out, so that no number comes twice. A version's name holds the number of its build only up to 1.25; the note of the download server holds the true one."""
    names = [(p, f) for d, p in ((DRIVE + "/App versions", FOLDER), (PLACE, OURS)) if os.path.isdir(d) for f in os.listdir(d)]
    return max([int(m[1]) for p, f in names if (m := p.match(f))] + [int(last_note().get("build", 0))], default=0)


def following(last, point):
    """The name after this one: 1.24 and 1.25.2 are followed by the next number, or with point by the next part of the same one."""
    parts = [int(x) for x in last.split(".")]
    if point:
        return f"1.{parts[1]}.{parts[2] + 1 if len(parts) > 2 else 1}"
    return f"1.{parts[1] + 1}"


def fresh_copy(commit, version, notes):
    """The second copy holds exactly this commit, plus the moves that must not be in Git. Its Library stays, so only the first build is slow."""
    if not os.path.exists(COPY + "/.git"):
        need(not os.path.exists(COPY), f"{COPY} is there but is no copy of the project")
        git("worktree", "add", "--detach", COPY, commit)
    need(os.path.normcase(os.path.abspath(git("rev-parse", "--show-toplevel", at=COPY))) == os.path.normcase(os.path.abspath(COPY)), f"{COPY} is not a checkout of its own")
    git("checkout", "--detach", "--force", commit, at=COPY)
    src, dst = MAIN + "/Assets/Moves", COPY + "/Assets/Moves"
    os.makedirs(dst, exist_ok=True)
    wanted = {f for f in os.listdir(src) if f.lower().endswith((".fbx", ".fbx.meta"))}
    need(any(f.lower().endswith(".fbx") for f in wanted), "no moves in Assets/Moves of the main folder")
    for f in os.listdir(dst):
        if f.lower().endswith((".fbx", ".fbx.meta")) and f not in wanted:
            os.remove(f"{dst}/{f}")
    for f in wanted:
        a, b = f"{src}/{f}", f"{dst}/{f}"
        # The metas are written anew by every build; only what is missing is taken over.
        if not os.path.exists(b) or (f.lower().endswith(".fbx") and os.path.getsize(a) != os.path.getsize(b)):
            shutil.copy2(a, b)
    with open(COPY + "/version.json", "w", encoding="utf-8", newline="\n") as f:
        f.write(json.dumps(version, separators=(",", ":")) + "\n")
    with open(f"{COPY}/{NOTES}", "w", encoding="utf-8", newline="\n") as f:
        f.write(notes)


def unity(target="Android", method="Release.Batch", answer="result.txt", journal="apk.log"):
    """One Unity without a window, slower than everything else on this PC."""
    result, log = f"{COPY}/Build/{answer}", f"{COPY}/Logs/{journal}"
    os.makedirs(COPY + "/Logs", exist_ok=True)
    if os.path.exists(result):
        os.remove(result)
    env = {**os.environ, "GRADLE_USER_HOME": "E:/JDK-SDK/Gradle"}
    p = subprocess.Popen([EDITOR + "/Unity.exe", "-batchmode", "-projectPath", COPY, "-buildTarget", target, "-executeMethod", method, "-logFile", log],
                         env=env, creationflags=subprocess.BELOW_NORMAL_PRIORITY_CLASS)
    try:
        p.wait(MINUTES * 60)
    except (subprocess.TimeoutExpired, KeyboardInterrupt):
        subprocess.run(["taskkill", "/PID", str(p.pid), "/T", "/F"], capture_output=True)
        raise Stop(f"Unity was stopped after more than {MINUTES} minutes or by hand, see {log}")
    said = open(result, encoding="utf-8").read().strip() if os.path.exists(result) else "Unity ended without a result"
    if not said.startswith("ok"):
        lines = open(log, encoding="utf-8", errors="replace").read().splitlines() if os.path.exists(log) else []
        found = [l for l in lines if re.search(r"error CS|Shader error|BuildFailedException|^Error|FAILURE:|What went wrong|OutOfMemory", l)]
        raise Stop(said + "\n" + "\n".join(dict.fromkeys(found[-15:])) + f"\nLog: {log}")
    # A shader of the game that does not compile leaves a hole on the phone, and Unity builds on all the same.
    bad = [l for l in open(log, encoding="utf-8", errors="replace").read().splitlines() if l.startswith("Shader error in 'Game/")]
    need(not bad, "a shader of the game does not compile:\n" + "\n".join(dict.fromkeys(bad[:6])) + f"\nLog: {log}")
    return said


def sign(raw, out):
    """Packs the large parts anew with our own packers, so that a phone can rebuild this very file from a small update, aligns it again and signs it."""
    with tempfile.TemporaryDirectory() as folder:
        folder = folder.replace("\\", "/")
        patch.java(folder, "repack", raw, folder + "/packed.apk")
        run(TOOLS + "/zipalign.exe", "-f", "-P", "16", "4", folder + "/packed.apk", folder + "/aligned.apk")
        signature(folder + "/aligned.apk", out)


def signature(raw, out):
    run(JAVA, "-jar", TOOLS + "/lib/apksigner.jar", "sign", "--ks", KEY, "--ks-key-alias", "androiddebugkey", "--ks-pass", "pass:android", "--out", out, raw)


def check(apk, build, name, fingerprint=FINGERPRINT):
    """The things a phone would refuse, or that must never leave this PC."""
    certs = run(JAVA, "-jar", TOOLS + "/lib/apksigner.jar", "verify", "--print-certs", apk)
    need(re.findall(r"certificate SHA-256 digest: ([0-9a-f]{64})", certs) and set(re.findall(r"certificate SHA-256 digest: ([0-9a-f]{64})", certs)) == {fingerprint}, "signed with another key")
    about = run(TOOLS + "/aapt2.exe", "dump", "badging", apk)
    need(f"package: name='{PACKAGE}' versionCode='{build}' versionName='{name}'" in about, "wrong package or version: " + about.splitlines()[0])
    need("application-debuggable" not in about, "it is a test build (debuggable)")
    run(TOOLS + "/zipalign.exe", "-c", "-P", "16", "4", apk)
    with zipfile.ZipFile(apk) as z:
        entries = z.infolist()
    libs = {e.filename.split("/")[1] for e in entries if e.filename.startswith("lib/")}
    need(libs == {"arm64-v8a"}, f"wrong processors: {libs}")
    bad = [e.filename for e in entries if re.search(r"\.(fbx|vrm|vroid|pmx|psd|blend|log|cs|pdb|keystore)$|password", e.filename, re.I)]
    need(not bad, "must not be in the game: " + ", ".join(bad[:5]))
    return entries


def groups(entries):
    size = {}
    for e in entries:
        kind = "program (lib)" if e.filename.startswith("lib/") else "pictures, models, scene (assets/bin/Data)" if e.filename.startswith("assets/bin/Data") else "other"
        size[kind] = size.get(kind, 0) + e.compress_size
    return sorted(size.items(), key=lambda x: -x[1])


def sha256(path):
    with open(path, "rb") as f:
        return hashlib.file_digest(f, "sha256").hexdigest()


def publish(apk, version, notes, place=PLACE):
    """The file first, the note last and in one step: phones never hear of a file that is not complete. The note also names the older files that stay, for a phone that has asked just before."""
    os.makedirs(place, exist_ok=True)
    file = f"HeroGacha-{version['name']}.apk"
    shutil.copyfile(apk, f"{place}/{file}.part")
    os.replace(f"{place}/{file}.part", f"{place}/{file}")
    last = last_note(place)          # it knows the build of every file it names
    known = {int(b): f for b, f in {**last.get("older", {}), **({str(last["build"]): last["file"]} if "file" in last else {})}.items()}
    older = [(b, f) for b, f in sorted(known.items(), reverse=True) if f != file and b != version["build"] and os.path.exists(f"{place}/{f}")][:KEEP - 1]
    note = {**version, "file": file, "size": os.path.getsize(f"{place}/{file}"), "sha256": sha256(f"{place}/{file}"), "notes": told(notes)[:TOLD],
            "older": {str(b): f for b, f in older}}
    need(note["sha256"] == sha256(apk), "the copy differs from the file")
    note["patches"] = small(place, version["name"], file, [o for o in older if o[0] >= PATCHABLE][:FROM])
    with open(place + "/android.json.new", "w", encoding="utf-8", newline="\n") as f:
        json.dump(note, f, ensure_ascii=False)
    rename(place + "/android.json.new", place + "/android.json")          # the server may hold the old one for a moment
    kept = {file, *(f for _, f in older)}
    kept |= {p["file"] for p in note["patches"].values()}
    for f in [f for f in os.listdir(place) if (OURS.match(f) or f.endswith((".patch", ".patch.part"))) and f not in kept]:
        try:
            os.remove(f"{place}/{f}")
        except PermissionError:          # a phone is loading it; it goes with the next release
            pass
    return note


def small(place, name, file, older):
    """The small updates from older versions to this one, each proven by rebuilding the file. A phone without one loads the whole file, so a fault here holds nothing up."""
    out = {}
    for build, old in older:
        made = f"HeroGacha-{name}-from-{build}.patch"
        try:
            size = patch.make(f"{place}/{old}", f"{place}/{file}", f"{place}/{made}.part")
            if size > WORTH_IT * os.path.getsize(f"{place}/{file}"):
                os.remove(f"{place}/{made}.part")
                continue
            os.replace(f"{place}/{made}.part", f"{place}/{made}")
            out[str(build)] = {"file": made, "size": size, "sha256": sha256(f"{place}/{made}")}
            print(f"Small update from {old}: {size / 2**20:.1f} MB", flush=True)
        except Exception as e:          # whatever it is: the release goes on with the whole file
            print(f"WARNING: no small update from {old}: {type(e).__name__}: {e}", flush=True)
    return out


def rename(old, new):
    """Google Drive, or the download server, may still hold a file for a moment."""
    for wait in (1, 2, 4, 8, 0):
        try:
            return os.replace(old, new)
        except PermissionError:
            if not wait:
                raise
            time.sleep(wait)


def differs(copy, apk):
    """What is wrong with a copy, or nothing. The drive can answer with something unfinished for a moment, so it is asked again for about a minute."""
    want, right = os.path.getsize(apk), sha256(apk)
    for wait in WAITS:
        time.sleep(wait)
        try:
            size = os.path.getsize(copy)
            if size != want:
                why = f"size: {size} instead of {want}"
            elif (got := sha256(copy)) != right:
                why = f"checksum: {got[:12]} instead of {right[:12]}, the size is right"
            else:
                return ""
        except OSError as e:
            why = f"it cannot be read: {e}"
    return why


def same(copy, apk):
    why = differs(copy, apk)
    need(not why, f"the copy in the drive differs, {why}: {copy}")


def copy_to(apk, target):
    for i in range(COPIES):
        shutil.copyfile(apk, target)
        why = differs(target, apk)
        if not why:
            return
        print(f"Copy {i + 1} of {COPIES} differs, {why}", flush=True)
    raise Stop(f"{COPIES} copies in the drive differ from the file, {why}: {target}")


def to_drive(apk, version, news):
    """The owner's Google Drive of 400 GB: one folder for each version, which stays for ever, and the newest one again in Latest.
    Everything gets its real name only when it is complete. Nothing outside HeroGacha is touched."""
    today, name = time.localtime(), version["name"]
    folder = f"{DRIVE}/App versions/{name} ({time.strftime('%Y-%m-%d', today)})"
    need(not os.path.exists(folder), f"{folder} is there already")
    part = folder + ".part"
    need(not os.path.exists(part), f"{part} is left from a release that was cut off; take it away first")
    os.makedirs(part)
    try:
        copy_to(apk, f"{part}/HeroGacha-{name}.apk")
    except (OSError, Stop):
        shutil.rmtree(part, ignore_errors=True)          # only what was made here a moment ago
        raise
    with open(part + "/What is new.txt", "w", encoding="utf-8", newline="\r\n") as f:
        f.write(f"Afterquiet {name}\n{today.tm_mday} {time.strftime('%B %Y', today)}\n\nWhat is new:\n" + "".join(f"\n{l[3:]}\n" if heading(l) else f"- {l}\n" for l in news))
    rename(part, folder)
    same(f"{folder}/HeroGacha-{name}.apk", apk)
    latest = DRIVE + "/Latest/HeroGacha.apk"
    os.makedirs(DRIVE + "/Latest", exist_ok=True)
    copy_to(apk, latest + ".part")
    rename(latest + ".part", latest)
    same(latest, apk)
    return f"{folder}\n              {latest}"


def outside():
    """Asks the address as a phone would, through the tunnel: the note, the size of its file, a piece of it. (False, why) or (True, what is there).
    Nothing it returns holds the address."""
    def ask(address, method="GET", **head):
        return urllib.request.urlopen(urllib.request.Request(address, method=method, headers={"User-Agent": "HeroGacha", **head}), timeout=20)
    try:
        with ask(link()) as r:
            note = json.load(r)
        file = f"{link()}/apk?build={int(note['build'])}"
        with ask(file, "HEAD") as r:
            if r.headers.get("Content-Length") != str(note["size"]):
                return False, f"its file of {note['name']} has another size than the note says"
        with ask(file, Range="bytes=100-199") as r:
            if r.status != 206 or len(r.read()) != 100:
                return False, "it does not hand out pieces, a broken download would begin anew"
        for build, small_one in list(note.get("patches", {}).items())[:1]:
            with ask(f"{file}&from={int(build)}", "HEAD") as r:
                if r.headers.get("Content-Length") != str(small_one["size"]):
                    return False, "it does not hand out the small updates (server.py there is an older one: server.ps1 stop, then setup)"
        return True, f"version {note['name']}"
    except urllib.error.HTTPError as e:
        if e.code == 404 and e.read(100).strip() == b"no version yet":
            return True, "nothing is published yet"
        return False, f"it answers {e.code}"
    except (OSError, ValueError, KeyError, TypeError) as e:
        return False, f"no answer that can be read ({type(getattr(e, 'reason', e)).__name__})"


def hand_out(signed, version, news, notes, home, said):
    """From the signed file to the owner's drive and the commit in this checkout."""
    entries, size = check(signed, version["build"], version["name"]), os.path.getsize(signed)
    there = to_drive(signed, version, news)
    note, trouble = None, ""
    if link():
        try:
            note = publish(signed, version, notes)
        except (OSError, Stop) as e:          # the drive has it already, so the release goes on
            trouble = str(e)
    with open(home + "/version.json", "w", encoding="utf-8", newline="\n") as f:
        f.write(json.dumps(version, separators=(",", ":")) + "\n")
    with open(f"{home}/{NOTES}", "w", encoding="utf-8", newline="\n") as f:
        f.write(notes)
    print(f"Released {version['name']}: {size / 2**20:.0f} MB, {said}")
    for kind, part in groups(entries):
        print(f"  {part / 2**20:6.1f} MB  {kind}")
    print("  The largest pictures and models: " + COPY + "/Build/contents.txt")
    print("In the drive: " + there)
    print("Google uploads both by itself, that can take some minutes.")
    if note:
        good, what = outside()
        print("The phones can load it." if good and what == f"version {version['name']}" else f"WARNING: the download address does not hand it out yet: {what}. The file is ready in {PLACE}.")
    elif trouble:
        print(f"WARNING: the phones are not told, {PLACE} could not be written: {trouble}")
    git("commit", "-q", "-m", f"Version {version['name']}: {next(l for l in news if not heading(l))}\n\nCo-Authored-By: Claude Sonnet 5.6 <noreply@anthropic.com>", "--", "version.json", NOTES, at=home)
    print(f"Version and patch notes are committed in {home}. Push main.")


def pack(folder, out, top):
    """The Windows folder as one zip. What Unity puts beside it for looking for faults stays here."""
    with zipfile.ZipFile(out, "w", zipfile.ZIP_DEFLATED, compresslevel=6) as z:
        for at, dirs, files in os.walk(folder):
            dirs[:] = [d for d in dirs if not d.endswith(("_DoNotShip", "_ButDontShipItWithYourGame"))]
            for f in files:
                z.write(os.path.join(at, f), top + "/" + os.path.relpath(os.path.join(at, f), folder).replace("\\", "/"))
    with zipfile.ZipFile(out) as z:
        names = z.namelist()
        need(z.testzip() is None, "the zip is damaged")
    bad = [n for n in names if re.search(r"\.(fbx|vrm|vroid|pmx|psd|blend|log|cs|pdb|keystore)$|password", n, re.I)]
    need(not bad, "must not be in the game: " + ", ".join(bad[:5]))
    need(top + "/Afterquiet.exe" in names, "no program in the zip")


def windows(version):
    """Builds what lies in the second copy for Windows and puts the zip beside the APK of this version, and the newest again into Latest."""
    there = DRIVE + "/App versions"
    folder = next((f"{there}/{f}" for f in os.listdir(there) if FOLDER.match(f) and f.startswith(version["name"] + " (")), None)
    need(folder, f"the drive has no folder of {version['name']}")
    began = time.time()
    said = unity("Win64", "Release.Windows", "result-windows.txt", "windows.log")
    name, out = f"HeroGacha-{version['name']}-windows.zip", COPY + "/Build/HeroGacha-windows.zip"
    pack(COPY + "/Build/Windows", out, f"Afterquiet {version['name']}")
    copy_to(out, f"{folder}/{name}.part")
    rename(f"{folder}/{name}.part", f"{folder}/{name}")
    latest = DRIVE + "/Latest/HeroGacha-windows.zip"
    copy_to(out, latest + ".part")
    rename(latest + ".part", latest)
    same(latest, out)
    print(f"Windows {version['name']}: {os.path.getsize(out) / 2**20:.0f} MB, {(time.time() - began) / 60:.0f} min ({said})")
    print(f"In the drive: {folder}/{name}\n              {latest}")
    if link():
        with open(f"{COPY}/{NOTES}", encoding="utf-8") as f:
            publish_windows(out, version, f.read())
        print("The Windows game can load it.")


def publish_windows(zipped, version, notes, place=PLACE):
    """As publish() for the phones: the zip first, the note last and in one step. The note is plain lines, read by WindowsUpdate.cs: build, name, size, sha256, then the patch notes."""
    os.makedirs(place, exist_ok=True)
    file = f"HeroGacha-{version['name']}-windows-{sha256(zipped)[:8]}.zip"          # a zip made anew never takes the place of one that is being loaded
    shutil.copyfile(zipped, f"{place}/{file}.part")
    rename(f"{place}/{file}.part", f"{place}/{file}")
    need(sha256(f"{place}/{file}") == sha256(zipped), "the copy differs from the file")
    newest_notes = re.split(r"\n(?=# )", notes.strip())[:TOLD]
    with open(place + "/windows.txt.new", "w", encoding="utf-8", newline="\n") as f:
        f.write(f"{version['build']}\n{version['name']}\n{os.path.getsize(f'{place}/{file}')}\n{sha256(f'{place}/{file}')}\n" + "\n".join(newest_notes) + "\n")
    rename(place + "/windows.txt.new", place + "/windows.txt")
    for f in os.listdir(place):
        if f != file and re.fullmatch(r"HeroGacha-[\d.]+-windows(-[0-9a-f]{8})?\.zip(\.part)?", f):
            try:
                os.remove(f"{place}/{f}")
            except PermissionError:          # someone is loading it; it goes with the next release
                pass


def windows_again():
    """The last version once more, for Windows. The game must be the very one that went out: only the build script may differ from the commit of that version."""
    version, released = json.loads(git("show", "main:version.json")), git("log", "-1", "--format=%H", "main", "--", "version.json")
    changed = git("diff", "--name-only", released, "main", "--", "Assets", "ProjectSettings", "Packages", ":(exclude)Assets/Editor/Release.cs")
    need(not changed, f"main holds more than {version['name']}: " + ", ".join(changed.splitlines()[:8]))
    fresh_copy(git("rev-parse", "main"), version, git("show", f"main:{NOTES}") + "\n")
    windows(version)


def version_in(folder):
    with open(folder + "/version.json", encoding="utf-8") as f:
        return json.load(f)


def deliver(news, point):
    """A file that was built and signed, but did not reach the drive."""
    version, signed = version_in(COPY), COPY + "/Build/HeroGacha-signed.apk"
    build = max(version_in(HERE)["build"], newest()) + 1
    name = following(version_in(HERE)["name"], point)
    need(version == {"build": build, "name": name}, f"the last build is {version['name']}, but {name} (build {build}) would be next")
    commit = git("rev-parse", "HEAD", at=COPY)
    need(subprocess.run(["git", "-C", MAIN, "merge-base", "--is-ancestor", commit, "main"], capture_output=True).returncode == 0, f"the commit of the build, {commit[:7]}, is not in main")
    with open(COPY + "/Build/result.txt", encoding="utf-8") as f:
        said = f.read().strip()
    need(said.startswith(f"ok {build} "), "the last build did not end well: " + said)
    need(os.path.exists(signed), f"there is no signed file: {signed}")
    with open(f"{COPY}/{NOTES}", encoding="utf-8") as f:
        inside = told(f.read())
    need(inside and {k: v for k, v in inside[0].items() if k != "date"} == {**version, "lines": news}, "the lines are not the ones inside the game: " + " | ".join(inside[0]["lines"] if inside else []))
    print(f"Delivering {version['name']}, built from {commit[:7]}, sha256 {sha256(signed)}", flush=True)
    hand_out(signed, version, news, with_notes(HERE, version, news, inside[0].get("date")), HERE, said)


def main(args):
    if args == ["--check"]:
        out = missing()
        if link():
            good, what = outside()
            if good:
                print("The download address answers from outside: " + what + ".")
            else:
                out.append(f"the download address does not work from outside: {what} (server.ps1 status, RELEASE.md)")
        else:
            print(f"No download address in {LINK}: the game of the next build would never ask for a newer one.")
        print("\n".join(out) if out else "Ready to ship.")
        return 1 if out else 0
    if args == ["--windows"]:
        need(free_memory() >= FREE_GB, f"only {free_memory():.1f} GB of memory free, {FREE_GB} are needed")
        windows_again()
        return 0
    point = args[:1] == ["--point"]
    args = args[1:] if point else args
    built = args[:1] == ["--deliver"]
    news = args[1:] if built else args
    lines = [a for a in news if not heading(a)]
    need(1 <= len(lines) <= 6 and all(0 < len(a) <= 120 and not a.startswith("-") for a in lines) and not any(set("<>\n") & set(a) for a in news),
         "say what is new in one to six lines of at most 120 letters, for players; headings (\"## Heroes\") do not count")
    if built:
        deliver(news, point)
        return 0
    out = missing()
    need(not out, "\n".join(out))
    commit = git("rev-parse", "HEAD")
    build = max(version_in(MAIN)["build"], newest()) + 1
    version = {"build": build, "name": following(version_in(MAIN)["name"], point)}
    print(f"Building {version['name']} from {commit[:7]}", flush=True)
    began = time.time()
    notes = with_notes(MAIN, version, news)
    fresh_copy(commit, version, notes)
    said = unity()
    raw, signed = COPY + "/Build/HeroGacha.apk", COPY + "/Build/HeroGacha-signed.apk"
    if os.path.exists(signed):
        os.remove(signed)
    sign(raw, signed)
    hand_out(signed, version, news, notes, MAIN, f"{(time.time() - began) / 60:.0f} min ({said})")
    try:          # the phones have theirs already, so a fault here takes nothing back
        windows(version)
    except (Stop, OSError) as e:
        print(f"WARNING: no Windows version of {version['name']}: {e}. Once it is mended: python Tools/release.py --windows")
    return 0


if __name__ == "__main__":
    sys.stdout.reconfigure(encoding="utf-8", errors="replace")
    try:
        sys.exit(main(sys.argv[1:]))
    except (Stop, OSError) as e:
        print(f"NOT RELEASED. {e}")
        sys.exit(1)
