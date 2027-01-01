package com.herogacha.game;

import java.io.BufferedInputStream;
import java.io.BufferedOutputStream;
import java.io.ByteArrayOutputStream;
import java.io.DataInputStream;
import java.io.DataOutputStream;
import java.io.EOFException;
import java.io.File;
import java.io.FileInputStream;
import java.io.FileOutputStream;
import java.io.IOException;
import java.io.InputStream;
import java.io.OutputStream;
import java.io.RandomAccessFile;
import java.nio.charset.StandardCharsets;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.List;
import java.util.zip.CRC32;
import java.util.zip.Inflater;

/**
 * Small updates: builds the new APK from the installed one and a patch. An APK holds its large parts packed (the program with deflate, Unity's data with LZ4),
 * and a changed byte changes everything behind it in the packed form. So the patch holds the differences of the unpacked parts, and they are packed again here.
 * The packing must give the very bytes of the released file on every machine, so the two packers are written out below: Android's own zlib differs from phone to phone.
 * The same file runs on the PC: release.py packs each build with it (main "repack") before signing, and Tools/patch.py proves every patch with it (main "apply").
 * No Android classes in here, so that the PC can compile it.
 */
public final class Patching {

    private static final int MAGIC = 0x48475031;          // "HGP1"
    private static final int END = 0, BYTES = 1, COPY = 2, PART = 3;
    private static final int STORED = 0, DEFLATE = 1, UNITYFS = 2;
    private static final int PIECE = 64 * 1024;

    private Patching() { }

    /* ---------------------------------------------------------------- applying */

    /** Writes target from old and patch. work is an empty folder for the unpacked old parts. The caller checks size and SHA-256 of the target. */
    public static void apply(File old, File patch, File target, File work) throws IOException {
        try (InputStream raw = new BufferedInputStream(new FileInputStream(patch));
             RandomAccessFile source = new RandomAccessFile(old, "r");
             OutputStream out = new BufferedOutputStream(new FileOutputStream(target), PIECE)) {
            if (new DataInputStream(raw).readInt() != MAGIC) throw new IOException("not a patch");
            DataInputStream in = new DataInputStream(new BufferedInputStream(new Unlzma(raw), PIECE));
            byte[] buffer = new byte[PIECE];
            while (true) {
                int what = in.readUnsignedByte();
                if (what == END) break;
                if (what == BYTES) pass(in, out, in.readInt(), buffer);
                else if (what == COPY) {
                    source.seek(in.readLong());
                    for (long left = in.readLong(); left > 0; ) {
                        int count = (int) Math.min(left, buffer.length);
                        source.readFully(buffer, 0, count);
                        out.write(buffer, 0, count);
                        left -= count;
                    }
                } else if (what == PART) part(source, in, out, work, buffer);
                else throw new IOException("unknown step in the patch");
            }
        }
    }

    private static void pass(InputStream in, OutputStream out, long left, byte[] buffer) throws IOException {
        while (left > 0) {
            int count = in.read(buffer, 0, (int) Math.min(left, buffer.length));
            if (count < 0) throw new EOFException();
            out.write(buffer, 0, count);
            left -= count;
        }
    }

    /** One packed part of the new file: unpacks the old part it comes from, then takes "so much of the old with these differences, then these new bytes" until the part is full. */
    private static void part(RandomAccessFile source, DataInputStream in, OutputStream out, File work, byte[] buffer) throws IOException {
        int form = in.readUnsignedByte(), from = in.readUnsignedByte();
        long at = in.readLong(), length = in.readLong();
        File plain = new File(work, "part");
        try {
            try (OutputStream to = new BufferedOutputStream(new FileOutputStream(plain), PIECE)) {
                if (from == STORED) copy(source, at, length, to);
                else if (from == DEFLATE) inflate(source, at, length, to);
                else if (from == UNITYFS) Bundle.read(source, at).unpack(source, to);
                else throw new IOException("unknown form in the patch");
            }
            int[] sizes = null;
            boolean[] packed = null;
            if (form == UNITYFS) {
                sizes = new int[in.readInt()];
                packed = new boolean[sizes.length];
                for (int i = 0; i < sizes.length; i++) {
                    sizes[i] = in.readInt();
                    packed[i] = in.readBoolean();
                }
            }
            Packer packer = form == STORED ? new Packer(out) : form == DEFLATE ? new Deflate(out) : form == UNITYFS ? new Blocks(out, sizes, packed) : null;
            if (packer == null) throw new IOException("unknown form in the patch");
            byte[] before = new byte[PIECE];
            try (RandomAccessFile was = new RandomAccessFile(plain, "r")) {
                while (true) {
                    int same = in.readInt();
                    if (same < 0) break;
                    was.seek(in.readLong());
                    int fresh = in.readInt();
                    while (same > 0) {
                        int count = Math.min(same, PIECE);
                        in.readFully(buffer, 0, count);
                        was.readFully(before, 0, count);
                        for (int i = 0; i < count; i++) buffer[i] += before[i];
                        packer.write(buffer, 0, count);
                        same -= count;
                    }
                    pass(in, packer, fresh, buffer);
                }
            }
            packer.finish();
        } finally {
            plain.delete();
        }
    }

