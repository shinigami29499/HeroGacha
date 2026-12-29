# The after-images of an evade with the real Ghost.shader and Flake.shader, without Unity: python wake.py <out folder> <name>=<file of "run.sh wake">[,old][,soft][,right=<m>][,high=<m>] ...
# Writes the pictures of each film into <out folder>/<name>, a film <name>.mp4 (30 pictures a second, half speed) and one sheet of all, a row for each. old: the trail as it was before (soft: in the healer's colours).
import sys, os, re, json, math, threading, subprocess, tempfile, http.server
import numpy as np, cv2
here = os.path.dirname(os.path.abspath(__file__)); out = os.path.abspath(sys.argv[1]); os.makedirs(out, exist_ok=True); argv, sys.argv = sys.argv, ['x']
src = open(here + '/page.py', encoding='utf8').read(); env = {'__file__': here + '/page.py'}; exec(src[:src.index('noise, ink')], env); glsl, read = env['glsl'], env['read']
cut = lambda s: s[s.index('// BEGIN PAINT'):s.index('// END PAINT')]
fix = lambda s: re.sub(r'for \(int k = 0\.0; k < (\d+)\.0; k\+\+\)', r'for (int k = 0; k < \1; k++)', s).replace('k % 2.0', 'k % 2').replace('k / 2.0', 'k / 2').replace('vec2(k % 2, k / 2)', 'vec2(float(k % 2), float(k / 2))')
ghost = fix(glsl(cut(read('Resources/Ghost.shader')))); noise = glsl(read('Noise.hlsl')); at = ghost.index('float Drops'); head = 'const float PI_ = 3.14159265;\n'
before = '''vec4 Paint(vec3 w, vec2 plane, float face, float lit) { vec3 c = _Edge.rgb * mix(.62, 1.08, smoothstep(.30, .62, lit)); c = mix(vec3(.10, .02, .03), c, smoothstep(.20, .42, face)); return vec4(saturate(c), 1.0) * _Edge.a; }'''
films, paths = [], {}
for a in argv[2:]:
    name, rest = a.split('=', 1); f, *more = rest.split(','); o = dict(m.split('=') if '=' in m else (m, 1) for m in more); paths['/' + name + '.bin'] = f
    films.append(dict(name=name, file='/' + name + '.bin', old=int(o.get('old', 0)), soft=int(o.get('soft', 0)), right=float(o.get('right', 0)), high=float(o.get('high', 2.7)), floor=float(o.get('floor', .8)))); os.makedirs(f'{out}/{name}', exist_ok=True)
page = open(here + '/wake.html', encoding='utf8').read()
for k, v in (('@PAINT@', noise + ghost[at:]), ('@BEFORE@', before), ('@MOVED@', ghost[:at]), ('@FLAKE@', fix(glsl(cut(read('Resources/Flake.shader'))))), ('@JOB@', json.dumps(dict(w=640, h=420, films=films))), ('@COS@', repr(math.cos(math.radians(44)))), ('@SIN@', repr(math.sin(math.radians(44))))): page = page.replace(k, v)
done = threading.Event(); told = []
class S(http.server.BaseHTTPRequestHandler):
    def log_message(self, *a): pass
    def do_GET(self):
        b = page.encode() if self.path == '/' else open(here + '/../../Assets/Stage/ground.png', 'rb').read() if self.path == '/ground.png' else open(paths[self.path], 'rb').read() if self.path in paths else None
        self.send_response(200 if b else 404); self.send_header('Content-Type', 'text/html' if self.path == '/' else 'application/octet-stream'); self.end_headers(); self.wfile.write(b or b'')
    def do_POST(self):
        b = self.rfile.read(int(self.headers['Content-Length'])); self.send_response(200); self.end_headers()
        if self.path == '/done': told.append(b.decode()); done.set()
        else:
            m = re.fullmatch(r'/save/([\w-]+)/(\d+\.jpg)', self.path)
            if m: open(f'{out}/{m[1]}/{m[2]}', 'wb').write(b)
s = http.server.ThreadingHTTPServer(('127.0.0.1', 0), S); threading.Thread(target=s.serve_forever, daemon=True).start()
with tempfile.TemporaryDirectory(ignore_cleanup_errors=True) as t:
    e = subprocess.Popen([r'C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe', '--headless=new', f'--user-data-dir={t}', f'http://127.0.0.1:{s.server_port}/']); ok = done.wait(100); e.terminate(); e.wait()
print(told[0] if ok else 'no answer from the page within 100 s'); rows = []
for f in films:
    d = f'{out}/{f["name"]}'; pics = [cv2.imread(f'{d}/{p}') for p in sorted(os.listdir(d)) if p.endswith('.jpg')]
    if not pics: continue
    v = cv2.VideoWriter(f'{out}/{f["name"]}.mp4', cv2.VideoWriter_fourcc(*'mp4v'), 30, pics[0].shape[1::-1]); [v.write(p) for p in pics]; v.release()
    r = np.concatenate([pics[min(i, len(pics) - 1)] for i in (6, 14, 22, 30, 38, 48)], 1); cv2.putText(r, f['name'], (10, 30), 0, .9, (255, 255, 255), 2); rows.append(r)
if rows: cv2.imwrite(out + '/sheet.jpg', cv2.resize(np.concatenate(rows, 0), None, fx=.6, fy=.6, interpolation=cv2.INTER_AREA), [1, 90])
