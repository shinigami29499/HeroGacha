"""The broken floor under Lin's Fire Dome on a page of `run.sh dome`: foot.py <page.html> <new page.html>. Glowing cracks, slabs and the stones that hang over them (Domefire.cs, Crater.Foot and Crater.Rock),
with the real Crater.shader, translated as in crater.py. The calls and the two meshes lie beside the frames (Logs/look/frames.bin.foot.json and .clay.json). Run it before shell.py. Light is a plain stand-in."""
import sys, os, re, json, base64
here = os.path.dirname(os.path.abspath(__file__)); args = sys.argv; page, out = args[1:3]; frames = here + '/../../Logs/look/frames.bin'
src = open(here + '/crater.py', encoding='utf8').read(); ns = {'__file__': here + '/crater.py'}; sys.argv = ['x', '', '', '']; exec(src[:src.index("b64 = lambda")], ns); sys.argv = args
# The camera of the page instead of one of its own, a full placing of each mesh instead of a middle and a size.
clip = 'uniform vec4 L; vec4 TransformWorldToHClip(vec3 p) { float t = radians(44.0); vec3 e = p - vec3(0, .38, -.62 + L.z); float up = e.y * cos(t) + e.z * sin(t), far = 12.0 + e.z * cos(t) - e.y * sin(t); return vec4(e.x / L.y / (L.x / 24.0), up / (L.x / 24.0), (far - 12.0) / 12.0 * far, far); }'
def fit(s):
    s = re.sub(r'uniform mat4 VP; uniform vec3 Mid; uniform float Big;', 'uniform mat4 M;\n#define Mid M[3].xyz\n#define Big length(M[0].xyz)\n', s)
    s = re.sub(r'vec3 TransformObjectToWorld\(vec3 p\) \{[^}]*\} vec3 TransformObjectToWorldNormal\(vec3 n\) \{[^}]*\} vec4 TransformWorldToHClip\(vec3 w\) \{[^}]*\}', lambda m: 'vec3 TransformObjectToWorld(vec3 p) { return (M * vec4(p, 1.0)).xyz; } vec3 TransformObjectToWorldNormal(vec3 n) { return normalize(mat3(M) * n); } ' + clip, s)
    return s.replace('const float _Night = 0.0;', 'const float _Night = 0.0; const vec4 _ScaledScreenParams = vec4(1438.0, 766.0, 0.0, 0.0);').replace('res.rgb = pow(max(res.rgb / max(res.a, .001), 0.0), vec3(1.0 / 2.2)) * res.a; ', '')
vs, fs = fit(ns['vs']), fit(ns['fs'])
data = dict(vs=vs, fs=fs, clay=json.load(open(frames + '.clay.json')), calls=json.load(open(frames + '.foot.json')),
            map='data:image/png;base64,' + base64.b64encode(open(here + '/../../Assets/Stage/ground.png', 'rb').read()).decode())
js = r'''
const footD = @DATA@, footQ = prog(footD.vs, footD.fs, ['ap', 'an', 'aw', 'ak', 'as_', 'ae']), footMap = g.createTexture(), footImg = new Image(); let footThere = false;
const footMesh = m => { const a = g.createVertexArray(); g.bindVertexArray(a); g.bindBuffer(g.ARRAY_BUFFER, g.createBuffer()); g.bufferData(g.ARRAY_BUFFER, new Float32Array(m.v), g.STATIC_DRAW); let o = 0; [3, 3, 4, 4, 4, 2].forEach((n, i) => { g.enableVertexAttribArray(i); g.vertexAttribPointer(i, n, g.FLOAT, false, 80, o); o += n * 4; }); g.bindBuffer(g.ELEMENT_ARRAY_BUFFER, g.createBuffer()); g.bufferData(g.ELEMENT_ARRAY_BUFFER, new Uint16Array(m.t), g.STATIC_DRAW); g.bindVertexArray(null); return [a, m.t.length]; };
const floorMesh = footMesh(footD.clay.foot), rockMesh = footMesh(footD.clay.rock);
footImg.onload = () => { g.bindTexture(g.TEXTURE_2D, footMap); g.pixelStorei(g.UNPACK_FLIP_Y_WEBGL, true); g.texImage2D(g.TEXTURE_2D, 0, g.SRGB8_ALPHA8, g.RGBA, g.UNSIGNED_BYTE, footImg); g.pixelStorei(g.UNPACK_FLIP_Y_WEBGL, false); g.generateMipmap(g.TEXTURE_2D); g.texParameteri(g.TEXTURE_2D, g.TEXTURE_MIN_FILTER, g.LINEAR_MIPMAP_LINEAR); footThere = true; };
footImg.src = footD.map;
function footUse(M, life) { const u = n => g.getUniformLocation(footQ, n), t = 44 * Math.PI / 180; g.useProgram(footQ); g.uniformMatrix4fv(u('M'), false, M); g.uniform4f(u('_Life'), ...life); g.uniform4f(u('_Size'), 20, 14, -7, 0); g.uniform4f(u('S'), W, H, 0, 0); g.uniform3f(u('Eye'), 0, .38 + 12 * Math.sin(t), -.62 + shift - 12 * Math.cos(t)); g.uniform4f(u('L'), high, W / H, shift, 0); g.activeTexture(g.TEXTURE0); g.bindTexture(g.TEXTURE_2D, footMap); g.uniform1i(u('Map'), 0); }
function footAll(i, stones) {
  const c = footD.calls[i]; if (!c) return; g.enable(g.BLEND); g.blendFunc(g.ONE, g.ONE_MINUS_SRC_ALPHA); g.enable(g.CULL_FACE); g.cullFace(g.BACK); g.frontFace(g.CW);
  if (!stones) { g.disable(g.DEPTH_TEST); g.bindVertexArray(floorMesh[0]); for (const [x, z, s, age, back, heat, own] of c.f) { footUse([s, 0, 0, 0, 0, s, 0, 0, 0, 0, s, 0, x, 0, z, 1], [age, back, own, heat]); g.drawElements(g.TRIANGLES, floorMesh[1], g.UNSIGNED_SHORT, 0); } }
  else { g.enable(g.DEPTH_TEST); g.depthMask(true); g.bindVertexArray(rockMesh[0]); for (const r of c.r) { footUse(r.slice(0, 16), [.3, r[16], 0, 1]); g.drawElements(g.TRIANGLES, rockMesh[1], g.UNSIGNED_SHORT, 0); } g.depthMask(false); }
  g.disable(g.CULL_FACE); g.frontFace(g.CCW);
}
'''.replace('@DATA@', json.dumps(data))
s = open(page, encoding='utf8').read()
def once(s, a, b): assert s.count(a) == 1, (s.count(a), a); return s.replace(a, b)
s = once(s, '// One picture: frame number', js + '// One picture: frame number')
s = once(s, 'full(back, photo, photo, big.f, 0, 0, W, H); ', 'full(back, photo, photo, big.f, 0, 0, W, H); footAll(i, false); ')
s = once(s, 'g.depthMask(false); for (const k of which > 1', 'footAll(i, true); g.depthMask(false); for (const k of which > 1')
# The picture of the game is loaded only after the paving, so that no picture is drawn without it.
s, n = re.subn(r"im\.src = ('data:image/png;base64,[^']*');", lambda m: "footImg.addEventListener('load', () => { im.src = %s; });" % m[1], s); assert n == 1, n
open(out, 'w', encoding='utf8').write(s)