    private static void copy(RandomAccessFile source, long at, long length, OutputStream to) throws IOException {
        byte[] buffer = new byte[PIECE];
        source.seek(at);
        while (length > 0) {
            int count = (int) Math.min(length, buffer.length);
            source.readFully(buffer, 0, count);
            to.write(buffer, 0, count);
            length -= count;
        }
    }

    private static void inflate(RandomAccessFile source, long at, long length, OutputStream to) throws IOException {
        Inflater inflater = new Inflater(true);
        byte[] in = new byte[PIECE], out = new byte[PIECE];
        try {
            source.seek(at);
            while (!inflater.finished()) {
                if (inflater.needsInput()) {
                    int count = (int) Math.min(length, in.length);
                    if (count == 0) throw new EOFException();
                    source.readFully(in, 0, count);
                    inflater.setInput(in, 0, count);
                    length -= count;
                }
                to.write(out, 0, inflater.inflate(out));
            }
        } catch (java.util.zip.DataFormatException exception) {
            throw new IOException(exception);
        } finally {
            inflater.end();
        }
    }

    /* ---------------------------------------------------------------- the patch's own packing: LZMA, a third smaller than deflate; Android has no unpacker for it */

    /** An ".lzma" stream as Python's lzma writes it (LZMA1, end marker), after the published description of the format (LzmaSpec, public domain). */
    static final class Unlzma extends InputStream {
        private static final int END_MARK = -1;
        private final InputStream in;
        private final int lc, literalPlaceMask, placeMask;
        private final byte[] window;
        private int head, filled, state, rep0, rep1, rep2, rep3, left;          // left: bytes of a match still to hand out
        private long total, range = 0xFFFFFFFFL, code;
        private boolean done;

        private final short[] isMatch = fresh(12 << 4), isRep = fresh(12), isRep0 = fresh(12), isRep1 = fresh(12), isRep2 = fresh(12), isRep0Long = fresh(12 << 4);
        private final short[] literal, slot = fresh(4 << 6), special = fresh(115), align = fresh(16);
        private final Length length = new Length(), repLength = new Length();

        private static short[] fresh(int n) {
            short[] p = new short[n];
            Arrays.fill(p, (short) 1024);
            return p;
        }

        private static final class Length {
            final short[] choice = fresh(2), low = fresh(16 << 3), middle = fresh(16 << 3), high = fresh(256);
        }

        Unlzma(InputStream in) throws IOException {
            this.in = in;
            int kind = next();
            if (kind >= 225) throw new IOException("not LZMA");
            lc = kind % 9;
            literalPlaceMask = (1 << kind / 9 % 5) - 1;
            placeMask = (1 << kind / 9 / 5) - 1;
            literal = fresh(0x300 << (lc + kind / 9 % 5));
            int size = 0;
            for (int i = 0; i < 4; i++) size |= next() << 8 * i;
            if (size <= 0 || size > 1 << 26) throw new IOException("a window too large");
            window = new byte[Math.max(size, 4096)];
            for (int i = 0; i < 8; i++) next();          // the length: unknown, the end marker says it
            if (next() != 0) throw new IOException("not LZMA");
            for (int i = 0; i < 4; i++) code = code << 8 | next();
        }

        private int next() throws IOException {
            int b = in.read();
            if (b < 0) throw new EOFException();
            return b;
        }

        private void shift() throws IOException {
            if (range < 1 << 24) {
                range <<= 8;
                code = (code << 8 | next()) & 0xFFFFFFFFL;
            }
        }

        private int bit(short[] p, int i) throws IOException {
            long bound = (range >>> 11) * p[i];
            int bit;
            if (code < bound) {
                range = bound;
                p[i] += (2048 - p[i]) >> 5;
                bit = 0;
            } else {
                range -= bound;
                code -= bound;
                p[i] -= p[i] >> 5;
                bit = 1;
            }
            shift();
            return bit;
        }

        private int tree(short[] p, int at, int bits) throws IOException {
            int m = 1;
            for (int i = 0; i < bits; i++) m = m << 1 | bit(p, at + m);
            return m - (1 << bits);
        }

        private int reverse(short[] p, int at, int bits) throws IOException {
            int m = 1, value = 0;
            for (int i = 0; i < bits; i++) {
                int b = bit(p, at + m);
                m = m << 1 | b;
                value |= b << i;
            }
            return value;
        }

        private int length(Length l, int place) throws IOException {
            if (bit(l.choice, 0) == 0) return tree(l.low, place << 3, 3);
            if (bit(l.choice, 1) == 0) return 8 + tree(l.middle, place << 3, 3);
            return 16 + tree(l.high, 0, 8);
        }

