# The light of a draw with the real Omen.shader, without Unity: python omen.py <out folder> [<card picture>]
# Three ranks side by side (common, rare, great) over the darkened court, in linear light as in the game; the times come out of Omen.cs. Writes pictures, omen.mp4 (30 a second, real speed) and omen.jpg (a row for each rank). About 15 s.
import sys, os, re, json, threading, subprocess, tempfile, http.server
import numpy as np, cv2
here = os.path.dirname(os.path.abspath(__file__)); out = os.path.abspath(sys.argv[1]); os.makedirs(out + '/one', exist_ok=True); root = here + '/../../Assets/'
card = sys.argv[2] if len(sys.argv) > 2 else root + 'UI/Resources/Cards/celeste/portrait.png'
src = open(here + '/page.py', encoding='utf8').read(); env = {'__file__': here + '/page.py'}; exec(src[:src.index('noise, ink')], env); glsl, read = env['glsl'], env['read']
s = read('Resources/Omen.shader'); hash_ = glsl(re.search(r'float Hash\([^\n]*', s)[0]); s = glsl(s[s.index('// BEGIN PAINT'):s.index('// END PAINT')]).replace('for (int k = 0.0;', 'for (float k = 0.0;')
cs = read('Omen.cs'); times = {k: float(v) for k, v in re.findall(r'(GatherTime|Breath|OpenTime|CardAfter|CardThere|GoneTime) = ([\d.]+)f', cs)}
tones = [[float(x) if x[0] != '.' else float('0' + x) for x in re.findall(r'(?<![\w.])(\.?\d[\d.]*)', re.sub(r'f\b', '', t))] for t in re.findall(r'\((new\([^)]*\), new\([^)]*\))\)', cs[cs.index('tones ='):])[:3]]; assert len(tones) == 3 and all(len(t) == 6 for t in tones), tones
page = '''<canvas id=C width=1920 height=640></canvas><script>
const T=@TIMES@,N=@TONES@,g=C.getContext('webgl2',{preserveDrawingBuffer:true});const say=m=>fetch('/done',{method:'POST',body:m});
const V=`#version 300 es
in vec2 p;out vec2 u;void main(){u=p;gl_Position=vec4(p,0.0,1.0);}`,F=`#version 300 es
precision highp float;in vec2 u;out vec4 o;uniform vec4 Clock,Kind;uniform vec3 Low,Top;uniform vec2 Wide;uniform float Shown;uniform sampler2D Back,Face;
float saturate(float x){return clamp(x,0.0,1.0);}vec3 saturate(vec3 x){return clamp(x,0.0,1.0);}vec3 lin(vec3 c){return pow(c,vec3(2.2));}
@SHADER@
void main(){vec2 p=u*Wide;vec4 a,b;Curves(Clock,Kind,a,b);vec3 c=lin(texture(Back,vec2(.5+u.x*.32,.5-u.y*.5)).rgb)*.10;vec4 l=Paint(p,a,b,Kind,Wide,Clock.x,lin(Low),lin(Top));c=l.rgb+c*(1.0-l.a);
vec2 q=p/Kind.zw;if(max(abs(q.x),abs(q.y))<1.0)c=mix(c,lin(texture(Face,vec2(.5+q.x*.5,.5-q.y*.5)).rgb),Shown*a.x);o=vec4(pow(min(c,1.0),vec3(1.0/2.2)),1.0);}`;
const S=(t,x)=>{const h=g.createShader(t);g.shaderSource(h,x);g.compileShader(h);if(!g.getShaderParameter(h,g.COMPILE_STATUS))throw g.getShaderInfoLog(h);return h;};
const pic=async(n,u)=>{const i=new Image();i.src=u;await i.decode();g.activeTexture(g.TEXTURE0+n);g.bindTexture(g.TEXTURE_2D,g.createTexture());g.texImage2D(g.TEXTURE_2D,0,g.RGBA,g.RGBA,g.UNSIGNED_BYTE,i);g.generateMipmap(g.TEXTURE_2D);};
(async()=>{try{const q=g.createProgram();g.attachShader(q,S(g.VERTEX_SHADER,V));g.attachShader(q,S(g.FRAGMENT_SHADER,F));g.linkProgram(q);if(!g.getProgramParameter(q,g.LINK_STATUS))throw g.getProgramInfoLog(q);g.useProgram(q);
g.bindBuffer(g.ARRAY_BUFFER,g.createBuffer());g.bufferData(g.ARRAY_BUFFER,new Float32Array([-1,-1,1,-1,-1,1,1,1]),g.STATIC_DRAW);g.enableVertexAttribArray(0);g.bindAttribLocation(q,0,'p');g.vertexAttribPointer(0,2,g.FLOAT,false,0,0);
await pic(0,'/back.png');await pic(1,'/card.png');const U=n=>g.getUniformLocation(q,n);g.uniform1i(U('Back'),0);g.uniform1i(U('Face'),1);g.uniform2f(U('Wide'),1,1);const sm=x=>{x=Math.min(1,Math.max(0,x));return x*x*(3-2*x);};
for(let i=0;i<156;i++){const t=i/30;for(let k=0;k<3;k++){const y=t-1,hold=k==2?T.Breath:0,z=y-T.GatherTime-hold,w=t-4.7;g.viewport(k*640,0,640,640);g.uniform4f(U('Clock'),t,y<0?-1:y,z<0?-1:z,w<0?-1:w);g.uniform4f(U('Kind'),k+1,hold,.42,.588);g.uniform3f(U('Low'),...N[k].slice(0,3));g.uniform3f(U('Top'),...N[k].slice(3));g.uniform1f(U('Shown'),z<0?0:sm((z-T.CardAfter)/(T.CardThere-T.CardAfter)));g.drawArrays(g.TRIANGLE_STRIP,0,4);}
const b=await new Promise(r=>C.toBlob(r,'image/jpeg',.94));await fetch('/save/'+String(i).padStart(3,'0')+'.jpg',{method:'POST',body:b});}
say('156 pictures');}catch(e){say('ERROR '+e);}})();</script>'''
page = page.replace('@TIMES@', json.dumps(times)).replace('@TONES@', json.dumps(tones)).replace('@SHADER@', hash_ + s)
paths = {'/back.png': root + 'UI/Resources/Places/court.png', '/card.png': card}; done = threading.Event(); told = []
class S(http.server.BaseHTTPRequestHandler):
    def log_message(self, *a): pass
    def do_GET(self):
        b = page.encode() if self.path == '/' else open(paths[self.path], 'rb').read() if self.path in paths else None
        self.send_response(200 if b else 404); self.send_header('Content-Type', 'text/html' if self.path == '/' else 'application/octet-stream'); self.end_headers(); self.wfile.write(b or b'')
    def do_POST(self):
        b = self.rfile.read(int(self.headers['Content-Length'])); self.send_response(200); self.end_headers()
        if self.path == '/done': told.append(b.decode()); done.set()
        elif re.fullmatch(r'/save/\d+\.jpg', self.path): open(f'{out}/one/{self.path[6:]}', 'wb').write(b)
