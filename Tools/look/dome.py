"""The plates of Lin's dome without Unity: python dome.py <picture of the game> <out.jpg>. Above as on origin/main, below as now, with the real Dome.shader and the plates of Forge.Plates (other numbers of their own, so other plates stand out).
Columns: whole, half used up, two that overlap, then three moments of the burst. Stand-ins are where heroes would be. The flames on the rim are not drawn, the burning rim is a plain ring. Light and tone are only nearly those of Unity."""
import re, sys, os, json, math, random, subprocess, tempfile, base64
sys.argv, args = [sys.argv[0]], sys.argv; here = os.path.dirname(os.path.abspath(__file__)); game = here + '/../../Assets/Game/'
read = lambda f: open(game + f, encoding='utf8').read()
src = open(here + '/page.py', encoding='utf8').read(); ns = {'re': re}; exec(src[src.index('def glsl'):src.index('noise, ink')], ns); glsl = ns['glsl']

def plates():
    g = (1 + 5 ** .5) / 2; norm = lambda p: tuple(x / math.sqrt(sum(y * y for y in p)) for x in p); dot = lambda a, b: sum(x * y for x, y in zip(a, b)); cross = lambda a, b: (a[1]*b[2]-a[2]*b[1], a[2]*b[0]-a[0]*b[2], a[0]*b[1]-a[1]*b[0])
    c = [(-1,g,0),(1,g,0),(-1,-g,0),(1,-g,0),(0,-1,g),(0,1,g),(0,-1,-g),(0,1,-g),(g,0,-1),(g,0,1),(-g,0,-1),(-g,0,1)]
    face = [0,11,5,0,5,1,0,1,7,0,7,10,0,10,11,1,5,9,5,11,4,11,10,2,10,7,6,7,1,8,3,9,4,3,4,2,3,2,6,3,6,8,3,8,9,4,9,5,2,4,11,6,2,10,8,6,7,9,8,1]
    up = norm(tuple(sum(q) for q in zip(c[0], c[1], c[5]))); ax = cross(up, (0,1,0)); s = math.sqrt(dot(ax, ax)); co = up[1]; ax = norm(ax)
    def turn(p): k = cross(ax, p); d = dot(ax, p); return tuple(p[i]*co + k[i]*s + ax[i]*d*(1-co) for i in range(3))
    spots = []; rnd = []
    def spot(p):
        p = norm(p)
        for i, q in enumerate(spots):
            if sum((a-b)**2 for a, b in zip(p, q)) < 1e-4: return i
        spots.append(p); rnd.append([]); return len(spots) - 1
    for t in range(0, 60, 3):
        a, b, d = (turn(c[face[t+k]]) for k in range(3)); at = lambda i, j: tuple(a[k] + (b[k]-a[k])*i/3 + (d[k]-a[k])*j/3 for k in range(3))
        def three(*q):
            m = norm(tuple(sum(z) for z in zip(*map(norm, q))))
            for x in q: rnd[spot(x)].append(m)
        for i in range(3):
            for j in range(3 - i):
                three(at(i,j), at(i+1,j), at(i,j+1))
                if i + j < 2: three(at(i+1,j), at(i+1,j+1), at(i,j+1))
    v = []; tri = []; dice = random.Random(8)
    for n, rim in zip(spots, rnd):
        if all(p[1] < .001 - .375 for p in rim): continue
        x = norm(cross((0,0,1) if abs(n[1]) > .95 else (0,1,0), n)); y = cross(n, x); own = dice.random(); first = len(v); rim = sorted(rim, key=lambda p: math.atan2(dot(p,y), dot(p,x))); corner = sum(math.dist(p, n) for p in rim) / len(rim); m = len(rim) * 2
        put = lambda p, d: v.append([*p, *n, d, own, -dot(p,x)/corner, dot(p,y)/corner]); put(n, 0); mix = lambda a, b, t: tuple(p + (q-p)*t for p, q in zip(a, b))
        for j in range(1, 4):
            for k in range(m): put(norm(mix(n, mix(rim[k//2], rim[(k//2+1) % len(rim)], k % 2 / 2), j/3)), j/3)
        for k in range(m): put(tuple(v[first+1+2*m+k][:3]), 2)
        for k in range(m):
            q = (k+1) % m; tri += [first, first+1+q, first+1+k]
            for j in range(1, 4): a = first+1+(j-1)*m; b = a+m; tri += [a+k, a+q, b+q, a+k, b+q, b+k]
    return v, tri

def shader(s):
    s = s.replace('\r', ''); body = s[s.index('float4 _Burst'):s.index('ENDHLSL')]; body = re.sub(r'\n\s*struct A [^\n]*|\n\s*struct V [^\n]*', '', body).replace('[branch]', '')
    for a, b in (('(float3x3)UNITY_MATRIX_M', 'mat3(M)'), ('(float3x3)UNITY_MATRIX_V', 'mat3(VW)'), ('UNITY_MATRIX_M._m03_m13_m23', 'MID'), ('UNITY_MATRIX_M._m00_m10_m20', 'MX'), ('UNITY_MATRIX_V', 'VW'), ('V o;', 'V o = V(vec4(0),vec2(0),vec2(0),vec3(0),vec3(0),vec3(0),vec3(0));'), ('half on = step', 'float on = step')): body = body.replace(a, b)
    body = re.sub(r'half3\((_?\w+|\.\d+)\)(?=\S*\s*;)', r'vec3(\1)', body); body = re.sub(r'\bfloat4 (_Burst[^;]*); float (_Side[^;]*);', r'uniform vec4 \1; uniform float \2;', body); body = glsl(body).replace(': SV_Target', '').replace('int k', 'float k').replace('else 0', '')
    body = body.replace('vec2 o = 0.0;', 'vec2 o = vec2(0.0);').replace('bool sign =', 'bool sign_ =').replace('sign ?', 'sign_ ?').replace('(_Part > 1.5) != (any > .001)', '(_Part > 1.5) != (any > .001)').replace('d = 0.0;', 'd = vec3(0.0);').replace('max(-1.0', 'max(-1.0').replace('lerp(', 'mix(')
    body = body.replace('mix(c, 1.0, _Impact)', 'c').replace('return Shine(c * a, a)', 'return Shine(c * a, a)').replace('vec3 p = normalize(mul', 'vec3 p = normalize(mul').replace('k = Cracks', 'k = Cracks')
    cut = body.index('float Bar('); share = '''#version 300 es
precision highp float; uniform float T; uniform vec4 S; uniform mat4 M, VW, PR; uniform vec3 _WorldSpaceCameraPos;
#define MID M[3].xyz
#define MX M[0].xyz
struct A { vec4 p; vec3 n; vec2 uv; vec2 q; }; struct V { vec4 p; vec2 uv; vec2 q; vec3 w; vec3 n; vec3 lit; vec3 v; };
float saturate(float x) { return clamp(x, 0.0, 1.0); } vec3 saturate(vec3 x) { return clamp(x, 0.0, 1.0); } void sincos(float a, out float s, out float c) { s = sin(a); c = cos(a); } vec3 mul(mat3 m, vec3 v) { return m * v; } vec4 mul(mat4 m, vec4 v) { return m * v; } vec3 mul(vec3 v, mat3 m) { return v * m; }
void clip(float x) { if (x < 0.0) FRAG; } vec3 TransformObjectToWorld(vec3 p) { return (M * vec4(p, 1)).xyz; } vec3 TransformObjectToWorldNormal(vec3 n) { return normalize(mat3(M) * n); } vec4 TransformWorldToHClip(vec3 p) { return PR * VW * vec4(p, 1); }
'''
    decl = body[:cut]; i = decl.index('V vert('); vert = share.replace('FRAG', 'return') + glsl(read('Noise.hlsl')) + decl + 'in vec3 a0, a1; in vec2 a2, a3; out vec2 uv, q; out vec3 w, n, lit, v; void main() { V o = vert(A(vec4(a0, 1), a1, a2, a3)); gl_Position = o.p; uv = o.uv; q = o.q; w = o.w; n = o.n; lit = o.lit; v = o.v; }'
    frag = share.replace('FRAG', 'discard') + glsl(read('Noise.hlsl') + read('Lava.hlsl') + read('Ink.hlsl')) + decl[:i] + body[cut:] + 'in vec2 uv, q; in vec3 w, n, lit, v; out vec4 col; void main() { col = frag(V(gl_FragCoord, uv, q, w, n, lit, v)); }'
    return vert, frag

pic, out = args[1], args[2]; v, tri = plates(); old = subprocess.run(['git', '-C', here, 'show', 'origin/main:Assets/Game/Dome.shader'], capture_output=True, check=True).stdout.decode('utf8')
data = dict(v=v, t=tri, s=[shader(old), shader(read('Dome.shader'))], pic='data:image/png;base64,' + base64.b64encode(open(pic, 'rb').read()).decode())
page = '<!doctype html><body style="margin:0;background:#111;color:#fff;font:14px sans-serif"><canvas id=c></canvas><pre id=say></pre><script>const D=' + json.dumps(data) + r''';
const say=t=>document.getElementById('say').textContent+=t+'\n',C=document.getElementById('c'),W=600,H=520,N=6;C.width=W*N;C.height=H*2;const g=C.getContext('webgl2',{preserveDrawingBuffer:true,antialias:true});
function prog(vs,fs,at){const p=g.createProgram();for(const[k,s]of[[g.VERTEX_SHADER,vs],[g.FRAGMENT_SHADER,fs]]){const h=g.createShader(k);g.shaderSource(h,s.trim());g.compileShader(h);if(!g.getShaderParameter(h,g.COMPILE_STATUS)){const m=g.getShaderInfoLog(h);say(m.slice(0,900));for(const x of m.matchAll(/0:(\d+)/g)){say(s.trim().split('\n')[x[1]-1].slice(0,500));break}}g.attachShader(p,h)}at.forEach((n,i)=>g.bindAttribLocation(p,i,n));g.linkProgram(p);return p}
const L=g.getUniformLocation.bind(g),dome=D.s.map(s=>prog(s[0],s[1],['a0','a1','a2','a3'])),flat=prog(`#version 300 es
in vec3 a0,a1;uniform mat4 VP;out vec3 k;void main(){k=a1;gl_Position=VP*vec4(a0,1);}`,`#version 300 es
precision highp float;in vec3 k;out vec4 o;void main(){o=vec4(k,1);}`,['a0','a1']),back=prog(`#version 300 es
in vec2 a0;out vec2 u;void main(){u=a0*.5+.5;gl_Position=vec4(a0,0,1);}`,`#version 300 es
precision highp float;in vec2 u;uniform sampler2D A;out vec4 o;void main(){o=vec4(pow(texture(A,vec2(.30+.40*u.x,.62-.40*u.y)).rgb,vec3(2.2)),1);}`,['a0']);
// everything is drawn linear into a float picture, then toned
g.getExtension('EXT_color_buffer_float');const T=g.createTexture(),F=g.createFramebuffer(),Z=g.createRenderbuffer();g.bindTexture(g.TEXTURE_2D,T);g.texImage2D(g.TEXTURE_2D,0,g.RGBA16F,W*2,H*2,0,g.RGBA,g.HALF_FLOAT,null);g.texParameteri(g.TEXTURE_2D,g.TEXTURE_MIN_FILTER,g.LINEAR);g.bindFramebuffer(g.FRAMEBUFFER,F);g.framebufferTexture2D(g.FRAMEBUFFER,g.COLOR_ATTACHMENT0,g.TEXTURE_2D,T,0);g.bindRenderbuffer(g.RENDERBUFFER,Z);g.renderbufferStorage(g.RENDERBUFFER,g.DEPTH_COMPONENT24,W*2,H*2);g.framebufferRenderbuffer(g.FRAMEBUFFER,g.DEPTH_ATTACHMENT,g.RENDERBUFFER,Z);
const tone=prog(`#version 300 es
in vec2 a0;out vec2 u;void main(){u=a0*.5+.5;gl_Position=vec4(a0,0,1);}`,`#version 300 es
precision highp float;in vec2 u;uniform sampler2D A;out vec4 o;void main(){vec3 c=texture(A,u).rgb,b=vec3(0);float n=0.;for(int i=-5;i<=5;i++)for(int j=-5;j<=5;j++){float w=exp(-float(i*i+j*j)/12.);vec3 x=min(texture(A,u+vec2(i,j)*.006).rgb,3.);float m=max(x.r,max(x.g,x.b));b+=x*max(m-.95,0.)/max(m,1e-4)*w;n+=w;}c+=b/n*.5;o=vec4(pow(clamp(c/(1.+max(c-.7,0.)*.45),0.,1.),vec3(1./2.2)),1);}`,['a0']);
const buf=(a,n)=>{const b=g.createBuffer();g.bindBuffer(g.ARRAY_BUFFER,b);g.bufferData(g.ARRAY_BUFFER,new Float32Array(a),g.STATIC_DRAW);let o=0;const s=n.reduce((x,y)=>x+y)*4;for(let i=0;i<4;i++)g.disableVertexAttribArray(i);n.forEach((k,i)=>{g.enableVertexAttribArray(i);g.vertexAttribPointer(i,k,g.FLOAT,false,s,o);o+=k*4})};
const mm=(a,b)=>{const r=Array(16).fill(0);for(let c=0;c<4;c++)for(let i=0;i<4;i++)for(let k=0;k<4;k++)r[c*4+i]+=a[k*4+i]*b[c*4+k];return r},sn=Math.sin(44*Math.PI/180),cs=Math.cos(44*Math.PI/180),far=12,mid=[0,.7,0],eye=[0,.7+far*sn,-far*cs],R=[1,0,0],U=[0,cs,sn],B=[0,sn,-cs],dot=(a,b)=>a[0]*b[0]+a[1]*b[1]+a[2]*b[2];
const VW=[R[0],U[0],B[0],0,R[1],U[1],B[1],0,R[2],U[2],B[2],0,-dot(R,eye),-dot(U,eye),-dot(B,eye),1],tall=3.6,f=far/(tall/2),n0=2,f0=40,PR=[f*H/W,0,0,0,0,f,0,0,0,0,-(f0+n0)/(f0-n0),-1,0,0,-2*f0*n0/(f0-n0),0],VP=mm(PR,VW);
function body(at,tint){const o=[],ball=(x,y,z,rx,ry,rz,k)=>{for(let i=0;i<10;i++)for(let j=0;j<14;j++){const P=(i,j)=>{const a=i/10*Math.PI,b=j/14*6.28318;return[Math.sin(a)*Math.cos(b),Math.cos(a),Math.sin(a)*Math.sin(b)]},q=[P(i,j),P(i+1,j),P(i+1,j+1),P(i,j),P(i+1,j+1),P(i,j+1)];for(const n of q){const l=.55+.45*Math.max(0,n[0]*-.4+n[1]*.8-n[2]*.5);o.push(at[0]+x+n[0]*rx,y+n[1]*ry,at[1]+z+n[2]*rz,...k.map(c=>c*l))}}};
ball(0,1.0,0,.17,.18,.17,tint);ball(0,.98,-.05,.11,.12,.13,[.75,.45,.32]);ball(0,.66,0,.15,.22,.11,[.10,.07,.06]);ball(.20,.72,-.1,.17,.05,.05,[.7,.42,.3]);ball(-.20,.70,-.1,.17,.05,.05,[.7,.42,.3]);ball(.09,.27,0,.07,.29,.08,[.14,.09,.07]);ball(-.10,.27,.03,.07,.29,.08,[.14,.09,.07]);return o}
const red=[.55,.05,.03],blue=[.05,.05,.12],idx=g.createBuffer();
const scenes=[{d:[{at:[0,0],worn:0}],b:[[0,0,red],[1.15,.1,blue],[-.55,1.15,red]]},{d:[{at:[0,0],worn:.5}],b:[[0,0,red],[1.15,.1,blue],[-.55,1.15,red]]},{d:[{at:[-.45,.35],worn:0},{at:[.45,-.25],worn:.25}],b:[[-.45,.35,red],[.45,-.25,red],[1.45,.5,blue],[-1.3,-.2,blue]]},...[.10,.35,.62].map(b=>({d:[{at:[0,0],worn:1,b,burst:1}],b:[[0,0,red],[1.15,.1,blue],[-.95,.75,red],[-1.0,-.5,red]]}))];
function show(col,row){const q=scenes[col],p=dome[row],fit=.8,r=1.2*fit,time=7.3;g.bindFramebuffer(g.FRAMEBUFFER,F);g.viewport(0,0,W*2,H*2);g.depthMask(true);g.clearColor(0,0,0,1);g.clear(g.COLOR_BUFFER_BIT|g.DEPTH_BUFFER_BIT);g.disable(g.DEPTH_TEST);g.disable(g.BLEND);g.disable(g.CULL_FACE);g.useProgram(back);g.bindTexture(g.TEXTURE_2D,photo);buf([-1,-1,3,-1,-1,3],[2]);g.drawArrays(g.TRIANGLES,0,3);
g.enable(g.DEPTH_TEST);const v=q.b.flatMap(b=>body(b,b[2]));g.useProgram(flat);g.uniformMatrix4fv(L(flat,'VP'),false,VP);buf(v,[3,3]);g.drawArrays(g.TRIANGLES,0,v.length/6);g.depthMask(false);
const place=q.d.map(d=>{const m=[d.at[0],.45*fit,d.at[1]],e=[m[0]-eye[0],m[1]-eye[1],m[2]-eye[2]];return{m,x:dot(R,e),y:dot(U,e),z:-dot(B,e)}});
const pass=(side,part)=>q.d.forEach((d,i)=>{const a=.6+i,c=Math.cos(a),s=Math.sin(a),m=place[i].m;g.useProgram(p);g.uniformMatrix4fv(L(p,'M'),false,[c*r,0,-s*r,0,0,r,0,0,s*r,0,c*r,0,...m,1]);g.uniformMatrix4fv(L(p,'VW'),false,VW);g.uniformMatrix4fv(L(p,'PR'),false,PR);g.uniform3f(L(p,'_WorldSpaceCameraPos'),...eye);g.uniform1f(L(p,'T'),time);g.uniform4f(L(p,'S'),W*2,H*2,0,0);g.uniform4f(L(p,'_Burst'),1,5.3+i*9,d.b||0,0);g.uniform4f(L(p,'_HitAt'),9,9,9,0);g.uniform4f(L(p,'_Wear'),d.worn,d.burst||0,0,0);g.uniform1f(L(p,'_Side'),side);g.uniform1f(L(p,'_Part'),part);
const o=place[1-i];if(o&&L(p,'_Near0')){const me=place[i];g.uniform4f(L(p,'_Near0'),(me.x/me.z-o.x/o.z)*o.z/r,(me.y/me.z-o.y/o.z)*o.z/r,o.z/me.z,1)}else g.uniform4f(L(p,'_Near0'),0,0,0,0);
buf(D.v.flat(),[3,3,2,2]);g.bindBuffer(g.ELEMENT_ARRAY_BUFFER,idx);g.bufferData(g.ELEMENT_ARRAY_BUFFER,new Uint16Array(D.t),g.STATIC_DRAW);g.enable(g.BLEND);g.blendFunc(g.ONE,g.ONE_MINUS_SRC_ALPHA);g.enable(g.CULL_FACE);g.cullFace(side==1?FRONT:BACK);g.drawElements(g.TRIANGLES,D.t.length,g.UNSIGNED_SHORT,0);g.disable(g.CULL_FACE)});
const FRONT=g.BACK,BACK=g.FRONT;pass(1,0);
g.disable(g.DEPTH_TEST);q.d.forEach((d,i)=>{if(d.b)return;const m=place[i].m,o=[],W0=row?.026:.020;for(let k=0;k<=90;k++){const a=(-.55+k/90*4.24),e=Math.min(1,Math.max(0,(Math.abs(k/45-1)-.45)/.55)),w=row?W0*(1-.66*e*e*(3-2*e)):W0;for(const s of[-w,w]){const y=r*.985+s;o.push(m[0]+Math.cos(a)*y,m[1]+U[1]*Math.sin(a)*y,m[2]+U[2]*Math.sin(a)*y,1.7,.8,.12)}}g.useProgram(flat);buf(o,[3,3]);g.disable(g.BLEND);g.drawArrays(g.TRIANGLE_STRIP,0,o.length/6);const o2=[],q0=r*.927*.985;for(let k=0;k<=60;k++){const a=Math.PI+k/60*Math.PI,w=row?W0*.34:W0;for(const s of[-w,w]){const y=q0+s;o2.push(m[0]+Math.cos(a)*y,.02,m[2]+Math.sin(a)*y,1.7,.8,.12)}}buf(o2,[3,3]);g.drawArrays(g.TRIANGLE_STRIP,0,o2.length/6)});g.enable(g.DEPTH_TEST);
pass(2,1);pass(2,2);
g.bindFramebuffer(g.FRAMEBUFFER,null);g.disable(g.BLEND);g.disable(g.DEPTH_TEST);g.viewport(col*W,(1-row)*H,W,H);g.useProgram(tone);g.bindTexture(g.TEXTURE_2D,T);buf([-1,-1,3,-1,-1,3],[2]);g.drawArrays(g.TRIANGLES,0,3)}
const photo=g.createTexture(),im=new Image();im.onload=()=>{g.bindTexture(g.TEXTURE_2D,photo);g.texImage2D(g.TEXTURE_2D,0,g.RGBA,g.RGBA,g.UNSIGNED_BYTE,im);g.texParameteri(g.TEXTURE_2D,g.TEXTURE_MIN_FILTER,g.LINEAR);for(let r=0;r<2;r++)for(let c=0;c<N;c++)show(c,r);say('gl error '+g.getError())};im.src=D.pic;</script>'''
html = os.path.abspath(out) + '.html'; open(html, 'w', encoding='utf8').write(page); exe = r'C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe'
def edge(*extra): return subprocess.run([exe, '--headless=new', '--hide-scrollbars', '--force-device-scale-factor=1', '--virtual-time-budget=15000', '--user-data-dir=' + tempfile.mkdtemp(), *extra, 'file:///' + html.replace('\\', '/')], capture_output=True, timeout=120).stdout.decode('utf8', 'ignore')
png = os.path.abspath(out) + '.png'; edge('--window-size=3600,1040', '--screenshot=' + png); print(re.search(r'id="say">(.*?)</pre>', edge('--dump-dom'), re.S)[1][:3000])
from PIL import Image
Image.open(png).convert('RGB').save(out, quality=92); os.remove(png); os.remove(html)
