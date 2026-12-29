# Shows the crater with the real mesh (bash Tools/sim/run.sh clay <file>) and the real shader, without Unity: python crater.py <clay.json> <picture of the floor> <out.png> [Crater.shader] [size, 1.4] [high of the picture in metres, 4.4]
# Six moments of its life. Light is a plain stand-in for a clear day: one sun, one sky, no clouds; no figures and no fire above it.
import re, sys, os, base64, subprocess, tempfile
here = os.path.dirname(os.path.abspath(__file__)); args = sys.argv; src = open(here + '/page.py', encoding='utf8').read(); env = {'__file__': here + '/page.py'}; exec(src[:src.index('noise, ink')], env); glsl, read = env['glsl'], env['read']
s = open(args[4] if len(args) > 4 and args[4] != '-' else here + '/../../Assets/Game/Crater.shader', encoding='utf8').read(); s = s[:s.index('Name "') if 'Name "' in s else s.index('ENDHLSL')]
size = args[5] if len(args) > 5 else '1.4'; high = args[6] if len(args) > 6 else '4.4'; edge = 'TEXCOORD2; };' in s
def clean(t):
    t = glsl(t); t = t.replace('SAMPLE_TEXTURE2D_LOD(_Map, sampler_Map, at, 5.0)', 'textureLod(Map, vec2(at.x, at.y), 5.0)').replace('SAMPLE_TEXTURE2D(_Map, sampler_Map, at)', 'texture(Map, at)'); t = re.sub(r'\bpow2\b', 'pow2', t); return re.sub(r'(?<![\w.])(\d+\.\d*|\.\d+)f\b', r'\1', t)
