"""The download server of the phones (RELEASE.md, "The download server"). It listens on this PC only; the tunnel brings the phones to it.
    python server.py [--folder F] [--link L] [--port N]
It answers GET and HEAD, and only two things, both behind the long random key of the address in E:/Secrets/HeroGacha/link.txt:
    /<key>              the note about the newest version (android.json, which release.py writes last)
    /<key>/apk[?build=N]  the file of that version, or of an older one that the note still names; with ranges, so a broken download goes on
    /<key>/apk?build=N&from=M  the small update from build M to the newest one, if the note names one
    /<key>/windows      the note for the Windows game (windows.txt)
    /<key>/zip?build=N  its file, with ranges
Everything else is "not found". It writes no key and no asked address anywhere."""
import argparse, hmac, http.server, json, os, re, sys, time
from urllib.parse import parse_qs, urlsplit

PORT = 8377
FOLDER, LINK = "E:/Project/HeroGacha-Releases", "E:/Secrets/HeroGacha/link.txt"
OURS = re.compile(r"HeroGacha-1\.[1-9]\d{0,5}(\.[1-9]\d?)?\.apk")
PATCH = re.compile(r"HeroGacha-1\.[1-9]\d{0,5}(\.[1-9]\d?)?-from-[1-9]\d{0,8}\.patch")
ZIP = re.compile(r"HeroGacha-1\.[1-9]\d{0,5}(\.[1-9]\d?)?-windows-[0-9a-f]{8}\.zip")
NONE_YET = b"no version yet\n"          # only for who knows the key: release.py --check tells by it that the way works before the first release


def part(header, size):
    """The piece a Range header asks for as (first, last); None: the whole file; False: a piece the file does not have.
    Only one piece at a time: a header with more, or with something else, is as if there were none."""
    m = re.fullmatch(r"bytes=(\d*)-(\d*)", (header or "").strip())
    if not m or not (m[1] or m[2]):
        return None
    if not m[1]:                                    # the last so many bytes
        return (max(size - int(m[2]), 0), size - 1) if int(m[2]) and size else False
    first, last = int(m[1]), int(m[2]) if m[2] else size - 1
    if m[2] and last < first:
        return None
    return (first, min(last, size - 1)) if first < size else False


