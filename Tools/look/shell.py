"""The shell of Lin's Fire Dome on a page of `run.sh dome`: shell.py <page.html> <new page.html> <plates|storm> [calm]. plates: as Dome.shader draws it, storm: Firedome.shader. With her fire at its foot, stand-ins inside and beside it; then near.py ... 2.
Her strength is used up between 0.5 and 1.6 s, a blow meets the shell at 1.0 s; it breaks at 1.6 s by force, or with calm at the end of its time (page from `run.sh dome calm`). two: a second dome overlaps it."""
import sys, os, json, math, re
here = os.path.dirname(os.path.abspath(__file__)); args = sys.argv; __file__ = here + '/dome.py'
src = open(here + '/dome.py', encoding='utf8').read(); exec(src[:src.index('pic, out = args[1]')]); page, out, kind = args[1:4]; more = args[4:]

def storm():
    s = read('Resources/Firedome.shader').replace('\r', ''); s = s.replace('float Weave(', 'float Bar_; float Weave(')
    global re_cut; body = s
    low = math.acos(-.375); v = []; t = []
    for i in range(49):
        for k in range(15):
            a, b, q = i * math.pi * 2 / 48, low * k / 14, i * 15 + k; p = (math.cos(a) * math.sin(b), math.cos(b), math.sin(a) * math.sin(b)); v.append([*p, *p, 0, 0, 0, 0])
            if i < 48 and k < 14: t += [q, q + 15, q + 1, q + 1, q + 15, q + 16]
    # shader() cuts the file before "float Bar(": here that is the noise of the bands.
    vs, fs = shader(s.replace('float Bar_; float Weave(', 'float Bar(').replace('Weave(', 'Bar(')); return v, t, vs, fs