s = http.server.ThreadingHTTPServer(('127.0.0.1', 0), S); s.daemon_threads = True; threading.Thread(target=s.serve_forever, daemon=True).start(); t = tempfile.mkdtemp()
e = subprocess.Popen([r'C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe', '--headless=new', f'--user-data-dir={t}', f'http://127.0.0.1:{s.server_port}/'], stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL); ok = done.wait(60)
subprocess.run(['taskkill', '/PID', str(e.pid), '/T', '/F'], capture_output=True); print(told[0] if ok else 'no answer from the page within 60 s')          # with its children: they kept an earlier tool waiting for ever
if ok and not told[0].startswith('ERROR'):
    p = [cv2.imread(f'{out}/one/{i:03}.jpg') for i in range(156)]; v = cv2.VideoWriter(out + '/omen.mp4', cv2.VideoWriter_fourcc(*'mp4v'), 30, (1920, 640)); [v.write(x) for x in p]; v.release()
    def at(sec, k): return p[min(155, round(sec * 30))][:, k * 640:k * 640 + 640]
    rows = [np.concatenate([at(x, k) for x in ((.8, 1.35, 1.75, 2.15) + ((2.27, 2.36, 2.5, 3.6) if k < 2 else (2.65, 2.77, 2.95, 4.2)))], 1) for k in range(3)]
    cv2.imwrite(out + '/omen.jpg', cv2.resize(np.concatenate(rows, 0), None, fx=.5, fy=.5, interpolation=cv2.INTER_AREA), [1, 92])
sys.stdout.flush(); import shutil; shutil.rmtree(t, ignore_errors=True); os._exit(0)
