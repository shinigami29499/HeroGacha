using System;using System.Linq;using UnityEngine;
// strikes: what reaches the enemy when a blow counts. For every hero with a blade and every button of the playground: metres between the two at the hit, and how far ahead of her (towards the enemy) each fist and the point of each weapon are.
public static partial class Sim{
 static void Strikes_(string[] a){Component.Dressed=true;
  // strikes fight: in whole fights, how far apart the two are and how far ahead the fists are at every basic blow of a hero with a blade
  if(a.Contains("fight")){foreach(var job in new[]{Job.Assassin,Job.Knight,Job.Supporter}){var seen=new System.Collections.Generic.List<(float apart,float fist)>();for(int s=1;s<=6;s++){Team_(Job.Warrior,job,Job.Healer);Start(s,true);Ready();Fighter.Landed=(f,b,k)=>{if(b is Hero h&&(h.Frame.Blade!=null||h.Frame.Spirit!=null)&&k.basic){var to=f.transform.position-h.transform.position;to.y=0;var n=to.normalized;var an=h.GetComponent<Animator>();float At(HumanBodyBones x)=>Vector3.Dot(an.GetBoneTransform(x).position-h.transform.position,n);seen.Add((to.magnitude,Mathf.Max(At(HumanBodyBones.LeftHand),At(HumanBodyBones.RightHand))));}};for(int i=0;i<60*90;i++)World.Frame(1/60f);Fighter.Landed=null;}
    var d=seen.Select(x=>x.apart).OrderBy(x=>x).ToList();var fi=seen.Select(x=>x.apart-x.fist).OrderBy(x=>x).ToList();if(d.Count==0){Console.WriteLine($"{job}: no blows");continue;}Console.WriteLine($"{job}: {d.Count} basic blows, apart {d[d.Count/10]:0.00} / {d[d.Count/2]:0.00} / {d[d.Count*9/10]:0.00} (tenth, middle, nine tenths), fist to the enemy's middle {fi[fi.Count/10]:0.00} / {fi[fi.Count/2]:0.00} / {fi[fi.Count*9/10]:0.00}");}return;}

  foreach(var (who,job) in new[]{("lielle",Job.Assassin),("amarante",Job.Knight),("eva",Job.Supporter),("mor",Job.Supporter),("spear",Job.Supporter)})foreach(var way in new[]{"right","left"}){
   foreach(var name in Playground.Actions(job).Where(x=>x.group!=Playground.Group.Dummies).Select(x=>x.name).Concat(new[]{"attack","one","great one","great two","bashes"}).Distinct()){
    var (star,dummy,eye)=Alone_(way,job);var h=star;bool sister=who is "eva" or "mor" or "spear";if(sister){h=Sister_(star,dummy,way,who=="mor");if(who=="spear"&&!Becomes_(h,Form.Spear,eye))continue;}
    var act=Playground.Actions(job).Find(x=>x.name==name);bool own=sister&&(Sisters_.ContainsKey(name)||Angels_.ContainsKey(name));if(!own&&(sister||act==null||!act.can()))continue;
    var body=h.GetComponent<Animator>();int said=0;bool landed=false;Fighter.Landed=(f,b,k)=>{if(b==h)landed=true;};
    if(own)(Angels_.TryGetValue(name,out var d)&&who=="spear"?d:Sisters_.TryGetValue(name,out var e)?e:Angels_[name])(h,dummy);else act.run();
    for(int i=0;i<400&&said<4&&(i<200||Playground.Busy);i++){eye();World.Frame(1/60f);if(!landed)continue;landed=false;said++;
     var to=dummy.transform.position-h.transform.position;to.y=0;var n=to.normalized;float Ahead(Vector3 p)=>Vector3.Dot(p-h.transform.position,n);var l=body.GetBoneTransform(HumanBodyBones.LeftHand).position;var r=body.GetBoneTransform(HumanBodyBones.RightHand).position;
     var tip="";if(h.Frame.Blade!=null)tip=$"point {Ahead(h.Frame.Blade.Point):0.00}";if(h.Frame.Spirit!=null){var w=h.Frame.Spirit;tip=$"point {Ahead(w.Point):0.00}{(w.Twin?$" / {Ahead(w.Grip2+w.Way2*w.Ahead):0.00}":"")}";}
     Console.WriteLine($"{who} {way} {name} {i}: apart {to.magnitude:0.00}, fists {Ahead(l):0.00} / {Ahead(r):0.00}, {tip}, feet {Ahead(body.GetBoneTransform(HumanBodyBones.LeftFoot).position):0.00} / {Ahead(body.GetBoneTransform(HumanBodyBones.RightFoot).position):0.00}");}
    Fighter.Landed=null;}}}
}