        private int distance(int len) throws IOException {
            int s = tree(slot, Math.min(len, 3) << 6, 6);
            if (s < 4) return s;
            int direct = (s >> 1) - 1, far = (2 | (s & 1)) << direct;
            if (s < 14) return far + reverse(special, far - s, direct);
            int plain = 0;
            for (int i = 0; i < direct - 4; i++) {
                range >>>= 1;
                int b = code >= range ? 1 : 0;
                if (b == 1) code -= range;
                plain = plain << 1 | b;
                shift();
            }
            return far + (plain << 4) + reverse(align, 0, 4);
        }

        private byte back(int far) {
            int i = head - far - 1;
            return window[i < 0 ? i + window.length : i];
        }

        private void put(byte b) {
            window[head] = b;
            if (++head == window.length) head = 0;
            if (filled < window.length) filled++;
            total++;
        }

        /** The next symbol: a byte (0 to 255) is returned; a match only sets left, then -2; the end marker gives END_MARK. */
        private int symbol() throws IOException {
            int place = (int) total & placeMask;
            if (bit(isMatch, state << 4 | place) == 0) {
                int before = filled > 0 ? back(0) & 255 : 0;
                int at = 0x300 * ((((int) total & literalPlaceMask) << lc) + (before >> (8 - lc)));
                int s = 1;
                if (state >= 7) {
                    int like = back(rep0) & 255;
                    while (s < 0x100) {
                        int expected = like >> 7 & 1;
                        like <<= 1;
                        int b = bit(literal, at + ((1 + expected) << 8) + s);
                        s = s << 1 | b;
                        if (b != expected) break;
                    }
                }
                while (s < 0x100) s = s << 1 | bit(literal, at + s);
                state = state < 4 ? 0 : state < 10 ? state - 3 : state - 6;
                return s & 255;
            }
            int len;
            if (bit(isRep, state) == 0) {
                rep3 = rep2;
                rep2 = rep1;
                rep1 = rep0;
                len = length(length, place);
                state = state < 7 ? 7 : 10;
                rep0 = distance(len);
                if (rep0 == -1) return END_MARK;
            } else {
                if (bit(isRep0, state) == 0) {
                    if (bit(isRep0Long, state << 4 | place) == 0) {
                        state = state < 7 ? 9 : 11;
                        left = 1;
                        return -2;
                    }
                } else {
                    int far;
                    if (bit(isRep1, state) == 0) far = rep1;
                    else {
                        if (bit(isRep2, state) == 0) far = rep2;
                        else {
                            far = rep3;
                            rep3 = rep2;
                        }
                        rep2 = rep1;
                    }
                    rep1 = rep0;
                    rep0 = far;
                }
                len = length(repLength, place);
                state = state < 7 ? 8 : 11;
            }
            if (rep0 < 0 || rep0 >= filled) throw new IOException("a damaged patch");
            left = len + 2;
            return -2;
        }

        @Override public int read() throws IOException {
            byte[] one = new byte[1];
            return read(one, 0, 1) < 0 ? -1 : one[0] & 255;
        }

        @Override public int read(byte[] b, int off, int len) throws IOException {
            int n = 0;
            while (n < len) {
                if (left > 0) {
                    byte c = back(rep0);
                    put(c);
                    b[off + n++] = c;
                    left--;
                } else if (done) break;
                else {
                    int s = symbol();
                    if (s >= 0) {
                        put((byte) s);
                        b[off + n++] = (byte) s;
                    } else if (s == END_MARK) done = true;
                }
            }
            return n == 0 && len > 0 ? -1 : n;
        }
    }

    /* ---------------------------------------------------------------- the packers */

    /** Takes the plain bytes of a part and writes its packed form; this one does not pack. */
    static class Packer extends OutputStream {
        final OutputStream out;

        Packer(OutputStream out) { this.out = out; }

        @Override public void write(int b) throws IOException { write(new byte[] { (byte) b }, 0, 1); }

        @Override public void write(byte[] b, int off, int len) throws IOException { out.write(b, off, len); }

        void finish() throws IOException { }
    }

    /** The data blocks of a UnityFS file, each packed with LZ4 by itself. */
    static final class Blocks extends Packer {
        private final int[] sizes;
        private final boolean[] packed;
        private byte[] block = new byte[0];
        private int number, filled;

        Blocks(OutputStream out, int[] sizes, boolean[] packed) {
            super(out);
            this.sizes = sizes;
            this.packed = packed;
        }

        @Override public void write(byte[] b, int off, int len) throws IOException {
            while (len > 0) {
                if (number >= sizes.length) throw new IOException("more data than blocks");
                if (filled == 0 && block.length < sizes[number]) block = new byte[sizes[number]];
                int count = Math.min(len, sizes[number] - filled);
                System.arraycopy(b, off, block, filled, count);
                filled += count;
                off += count;
                len -= count;
                if (filled == sizes[number]) {
                    if (packed[number]) out.write(lz4(block, filled));
                    else out.write(block, 0, filled);
                    number++;
                    filled = 0;
                }
            }
        }

        @Override void finish() throws IOException {
            if (number != sizes.length) throw new IOException("blocks missing");
        }
    }