if kind == 'storm': v, tri, vs, fs = storm()
else: (v, tri), (vs, fs) = plates(), shader(read('Dome.shader'))
fs = fs.replace('precision highp float;', 'precision highp float; const vec4 _ScaledScreenParams = vec4(1438.0, 766.0, 0.0, 0.0);')          # Ink.hlsl asks how large the picture is
# The camera of the page instead of a common one, the depth as there.
clip = 'uniform vec4 L; uniform float F; vec4 TransformWorldToHClip(vec3 p) { vec4 e = VW * vec4(p, 1.0); float far = -e.z; return vec4(e.x / L.y / (L.x / 24.0), e.y / (L.x / 24.0), (far - 12.0) / 12.0 * far, far); }'
vs, fs = (re.sub(r'vec4 TransformWorldToHClip\(vec3 p\) \{[^}]*\}', clip, x) for x in (vs, fs))
js = r'''
const edgeQ = prog(vs, '#version 300 es\nprecision highp float; uniform float I; out vec4 o; void main() { o = vec4(vec3(1.7, .8, .12) * I, I); }', names), shellD = @DATA@, shellQ = prog(shellD.vs, shellD.fs, ['a0', 'a1', 'a2', 'a3']), sva = g.createVertexArray(), svb = g.createBuffer(), sib = g.createBuffer();
g.bindVertexArray(sva); g.bindBuffer(g.ARRAY_BUFFER, svb); g.bufferData(g.ARRAY_BUFFER, new Float32Array(shellD.v.flat()), g.STATIC_DRAW); g.bindBuffer(g.ELEMENT_ARRAY_BUFFER, sib); g.bufferData(g.ELEMENT_ARRAY_BUFFER, new Uint16Array(shellD.t), g.STATIC_DRAW); { let o = 0; [3, 3, 2, 2].forEach((n, i) => { g.enableVertexAttribArray(i); g.vertexAttribPointer(i, n, g.FLOAT, false, 40, o); o += n * 4; }); } g.bindVertexArray(null);
const clamp = (x, a = 0, b = 1) => Math.min(b, Math.max(a, x)), mix = (a, b, u) => a + (b - a) * u, state = i => { let run = 3, q; for (let k = 0; k <= i; k++) { const t = k / fps, s = t - 1.6, up = Math.min(1, t * 3.4), struck = t < 1 ? 0 : clamp(1 - (t - 1) * 2.6), apart = s < 0 ? 0 : clamp(s * (shellD.calm ? 2.6 : 2.9)), worn = shellD.calm ? .25 * clamp((t - .5) / 1.1) : clamp((t - .5) / 1.1); run += (mix(.55, .16, worn) + .9 * struck + (apart > 0 && shellD.calm ? 1.2 + 3.2 * apart : 0)) / fps; q = { up, struck, apart, worn, run, t }; } return q; };
const eyeOf = () => { const t = 44 * Math.PI / 180, c = Math.cos(t), s = Math.sin(t), at = [0, .38, -.62 + shift], eye = [at[0], at[1] + 12 * s, at[2] - 12 * c], R = [1, 0, 0], U = [0, c, s], B = [0, s, -c], d = (a, b) => a[0] * b[0] + a[1] * b[1] + a[2] * b[2]; return { eye, R, U, B, d, vw: [R[0], U[0], B[0], 0, R[1], U[1], B[1], 0, R[2], U[2], B[2], 0, -d(R, eye), -d(U, eye), -d(B, eye), 1] }; };
function shell(i, side) {
  const q = state(i), e = eyeOf(); if (q.apart >= 1) return; const domes = shellD.two ? [[-.45, .30], [.50, -.22]] : [[0, 0]], fit = .8, r = 1.2 * fit * (1 + .05 * q.struck), u = n => g.getUniformLocation(shellQ, n), place = domes.map(d => { const m = [d[0], .45 * fit, d[1]], w = m.map((x, k) => x - e.eye[k]); return { m, x: e.d(e.R, w), y: e.d(e.U, w), z: -e.d(e.B, w) }; });
  g.useProgram(shellQ); g.bindVertexArray(sva); g.enable(g.BLEND); g.blendFunc(g.ONE, g.ONE_MINUS_SRC_ALPHA); g.enable(g.CULL_FACE); g.depthMask(false); g.uniformMatrix4fv(u('VW'), false, e.vw); g.uniform3f(u('_WorldSpaceCameraPos'), ...e.eye); g.uniform1f(u('T'), 20 + i / fps); g.uniform4f(u('S'), W, H, 0, 0); g.uniform4f(u('L'), high, W / H, shift, 0);
  domes.forEach((d, n) => { const a = shellD.storm ? 0 : .6 + n, c = Math.cos(a), s = Math.sin(a), m = place[n].m, o = place[1 - n], me = place[n]; g.uniformMatrix4fv(u('M'), false, [c * r, 0, -s * r, 0, 0, r, 0, 0, s * r, 0, c * r, 0, ...m, 1]); g.uniform4f(u('_Burst'), q.up, 5.3 + n * 9, q.apart, q.struck); g.uniform4f(u('_HitAt'), m[0] + .75, .75, m[2] - .35, q.run + n * 1.7); g.uniform4f(u('_Wear'), q.worn, shellD.calm ? 0 : q.apart > 0 ? 1 : 0, 0, 0); if (u('_Near0')) { if (o) g.uniform4f(u('_Near0'), (me.x / me.z - o.x / o.z) * o.z / r, (me.y / me.z - o.y / o.z) * o.z / r, o.z / me.z, 1 - clamp(q.apart * 4)); else g.uniform4f(u('_Near0'), 0, 0, 0, 0); g.uniform4f(u('_Near1'), 0, 0, 0, 0); }
    for (const part of side === 1 || shellD.storm ? [0] : [1, 2]) { g.uniform1f(u('_Side'), side); g.uniform1f(u('_Part'), part); g.cullFace(side === 1 ? g.FRONT : g.BACK); g.frontFace(g.CW); g.drawElements(g.TRIANGLES, shellD.t.length, g.UNSIGNED_SHORT, 0); } });
  // The burning edge of Fx.Ball as a plain bright line, the same for both shells.
  g.disable(g.CULL_FACE); const lit = clamp(q.up * 4) * clamp(1 - q.apart / (shellD.calm ? .35 : .10)); if (side !== 2 || lit < .02) return;
  if (shellD.storm) return;          // the closed ball draws its own edge
  domes.forEach((d, n) => { const m = place[n].m, v = [], arc = (at, w) => [-w, w].forEach(s_ => { const [x, y, z] = at(s_); v.push(x, y, z, ...Array(10).fill(0)); }), cut = .375, meet = Math.asin(Math.min(1, cut / e.U[1])), foot = Math.sqrt(1 - cut * cut), t = [];
    for (let k = 0; k < 44; k++) { const x = k / 43, a = mix(-meet, Math.PI + meet, x), h_ = clamp((Math.abs(x * 2 - 1) - .45) / .55), w = .020 * mix(1, .34, h_ * h_ * (3 - 2 * h_)); arc(s_ => { const y = r * .985 + s_; return [0, 1, 2].map(j => m[j] + (e.R[j] * Math.cos(a) + e.U[j] * Math.sin(a)) * y); }, w); if (k < 43) t.push(k * 2, k * 2 + 1, k * 2 + 2, k * 2 + 1, k * 2 + 3, k * 2 + 2); }
    g.useProgram(edgeQ); g.bindVertexArray(vao); g.bindBuffer(g.ARRAY_BUFFER, vb); g.bufferData(g.ARRAY_BUFFER, new Float32Array(v), g.DYNAMIC_DRAW); g.bufferData(g.ELEMENT_ARRAY_BUFFER, new Uint16Array(t), g.DYNAMIC_DRAW); g.uniform4f(g.getUniformLocation(edgeQ, 'L'), high, W / H, shift, 0); g.uniform1f(g.getUniformLocation(edgeQ, 'I'), lit); g.drawElements(g.TRIANGLES, t.length, g.UNSIGNED_SHORT, 0); });
}
'''.replace('@DATA@', json.dumps(dict(v=[[round(x, 5) for x in q] for q in v], t=tri, vs=vs, fs=fs, storm=kind == 'storm', calm='calm' in more, two='two' in more)))
s = open(page, encoding='utf8').read()
def once(s, a, b): assert s.count(a) == 1, (s.count(a), a); return s.replace(a, b)
s = once(s, '// One picture: frame number', js + '// One picture: frame number')
s = once(s, "g.depthMask(false); for (const k of which > 1", "g.depthMask(false); shell(i, 1); shell(i, 2); for (const k of which > 1")
open(out, 'w', encoding='utf8').write(s)
