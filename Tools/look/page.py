# Makes a page that shows the fire laid by Look.cs with the real shaders of the game, over a picture of the game: python page.py <frames> <picture> <page>
# The shaders are translated from HLSL to the browser's language by plain replacing. Light, tone and glow are set like in Setup.cs, nearly but not exactly.
import re, sys, base64, os
here = os.path.dirname(os.path.abspath(__file__)); game = here + '/../../Assets/Game/'
read = lambda f: open(game + f, encoding='utf8').read()
def glsl(s):
    s = re.sub(r'//[^\n]*', '', s)
    s = re.sub(r'\b(?:half|float)([234])\b', r'vec\1', s); s = re.sub(r'\bhalf\b', 'float', s); s = re.sub(r'\bstatic const\b', 'const', s)
    for a, b in (('lerp', 'mix'), ('frac', 'fract'), ('ddx', 'dFdx'), ('ddy', 'dFdy'), ('atan2', 'atan')): s = re.sub(r'\b%s\b' % a, b, s)
    s = re.sub(r'(?<!\de-)(?<![\w.])(\d+)(?![\w.])', r'\1.0', s); s = re.sub(r'#(ifndef|define|endif)[^\n]*', '', s)
    s = s.replace('float _Impact;', 'const float _Impact = 0.0;').replace('_Time.y', 'T').replace('_ScreenParams', 'S')
    return s.replace('mix(vec3(2.2, 1.9, 1.2), 0.0, _Impact)', 'vec3(2.2, 1.9, 1.2)')
noise, ink, lava = glsl(read('Noise.hlsl')), glsl(read('Ink.hlsl')), glsl(read('Lava.hlsl'))
fire = read('Fire.shader'); flow = glsl(re.search(r'float Flow[^\n]*', fire)[0]); fire = glsl(fire[fire.index('half4 frag'):fire.index('ENDHLSL')]).replace(': SV_Target', '')
thread = read('Resources/Thread.shader'); thread = glsl(thread[thread.index('// BEGIN PAINT'):thread.index('// END PAINT')])
holy = read('Resources/Holy.shader'); holy = holy[holy.index('float4 _Air;'):holy.index('ENDHLSL')]; holy = re.sub(r'\n\s*struct A [^\n]*|\n\s*struct V [^\n]*|\n\s*V vert[^\n]*', '', holy); holy = glsl(holy).replace(': SV_Target', '').replace('uniform', '').replace('vec4 _Air;', 'const vec4 _Air = vec4(0.0);').replace('mix(c, 1.0, _Impact)', 'c')
head = '''#version 300 es
precision highp float; const vec4 _ScaledScreenParams = vec4(1438.0, 766.0, 0.0, 0.0); uniform float T; uniform vec4 S; in vec2 uv, a, b; in vec4 c; in float high; out vec4 o;
float saturate(float x) { return clamp(x, 0.0, 1.0); } vec2 saturate(vec2 x) { return clamp(x, 0.0, 1.0); } vec3 saturate(vec3 x) { return clamp(x, 0.0, 1.0); }
'''
old = head + noise + lava + ink + flow + 'struct V { vec2 uv; vec2 l; vec4 c; float high; };' + fire + 'void main() { o = frag(V(uv, a, c, high)); }'
new = head + noise + thread + 'void main() { o = Paint(uv, vec4(a, b), c); }'
lit = head + 'void sincos(float a, out float s, out float c) { s = sin(a); c = cos(a); }\n' + noise + ink + 'struct V { vec2 a; vec4 b; vec2 what; float high; };' + holy + 'void main() { o = frag(V(uv, vec4(b, c.xy), a, high)); }'
live = read('Resources/Blaze.shader'); live = glsl(live[live.index('// Colour of fire'):live.index('ENDHLSL')]).replace(': SV_Target', '')
live = head + 'const float PI = 3.14159265; void sincos(float a, out float s, out float c) { s = sin(a); c = cos(a); }\n' + noise + ink + 'struct V { vec2 uv; vec3 kind; vec4 two; };' + live + 'void main() { o = frag(V(uv, vec3(a.y, b), c)); }'
mode = sys.argv[4] if len(sys.argv) > 4 else ''
if mode == 'hit':          # left the hit marks of main, right as now
    import subprocess
    def marks(s): return head + noise + ink + glsl(s[s.index('// One tongue'):]).replace('vec4 o = 0.0;', 'vec4 o = vec4(0.0);') + 'void main() { o = HitShape(uv, vec4(b.y, c.xyz), b.x, a.y, high); if (o.a < .004) discard; o = Shine(o.rgb, o.a); }'
    old, new = marks(subprocess.run(['git', '-C', here, 'show', 'origin/main:Assets/Game/HitShape.hlsl'], capture_output=True, check=True).stdout.decode('utf8').replace('\r', '').replace('InkVenom', 'InkHoly')), marks(read('HitShape.hlsl'))
