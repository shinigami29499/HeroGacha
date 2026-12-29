"""The broken rim of one of our markers as its skill lands (Areas.cs, Crater.Rim): rim.py <picture of the floor> <out.jpg> [reach in metres, 2.2], after `bash run.sh rim <reach>`.
Area.shader and Crater.shader as they are, over the picture. Above the marker alone, below with the floor broken. Columns: just before the blow, then 0.1, 0.3 and 1.2 s after it. Light is a plain stand-in."""
import sys, os, json, base64, subprocess, tempfile
here = os.path.dirname(os.path.abspath(__file__)); args = sys.argv; picture, out = args[1], os.path.abspath(args[2]); reach = float(args[3]) if len(args) > 3 else 2.2
def part(name, end, argv):
    ns = {'__file__': here + '/' + name}; src = open(here + '/' + name, encoding='utf8').read(); sys.argv = argv; exec(src[:src.index(end)], ns); return ns
mark = part('area.py', "page = '''", ['x', picture, ''])['code']
clay = part('foot.py', 'data = dict(', ['x', '', ''])
b64 = lambda f: base64.b64encode(open(f, 'rb').read()).decode()
# foot.py's page works in linear light and tones it at the end; this one draws straight to the screen.
assert 'res = frag(i); ' in clay['fs']; clay['fs'] = clay['fs'].replace('res = frag(i); ', 'res = frag(i); res.rgb = pow(max(res.rgb / max(res.a, .001), 0.0), vec3(1.0 / 2.2)) * res.a; ')
data = dict(mark=mark, vs=clay['vs'], fs=clay['fs'], clay=json.load(open(here + '/../../Logs/look/frames.bin.clay.json'))['rim'], reach=reach,
            map='data:image/png;base64,' + b64(here + '/../../Assets/Stage/ground.png'), pic='data:image/png;base64,' + b64(picture))