    /** One LZ4 block: at each place the longest of the earlier matches, one byte of waiting if the next place has a longer one. */
    static byte[] lz4(byte[] data, int length) {
        ByteArrayOutputStream out = new ByteArrayOutputStream(length / 2 + 16);
        int[] head = new int[1 << 16], chain = new int[1 << 16];
        Arrays.fill(head, -1);
        // The format's own rules: the last five bytes are literals, and no match begins in the last twelve.
        int lastStart = length - 12, lastByte = length - 5, anchor = 0, at = 0, known = 0;
        int[] best = new int[2], next = new int[2];
        while (at <= lastStart) {
            known = insert(data, head, chain, known, at);
            find(data, head, chain, at, lastByte, best);
            if (best[0] < 4) {
                at++;
                continue;
            }
            while (at < lastStart) {
                known = insert(data, head, chain, known, at + 1);
                find(data, head, chain, at + 1, lastByte, next);
                if (next[0] <= best[0]) break;
                at++;
                best[0] = next[0];
                best[1] = next[1];
            }
            sequence(out, data, anchor, at - anchor, best[1], best[0]);
            at += best[0];
            anchor = at;
        }
        sequence(out, data, anchor, length - anchor, 0, 0);
        return out.toByteArray();
    }

    private static int hash4(byte[] d, int i) {
        int four = (d[i] & 255) | (d[i + 1] & 255) << 8 | (d[i + 2] & 255) << 16 | (d[i + 3] & 255) << 24;
        return (four * -1640531535) >>> 16;
    }

    private static int insert(byte[] data, int[] head, int[] chain, int from, int to) {
        for (; from < to; from++) {
            int h = hash4(data, from);
            chain[from & 0xFFFF] = head[h];
            head[h] = from;
        }
        return from;
    }

    /** best[0] the length, best[1] the distance. */
    private static void find(byte[] data, int[] head, int[] chain, int at, int lastByte, int[] best) {
        best[0] = 0;
        int most = lastByte - at;
        for (int c = head[hash4(data, at)], tries = 64; c >= 0 && at - c <= 65535 && tries > 0; tries--) {
            if (best[0] < most && data[c + best[0]] == data[at + best[0]]) {
                int n = 0;
                while (n < most && data[c + n] == data[at + n]) n++;
                if (n > best[0]) {
                    best[0] = n;
                    best[1] = at - c;
                }
            }
            int earlier = chain[c & 0xFFFF];
            if (earlier >= c) break;
            c = earlier;
        }
    }

    private static void sequence(ByteArrayOutputStream out, byte[] data, int from, int literals, int distance, int match) {
        int more = match == 0 ? 0 : match - 4;
        out.write(Math.min(literals, 15) << 4 | Math.min(more, 15));
        if (literals >= 15) rest(out, literals - 15);
        out.write(data, from, literals);
        if (match == 0) return;
        out.write(distance);
        out.write(distance >> 8);
        if (more >= 15) rest(out, more - 15);
    }

    private static void rest(ByteArrayOutputStream out, int left) {
        for (; left >= 255; left -= 255) out.write(255);
        out.write(left);
    }

    /** Deflate (RFC 1951): matches by hash chains with one byte of waiting, then a block with its own Huffman codes for every 32768 symbols. */
    static final class Deflate extends Packer {
        private static final int WINDOW = 32768, MOST = 258, SYMBOLS = 32768, KEEP = MOST + 4;
        private static final int[] LENGTH_BASE = { 3, 4, 5, 6, 7, 8, 9, 10, 11, 13, 15, 17, 19, 23, 27, 31, 35, 43, 51, 59, 67, 83, 99, 115, 131, 163, 195, 227, 258 };
        private static final int[] LENGTH_BITS = { 0, 0, 0, 0, 0, 0, 0, 0, 1, 1, 1, 1, 2, 2, 2, 2, 3, 3, 3, 3, 4, 4, 4, 4, 5, 5, 5, 5, 0 };
        private static final int[] FAR_BASE = { 1, 2, 3, 4, 5, 7, 9, 13, 17, 25, 33, 49, 65, 97, 129, 193, 257, 385, 513, 769, 1025, 1537, 2049, 3073, 4097, 6145, 8193, 12289, 16385, 24577 };
        private static final int[] FAR_BITS = { 0, 0, 0, 0, 1, 1, 2, 2, 3, 3, 4, 4, 5, 5, 6, 6, 7, 7, 8, 8, 9, 9, 10, 10, 11, 11, 12, 12, 13, 13 };
        private static final int[] ORDER = { 16, 17, 18, 0, 8, 7, 9, 6, 10, 5, 11, 4, 12, 3, 13, 2, 14, 1, 15 };

        /** The last window and what is not packed yet; base is the place in the whole part of data[0]. */
        private final byte[] data = new byte[4 * WINDOW + PIECE];
        private final int[] head = new int[1 << 15], chain = new int[WINDOW];
        private long base;
        private int filled, at, known;
        private final int[] symbols = new int[SYMBOLS];          // literal, or length << 16 | distance
        private int count;
        private long bits;
        private int held;

        Deflate(OutputStream out) {
            super(out);
            Arrays.fill(head, -1);
        }

