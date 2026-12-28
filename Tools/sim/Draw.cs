using System;using System.Collections.Generic;using System.IO;using System.Linq;using System.Text;using UnityEngine;
// draw <model.bin> <out folder> <button>[,<button>...] [every=<pictures>] [way=right|left] [see=game,side,front,back]: plays buttons of the playground and draws the hero with its own model on the bones of the real game code: Poser, HealerBody, HealerCloth. No Unity, no Blender.
// The model comes from mesh.py; sheet.py makes one picture or a film of what is written here. Hair and tassels hang still, light is one lamp, effects are not drawn: it shows how the body, the staff and the cloth move, not how the game looks.
public class Doll{
 class Bone{public string name;public Transform t;public Vector3 rest;public int up;}
 class Half{public Transform bone,limb;public Vector3 axis;public float swing,twist;public bool child;}
 readonly List<Bone> all=new();readonly Vector3[] pts;readonly int[] wi,tris;readonly float[] ww;readonly byte[] tint;readonly List<Half> halves=new();public readonly RealCloth cloth;readonly Animator body;readonly Cloth stand;public Vector3[] now;
 static readonly string[] Fingers={"Thumb","Index","Middle","Ring","Little"},Part={"Proximal","Intermediate","Distal"};
 static HumanBodyBones? Human(string n){if(!n.StartsWith("J_Bip_"))return null;var q=n.Split('_');string s=q[2]=="C"?q[3]:(q[2]=="L"?"Left":"Right")+(q[3]=="ToeBase"?"Toes":q[3]);foreach(var f in Fingers)if(q[3].StartsWith(f)&&q[3].Length==f.Length+1)s=(q[2]=="L"?"Left":"Right")+f+Part[q[3][^1]-'1'];return Enum.TryParse<HumanBodyBones>(s,out var b)?b:null;}
 public Doll(string file,Animator body){this.body=body;stand=body.GetComponent<Cloth>();using var r=new BinaryReader(File.OpenRead(file));int B=r.ReadInt32(),P=r.ReadInt32(),T=r.ReadInt32();string S(){int n=r.ReadByte();return Encoding.UTF8.GetString(r.ReadBytes(n));}Vector3 V()=>new(r.ReadSingle(),r.ReadSingle(),r.ReadSingle());
  var ups=new List<string>();for(int i=0;i<B;i++){all.Add(new Bone{name=S()});ups.Add(S());all[i].rest=V();}pts=new Vector3[P];for(int i=0;i<P;i++)pts[i]=V();wi=new int[P*4];for(int i=0;i<P*4;i++)wi[i]=r.ReadInt32();ww=new float[P*4];for(int i=0;i<P*4;i++)ww[i]=r.ReadSingle();tris=new int[T*3];for(int i=0;i<T*3;i++)tris[i]=r.ReadInt32();tint=r.ReadBytes(T*3);now=new Vector3[P];
  for(int i=0;i<B;i++)all[i].up=all.FindIndex(b=>b.name==ups[i]);
  body.Rest();var root=body.transform;var hand=body.GetBoneTransform(HumanBodyBones.LeftHand);var made=new HashSet<Bone>();
  void Make(Bone b){if(!made.Add(b))return;if(Human(b.name) is {} h&&body.GetBoneTransform(h) is {} t){b.t=t;return;}if(b.name=="Staff"){b.t=hand.kids.First(k=>k.name=="Staff");b.t.localScale=Vector3.one*(.80f/1.02f);return;}if(b.up<0){b.t=root;return;}Make(all[b.up]);var up=all[b.up];b.t=new Transform{gameObject=body.gameObject,up=up.t,name=b.name,localPosition=b.rest-up.rest};}
  foreach(var b in all)Make(b);Transform N(string n)=>all.Find(b=>b.name==n)?.t;Vector3 At(string n)=>all.Find(b=>b.name==n).rest;
  void Size(string n,float s){if(N(n) is {} t)t.localScale=Vector3.one*s;}          // against the bone above, as in Joints.cs
  for(int c=0;c<6;c++){Size($"Cloth_Front_{c}_0",.805f/.94f);Size($"Cloth_Back_{c}_0",.805f/.94f);Size($"Cloth_Cape_{c}_0",.85f/.90f);}foreach(var k in "LMR")Size($"Hair_tail_{k}_0",.90f/1.28f);foreach(var k in "LR")Size($"Tassel_tail_{k}_0",.85f/.94f);Size("Halo",1.12f/1.28f);
  foreach(var k in "LR"){void Add(string n,string limb,string next,float swing,float twist,bool child=false){if(N($"Fix_{k}_{n}") is {} t)halves.Add(new Half{bone=t,limb=N($"J_Bip_{k}_{limb}"),axis=(At($"J_Bip_{k}_{next}")-At($"J_Bip_{k}_{limb}")).normalized,swing=swing,twist=twist,child=child});}
   Add("Deltoid","UpperArm","LowerArm",.5f,.12f);Add("ArmTop","UpperArm","LowerArm",1,.45f,true);Add("Elbow","LowerArm","Hand",.5f,.5f);Add("Hip","UpperLeg","LowerLeg",.5f,.4f);Add("Knee","LowerLeg","Foot",.5f,.5f);}
  body.GetComponent<Joints>().Build(true);cloth=new RealCloth{gameObject=body.gameObject};var bits=all.Where(b=>b.name.StartsWith("Cloth_")).Select(b=>b.t).ToList();if(bits.Count>0)cloth.Begin(body,bits);}
 /// after a picture of the game: cloth and helper bones, then every corner
 public void Step(bool skin=true){cloth.Hold(stand);cloth.Step();if(!skin)return;
  foreach(var h in halves){var d=h.limb.localRotation;if(d.w<0)d=new Quaternion(-d.x,-d.y,-d.z,-d.w);float a=2*Mathf.Atan2(d.x*h.axis.x+d.y*h.axis.y+d.z*h.axis.z,d.w)*Mathf.Rad2Deg;var bend=d*Quaternion.AngleAxis(-a,h.axis);if(h.child){h.bone.localRotation=Quaternion.AngleAxis(-a*(1-h.twist),h.axis);continue;}h.bone.localRotation=Quaternion.Slerp(Quaternion.identity,bend,h.swing)*Quaternion.AngleAxis(a*h.twist,h.axis);h.bone.localScale=Vector3.one*Mathf.Lerp(1,h.limb.localScale.x,.5f);}
  int B=all.Count;var x=new Vector3[B];var y=new Vector3[B];var z=new Vector3[B];var o=new Vector3[B];for(int i=0;i<B;i++){var t=all[i].t;var q=t.rotation;float s=t.lossyScale.x;x[i]=q*Vector3.right*s;y[i]=q*Vector3.up*s;z[i]=q*Vector3.forward*s;var m=all[i].rest;o[i]=t.position-x[i]*m.x-y[i]*m.y-z[i]*m.z;}
  for(int i=0;i<pts.Length;i++){Vector3 p=pts[i],r=default;for(int k=0;k<4;k++){float w=ww[i*4+k];if(w<=0)continue;int b=wi[i*4+k];r+=(o[b]+x[b]*p.x+y[b]*p.y+z[b]*p.z)*w;}now[i]=r;}}
 /// looks along 'ahead' at 'middle'; high: metres from the lower edge to the upper one
 public byte[] Picture(Vector3 middle,Vector3 ahead,float high,int W,int H,float ground){
  ahead=ahead.normalized;var right=Vector3.Cross(Vector3.up,ahead).normalized;var up=Vector3.Cross(ahead,right);float k=H/high;var pic=new byte[W*H*3];var deep=new float[W*H];
  for(int j=0;j<H;j++)for(int i=0;i<W;i++){var p=middle+right*((i+.5f-W/2f)/k)+up*((H/2f-j-.5f)/k);int n=j*W+i;deep[n]=1e9f;byte a=236;if(ahead.y<-.02f){float t=(ground-p.y)/ahead.y;var g=p+ahead*t;deep[n]=t+.004f;a=((int)Mathf.Floor(g.x*2)+(int)Mathf.Floor(g.z*2)&1)==0?(byte)206:(byte)190;}pic[n*3]=a;pic[n*3+1]=a;pic[n*3+2]=(byte)(a+8);}
  var lamp=(-ahead+up*.9f-right*.5f).normalized;var sx=new float[now.Length];var sy=new float[now.Length];var sz=new float[now.Length];for(int i=0;i<now.Length;i++){var d=now[i]-middle;sx[i]=Vector3.Dot(d,right)*k+W/2f;sy[i]=H/2f-Vector3.Dot(d,up)*k;sz[i]=Vector3.Dot(d,ahead);}
  for(int t=0;t<tris.Length;t+=3){int a=tris[t],b=tris[t+1],c=tris[t+2];float ax=sx[a],ay=sy[a],bx=sx[b],by=sy[b],cx=sx[c],cy=sy[c];float area=(bx-ax)*(cy-ay)-(by-ay)*(cx-ax);if(Mathf.Abs(area)<1e-6f)continue;
   int x0=Mathf.Max(0,(int)Mathf.Floor(Mathf.Min(ax,Mathf.Min(bx,cx)))),x1=Mathf.Min(W-1,(int)MathF.Ceiling(Mathf.Max(ax,Mathf.Max(bx,cx)))),y0=Mathf.Max(0,(int)Mathf.Floor(Mathf.Min(ay,Mathf.Min(by,cy)))),y1=Mathf.Min(H-1,(int)MathF.Ceiling(Mathf.Max(ay,Mathf.Max(by,cy))));if(x0>x1||y0>y1)continue;
   var n=Vector3.Cross(now[b]-now[a],now[c]-now[a]).normalized;if(Vector3.Dot(n,ahead)>0)n=-n;float light=.62f+.45f*Mathf.Clamp01(Vector3.Dot(n,lamp));byte R=(byte)Mathf.Min(255,tint[t]*light),G=(byte)Mathf.Min(255,tint[t+1]*light),L=(byte)Mathf.Min(255,tint[t+2]*light);
   for(int j=y0;j<=y1;j++)for(int i=x0;i<=x1;i++){float px=i+.5f,py=j+.5f,u=((bx-px)*(cy-py)-(by-py)*(cx-px))/area,v=((cx-px)*(ay-py)-(cy-py)*(ax-px))/area,w=1-u-v;if(u<0||v<0||w<0)continue;float d=u*sz[a]+v*sz[b]+w*sz[c];int q=j*W+i;if(d>=deep[q])continue;deep[q]=d;pic[q*3]=R;pic[q*3+1]=G;pic[q*3+2]=L;}}
  return pic;}
}
public partial class RealCloth{
 public void Begin(Animator b,List<Transform> bits){body=b;Sew(b,bits.GroupBy(t=>t.name.Split('_')[1]).ToArray());var root=b.transform;before=root.localToWorldMatrix;fwd=root.forward;}
 public void Hold(Cloth c){if(!c)return;Held=c.Held;Palm=c.Palm;HeldLeft=c.HeldLeft;c.Fold=Fold;}
}
public static partial class Sim{
 static readonly Dictionary<string,Action<Hero,Fighter>> Hurt_=new(){["thrown up"]=(h,_)=>h.React(Fighter.Reaction.Launch,Vector3.zero),["knocked down"]=(h,_)=>h.React(Fighter.Reaction.Slam,Vector3.zero),["thrown away"]=(h,f)=>h.React(Fighter.Reaction.Throw,(h.transform.position-f.transform.position).normalized),["turned round"]=(h,f)=>h.Await(f.transform.position+(f.transform.position-h.transform.position))};
 /// A fight with the healer alone before a dummy, she stands and waits. eye: to be called before every picture.
 static (Hero star,Fighter dummy,Action eye) Alone_(string way){Playground.Enter(Job.Healer);Start(7,false);Ready();
  void Eye(){var h=Hero.Team[0];Camera.main.transform.position=h.transform.position+Vector3.up*.38f+Quaternion.Euler(44,0,0)*Vector3.back*12;Camera.main.transform.rotation=Quaternion.Euler(44,0,0);var c=h.GetComponent<Cloth>();if(c&&c.Fold==Vector3.zero)c.Fold=h.GetComponent<Animator>().GetBoneTransform(HumanBodyBones.Hips).position+h.transform.forward*.15f-Vector3.up*.2f;}
  for(int i=0;i<60;i++){Eye();World.Frame(1/60f);}var star=Hero.Team[0];Fighter dummy=null;foreach(var f in Fighter.All)if(f is Foe{Alive:true})dummy=f;star.Await(dummy.transform.position+new Vector3(way=="right"?-2.6f:2.6f,0,0));for(int i=0;i<75;i++){Eye();World.Frame(1/60f);}return (star,dummy,Eye);}
 static void Draw_(string[] a){Component.Dressed=true;string Opt(string k,string d)=>a.FirstOrDefault(x=>x.StartsWith(k+"="))?[(k.Length+1)..]??d;int every=int.Parse(Opt("every","4")),most=int.Parse(Opt("most","240")),from=int.Parse(Opt("from","0")),W=int.Parse(Opt("wide","300")),H=int.Parse(Opt("high","300"));var see=Opt("see","game,side").Split(',');string way=Opt("way","right");
  foreach(var name in a[3].Split(',')){var (star,dummy,eye)=Alone_(way);var act=Playground.Actions(Job.Healer).Find(x=>x.name==name);bool own=Hurt_.ContainsKey(name);if(!own&&(act==null||!act.can())){Console.WriteLine($"{name}: not possible now");continue;}
   var doll=new Doll(a[1],star.GetComponent<Animator>());for(int i=0;i<20;i++){eye();World.Frame(1/60f);doll.Step();}if(own)Hurt_[name](star,dummy);else act.run();
   using var f=new BinaryWriter(File.Create(Path.Combine(a[2],name.Replace(' ','-')+"-"+way+".raw")));f.Write(W);f.Write(H);f.Write(see.Length);int n=0;
   for(int i=0;i<most&&(i<(own?150:20)||!own&&Playground.Busy);i++){eye();World.Frame(1/60f);Texts.Step(1/60f);doll.Step();if(i<from||(i-from)%every!=0)continue;n++;f.Write(i);var at=star.transform.position;float low=0;
    foreach(var s in see){var (mid,look,high)=s switch{"game"=>(at+Vector3.up*.75f,Quaternion.Euler(44,0,0)*Vector3.forward,2.5f),"side"=>(new Vector3(at.x,.8f,at.z),Quaternion.Euler(8,0,0)*Vector3.forward,2.4f),"front"=>(new Vector3(at.x,.8f,at.z),Quaternion.Euler(8,way=="right"?-90:90,0)*Vector3.forward,2.4f),_=>(new Vector3(at.x,.8f,at.z),Quaternion.Euler(8,180,0)*Vector3.forward,2.4f)};f.Write(doll.Picture(mid,look,high,W,H,low));}}
   Console.WriteLine($"{name}, {way}: {n} pictures");}}
}