page = '<!doctype html><meta charset="utf-8"><body style="margin:0;background:#111;color:#fff"><canvas id="c" width="2400" height="1280"></canvas><pre id="say" style="position:absolute;top:0"></pre><script>const D=' + json.dumps(data) + r''';
const g = c.getContext('webgl2', { preserveDrawingBuffer: true, antialias: true }), W = 1438, H = 766, high = 6.6, T = 44 * Math.PI / 180;
const prog = (v, f, at) => { const q = g.createProgram(); for (const [k, s] of [[g.VERTEX_SHADER, v], [g.FRAGMENT_SHADER, f]]) { const h = g.createShader(k); g.shaderSource(h, s.trim()); g.compileShader(h); if (!g.getShaderParameter(h, g.COMPILE_STATUS)) say.textContent += g.getShaderInfoLog(h); g.attachShader(q, h); } (at || []).forEach((n, i) => g.bindAttribLocation(q, i, n)); g.linkProgram(q); return q; };
const back = prog(`#version 300 es
out vec2 u; void main() { vec2 q = vec2((gl_VertexID << 1) & 2, gl_VertexID & 2); u = q; gl_Position = vec4(q * 2.0 - 1.0, 0, 1); }`, `#version 300 es
precision highp float; in vec2 u; out vec4 o; uniform sampler2D A; void main() { o = texture(A, vec2(u.x, 1.0 - u.y)); }`);
const mark = prog(`#version 300 es
in vec3 p; out vec3 at; void main() { at = p; float t = radians(44.0); vec3 e = p - vec3(0, .38, -.62); float up = e.y * cos(t) + e.z * sin(t), far = 12.0 + e.z * cos(t) - e.y * sin(t); gl_Position = vec4(e.x / 1.877 / (6.6 / 24.0), up / (6.6 / 24.0), 0, far); }`, D.mark, ['p']);
const clay = prog(D.vs, D.fs, ['ap', 'an', 'aw', 'ak', 'as_', 'ae']);
const mesh = g.createVertexArray(); g.bindVertexArray(mesh); g.bindBuffer(g.ARRAY_BUFFER, g.createBuffer()); g.bufferData(g.ARRAY_BUFFER, new Float32Array(D.clay.v), g.STATIC_DRAW); { let o = 0; [3, 3, 4, 4, 4, 2].forEach((n, i) => { g.enableVertexAttribArray(i); g.vertexAttribPointer(i, n, g.FLOAT, false, 80, o); o += n * 4; }); } g.bindBuffer(g.ELEMENT_ARRAY_BUFFER, g.createBuffer()); g.bufferData(g.ELEMENT_ARRAY_BUFFER, new Uint16Array(D.clay.t), g.STATIC_DRAW);
const quad = g.createVertexArray(); g.bindVertexArray(quad); g.bindBuffer(g.ARRAY_BUFFER, g.createBuffer()); g.bufferData(g.ARRAY_BUFFER, new Float32Array([-9, 0, -4, 9, 0, -4, -9, 0, 5, 9, 0, 5]), g.STATIC_DRAW); g.enableVertexAttribArray(0); g.vertexAttribPointer(0, 3, g.FLOAT, false, 0, 0); g.bindVertexArray(null);
const image = src => new Promise(ok => { const i = new Image(); i.onload = () => ok(i); i.src = src; });
(async () => {
  const [pic, map] = await Promise.all([image(D.pic), image(D.map)]), tex = (img, flip) => { const t = g.createTexture(); g.bindTexture(g.TEXTURE_2D, t); g.pixelStorei(g.UNPACK_FLIP_Y_WEBGL, flip); g.texImage2D(g.TEXTURE_2D, 0, flip ? g.SRGB8_ALPHA8 : g.RGBA, g.RGBA, g.UNSIGNED_BYTE, img); g.generateMipmap(g.TEXTURE_2D); g.texParameteri(g.TEXTURE_2D, g.TEXTURE_WRAP_S, g.CLAMP_TO_EDGE); g.texParameteri(g.TEXTURE_2D, g.TEXTURE_WRAP_T, g.CLAMP_TO_EDGE); return t; };
  const P = tex(pic, false), M = tex(map, true), soft = x => { x = Math.min(1, Math.max(0, x)); return x * x * (3 - 2 * x); };
  g.enable(g.SCISSOR_TEST);
  [[0, -1], [1, -1], [0, .1], [1, .1], [0, .3], [1, .3], [0, 1.2], [1, 1.2]].forEach(([broken, hit], n) => {
    const col = n >> 1, row = n % 2, x = col * 600, y = row ? 0 : 640, w = 600, h = 640;
    // A part of the whole picture round the circle.
    g.viewport(x - (1438 - w) / 2, y - (766 - h) / 2 - 40, W, H); g.scissor(x, y, w, h); g.disable(g.CULL_FACE);
    g.useProgram(back); g.bindVertexArray(null); g.bindTexture(g.TEXTURE_2D, P); g.disable(g.BLEND); g.drawArrays(g.TRIANGLES, 0, 3); g.enable(g.BLEND); g.blendFunc(g.ONE, g.ONE_MINUS_SRC_ALPHA);
    const u = (q, k, ...v) => g['uniform' + v.length + 'f'](g.getUniformLocation(q, k), ...v);
    if (broken && hit >= 0) {
      g.useProgram(clay); g.bindTexture(g.TEXTURE_2D, M); g.uniform1i(g.getUniformLocation(clay, 'Map'), 0); g.uniformMatrix4fv(g.getUniformLocation(clay, 'M'), false, [D.reach, 0, 0, 0, 0, D.reach, 0, 0, 0, 0, D.reach, 0, 0, 0, 0, 1]); u(clay, '_Life', hit, 0, 7, 1); u(clay, '_Size', 20, 14, -7, 0); u(clay, 'S', W, H, 0, 0); u(clay, 'Eye', 0, .38 + 12 * Math.sin(T), -.62 - 12 * Math.cos(T)); u(clay, 'L', high, W / H, 0, 0);
      g.enable(g.CULL_FACE); g.cullFace(g.BACK); g.frontFace(g.CW); g.bindVertexArray(mesh); g.drawElements(g.TRIANGLES, D.clay.t.length, g.UNSIGNED_SHORT, 0); g.disable(g.CULL_FACE);
    }
    const grown = hit < 0 ? .97 : 1, there = hit < 0 ? 1 : 1 - soft((hit - .08) / .37), pulse = hit < 0 ? 0 : soft(hit / .10) * (1 - soft((hit - .10) / .35));
    if (there > 0) { g.useProgram(mark); g.bindVertexArray(quad); u(mark, 'Pl', 0, 0, D.reach, 0); u(mark, 'Lo', 1, 0, 0, .1); u(mark, 'No', grown, there, pulse, 2); u(mark, 'T', 3); g.drawArrays(g.TRIANGLE_STRIP, 0, 4); }
  });
})();
</script>'''
t = out + '.html'; open(t, 'w', encoding='utf8').write(page)
subprocess.run([r'C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe', '--headless=new', '--hide-scrollbars', '--force-device-scale-factor=1', '--window-size=2400,1280', '--virtual-time-budget=9000', f'--user-data-dir={tempfile.mkdtemp()}', f'--screenshot={out}.png', 'file:///' + t.replace('\\', '/')], capture_output=True, timeout=100)
from PIL import Image
Image.open(out + '.png').convert('RGB').save(out, quality=92); os.remove(out + '.png'); os.remove(t)