        @Override public void write(byte[] b, int off, int len) throws IOException {
            while (len > 0) {
                if (filled == data.length) slide();
                int n = Math.min(len, data.length - filled);
                System.arraycopy(b, off, data, filled, n);
                filled += n;
                off += n;
                len -= n;
                pack(filled - KEEP);
            }
        }

        @Override void finish() throws IOException {
            pack(filled);
            block(true);
            if (held > 0) out.write((int) bits);
            held = 0;
        }

        private void slide() {
            int drop = at - WINDOW;          // at is within KEEP of filled, so this is most of the buffer
            System.arraycopy(data, drop, data, 0, filled - drop);
            filled -= drop;
            at -= drop;
            base += drop;
        }

        private int hash3(int i) {
            int three = (data[i] & 255) | (data[i + 1] & 255) << 8 | (data[i + 2] & 255) << 16;
            return (three * -1640531535) >>> 17;
        }

        /** Places are counted in the whole part, so that they stay right when the buffer slides. A part is under 2 GB. */
        private void insert(int to) {
            int place = (int) base;
            for (; known < place + to && known - place + 2 < filled; known++) {
                int h = hash3(known - place);
                chain[known & (WINDOW - 1)] = head[h];
                head[h] = known;
            }
        }

        private void find(int i, int[] best) {
            best[0] = 0;
            int most = Math.min(MOST, filled - i);
            if (most < 3) return;
            int place = (int) base, here = place + i;
            for (int c = head[hash3(i)], tries = 128; c >= 0 && here - c <= WINDOW && c >= place && tries > 0; tries--) {
                int j = c - place;
                if (best[0] < most && data[j + best[0]] == data[i + best[0]]) {
                    int n = 0;
                    while (n < most && data[j + n] == data[i + n]) n++;
                    if (n > best[0]) {
                        best[0] = n;
                        best[1] = here - c;
                        if (n == most) break;
                    }
                }
                int earlier = chain[c & (WINDOW - 1)];
                if (earlier >= c) break;
                c = earlier;
            }
            if (best[0] == 3 && best[1] > 4096) best[0] = 0;
        }

        /** Packs every place before end. */
        private void pack(int end) throws IOException {
            int[] best = new int[2], next = new int[2];
            while (at < end) {
                insert(at);
                find(at, best);
                if (best[0] >= 3 && at + 1 < filled) {
                    insert(at + 1);
                    find(at + 1, next);
                    if (next[0] > best[0]) best[0] = 0;          // this byte goes as it is, the longer match follows
                }
                if (best[0] >= 3) {
                    symbols[count++] = best[0] << 16 | best[1] - 1;
                    at += best[0];
                } else symbols[count++] = data[at++] & 255;
                if (count == SYMBOLS) block(false);
            }
        }

        private static int code(int[] bases, int value) {
            int i = Arrays.binarySearch(bases, value);
            return i >= 0 ? i : -i - 2;
        }

        private void put(int value, int length) throws IOException {
            bits |= (long) value << held;
            held += length;
            while (held >= 8) {
                out.write((int) bits & 255);
                bits >>>= 8;
                held -= 8;
            }
        }

        /** Huffman code lengths of at most limit bits: the usual tree; if it comes out too deep, the counts are halved and it is built again. */
        private static int[] lengths(int[] counts, int limit) {
            int n = counts.length;
            int[] weight = counts.clone(), result = new int[n];
            while (true) {
                long[] heap = new long[n];          // weight << 20 | node, so that equal weights have one order
                int[] parent = new int[2 * n];
                int size = 0;
                for (int i = 0; i < n; i++) if (weight[i] > 0) size = add(heap, size, (long) weight[i] << 20 | i);
                for (int i = 0; size < 2; i++) if (weight[i] == 0) size = add(heap, size, 1L << 20 | i);          // a code needs two symbols
                int node = n;
                long[] used = heap;
                int[] leaves = new int[size];
                for (int i = 0; i < size; i++) leaves[i] = (int) (heap[i] & 0xFFFFF);
                while (size > 1) {
                    long a = used[0];
                    size = take(used, size);
                    long b = used[0];
                    size = take(used, size);
                    parent[(int) (a & 0xFFFFF)] = node;
                    parent[(int) (b & 0xFFFFF)] = node;
                    size = add(used, size, (a >>> 20) + (b >>> 20) << 20 | node);
                    node++;
                }
                boolean deep = false;
                for (int leaf : leaves) {
                    int depth = 0;
                    for (int k = leaf; k != node - 1; k = parent[k]) depth++;
                    result[leaf] = depth;
                    deep |= depth > limit;
                }
                if (!deep) return result;
                for (int i = 0; i < n; i++) if (weight[i] > 0) weight[i] = (weight[i] + 1) / 2;
            }
        }

        private static int add(long[] heap, int size, long value) {
            int i = size;
            for (; i > 0 && heap[(i - 1) / 2] > value; i = (i - 1) / 2) heap[i] = heap[(i - 1) / 2];
            heap[i] = value;
            return size + 1;
        }

