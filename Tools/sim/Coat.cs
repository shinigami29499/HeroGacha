using System;using System.Collections.Generic;using System.Linq;using UnityEngine;
// coat <model.bin> [who=lin|lielle|isveig|severine|nashira] [button,...]: a coat and a cloak from Cloth.cs (PlainCloth) on another hero's moves, both ways. Measured on the points of the cloth: how deep they get into a leg, an arm or the trunk, how far the front edges come together against how they are cut, how fast the hem goes.
public partial class PlainCloth{
 public IEnumerable<(string name,bool open,int chains,int rows,Vector3[] now,Vector3[] aim,Transform anchor)> Sheets(){foreach(var s in sheets)yield return (s.bone[0].name.Split('_')[1],s.open,s.chains,s.rows,s.shown??s.now,s.aim,s.anchor);}
 /// the deepest point in a limb of the body, metres, with the thickness of the body itself (no spare room)
 public IEnumerable<(string part,float deep)> Deep(int k){var s=sheets[k];for(int n=0;n<s.limbs.Length;n++){var l=s.limbs[n];float most=-1;for(int i=0;i<s.now.Length;i++)if(i%s.rows>0)most=Mathf.Max(most,Under(s.now[i],l.a.position,l.b.position,n<4?.105f:n==4?.10f:.05f));yield return (n<4?"leg":n==4?"trunk":"arm",most);}}          // legs, trunk, arms: the order in Cloth.Start
 /// how much longer than cut a piece gets, in parts
 public float Longer(int k){var s=sheets[k];float m=0;for(int i=0;i<s.now.Length;i++)if(i%s.rows>0)m=Mathf.Max(m,(s.now[i]-s.now[i-1]).magnitude/s.down[i]-1);return m;}
 static float Under(Vector3 p,Vector3 a,Vector3 b,float r){var w=b-a;float t=Mathf.Clamp01(Vector3.Dot(p-a,w)/w.sqrMagnitude);return r-(p-a-w*t).magnitude;}
}
public static partial class Sim{
 static void Coat_(string[] a){Component.Dressed=true;var who=a.Contains("who=lielle")?Job.Assassin:a.Contains("who=isveig")?Job.Frost:a.Contains("who=severine")?Job.Knight:a.Contains("who=nashira")?Job.Mage:Job.Warrior;var only=a.Skip(2).FirstOrDefault(x=>!x.Contains('='))?.Split(',')??new[]{"Idle","Attack 1","Attack 2","thrown up","knocked down","steps"};int bad=0;
  foreach(var name in only)foreach(var way in new[]{"right","left"}){var (star,dummy,eye)=Alone_(way,who);var doll=new Doll(a[1],star.GetComponent<Animator>());for(int i=0;i<30;i++){eye();World.Frame(1/60f);doll.Step(false);}
   var act=Playground.Actions(who).Find(x=>x.name==name);bool own=Hurt_.ContainsKey(name);if(name=="steps")star.StartCoroutine(Steps_(star));else if(own)Hurt_[name](star,dummy);else if(act==null||!act.can()){Console.WriteLine($"{name}: not possible now");continue;}else act.run();
   var set=doll.dress.Sheets().ToArray();var worst=new Dictionary<string,float>();var fast=new float[set.Length];var shut=new float[set.Length];var more=new float[set.Length];for(int k=0;k<set.Length;k++)shut[k]=9;var was=set.Select(s=>s.now.Select(p=>star.transform.InverseTransformPoint(p)).ToArray()).ToArray();int n=0;
   for(int i=0;i<150;i++){eye();World.Frame(1/60f);Texts.Step(1/60f);doll.Step(false);n++;for(int k=0;k<set.Length;k++){var s=set[k];foreach(var (part,deep) in doll.dress.Deep(k)){var key=s.name+" in "+part;worst[key]=Mathf.Max(worst.GetValueOrDefault(key),deep);}
     more[k]=Mathf.Max(more[k],doll.dress.Longer(k));int last=s.now.Length-1;shut[k]=Mathf.Min(shut[k],(s.now[last]-s.now[s.rows-1]).magnitude/(s.aim[last]-s.aim[s.rows-1]).magnitude);for(int j=0;j<s.now.Length;j++){var p=star.transform.InverseTransformPoint(s.now[j]);if(i>2)fast[k]=Mathf.Max(fast[k],(p-was[k][j]).magnitude*60);was[k][j]=p;}}}
   bool ok=worst.Values.All(v=>v<.02f);if(!ok)bad++;Console.WriteLine($"{name}, {way}: "+string.Join(", ",worst.Select(w=>$"{w.Key} {w.Value*100:0.0} cm"))+"; "+string.Join(", ",set.Select((s,k)=>$"{s.name} {(s.open?"open":"closed")}, front edges at least {shut[k]*100:0} % of the cut apart, fastest {fast[k]:0.0} m/s, longer {more[k]*100:0} %"))+(ok?" ok":" WRONG"));}
  Console.WriteLine(bad==0?"coat: ok":$"coat: {bad} WRONG");}
}