body = s[s.index('float3 Turned'):]; vert = clean(body[:body.index('// Drawn like') if '// Drawn like' in body else body.index('half4 frag')]); frag = clean(body[body.index('// Drawn like') if '// Drawn like' in body else body.index('half4 frag'):])
common = '''#version 300 es
precision highp float; precision highp int; uniform vec4 _Life, _Size, S; uniform vec3 Eye; uniform mat4 VP; uniform vec3 Mid; uniform float Big; uniform sampler2D Map;
const vec4 _Air = vec4(1.0, 0.0, 0.0, 0.0), _Own = vec4(0.0); const float _Night = 0.0;
float saturate(float x) { return clamp(x, 0.0, 1.0); } vec2 saturate(vec2 x) { return clamp(x, 0.0, 1.0); } vec3 saturate(vec3 x) { return clamp(x, 0.0, 1.0); }
struct A { vec4 p; vec3 n; vec4 was; vec4 kind; vec4 start; vec2 edge; }; struct V { vec4 p; vec2 lay; vec3 w; vec4 kind; vec3 light; vec3 pools; vec4 glow; vec2 edge; };
vec3 TransformObjectToWorld(vec3 p) { return p * Big + Mid; } vec3 TransformObjectToWorldNormal(vec3 n) { return n; } vec4 TransformWorldToHClip(vec3 w) { return VP * vec4(w, 1.0); }
vec3 Above(vec3 w, vec3 n) { return vec3(.46, .50, .56) * (.80 + .20 * n.y) + vec3(.95, .84, .66) * saturate(dot(n, normalize(vec3(.35, .85, -.2))) * 1.35) * .8; } vec3 Pools(vec3 w, vec3 n) { return vec3(.05, .025, .008); } float Cover(vec3 w, float u) { return 0.0; }
vec3 Air(vec3 c, vec3 w) { c = mix(c, vec3(dot(c, vec3(.3, .59, .11))), .22); return mix(c, vec3(.13, .16, .18), .24); }
'''
fix = lambda t: re.sub(r'dot\((soft|map), (0?\.33)\)', r'dot(\1, vec3(\2))', re.sub(r'mix\(dot\(map, (vec3\([^)]*\))\), map', r'mix(vec3(dot(map, \1)), map', t)).replace('vec4 _Own;', '').replace('_WorldSpaceCameraPos', 'Eye').replace('UNITY_MATRIX_M._m03_m23', 'Mid.xz').replace('length(UNITY_MATRIX_M._m00_m10_m20)', 'Big').replace('UNITY_MATRIX_M._m03', 'Mid.x').replace('UNITY_MATRIX_M._m23', 'Mid.z').replace(': SV_Target', '').replace('_ScreenParams', 'S')
names = 'lay w kind light pools glow edge'.split(); kinds = 'vec2 vec3 vec4 vec3 vec3 vec4 vec2'.split()
vs = common + clean(read('Noise.hlsl')) + fix(vert) + 'in vec3 ap, an; in vec4 aw, ak, as_; in vec2 ae; ' + ' '.join(f'out {k} o_{n};' for n, k in zip(names, kinds)) + ' void main() { V o = vert(A(vec4(ap, 1.0), an, aw, ak, as_, ae)); gl_Position = o.p; ' + ' '.join(f'o_{n} = o.{n};' for n in names) + ' o_edge = ae; }'
fs = common + clean(read('Noise.hlsl')) + clean(read('Lava.hlsl')) + fix(clean(read('Ink.hlsl'))) + fix(frag) + ' '.join(f'in {k} o_{n};' for n, k in zip(names, kinds)) + ' out vec4 res; void main() { V i = V(vec4(0.0), ' + ', '.join('o_' + n for n in names) + '); res = frag(i); res.rgb = pow(max(res.rgb / max(res.a, .001), 0.0), vec3(1.0 / 2.2)) * res.a; }'
floor = common + 'in vec3 at; out vec4 res; void main() { vec3 m = texture(Map, (at.xz - vec2(0.0, _Size.z)) / _Size.xy).rgb; vec3 o = mix(vec3(dot(m, vec3(.3, .59, .11))), m, .68) * vec3(.80, .81, .84); res = vec4(pow(Air(o * Above(at, vec3(0, 1, 0)), at), vec3(1.0 / 2.2)), 1.0); }'
floorv = common + 'in vec3 ap; out vec3 at; void main() { at = ap; gl_Position = VP * vec4(ap, 1.0); }'
b64 = lambda f: base64.b64encode(open(f, 'rb').read()).decode()
page = '''<!doctype html><meta charset="utf-8"><body style="margin:0;background:#111;color:#fff;font:14px sans-serif"><canvas id="c" width="1920" height="1080"></canvas><pre id="say" style="position:absolute;top:0"></pre>
<script id="vs" type="x">@VS@</script><script id="fs" type="x">@FS@</script><script id="gv" type="x">@GV@</script><script id="gf" type="x">@GF@</script><img id="map" src="data:image/png;base64,@MAP@" style="display:none"><script>
const clay = @CLAY@, g = c.getContext('webgl2', { preserveDrawingBuffer: true, antialias: true, depth: true });
const make = (v, f) => { const q = g.createProgram(); for (const [k, id] of [[g.VERTEX_SHADER, v], [g.FRAGMENT_SHADER, f]]) { const h = g.createShader(k), t = document.getElementById(id).textContent.trim().replace(/&lt;/g, '<').replace(/&amp;/g, '&'); g.shaderSource(h, t); g.compileShader(h); if (!g.getShaderParameter(h, g.COMPILE_STATUS)) say.textContent += id + ' ' + g.getShaderInfoLog(h); g.attachShader(q, h); } g.linkProgram(q); if (!g.getProgramParameter(q, g.LINK_STATUS)) say.textContent += g.getProgramInfoLog(q); return q; };
window.onload = () => {
  const q = make('vs', 'fs'), fl = make('gv', 'gf'), tex = g.createTexture(); g.bindTexture(g.TEXTURE_2D, tex); g.pixelStorei(g.UNPACK_FLIP_Y_WEBGL, true); g.texImage2D(g.TEXTURE_2D, 0, g.SRGB8_ALPHA8, g.RGBA, g.UNSIGNED_BYTE, map); g.generateMipmap(g.TEXTURE_2D); g.texParameteri(g.TEXTURE_2D, g.TEXTURE_MIN_FILTER, g.LINEAR_MIPMAP_LINEAR);
  const mesh = m => { const a = g.createVertexArray(); g.bindVertexArray(a); g.bindBuffer(g.ARRAY_BUFFER, g.createBuffer()); g.bufferData(g.ARRAY_BUFFER, new Float32Array(m.v), g.STATIC_DRAW); let o = 0; for (const [n, k] of [['ap', 3], ['an', 3], ['aw', 4], ['ak', 4], ['as_', 4], ['ae', 2]]) { const l = g.getAttribLocation(q, n); if (l >= 0) { g.enableVertexAttribArray(l); g.vertexAttribPointer(l, k, g.FLOAT, false, 80, o); } o += k * 4; } g.bindBuffer(g.ELEMENT_ARRAY_BUFFER, g.createBuffer()); g.bufferData(g.ELEMENT_ARRAY_BUFFER, new Uint32Array(m.t), g.STATIC_DRAW); return [a, m.t.length]; };
  const ground = mesh(clay.ground), stones = mesh(clay.stones), quad = g.createVertexArray(); g.bindVertexArray(quad); g.bindBuffer(g.ARRAY_BUFFER, g.createBuffer()); g.bufferData(g.ARRAY_BUFFER, new Float32Array([-12, 0, -8, 12, 0, -8, -12, 0, 9, 12, 0, 9]), g.STATIC_DRAW); const l = g.getAttribLocation(fl, 'ap'); g.enableVertexAttribArray(l); g.vertexAttribPointer(l, 3, g.FLOAT, false, 0, 0);
  const t = 44 * Math.PI / 180, far = 12, high = @HIGH@, C = Math.cos(t), N = Math.sin(t), mid = [0, 0, 0], eye = [0, .38 + far * N, -far * C], w = 640, h = 540, sy = far / (high / 2), sx = sy * h / w, n = 2, f = 60, A = (f + n) / (f - n), B = -2 * f * n / (f - n);
  // rows of the view: right (1,0,0), up (0,C,N), ahead (0,-N,C)
  const ez = eye[1] * -N + eye[2] * C, ey = eye[1] * C + eye[2] * N, vp = [sx, 0, 0, 0, 0, sy * C, A * -N, -N, 0, sy * N, A * C, C, 0, -sy * ey, -A * ez + B, -ez];
  g.enable(g.SCISSOR_TEST); [[.1, 0], [.35, 0], [.8, 0], [1.6, 0], [3.2, 0], [3.6, .5]].forEach(([age, gone], i) => {
    const x = i % 3 * w, y = i < 3 ? h : 0; g.viewport(x, y, w, h); g.scissor(x, y, w, h); g.clearColor(0, 0, 0, 1); g.clear(g.COLOR_BUFFER_BIT | g.DEPTH_BUFFER_BIT); g.disable(g.CULL_FACE); g.depthFunc(g.LEQUAL);
    for (const p of [fl, q]) { g.useProgram(p); const u = (k, ...v) => g['uniform' + v.length + 'f'](g.getUniformLocation(p, k), ...v); g.uniformMatrix4fv(g.getUniformLocation(p, 'VP'), false, vp); u('_Size', 20, 14, -7, 0); u('S', 1920, 1080, 0, 0); u('Eye', ...eye); u('Mid', ...mid); u('Big', @SIZE@); u('_Life', age, gone, 7, 1); }
    g.useProgram(fl); g.disable(g.BLEND); g.disable(g.DEPTH_TEST); g.bindVertexArray(quad); g.drawArrays(g.TRIANGLE_STRIP, 0, 4);
    g.useProgram(q); g.enable(g.BLEND); g.blendFunc(g.ONE, g.ONE_MINUS_SRC_ALPHA); g.enable(g.CULL_FACE); g.cullFace(g.BACK); g.frontFace(g.CW); g.bindVertexArray(ground[0]); g.drawElements(g.TRIANGLES, ground[1], g.UNSIGNED_INT, 0);
    g.enable(g.DEPTH_TEST); g.depthMask(true); g.bindVertexArray(stones[0]); g.drawElements(g.TRIANGLES, stones[1], g.UNSIGNED_INT, 0);
  }); say.textContent += g.getError() || '';
};
</script>'''
esc = lambda t: t.replace('&', '&amp;').replace('</', '<\\/')
for k, v in (('@VS@', vs), ('@FS@', fs), ('@GV@', floorv), ('@GF@', floor), ('@MAP@', b64(args[2])), ('@CLAY@', open(args[1]).read()), ('@HIGH@', high), ('@SIZE@', size)): page = page.replace(k, v)
t = os.path.abspath(args[3]) + '.html'; open(t, 'w', encoding='utf8').write(page)
subprocess.run([r'C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe', '--headless=new', '--hide-scrollbars', '--force-device-scale-factor=1', '--window-size=1920,1080', '--virtual-time-budget=9000', f'--user-data-dir={tempfile.mkdtemp()}', f'--screenshot={os.path.abspath(args[3])}', 'file:///' + t.replace('\\', '/')], capture_output=True, timeout=100)
