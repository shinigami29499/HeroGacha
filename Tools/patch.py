"""The small update from one released APK to the next (RELEASE.md, "Small updates"). The phone rebuilds the new file from the installed one and this patch.
    python Tools/patch.py old.apk new.apk out.patch
new.apk must be packed by Assets/Plugins/Android/Patching.java ("repack", release.py does it). Every patch is proven here: the very Java code of the phone rebuilds the new file, byte for byte."""
import hashlib, lzma, os, struct, subprocess, sys, tempfile, zipfile, zlib
import numpy as np          # D:/AnimeArt/env/Scripts/python.exe has it

HERE = os.path.dirname(os.path.dirname(os.path.abspath(__file__))).replace("\\", "/")
SOURCE = HERE + "/Assets/Plugins/Android/Patching.java"
JDK = "E:/JDK-SDK/Java/jdk-17/bin/"
DATA = "assets/bin/Data/data.unity3d"
STORED, DEFLATE, UNITYFS = 0, 1, 2          # the numbers of Patching.java
WORTH = 64 * 1024
B = 32          # bytes that must agree exactly for a stretch to be looked at
CHUNK = 8 << 20
P = 0x100000001b3


def java(folder, *args):
    """Compiles Patching.java into folder, if it is not there yet, and runs its main."""
    classes = folder + "/classes"
    if not os.path.exists(classes + "/com/herogacha/game/Patching.class"):
        subprocess.run([JDK + "javac.exe", "-d", classes, SOURCE], check=True)
    subprocess.run([JDK + "java.exe", "-Xmx1g", "-cp", classes, "com.herogacha.game.Patching", *args], check=True)


def powers(x, n):
    a = np.full(n, x, np.uint64)
    a[0] = 1
    return np.multiply.accumulate(a)


def rolling(b):
    """The hash of the B bytes at every place of b: sum of b[i + k] * P^(B - 1 - k)."""
    n = len(b)
    c = np.zeros(n + 1, np.uint64)
    c[1:] = np.cumsum(b.astype(np.uint64) * powers(np.uint64(pow(P, -1, 2**64)), n))
    h = c[B:] - c[:-B]
    h *= powers(np.uint64(P), n - B + 1) * np.uint64(pow(P, B - 1, 2**64))
    return h