class Handler(http.server.BaseHTTPRequestHandler):
    protocol_version = "HTTP/1.1"
    timeout = 60                                    # seconds a silent connection is kept
    what = "other"                                  # for the log: never the asked address

    def version_string(self):
        return "HeroGacha"

    def log_message(self, form, *args):
        pass

    def log_request(self, code="-", size="-"):
        line = f"{time.strftime('%Y-%m-%d %H:%M:%S')} {self.command if self.command in ('GET', 'HEAD') else 'other'} {self.what} {int(code) if str(code) != '-' else code}"
        try:
            if os.path.exists(self.server.log) and os.path.getsize(self.server.log) > 1024 * 1024:
                os.replace(self.server.log, self.server.log + ".old")
            with open(self.server.log, "a", encoding="utf-8") as f:
                f.write(line + "\n")
        except OSError:
            pass

    def answer(self, code, kind="text/plain", body=b"", extra=(), length=None):
        self.send_response(code)
        for name, value in [("Content-Type", kind), ("Content-Length", str(len(body) if length is None else length)),
                            ("Cache-Control", "private, no-store"), ("X-Robots-Tag", "noindex, nofollow"), ("X-Content-Type-Options", "nosniff"), *extra]:
            self.send_header(name, value)
        self.end_headers()
        if body and self.command == "GET":
            self.wfile.write(body)

    def note(self):
        try:
            with open(self.server.folder + "/android.json", "rb") as f:
                return f.read()
        except OSError:
            return None

    def do_GET(self):
        try:
            self.serve()
        except (ConnectionError, TimeoutError):
            self.close_connection = True            # the phone went away, it asks again

    do_HEAD = do_GET

    def serve(self):
        self.what = "other"
        address = urlsplit(self.path)
        steps = address.path.split("/")
        if len(steps) not in (2, 3) or steps[0] or not hmac.compare_digest(steps[1].encode("utf-8", "replace"), self.server.key) or len(steps) == 3 and steps[2] not in ("apk", "windows", "zip"):
            return self.answer(404)
        if len(steps) == 3 and steps[2] != "apk":
            self.what = "note" if steps[2] == "windows" else "file"
            return self.windows(steps[2], parse_qs(address.query).get("build", [None])[0])
        self.what = "note" if len(steps) == 2 else "file"
        text = self.note()
        if text is None:
            return self.answer(404, body=NONE_YET)
        if len(steps) == 2:
            return self.answer(200, "application/json", text)
        asked = parse_qs(address.query)
        self.send_file(text, asked.get("build", [None])[0], asked.get("from", [None])[0])

    def windows(self, asked, build):
        try:
            with open(self.server.folder + "/windows.txt", "rb") as f:
                text = f.read()
            if asked == "windows":
                return self.answer(200, "text/plain; charset=utf-8", text)
            newest, version, _, digest = text.split(b"\n")[:4]
            name = f"HeroGacha-{version.decode('ascii')}-windows-{digest[:8].decode('ascii')}.zip"
            if build != newest.decode("ascii") or not ZIP.fullmatch(name):
                return self.answer(404)
            file = open(f"{self.server.folder}/{name}", "rb")
        except (OSError, ValueError):
            return self.answer(404)
        self.stream(file, name, "application/zip")

    def send_file(self, text, build, since=None):
        try:
            note = json.loads(text)
            if since is None:
                ours, name = OURS, note["file"] if build is None or build == str(note["build"]) else note.get("older", {}).get(build)
            else:
                ours, name = PATCH, note.get("patches", {}).get(since, {}).get("file") if build == str(note["build"]) else None
            if not isinstance(name, str) or not ours.fullmatch(name):
                return self.answer(404)
            file = open(f"{self.server.folder}/{name}", "rb")
        except (OSError, ValueError, KeyError, TypeError, AttributeError):
            return self.answer(404)
        self.stream(file, name, "application/vnd.android.package-archive")

    def stream(self, file, name, kind):
        """The file, or the piece of it that is asked for."""
        with file:
            size = os.fstat(file.fileno()).st_size
            piece = part(self.headers.get("Range"), size)
            if piece is False:
                return self.answer(416, extra=[("Content-Range", f"bytes */{size}")])
            first, last = piece or (0, size - 1)
            left = last - first + 1
            extra = [("Accept-Ranges", "bytes"), ("Content-Disposition", f'attachment; filename="{name}"')]
            if piece:
                extra.append(("Content-Range", f"bytes {first}-{last}/{size}"))
            self.answer(206 if piece else 200, kind, extra=extra, length=left)
            if self.command != "GET":
                return
            file.seek(first)
            while left and (chunk := file.read(min(left, 64 * 1024))):
                self.wfile.write(chunk)
                left -= len(chunk)
            if left:
                self.close_connection = True        # the file became shorter: the phone sees a broken download


class Server(http.server.ThreadingHTTPServer):
    allow_reuse_address = False                     # on Windows a second server could else take the same port without a word
    daemon_threads = True


def key_of(link):
    with open(link, encoding="utf-8") as f:
        key = f.read().strip().rstrip("/").split("/")[-1]
    if not re.fullmatch(r"[A-Za-z0-9]{32,}", key):
        sys.exit(f"{link} holds no address with a key of at least 32 letters")
    return key.encode()


def main():
    p = argparse.ArgumentParser()
    p.add_argument("--folder", default=FOLDER)
    p.add_argument("--link", default=LINK)
    p.add_argument("--port", type=int, default=PORT)
    a = p.parse_args()
    server = Server(("127.0.0.1", a.port), Handler)
    server.folder, server.key, server.log = a.folder, key_of(a.link), a.folder + "/server.log"
    server.serve_forever()


if __name__ == "__main__":
    main()