        private static int take(long[] heap, int size) {
            long last = heap[--size];
            int i = 0;
            for (int child; (child = 2 * i + 1) < size; i = child) {
                if (child + 1 < size && heap[child + 1] < heap[child]) child++;
                if (heap[child] >= last) break;
                heap[i] = heap[child];
            }
            heap[i] = last;
            return size;
        }

        /** The canonical codes of those lengths, already turned round, because deflate writes a code from its highest bit. */
        private static int[] codes(int[] lengths) {
            int[] number = new int[16], next = new int[16], codes = new int[lengths.length];
            for (int length : lengths) if (length > 0) number[length]++;
            for (int i = 1, code = 0; i < 16; i++) next[i] = code = (code + number[i - 1]) << 1;
            for (int i = 0; i < lengths.length; i++)
                if (lengths[i] > 0) codes[i] = Integer.reverse(next[lengths[i]]++) >>> (32 - lengths[i]);
            return codes;
        }

        private void block(boolean last) throws IOException {
            int[] literal = new int[286], far = new int[30];
            for (int i = 0; i < count; i++) {
                int s = symbols[i];
                if (s < 1 << 16) literal[s]++;
                else {
                    literal[257 + code(LENGTH_BASE, s >>> 16)]++;
                    far[code(FAR_BASE, (s & 0xFFFF) + 1)]++;
                }
            }
            literal[256] = 1;
            int[] literalLengths = lengths(literal, 15), farLengths = lengths(far, 15);
            int literals = 286, fars = 30;
            while (literals > 257 && literalLengths[literals - 1] == 0) literals--;
            while (fars > 1 && farLengths[fars - 1] == 0) fars--;
            int[] all = new int[literals + fars];
            System.arraycopy(literalLengths, 0, all, 0, literals);
            System.arraycopy(farLengths, 0, all, literals, fars);
            // The lengths themselves, with runs: symbol | extra value << 8
            int[] told = new int[all.length], often = new int[19];
            int m = 0;
            for (int i = 0; i < all.length; ) {
                int run = 1;
                while (i + run < all.length && all[i + run] == all[i]) run++;
                if (all[i] == 0 && run >= 3) {
                    run = Math.min(run, 138);
                    told[m++] = run >= 11 ? 18 | (run - 11) << 8 : 17 | (run - 3) << 8;
                } else if (all[i] != 0 && run >= 4) {
                    run = Math.min(run, 7);
                    told[m++] = all[i];
                    often[all[i]]++;
                    told[m++] = 16 | (run - 4) << 8;
                } else {
                    run = 1;
                    told[m++] = all[i];
                }
                often[told[m - 1] & 255]++;
                i += run;
            }
            int[] smallLengths = lengths(often, 7), small = codes(smallLengths);
            int shown = 19;
            while (shown > 4 && smallLengths[ORDER[shown - 1]] == 0) shown--;
            put(last ? 1 : 0, 1);
            put(2, 2);
            put(literals - 257, 5);
            put(fars - 1, 5);
            put(shown - 4, 4);
            for (int i = 0; i < shown; i++) put(smallLengths[ORDER[i]], 3);
            for (int i = 0; i < m; i++) {
                int symbol = told[i] & 255;
                put(small[symbol], smallLengths[symbol]);
                if (symbol >= 16) put(told[i] >>> 8, symbol == 16 ? 2 : symbol == 17 ? 3 : 7);
            }
            int[] literalCodes = codes(literalLengths), farCodes = codes(farLengths);
            for (int i = 0; i < count; i++) {
                int s = symbols[i];
                if (s < 1 << 16) put(literalCodes[s], literalLengths[s]);
                else {
                    int length = s >>> 16, distance = (s & 0xFFFF) + 1, l = code(LENGTH_BASE, length), d = code(FAR_BASE, distance);
                    put(literalCodes[257 + l], literalLengths[257 + l]);
                    put(length - LENGTH_BASE[l], LENGTH_BITS[l]);
                    put(farCodes[d], farLengths[d]);
                    put(distance - FAR_BASE[d], FAR_BITS[d]);
                }
            }
            put(literalCodes[256], literalLengths[256]);
            count = 0;
        }
    }

    /* ---------------------------------------------------------------- UnityFS */

    /** Unity's container of the game's data (assets/bin/Data/data.unity3d): a header, a table of the blocks, the blocks. */
    static final class Bundle {
        byte[] start;          // up to the size of the whole file
        int form, flags, unpackedTable;
        byte[] table;          // unpacked
        int[] sizes, packedSizes, blockFlags;
        long data;             // where the blocks begin in the source file