if mode == 'slash':          # swings and thrusts: right Slash.shader, left nothing
    s = read('Resources/Slash.shader'); s = glsl(s[s.index('// BEGIN PAINT'):s.index('// END PAINT')])
    new = head + noise + ink + s + 'void main() { o = Paint(uv, a.x, a.y, b.x, b.y, c.x, c.y, high); if (o.a < .004) discard; o = Shine(o.rgb, o.a); }'
if mode == 'deluge':          # Lielle's ultimate: left Slash.shader, right Deluge.shader
    def painted(f, call): s = read('Resources/' + f); return head + noise + ink + glsl(s[s.index('// BEGIN PAINT'):s.index('// END PAINT')]) + 'void main() { o = ' + call + '; if (o.a < .004) discard; o = Shine(o.rgb, o.a); }'
    old, new = painted('Slash.shader', 'Paint(uv, a.x, a.y, b.x, b.y, c.x, c.y, high)'), painted('Deluge.shader', 'Paint(uv, a.x, a.y, b.x, b.y, c.x)')
if mode == 'crafts':          # ice, steel and night (Crafts.cs): only on the right
    s = read('Resources/Crafts.shader'); s = glsl(s[s.index('// BEGIN PAINT'):s.index('// END PAINT')])
    old = new = head + noise + ink + s + 'void main() { o = Paint(uv, b.x, b.y, c); o = Shine(o.rgb, o.a); }'
if mode == 'holy': old = new = lit          # her light, not fire
if mode == 'live': old, new = new, live          # the live fire on the right
if mode == 'fight': marks_ = read('HitShape.hlsl'); old, new = head + noise + ink + glsl(marks_[marks_.index('// One tongue'):]).replace('vec4 o = 0.0;', 'vec4 o = vec4(0.0);') + 'void main() { o = HitShape(uv, vec4(b.y, c.xyz), b.x, a.y, high); if (o.a < .004) discard; o = Shine(o.rgb, o.a); }', live          # the marks of the hits and the live fire, both in one picture
b64 = lambda f: base64.b64encode(open(f, 'rb').read()).decode()
page = open(here + '/page.html', encoding='utf8').read().replace('radians(44.0)', 'radians(%s)' % os.environ.get('TILT', '44.0'))
if mode == 'fight': page = page.replace('k * @LIVE@', '1')          # both lie in depth
for k, v in (('@OLD@', old), ('@NEW@', new), ('@FRAMES@', b64(sys.argv[1])), ('@PICTURE@', b64(sys.argv[2])), ('@LIVE@', '1' if mode == 'live' else '0'), ('@LIMBS@', open(sys.argv[1] + '.json').read() if mode not in ('holy', 'hit') and os.path.exists(sys.argv[1] + '.json') else '[]')): page = page.replace(k, v)
open(sys.argv[3], 'w', encoding='utf8').write(page)
