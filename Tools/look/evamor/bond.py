# the thread on the bar, in the browser: size as on the phone (left) and four times larger
import re,os,threading,http.server,subprocess,tempfile
here='Tools/look'; src=open(here+'/page.py',encoding='utf8').read(); env={'__file__':os.path.abspath(here+'/page.py')}; exec(src[:src.index('noise, ink')],env); f=open('Assets/Game/Resources/Bond.shader',encoding='utf8').read(); s=env['glsl'](f[f.index('// BEGIN PAINT'):f.index('// END PAINT')]); s=re.sub(r'for \(int (\w) = (\d+)\.0; \w < (\d+)\.0; \w\+\+\)',r'for (int \1 = \2; \1 < \3; \1++)',s).replace('vec4 o = 0.0;','vec4 o = vec4(0.0);').replace('k * 3.14159','float(k) * 3.14159').replace('k * 2','float(k) * 2')
page='''<canvas id=c width=1500 height=760></canvas><script>const C=document.getElementById('c'),g=C.getContext('webgl2',{preserveDrawingBuffer:true});const S=(t,s)=>{const h=g.createShader(t);g.shaderSource(h,s);g.compileShader(h);if(!g.getShaderParameter(h,g.COMPILE_STATUS))msg+=g.getShaderInfoLog(h);return h};let msg='';
const p=g.createProgram();g.attachShader(p,S(g.VERTEX_SHADER,`#version 300 es
void main(){vec2 q=vec2((gl_VertexID<<1)&2,gl_VertexID&2);gl_Position=vec4(q*2.-1.,0,1);}`));g.attachShader(p,S(g.FRAGMENT_SHADER,`#version 300 es
precision highp float;out vec4 O;float saturate(float x){return clamp(x,0.,1.);}
@@
vec3 L(vec3 c){return pow(c,vec3(2.2));}
void main(){vec2 q=vec2(gl_FragCoord.x,760.-gl_FragCoord.y);float big=q.x>330.?9.:1.3;vec2 o=q.x>330.?vec2(380.,0.):vec2(60.,0.);float row=floor(q.y/152.);vec2 u=(q-o-vec2(0,row*152.+18.))/big;vec3 c=L(mix(vec3(.25,.42,.28),vec3(.62,.66,.55),step(750.,mod(q.x+row*400.,1500.))));float fill=row==0.?1.:row==1.?.8:row==2.?.8:row==3.?.45:1.;
if(u.x>-1.5&&u.x<101.5&&u.y>-1.5&&u.y<19.5)c=L(vec3(.05,.06,.09));if(u.x>0.&&u.x<100.){if(u.y>0.&&u.y<12.)c=u.x/100.<fill?L(vec3(.30,.78,.36)):c;if(u.y>14.&&u.y<18.)c=u.x<60.?L(vec3(.32,.62,.95)):c;float y=(u.y-12.9)/2.7;
if(abs(y)<1.){vec4 b=Bond(vec4(u.x/100.,-y,fill,row==1.||row==3.?1.:0.),vec4(row==2.?.45:row==3.?.4:1.,row==2.?1.:0.,row*3.1,0.));c=b.rgb+c*(1.-b.a);}}O=vec4(pow(c,vec3(1./2.2)),1);}`));g.linkProgram(p);msg+=g.getProgramInfoLog(p);g.useProgram(p);g.drawArrays(g.TRIANGLES,0,3);C.toBlob(b=>fetch('/p',{method:'POST',body:b}).then(()=>fetch('/done',{method:'POST',body:msg||'ok'})));</script>'''.replace('@@',s)
done=threading.Event()
class H(http.server.BaseHTTPRequestHandler):
    def log_message(s,*a):pass
    def do_GET(s):s.send_response(200);s.send_header('Content-Type','text/html');s.end_headers();s.wfile.write(page.encode())
    def do_POST(s):
        b=s.rfile.read(int(s.headers['Content-Length']));s.send_response(200);s.end_headers()
        if s.path=='/p':open('Logs/look/bond.png','wb').write(b)
        else:print(b.decode());done.set()
v=http.server.ThreadingHTTPServer(('127.0.0.1',0),H);threading.Thread(target=v.serve_forever,daemon=True).start()
with tempfile.TemporaryDirectory(ignore_cleanup_errors=True) as t:
    e=subprocess.Popen([r'C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe','--headless=new',f'--user-data-dir={t}',f'http://127.0.0.1:{v.server_port}/']);done.wait(30);subprocess.run(['taskkill','/PID',str(e.pid),'/T','/F'],capture_output=True)
