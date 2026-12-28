using System;using System.Collections.Generic;using System.Linq;using UnityEngine;
// straight <first seed> <seeds> <team> [seconds]: owner, 29 December 2026: "from the front and fro the back then stand straight don't till left or right". Real fights; for every body the lean to the side of the line from the hips to the head, of the chest and of the head,
// seen from the front of its hips and from the front of its way, the larger one counts; whether hips and shoulders are level; and, while it faces the camera or turns its back to it, the lean of that line in the picture of the game.
// Not judged: blows, blocks, evades, dashes (faster than 5 m/s), hits, falls, and the first .5 s after them.
public static partial class Sim{
 static void Straight_(string[] a){int bad=0;Component.Dressed=Celeste.OwnBody;var evading=typeof(Fighter).GetProperty("Evading",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance);var jolt=typeof(Fighter).GetField("jolt",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance);bool loud=a.Length>5;float len=a.Length>4?float.Parse(a[4]):60;var all=new SortedDictionary<string,List<float[]>>();
  for(int s=int.Parse(a[1]);s<int.Parse(a[1])+int.Parse(a[2]);s++){Start(s+1,a[3]!="lin");Ready();var calm=new Dictionary<Fighter,float>();var was=new Dictionary<Fighter,Vector3>();
   for(int i=0;i<len*60&&!Hero.Beaten;i++){World.Frame(1/60f);foreach(var h in Hero.Team)h.Heal(9);
    foreach(var f in Fighter.All.ToArray()){var at=f.transform.position;was.TryGetValue(f,out var o);was[f]=at;float v=(at-o).magnitude*60;string show=f.Showing;var hero=f as Hero;
     bool still=f.Alive&&v<5&&evading.GetValue(f)==null&&((Vector3)jolt.GetValue(f)).magnitude<.5f&&!f.Striking&&!f.Stunned&&!f.Dizzy&&!f.Lying&&(show is "idle" or "run" or "walk" or "win")&&(hero==null||!hero.Evades&&!hero.Guarding&&!hero.Casting);calm[f]=still?(calm.TryGetValue(f,out var c)?c:0)+1/60f:0;if(calm[f]<.5f||f.Frame==null)continue;
     var b=f.GetComponent<Animator>();Vector3 At(HumanBodyBones j)=>b.GetBoneTransform(j).position;Vector3 hips=(At(HumanBodyBones.LeftUpperLeg)+At(HumanBodyBones.RightUpperLeg))/2,head=At(HumanBodyBones.Head),line=head-hips;
     Vector3 across=At(HumanBodyBones.RightUpperLeg)-At(HumanBodyBones.LeftUpperLeg);float level=Mathf.Atan2(across.y,new Vector2(across.x,across.z).magnitude)*Mathf.Rad2Deg;var own=new Vector3(across.x,0,across.z).normalized;var way=f.transform.right;
     float Side(Vector3 l,Vector3 r)=>Mathf.Atan2(Vector3.Dot(l,r),l.y)*Mathf.Rad2Deg;Vector3 Up(HumanBodyBones j){var t=f.Frame.Tilt(j);return f.transform.forward*Mathf.Tan(t.x*Mathf.Deg2Rad)+Vector3.up+way*Mathf.Tan(t.y*Mathf.Deg2Rad);}
     float Worse(Vector3 l){float p=Side(l,own),q=Side(l,way);return v>.3f?q:Mathf.Abs(p)>Mathf.Abs(q)?p:q;}
     var cam=Quaternion.Euler(44,0,0);float turned=Mathf.Abs(f.transform.forward.z);float seen=turned>.94f?Mathf.Atan2(Vector3.Dot(line,cam*Vector3.right),Vector3.Dot(line,cam*Vector3.up))*Mathf.Rad2Deg:0;
     string who=hero!=null?hero.job.ToString():"enemy "+((f as Foe)?.kind is {Length:>0} k?k:"usual"),state=show=="win"?"win":f.Runs?"moves":v>.3f?"steps":"stands";
     string key=who+", "+state;if(!all.TryGetValue(key,out var l))all[key]=l=new();var sh=Up(HumanBodyBones.UpperChest);l.Add(new[]{Worse(line),Worse(sh),Worse(Up(HumanBodyBones.Head)),v>.3f?f.Frame.Tilt(HumanBodyBones.Hips).y:level,seen,Side(line,own)});}}}
  foreach(var (key,l) in all){float limit=key.EndsWith("stands")?3:8;if(l.Count<30)continue;string Say(int k,string name){var v=l.Select(x=>Mathf.Abs(x[k])).OrderBy(x=>x).ToArray();float mid=v[v.Length/2],most=v[(int)(v.Length*.98f)];bool ok=most<=limit;if(!ok)bad++;return ok&&!loud?"":$", {name} {mid:0.0} / {most:0.0}{(ok?"":" WRONG")}";}
   Console.WriteLine($"{key}: {l.Count} pictures, usual / most (98 %), degrees, limit {limit}{Say(0,"line")}{Say(1,"chest")}{Say(2,"head")}{Say(3,"hips level")}{Say(4,"in the picture")}");}
  Console.WriteLine(bad==0?"straight: ok":$"straight: {bad} WRONG");}
}
