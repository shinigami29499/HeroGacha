# Evamor with the light of her weapons, with the real Spirit.shader, without Unity: python spirit.py <out folder> <name>=<file of "run.sh lit">[,high=<m>][,floor=<how light>][,right=<m>][,up=<m>][,every=<n>][,with=0: the camera stays][,row=<picture>+<picture>...] ...
# Writes the pictures of each film, a film <name>.mp4 (30 pictures a second) and one sheet, a row for each.
import sys, os, re, json, math, threading, subprocess, tempfile, http.server
import numpy as np, cv2
here = os.path.dirname(os.path.abspath(__file__)); out = os.path.abspath(sys.argv[1]); os.makedirs(out, exist_ok=True); argv, sys.argv = sys.argv, ['x']
src = open(here + '/page.py', encoding='utf8').read(); env = {'__file__': here + '/page.py'}; exec(src[:src.index('noise, ink')], env); glsl, read = env['glsl'], env['read']
cut = lambda f: (lambda s: s[s.index('// BEGIN PAINT'):s.index('// END PAINT')])(read(f)); s = glsl(read('Spirit.hlsl') + cut('Resources/Spirit.shader').replace('half4 Paint(', 'half4 Arms(') + cut('Resources/SpiritArt.shader').replace('half4 Paint(', 'half4 Skills(') + 'half4 Paint(float2 p, float kind, float t, float gone, float own, float more, float extra, float high) { if (kind < 5.5 && (kind < 1.5 || kind > 2.5)) return Arms(p, kind, t, gone, own, more, extra, high); return Skills(p, kind, t, gone, own, more, extra, high); }'); s = re.sub(r'for \(int (\w) = (\d+)\.0; \w < (\d+)\.0; \w\+\+\)', r'for (int \1 = \2; \1 < \3; \1++)', s).replace('vec4 o = 0.0;', 'vec4 o = vec4(0.0);')
films, paths = [], {}
for a in argv[2:]:
    name, rest = a.split('=', 1); f, *more = rest.split(','); o = dict(m.split('=') for m in more); paths['/' + name + '.bin'] = f; os.makedirs(f'{out}/{name}', exist_ok=True); [os.remove(f'{out}/{name}/{p}') for p in os.listdir(f'{out}/{name}') if re.fullmatch(r'\d+\.jpg', p)]
    films.append(dict(name=name, file='/' + name + '.bin', high=float(o.get('high', 2.4)), floor=float(o.get('floor', .8)), right=float(o.get('right', 0)), up=float(o.get('up', .7)), every=int(o.get('every', 2)), **{'with': int(o.get('with', 1))}, row=[int(x) for x in o['row'].split('+')] if 'row' in o else None))
page = open(here + '/spirit.html', encoding='utf8').read()
for k, v in (('@PAINT@', glsl(read('Noise.hlsl')) + glsl(read('Ink.hlsl')) + s), ('@JOB@', json.dumps(dict(w=720, h=560, films=films))), ('@COS@', repr(math.cos(math.radians(44)))), ('@SIN@', repr(math.sin(math.radians(44))))): page = page.replace(k, v)
done = threading.Event(); told = []
class S(http.server.BaseHTTPRequestHandler):
    def log_message(self, *a): pass
    def do_GET(self):
        b = page.encode() if self.path == '/' else open(here + '/../../Assets/Stage/ground.png', 'rb').read() if self.path == '/ground.png' else open(paths[self.path], 'rb').read() if self.path in paths else None
        self.send_response(200 if b else 404); self.send_header('Content-Type', 'text/html' if self.path == '/' else 'application/octet-stream'); self.end_headers(); self.wfile.write(b or b'')
    def do_POST(self):
        b = self.rfile.read(int(self.headers['Content-Length'])); self.send_response(200); self.end_headers(); m = re.fullmatch(r'/save/([\w-]+)/(\d+\.jpg)', self.path)
        if self.path == '/done': told.append(b.decode()); done.set()
        elif m: open(f'{out}/{m[1]}/{m[2]}', 'wb').write(b)
s = http.server.ThreadingHTTPServer(('127.0.0.1', 0), S); threading.Thread(target=s.serve_forever, daemon=True).start()
with tempfile.TemporaryDirectory(ignore_cleanup_errors=True) as t:
    e = subprocess.Popen([r'C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe', '--headless=new', f'--user-data-dir={t}', f'http://127.0.0.1:{s.server_port}/']); ok = done.wait(80); subprocess.run(['taskkill', '/PID', str(e.pid), '/T', '/F'], capture_output=True)
print(told[0] if ok else 'no answer from the page within 80 s'); rows = []
for f in films:
    d = f'{out}/{f["name"]}'; pics = [cv2.imread(f'{d}/{p}') for p in sorted(os.listdir(d)) if p.endswith('.jpg')]
    if not pics: continue
    v = cv2.VideoWriter(f'{out}/{f["name"]}.mp4', cv2.VideoWriter_fourcc(*'mp4v'), 30, pics[0].shape[1::-1]); [v.write(p) for p in pics]; v.release()
    r = np.concatenate([pics[min(i, len(pics) - 1)] for i in f['row'] or [round((len(pics) - 1) * k / 4) for k in range(5)]], 1); cv2.putText(r, f['name'], (10, 30), 0, .9, (255, 255, 255), 2); rows.append(r)
if rows: w = max(r.shape[1] for r in rows); cv2.imwrite(out + '/sheet.jpg', np.concatenate([cv2.copyMakeBorder(r, 0, 0, 0, w - r.shape[1], cv2.BORDER_CONSTANT) for r in rows], 0), [1, 90])
