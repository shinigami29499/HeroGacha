using System;using System.Collections.Generic;using System.Linq;using UnityEngine;
// robe <model.bin> [button,...]: robe and sleeves of the healer with the real rules of HealerCloth.cs on her own bones (mesh.py), every button, both sides, every picture.
// Measured: how much higher than in her standing cut the hem hangs under her hips (only while she stands and leans less than 26 degrees), how fast it goes against her, how much too far the wide end of a sleeve stands off a raised forearm that is held still (the steeper the arm, the closer: 4 cm on one that points straight up, 11 on one half raised), how far under a level forearm its lower strips hang.
public partial class RealCloth{
 public IEnumerable<(string name,Transform anchor,Vector3[,] now,Vector3[,] rest,bool left)> Panels(){foreach(var s in hers)yield return (s.sleeve?"sleeve":s.cape?"cape":s.front?"front":"back",s.anchor,s.now,s.rest,s.left);}
}
public static partial class Sim{
 static void Robe_(string[] a){Component.Dressed=true;var only=a.Length>2?a[2].Split(','):null;int bad=0;
  foreach(var name in Playground.Actions(Job.Healer).Select(x=>x.name).Distinct().Concat(Hurt_.Keys).ToArray())foreach(var way in new[]{"right","left"}){if(only!=null&&!only.Contains(name))continue;
   var (star,dummy,eye)=Alone_(way);var act=Playground.Actions(Job.Healer).Find(x=>x.name==name);bool own=Hurt_.ContainsKey(name);if(!own&&(act==null||!act.can()))continue;
   var b=star.GetComponent<Animator>();var doll=new Doll(a[1],b);Transform B(HumanBodyBones k)=>b.GetBoneTransform(k);for(int i=0;i<30;i++){eye();World.Frame(1/60f);doll.Step(false);}
   var home=new Dictionary<string,float>();float hips=B(HumanBodyBones.Hips).position.y,tall=hips-star.transform.position.y;foreach(var p in doll.cloth.Panels())if(p.name is "front" or "back")for(int c=0;c<p.now.GetLength(0);c++)home[p.name+c]=p.now[c,p.now.GetLength(1)-1].y-hips;
   if(own)Hurt_[name](star,dummy);else act.run();float up=0,fast=0,cup=-.05f,level=1;int when=0,n=0,high=0,cups=0;var last=new Dictionary<string,Vector3>();var held=new int[2];float S=B(HumanBodyBones.LeftHand).lossyScale.x/1.02f;
   for(int i=0;i<420&&(i<(own?150:6)||!own&&Playground.Busy);i++){eye();World.Frame(1/60f);Texts.Step(1/60f);doll.Step(false);n++;var h=B(HumanBodyBones.Hips);bool stands=(B(HumanBodyBones.Neck).position-h.position).normalized.y>.9f&&star.transform.position.y<.05f&&h.position.y-star.transform.position.y>tall*.88f;
    float most=0;foreach(var p in doll.cloth.Panels()){int C=p.now.GetLength(0),R=p.now.GetLength(1);
     if(p.name is "front" or "back")for(int c=0;c<C;c++){var x=p.now[c,R-1];if(stands)most=Mathf.Max(most,x.y-h.position.y-home[p.name+c]);var q=x-star.transform.position;if(last.TryGetValue(p.name+c,out var o))fast=Mathf.Max(fast,(q-o).magnitude*60);last[p.name+c]=q;}
     if(p.name=="sleeve"){int k=p.left?0:1;Vector3 e=B(k==0?HumanBodyBones.LeftLowerArm:HumanBodyBones.RightLowerArm).position,w=B(k==0?HumanBodyBones.LeftHand:HumanBodyBones.RightHand).position,A=(w-e).normalized;float off=0,low=0;for(int c=0;c<C;c++){var d=p.now[c,1]-e;d-=A*Vector3.Dot(d,A);off=Mathf.Max(off,d.magnitude);low=Mathf.Max(low,-d.y);}
      var at=w-star.transform.position;string key=p.left?"L":"R";bool calm=A.y>.6f&&stands&&last.TryGetValue(key,out var o)&&(at-o).magnitude*60<.8f;last[key]=at;held[k]=calm?held[k]+1:0;if(held[k]>6){cups++;cup=Mathf.Max(cup,off-.04f-.09f*Mathf.Sqrt(1-A.y*A.y));}if(Mathf.Abs(A.y)<.35f)level=Mathf.Min(level,low);}}
    if(most>.25f)high++;if(most>up){up=most;when=i;}}
   bool ok=up<.30f&&cup<.025f;if(!ok)bad++;
   Console.WriteLine($"{name}, {way}: {n} pictures; hem at most {up*100:0} cm higher (picture {when}, {high} over 25), fastest {fast:0.0} m/s; sleeve on a raised arm {cup*100:0.0} cm too wide ({cups}), under a level one at least {(level<1?level*100:0):0.0} cm {(ok?"ok":"WRONG")}");}
  Console.WriteLine(bad==0?"robe: ok":$"robe: {bad} WRONG");}
}