        static Bundle read(RandomAccessFile file, long at) throws IOException {
            Bundle b = new Bundle();
            file.seek(at);
            ByteArrayOutputStream start = new ByteArrayOutputStream();
            byte[] name = new byte[8];
            file.readFully(name);
            if (!new String(name, StandardCharsets.US_ASCII).equals("UnityFS\0")) throw new IOException("not UnityFS");
            start.write(name);
            DataOutputStream s = new DataOutputStream(start);
            b.form = file.readInt();
            s.writeInt(b.form);
            for (int texts = 0; texts < 2; ) {
                int c = file.readUnsignedByte();
                start.write(c);
                if (c == 0) texts++;
            }
            b.start = start.toByteArray();
            file.readLong();
            int packedTable = file.readInt();
            b.unpackedTable = file.readInt();
            b.flags = file.readInt();
            if ((b.flags & 0x80) != 0 || b.form < 7) throw new IOException("a UnityFS of another make");
            long here = align(file.getFilePointer() - at);
            file.seek(at + here);
            byte[] table = new byte[packedTable];
            file.readFully(table);
            b.table = (b.flags & 0x3F) != 0 ? unlz4(table, b.unpackedTable) : table;
            long after = here + packedTable;
            if ((b.flags & 0x200) != 0) after = align(after);
            b.data = at + after;
            DataInputStream t = new DataInputStream(new java.io.ByteArrayInputStream(b.table, 16, b.table.length - 16));
            int count = t.readInt();
            b.sizes = new int[count];
            b.packedSizes = new int[count];
            b.blockFlags = new int[count];
            for (int i = 0; i < count; i++) {
                b.sizes[i] = t.readInt();
                b.packedSizes[i] = t.readInt();
                b.blockFlags[i] = t.readUnsignedShort();
                if ((b.blockFlags[i] & 0x3F) == 1) throw new IOException("LZMA blocks");
            }
            return b;
        }

        private static long align(long n) { return (n + 15) / 16 * 16; }

        void unpack(RandomAccessFile file, OutputStream to) throws IOException {
            long at = data;
            for (int i = 0; i < sizes.length; i++) {
                byte[] packed = new byte[packedSizes[i]];
                file.seek(at);
                file.readFully(packed);
                to.write((blockFlags[i] & 0x3F) != 0 ? unlz4(packed, sizes[i]) : packed);
                at += packed.length;
            }
        }

        /** The same container, its blocks and its table packed by the packers here. */
        void repack(RandomAccessFile file, File target) throws IOException {
            byte[] newTable = table.clone();
            File aside = new File(target.getPath() + ".blocks");          // not in memory: with 1.53 the growing array no longer fitted into the 1 GB of this step
            long held = 0;
            long at = data;
            try (OutputStream blocks = new BufferedOutputStream(new FileOutputStream(aside), PIECE)) {
                for (int i = 0; i < sizes.length; i++) {
                    byte[] packed = new byte[packedSizes[i]];
                    file.seek(at);
                    file.readFully(packed);
                    at += packed.length;
                    if ((blockFlags[i] & 0x3F) != 0) {
                        byte[] plain = unlz4(packed, sizes[i]);
                        packed = lz4(plain, plain.length);
                    }
                    blocks.write(packed);
                    held += packed.length;
                    int entry = 20 + 10 * i + 4;
                    for (int k = 0; k < 4; k++) newTable[entry + k] = (byte) (packed.length >>> (24 - 8 * k));
                }
            }
            byte[] told = (flags & 0x3F) != 0 ? lz4(newTable, newTable.length) : newTable;
            long header = align(start.length + 20), body = header + told.length;
            if ((flags & 0x200) != 0) body = align(body);
            try (DataOutputStream out = new DataOutputStream(new BufferedOutputStream(new FileOutputStream(target), PIECE))) {
                out.write(start);
                out.writeLong(body + held);
                out.writeInt(told.length);
                out.writeInt(unpackedTable);
                out.writeInt(flags);
                out.write(new byte[(int) (header - start.length - 20)]);
                out.write(told);
                out.write(new byte[(int) (body - header - told.length)]);
                try (InputStream in = new FileInputStream(aside)) {
                    pass(in, out, held, new byte[PIECE]);
                }
            } finally {
                aside.delete();
            }
        }
    }

    static byte[] unlz4(byte[] in, int size) throws IOException {
        byte[] out = new byte[size];
        int i = 0, o = 0;
        try {
            while (i < in.length) {
                int token = in[i++] & 255, length = token >>> 4;
                if (length == 15) for (int c = 255; c == 255; length += c) c = in[i++] & 255;
                System.arraycopy(in, i, out, o, length);
                i += length;
                o += length;
                if (i >= in.length) break;
                int distance = (in[i] & 255) | (in[i + 1] & 255) << 8;
                i += 2;
                int match = token & 15;
                if (match == 15) for (int c = 255; c == 255; match += c) c = in[i++] & 255;
                match += 4;
                for (int from = o - distance; match > 0; match--) out[o++] = out[from++];
            }
        } catch (ArrayIndexOutOfBoundsException exception) {
            throw new IOException("a damaged LZ4 block");
        }
        if (o != size) throw new IOException("a damaged LZ4 block");
        return out;
    }

    /* ---------------------------------------------------------------- on the PC: packing a build anew */

    private static final String DATA = "assets/bin/Data/data.unity3d";
    private static final int WORTH = 64 * 1024;          // smaller parts go whole into a patch if they changed

    private static int u16(byte[] b, int i) { return (b[i] & 255) | (b[i + 1] & 255) << 8; }

