import re
p='Tools/sim/sim.csproj'; s=open(p,encoding='utf-8',newline='').read()
m=re.search(r'<<<<<<<[^\n]*\n(.*?)=======\r?\n(.*?)>>>>>>>[^\n]*\n?',s,re.S)
a,b=m.group(1),m.group(2)
have=set(x for g in re.findall(r'Include="([^"]*)"',a) for x in g.split(';'))
new=[x for g in re.findall(r'Include="([^"]*)"',b) for x in g.split(';') if x not in have]
print('added',new)
a=a.replace('Include="','Include="'+''.join(x+';' for x in new),1)
open(p,'w',encoding='utf-8',newline='').write(s[:m.start()]+a+s[m.end():])