def aligned(b):
    """The same hash for the pieces of b that begin at 0, B, 2B and so on."""
    weights = powers(np.uint64(P), B)[::-1]
    out = np.empty(len(b) // B, np.uint64)
    for i in range(0, len(out), CHUNK // B):
        piece = b[i * B:min(i + CHUNK // B, len(out)) * B].reshape(-1, B).astype(np.uint64)
        out[i:i + len(piece)] = (piece * weights).sum(axis=1)
    return out


def stretches(old, new):
    """bsdiff's idea, small: where B bytes agree exactly, the match is stretched both ways while more bytes agree than not. Gives (place in new, place in old, length)."""
    O, N = np.frombuffer(old, np.uint8), np.frombuffer(new, np.uint8)
    if len(O) < B or len(N) < B:
        return []
    known = aligned(O)
    order = np.argsort(known, kind="stable")
    known = known[order]

    def stretch(x, y, most, step):
        best = score = got = k = 0
        while k < most:
            m = min(4096, most - k)
            a = N[x + k:x + k + m] if step > 0 else N[x - k - m:x - k][::-1]
            b = O[y + k:y + k + m] if step > 0 else O[y - k - m:y - k][::-1]
            s = score + np.cumsum(np.where(a == b, 1, -1))
            top = int(s.max())
            if top > best:
                best, got = top, k + int(s.argmax()) + 1
            score = int(s[-1])
            k += m
            if score < best - 64:
                break
        return got

    out, done = [], 0
    for start in range(0, len(N) - B + 1, CHUNK):
        h = rolling(N[start:start + CHUNK + B - 1])
        at = np.searchsorted(known, h)
        at[at == len(known)] = 0
        found = np.flatnonzero(known[at] == h)
        hits, where = found + start, order[at[found]] * B
        i = int(np.searchsorted(hits, done))
        while i < len(hits):
            x, y = int(hits[i]), int(where[i])
            if old[y:y + B] != new[x:x + B]:
                i += 1
                continue
            back = stretch(x, y, min(x - done, y), -1)
            ahead = stretch(x, y, min(len(N) - x, len(O) - y), 1)
            if ahead < B:
                i += 1
                continue
            out.append((x - back, y - back, back + ahead))
            done = x + ahead
            i = int(np.searchsorted(hits, done))
    return out


def delta(old, new, out):
    """The steps of one part, as Patching.java reads them: so much of the old with these differences, then these new bytes."""
    O, N = np.frombuffer(old, np.uint8), np.frombuffer(new, np.uint8)
    found = stretches(old, new)
    steps = [(0, 0, 0)] + found          # (place in new, place in old, length)
    for i, (x, y, n) in enumerate(steps):
        upto = steps[i + 1][0] if i + 1 < len(steps) else len(new)
        fresh = upto - x - n
        out.write(struct.pack(">iqi", n, y, fresh))
        out.write((N[x:x + n] - O[y:y + n]).tobytes())
        out.write(new[x + n:upto])
    out.write(struct.pack(">i", -1))


def lz4(src, size):
    out, i, end = bytearray(), 0, len(src)
    while i < end:
        token = src[i]
        i += 1
        length = token >> 4
        if length == 15:
            while True:
                c = src[i]
                i += 1
                length += c
                if c != 255:
                    break
        out += src[i:i + length]
        i += length
        if i >= end:
            break
        far = src[i] | src[i + 1] << 8
        i += 2
        match = token & 15
        if match == 15:
            while True:
                c = src[i]
                i += 1
                match += c
                if c != 255:
                    break
        match += 4
        a = len(out) - far
        if far >= match:
            out += out[a:a + match]
        else:
            out += (out[a:] * (match // far + 1))[:match]
    assert len(out) == size, "a damaged LZ4 block"
    return bytes(out)


def bundle(b):
    """A UnityFS file: where its blocks begin, their sizes and whether each is packed, and all of them unpacked."""
    assert b[:8] == b"UnityFS\0", "not UnityFS"
    version = struct.unpack_from(">I", b, 8)[0]
    i = 12
    for _ in range(2):
        i = b.index(0, i) + 1
    _, packed, unpacked, flags = struct.unpack_from(">qIII", b, i)
    assert version >= 7 and not flags & 0x80, "a UnityFS of another make"
    i = (i + 20 + 15) // 16 * 16
    table = b[i:i + packed]
    if flags & 0x3F:
        table = lz4(table, unpacked)
    at = i + packed
    if flags & 0x200:
        at = (at + 15) // 16 * 16
    blocks, plain, first = [], [], at
    for k in range(struct.unpack_from(">i", table, 16)[0]):
        size, stored, kind = struct.unpack_from(">IIH", table, 20 + 10 * k)
        blocks.append((size, bool(kind & 0x3F)))
        plain.append(lz4(b[at:at + stored], size) if kind & 0x3F else b[at:at + stored])
        at += stored
    assert at == len(b), "bytes behind the last block"
    return first, blocks, b"".join(plain)


class Apk:
    def __init__(self, path):
        with open(path, "rb") as f:
            self.bytes = f.read()
        with zipfile.ZipFile(path) as z:
            self.entries = sorted(z.infolist(), key=lambda e: e.header_offset)
        self.named = {e.filename: e for e in self.entries}

    def place(self, e):
        """Where the packed bytes of an entry lie."""
        name, extra = struct.unpack_from("<HH", self.bytes, e.header_offset + 26)
        return e.header_offset + 30 + name + extra, e.compress_size

    def raw(self, e):
        at, n = self.place(e)
        return self.bytes[at:at + n]


class Body:
    """The packed stream of steps behind the patch's first four bytes."""

    def __init__(self, f):
        self.f, self.z = f, lzma.LZMACompressor(format=lzma.FORMAT_ALONE, filters=[{"id": lzma.FILTER_LZMA1, "preset": 9, "dict_size": 1 << 23}])

    def write(self, data):
        self.f.write(self.z.compress(data))

    def close(self):
        self.f.write(self.z.flush())


def steps(old, new, out):
    written = 0

    def literal(upto):
        nonlocal written
        if upto > written:
            out.write(struct.pack(">Bi", 1, upto - written))
            out.write(new.bytes[written:upto])
            written = upto

    for e in new.entries:
        at, size = new.place(e)
        was = old.named.get(e.filename)
        if was is None or size < 1024:
            continue
        old_at, old_size = old.place(was)
        if old.raw(was) == new.raw(e):
            literal(at)
            out.write(struct.pack(">Bqq", 2, old_at, size))
        elif e.filename == DATA and e.compress_type == 0 and was.compress_type == 0:
            first, blocks, plain = bundle(new.raw(e))
            literal(at + first)
            out.write(struct.pack(">BBBqq", 3, UNITYFS, UNITYFS, old_at, old_size))
            out.write(struct.pack(">i", len(blocks)) + b"".join(struct.pack(">i?", n, packed) for n, packed in blocks))
            delta(bundle(old.raw(was))[2], plain, out)
        elif size >= WORTH and e.compress_type == was.compress_type and e.compress_type in (0, 8):
            literal(at)
            form = DEFLATE if e.compress_type == 8 else STORED
            unpack = (lambda x: zlib.decompress(x, -15)) if form == DEFLATE else (lambda x: x)
            out.write(struct.pack(">BBBqq", 3, form, form, old_at, old_size))
            delta(unpack(old.raw(was)), unpack(new.raw(e)), out)
        else:
            continue
        written = at + size
    literal(len(new.bytes))
    out.write(struct.pack(">B", 0))


def sha256(path):
    with open(path, "rb") as f:
        return hashlib.file_digest(f, "sha256").hexdigest()


def make(old, new, out):
    """Writes the patch and proves it. A patch that does not give the new file byte for byte is taken away again."""
    with open(out, "wb") as f:
        f.write(struct.pack(">I", 0x48475031))
        body = Body(f)
        steps(Apk(old), Apk(new), body)
        body.close()
    with tempfile.TemporaryDirectory() as folder:
        folder = folder.replace("\\", "/")
        java(folder, "apply", old, out, folder + "/rebuilt.apk")
        if sha256(folder + "/rebuilt.apk") != sha256(new):
            os.remove(out)
            raise RuntimeError("the patch does not give the new file")
    return os.path.getsize(out)


if __name__ == "__main__":
    size = make(*sys.argv[1:4])
    print(f"proven: {size / 2**20:.1f} MB instead of {os.path.getsize(sys.argv[2]) / 2**20:.1f} MB")
