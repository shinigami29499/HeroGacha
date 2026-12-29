# Shows ground markers with the real shader of the game, without Unity: python area.py <picture> <page>. Air and light are left out, the view is nearly that of the game.
import re, sys, base64, os
here = os.path.dirname(os.path.abspath(__file__)); sys.argv, args = ['x'], sys.argv
src = open(here + '/page.py', encoding='utf8').read(); env = {'__file__': here + '/page.py'}; exec(src[:src.index('noise, ink')], env); glsl = env['glsl']; read = env['read']
area = read('Resources/Area.shader'); area = glsl(area[area.index('// BEGIN PAINT'):area.index('// END PAINT')])
head = '''#version 300 es
precision highp float; uniform float T; uniform vec4 Pl, Lo, No, S; in vec3 at; out vec4 o; const vec4 _Air = vec4(0.0); const float _Night = 0.0; const vec4 _SkyTone = vec4(1.0), _SunTone = vec4(1.0), _ScaledScreenParams = vec4(1438.0, 766.0, 0.0, 0.0);
float saturate(float x) { return clamp(x, 0.0, 1.0); } vec2 saturate(vec2 x) { return clamp(x, 0.0, 1.0); } vec3 saturate(vec3 x) { return clamp(x, 0.0, 1.0); }
'''
code = head + glsl(read('Noise.hlsl')) + glsl(read('Ink.hlsl')) + 'vec3 Air(vec3 c, vec3 w) { return c; }\n' + area + '''
void main() { vec2 d = at.xz - Pl.xy, q = vec2(dot(d, Lo.xy), dot(d, vec2(-Lo.y, Lo.x))); o = Paint(q, at, Pl, Lo, No); o.rgb = pow(max(o.rgb / max(o.a, .001), 0.0), vec3(1.0 / 2.2)) * o.a; }'''
page = '''<!doctype html><meta charset="utf-8"><body style="margin:0;background:#111;color:#ddd"><canvas id="c" width="1438" height="766" style="width:100vw;background:url(data:image/png;base64,@PIC@);background-size:cover"></canvas><pre id="say"></pre><script id="f" type="x">@CODE@</script><script>
const g = c.getContext('webgl2', { preserveDrawingBuffer: true, premultipliedAlpha: true, antialias: true }), q = g.createProgram(), vs = `#version 300 es
in vec3 p; out vec3 at; void main() { at = p; float t = radians(44.0); vec3 e = p - vec3(0, .38, -.62); float up = e.y * cos(t) + e.z * sin(t), far = 12.0 + e.z * cos(t) - e.y * sin(t); gl_Position = vec4(e.x / 1.877 / (@HIGH@ / 24.0), up / (@HIGH@ / 24.0), 0, far); }`;
for (const [k, s] of [[g.VERTEX_SHADER, vs], [g.FRAGMENT_SHADER, f.textContent]]) { const h = g.createShader(k); g.shaderSource(h, s.trim()); g.compileShader(h); if (!g.getShaderParameter(h, g.COMPILE_STATUS)) say.textContent += g.getShaderInfoLog(h); g.attachShader(q, h); }
g.linkProgram(q); g.useProgram(q); const b = g.createBuffer(); g.bindBuffer(g.ARRAY_BUFFER, b); g.bufferData(g.ARRAY_BUFFER, new Float32Array([-9, 0, -4, 9, 0, -4, -9, 0, 5, 9, 0, 5]), g.STATIC_DRAW); g.enableVertexAttribArray(0); g.vertexAttribPointer(0, 3, g.FLOAT, false, 0, 0);
const u = (n, ...v) => g['uniform' + v.length + 'f'](g.getUniformLocation(q, n), ...v); g.enable(g.BLEND); g.blendFunc(g.ONE, g.ONE_MINUS_SRC_ALPHA);
// place: x, z, reach, shape; look: way x z, wide, kind + sign / 10; now: grown, there, pulse, thin + 2 * add
function draw(...marks) { g.clearColor(0, 0, 0, 0); g.clear(g.COLOR_BUFFER_BIT); for (const [p, l, n] of marks) { u('Pl', ...p); u('Lo', ...l); u('No', ...n); u('T', 3); g.drawArrays(g.TRIANGLE_STRIP, 0, 4); } }
@DRAW@
</script>'''
b64 = lambda f: base64.b64encode(open(f, 'rb').read()).decode()
draw = args[3] if len(args) > 3 else 'draw([[-2.9,.2,2.8,0],[1,0,1.4,.1],[.3,1,.5,2]],[[2.9,.2,2.8,0],[1,0,1.4,.1],[.8,1,.5,2]])'
for k, v in (('@CODE@', code), ('@PIC@', b64(args[1])), ('@HIGH@', '6.6'), ('@DRAW@', draw)): page = page.replace(k, v)
open(args[2], 'w', encoding='utf8').write(page)
