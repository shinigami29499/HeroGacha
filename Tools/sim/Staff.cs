using System;using System.Collections.Generic;using System.Linq;using UnityEngine;
// staff [loud] [button,...]: Celestia with her real body code (HealerBody.cs), every button of hers, facing right and left, every picture: standing, thrown, falling, lying, getting up.
// Measured on the bones as they are drawn after everything else: how far the shaft is from the palm that holds it, how far the four fingers of that hand reach round it (the finger that does it least) and how far their furthest joint is from it,
// the same of the second hand while both hold it, how deep an end of the staff is in the floor, how near the shaft comes to the middle of her trunk while she lies.
// How far the staff goes from one picture to the next, against her place: over 10 m/s it leaps. How deep the shaft is in her trunk, head or legs, how much too near her face it stands for the one who looks: while it goes from hand to hand (.26 s) it passes there, .25 s at most.
public static partial class Sim{
 static string V_(Vector3 v)=>$"{v.x*100:0},{v.y*100:0},{v.z*100:0}";
 const float Fist_=140,Near_=.055f;          // degrees; metres from the middle of the shaft to the furthest finger joint of a closed hand
 // staff real <from> <to>: whole fights of a mixed team, every picture with both her hands on the staff: how far the second one is off the shaft, and what she did where it was over 2 cm.
 static void Grips_(string[] a){
  Component.Dressed=true;int n=0,loose=0;float worst=0;var what=new Dictionary<string,(int n,float d)>();
  for(int s=int.Parse(a[2]);s<int.Parse(a[3]);s++){Start(s+1,true);for(int i=0;i<60*60&&!Hero.Beaten;i++){World.Frame(1/60f);Texts.Step(1/60f);foreach(var h in Hero.Team)if(h.Hers is {Both:true} b){n++;float g=b.Gap;worst=Mathf.Max(worst,g);if(g<=.02f)continue;loose++;var k=$"{h.Showing}, lies {b.Lies:0.0}, stunned {h.Stunned}, alive {h.Alive}";what.TryGetValue(k,out var o);what[k]=(o.n+1,Mathf.Max(o.d,g));}}}
  foreach(var k in what.OrderByDescending(x=>x.Value.n).Take(14))Console.WriteLine($"  {k.Value.n} pictures, at most {k.Value.d*100:0.0} cm: {k.Key}");
  Console.WriteLine($"staff in real fights: {n} pictures with both hands, second hand at most {worst*100:0.0} cm off, over 2 cm in {loose} {(n>0&&worst<.03f&&loose*50<=n?"ok":"WRONG")}");
 }
 static void Staff_(string[] a){
  if(a.Length>3&&a[1]=="real"){Grips_(a);return;}
  Component.Dressed=true;bool loud=a.Contains("loud");var only=a.Length>1&&a[^1]!="loud"?a[^1].Split(','):null;int bad=0,lain=0,flown=0;
  foreach(var name in Playground.Actions(Job.Healer).Select(x=>x.name).Distinct().Concat(Hurt_.Keys).ToArray())foreach(var way in new[]{"right","left"}){
   if(only!=null&&!only.Contains(name))continue;
   Playground.Enter(Job.Healer);Start(7,false);Ready();
   void Eye(){var h=Hero.Team[0];Camera.main.transform.position=h.transform.position+Vector3.up*.38f+Quaternion.Euler(44,0,0)*Vector3.back*12;Camera.main.transform.rotation=Quaternion.Euler(44,0,0);var c=h.GetComponent<Cloth>();if(c)c.Fold=h.GetComponent<Animator>().GetBoneTransform(HumanBodyBones.Hips).position+h.transform.forward*.15f-Vector3.up*.2f;}
   for(int i=0;i<60;i++){Eye();World.Frame(1/60f);}
   var star=Hero.Team[0];Fighter dummy=null;foreach(var f in Fighter.All)if(f is Foe{Alive:true})dummy=f;
   star.Await(dummy.transform.position+new Vector3(way=="right"?-2.6f:2.6f,0,0));for(int i=0;i<75;i++){Eye();World.Frame(1/60f);}
   var act=Playground.Actions(Job.Healer).Find(x=>x.name==name);bool own=Hurt_.ContainsKey(name);if(!own&&(act==null||!act.can())){Console.WriteLine($"{name}, {way}: not possible now, not judged");continue;}
   if(star.Hers==null){Console.WriteLine("no body WRONG");return;}
   var b=star.GetComponent<Animator>();Transform B(HumanBodyBones k)=>b.GetBoneTransform(k);var staff=B(HumanBodyBones.LeftHand).kids.First(k=>k.name=="Staff");
   float held=0,both=0,round=360,far=0,round2=360,far2=0,deep=0,body=9,jump=0,cut=0,brush=0;int cutAt=0,faced=0,run=0;int n=0,lies=0,air=0,two=0;Vector3? was=null;if(own)Hurt_[name](star,dummy);else act.run();int long_=own?180:6;string when="";
   for(int i=0;i<420&&(i<long_||!own&&Playground.Busy);i++){
    Eye();World.Frame(1/60f);Texts.Step(1/60f);var h=star.Hers;if(i<3)continue;n++;int first=h.Holder;
    held=Mathf.Max(held,h.Grasp);float r=h.Round(first,out var q);round=Mathf.Min(round,r);far=Mathf.Max(far,q);
    if(h.Both){two++;both=Mathf.Max(both,h.Gap);float r2=h.Round(1-first,out var q2);round2=Mathf.Min(round2,r2);far2=Mathf.Max(far2,q2);}
    if(h.Pierced>cut){cut=h.Pierced;cutAt=i;}brush=Mathf.Max(brush,h.Brush);run=h.Brush>.05f&&star.Glides?run+1:0;faced=Mathf.Max(faced,run);
    var along=staff.rotation*Vector3.forward;float S=B(HumanBodyBones.LeftHand).lossyScale.x/1.02f;Vector3 foot=staff.position-along*.80f*S,top=staff.position+along*.54f*S;deep=Mathf.Max(deep,star.transform.position.y-Mathf.Min(foot.y,top.y));
    if(star.transform.position.y>.3f||B(HumanBodyBones.Hips).position.y>.9f)air++;
    if(h.Lies>.99f){lies++;Vector3 p=B(HumanBodyBones.Hips).position,w=B(HumanBodyBones.Neck).position-p;for(int k=0;k<=20;k++){var x=foot+(top-foot)*(k/20f);float t=Mathf.Clamp01(Vector3.Dot(x-p,w)/w.sqrMagnitude);body=Mathf.Min(body,(x-p-w*t).magnitude);}}
    var at=staff.position-star.transform.position;if(was is {} o&&(at-o).magnitude>jump){jump=(at-o).magnitude;when=$" (picture {i})";}was=at;
    if(loud&&(i%6==0||only!=null||h.Both))Console.WriteLine($"  {name}, {way} {i}: palm {h.Grasp*100:0.0} cm, fingers {r:0} degrees round, furthest {q*100:0.0} cm, second hand {(h.Both?$"{h.Gap*100:0.0} cm":"free")}, lies {h.Lies:0.00}, foot of the staff {foot.y*100:0} cm, head {top.y*100:0} cm, {(star.Glides?"own":"common")}, staff {at.x*100:0},{at.y*100:0},{at.z*100:0} hand {h.Holder} east {star.Right}, shows {star.Showing}, stunned {star.Stunned}, in her body {h.Pierced*100:0.0}, near her face {h.Brush*100:0.0}, elbow {V_(B(HumanBodyBones.LeftLowerArm).position-B(HumanBodyBones.LeftUpperArm).position)} wrist {V_(B(HumanBodyBones.LeftHand).position-B(HumanBodyBones.LeftUpperArm).position)}");}
   lain+=lies;flown+=air;bool ok=n>0&&held<.02f&&round>=Fist_&&far<Near_&&(two==0||both<.02f&&round2>=Fist_&&far2<Near_)&&deep<.03f&&(lies==0||body>.09f)&&jump*60<10&&cut<.05f&&faced<=15;if(!ok)bad++;
   Console.WriteLine($"{name}, {way}: {n} pictures, {lies} lying; palm off the shaft {held*100:0.0} cm, fingers {round:0} degrees round it, furthest {far*100:0.0} cm; second hand in {two}{(two>0?$": {both*100:0.0} cm, {round2:0} degrees, {far2*100:0.0} cm":"")}; into the floor {Mathf.Max(0,deep)*100:0.0} cm; {(lies>0?$"lying {body*100:0} cm from her spine; ":"")}in her body {cut*100:0.0} cm (picture {cutAt}); too near her face {brush*100:0.0} cm ({faced} pictures in a row over 5 on her feet); fastest {jump*60:0.0} m/s{when} {(ok?"ok":"WRONG")}");}
  if(only==null&&lain==0){Console.WriteLine("staff: she never lay in this run, falls not judged WRONG");bad++;}
  Console.WriteLine(bad==0?"staff: always in her closed hand ok":$"staff: {bad} WRONG");}
}
