import re
class F:
    def __init__(s,n): s.n='Assets/Game/'+n+'.cs'; s.t=open(s.n,newline='',encoding='utf8').read().replace('\r\n','\n')
    def r(s,a,b,n=1):
        c=s.t.count(a); assert c==n,(s.n,c,a[:90]); s.t=s.t.replace(a,b); return s
    def cut(s,a,b,new):          # from a up to (not with) b
        assert s.t.count(a)==1,(s.n,s.t.count(a),a[:80]); i=s.t.index(a); j=s.t.index(b,i); s.t=s.t[:i]+new+s.t[j:]; return s
    def w(s): open(s.n,'w',newline='',encoding='utf8').write(s.t.replace('\n','\r\n'))