    private static int u32(byte[] b, int i) { return u16(b, i) | u16(b, i + 2) << 16; }

    private static void set16(byte[] b, int i, int v) { b[i] = (byte) v; b[i + 1] = (byte) (v >> 8); }

    private static void set32(byte[] b, int i, long v) { set16(b, i, (int) v); set16(b, i + 2, (int) (v >>> 16)); }

    /** Writes the APK again with the large packed parts packed by the packers above. Alignment and signature come after. */
    static void repack(File apk, File target, File work) throws IOException {
        try (RandomAccessFile file = new RandomAccessFile(apk, "r"); OutputStream out = new BufferedOutputStream(new FileOutputStream(target), PIECE)) {
            byte[] tail = new byte[(int) Math.min(file.length(), 65557)];
            file.seek(file.length() - tail.length);
            file.readFully(tail);
            int end = tail.length - 22;
            while (end >= 0 && u32(tail, end) != 0x06054b50) end--;
            if (end < 0) throw new IOException("not a zip");
            int entries = u16(tail, end + 10);
            byte[] directory = new byte[u32(tail, end + 12)];
            file.seek(u32(tail, end + 16));
            file.readFully(directory);
            long written = 0;
            for (int i = 0, at = 0; i < entries; i++) {
                if (u32(directory, at) != 0x02014b50) throw new IOException("a damaged zip");
                int method = u16(directory, at + 10), packed = u32(directory, at + 20), length = u16(directory, at + 28);
                long local = u32(directory, at + 42);
                String name = new String(directory, at + 46, length, StandardCharsets.UTF_8);
                byte[] header = new byte[30];
                file.seek(local);
                file.readFully(header);
                byte[] rest = new byte[u16(header, 26) + u16(header, 28)];
                file.readFully(rest);
                long from = local + 30 + rest.length;
                File made = new File(work, "entry");
                long size = packed;
                boolean anew = true;
                if (method == 8 && packed >= WORTH) {
                    File plain = new File(work, "plain");
                    try (OutputStream to = new BufferedOutputStream(new FileOutputStream(plain), PIECE)) {
                        inflate(file, from, packed, to);
                    }
                    try (InputStream in = new FileInputStream(plain); OutputStream to = new BufferedOutputStream(new FileOutputStream(made), PIECE)) {
                        Deflate deflate = new Deflate(to);
                        byte[] buffer = new byte[PIECE];
                        for (int n; (n = in.read(buffer)) >= 0; ) deflate.write(buffer, 0, n);
                        deflate.finish();
                    }
                    plain.delete();
                    size = made.length();
                } else if (method == 0 && name.equals(DATA)) {
                    Bundle.read(file, from).repack(file, made);
                    size = made.length();
                    CRC32 crc = new CRC32();
                    try (InputStream in = new FileInputStream(made)) {
                        byte[] buffer = new byte[PIECE];
                        for (int n; (n = in.read(buffer)) >= 0; ) crc.update(buffer, 0, n);
                    }
                    set32(directory, at + 16, crc.getValue());
                    set32(directory, at + 24, size);
                } else anew = false;
                set32(directory, at + 20, size);
                set16(directory, at + 8, u16(directory, at + 8) & ~8);          // the sizes stand in the header, no descriptor behind the data
                set32(directory, at + 42, written);
                set16(header, 6, u16(header, 6) & ~8);
                System.arraycopy(directory, at + 16, header, 14, 12);
                set16(header, 28, 0);          // what zipalign had put there; it puts it there again
                out.write(header);
                out.write(rest, 0, u16(header, 26));
                if (anew) {
                    try (InputStream in = new FileInputStream(made)) {
                        pass(in, out, size, new byte[PIECE]);
                    }
                    made.delete();
                } else copy(file, from, size, out);
                written += 30 + u16(header, 26) + size;
                at += 46 + length + u16(directory, at + 30) + u16(directory, at + 32);
            }
            byte[] closing = Arrays.copyOfRange(tail, end, tail.length);
            set32(closing, 12, directory.length);
            set32(closing, 16, written);
            out.write(directory);
            out.write(closing);
        }
    }

    /** repack in.apk out.apk | apply old.apk patch new.apk | bundle in out (one UnityFS file, for a check) */
    public static void main(String[] args) throws IOException {
        File work = File.createTempFile("patching", "");
        if (!work.delete() || !work.mkdir()) throw new IOException("no work folder");
        try {
            if (args[0].equals("repack")) repack(new File(args[1]), new File(args[2]), work);
            else if (args[0].equals("apply")) apply(new File(args[1]), new File(args[2]), new File(args[3]), work);
            else if (args[0].equals("bundle")) {
                try (RandomAccessFile file = new RandomAccessFile(args[1], "r")) {
                    Bundle.read(file, 0).repack(file, new File(args[2]));
                }
            } else throw new IOException("repack, apply or bundle");
        } finally {
            File[] left = work.listFiles();
            if (left != null) for (File f : left) f.delete();
            work.delete();
        }
    }
}
