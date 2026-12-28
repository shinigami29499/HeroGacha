using UnityEngine;using System;using System.Collections.Generic;using System.Linq;using System.Reflection;
// held <fights> <seconds> <lin|mixed>: what the feet of somebody do right after a light blow by hand, and why. Counted: light blows on somebody who was free to walk (no own blow, on its feet, not firm, no giant);
// how far the body goes in the next 0.2 s, whether a step begins within 0.3 s (a foot is lifted, or a run begins), and what moved the body then: a neighbour, or its own way.
public static partial class Sim{
 class Watch_{public Fighter f,by;public float t,apart,own,path,first=9;public bool held;public int frame;public Vector3 at;public bool step,moving,ran;public bool[] up;public Fighter foe;public string what;}
 static readonly FieldInfo FeetOf=typeof(Fighter).GetField("footwork",BindingFlags.NonPublic|BindingFlags.Instance);
 static bool[] Lifted(Fighter f){var w=FeetOf.GetValue(f);var feet=(Array)w.GetType().GetField("feet",BindingFlags.NonPublic|BindingFlags.Instance).GetValue(w);return new[]{(bool)feet.GetValue(0).GetType().GetField("up").GetValue(feet.GetValue(0)),(bool)feet.GetValue(1).GetType().GetField("up").GetValue(feet.GetValue(1))};}
 static bool OwnWay(Fighter f)=>typeof(Fighter).GetProperty("OwnWay",BindingFlags.NonPublic|BindingFlags.Instance) is { } p&&(bool)p.GetValue(f);
 static bool Is(Fighter f)=>typeof(Fighter).GetProperty("Planted") is { } p&&(bool)p.GetValue(f);
 static void HeldM(string[] a){int n=int.Parse(a[1]);float limit=float.Parse(a[2]);int hits=0,moved=0,steps=0,stood=0,stoodSteps=0;var why=new SortedDictionary<string,int>();double path=0;int[] in_=new int[2],far=new int[2],early=new int[2];double[] went=new double[2];int[] seen=new int[2],inside=new int[2],deep=new int[2];
  for(int s=1;s<=n;s++){Start(s,a[3]!="lin");Ready();var open=new List<Watch_>();Fighter by=null;
   Fighter.Landed=(of,b,x)=>by=b;
   Fighter.Met=(of,what,striking,x)=>{if(what!=Fighter.Impact.Flinch||x.shot||x.art!=Fighter.Art.None||x.name==null||by==of||striking||of.Busy_||of.Lying||of.Stunned||of.Firm||of.Safe||of is Foe{Giant:true})return;
    open.RemoveAll(w=>w.f==of);open.Add(new Watch_{f=of,by=by,t=0,at=of.transform.position,frame=(int)FeetOf.GetValue(of).GetType().GetField("frame",BindingFlags.NonPublic|BindingFlags.Instance).GetValue(FeetOf.GetValue(of)),moving=of.Going.magnitude>.15f,up=Lifted(of),ran=of.Showing=="run",foe=of is Ranked r?r.Against:null});};
   while(!Hero.Beaten&&Time.time<limit){World.Frame(1/60f);
    for(int i=open.Count-1;i>=0;i--){var w=open[i];var f=w.f;w.t+=1/60f;if(!f||!f.Alive||f.Busy_||f.Stunned||f is Ranked{Dashing:true}||f.Pushed||OwnWay(f)){open.RemoveAt(i);continue;}
     if(w.t<.02f)w.held=(float)(typeof(Fighter).GetField("planted",BindingFlags.NonPublic|BindingFlags.Instance)?.GetValue(f)??0f)>.16f;if(w.t<.19f){float near_=9;foreach(var o in Fighter.All)if(o!=f&&o.Alive&&!o.Lying&&!f.Safe&&!o.Safe&&!o.Carried&&o.transform.position.y<.1f){var g=o.transform.position-f.transform.position;g.y=0;near_=Mathf.Min(near_,g.magnitude);}seen[w.held?1:0]++;if(near_<.36f)inside[w.held?1:0]++;if(near_<.2f)deep[w.held?1:0]++;}
     var near=f.Nudged;var mine=f.Going-near;if(w.t>.02f&&w.t<.19f){w.apart+=near.magnitude/60f;w.own+=mine.magnitude/60f;var d=f.transform.position-w.at;d.y=0;w.path+=f.Going.magnitude/60f;}
     var up=Lifted(f);bool run=f.Showing=="run";
     // A foot that is in the air when the stance takes over again (from a run or a blow) only comes down: that is no new step.
     var fw=FeetOf.GetValue(f);int now=(int)fw.GetType().GetField("frame",BindingFlags.NonPublic|BindingFlags.Instance).GetValue(fw);bool on=now-w.frame<=1;w.frame=now;
     if(!w.step&&(on&&(up[0]?1:0)+(up[1]?1:0)>(w.up[0]?1:0)+(w.up[1]?1:0)||run&&!w.ran)){w.step=true;w.first=w.t;if(a.Length>4&&w.held&&w.t<.19f)Console.WriteLine($"step t {w.t:0.00} {f.GetType().Name} {f.Showing} ran {w.ran} run {run} lift {up[0]&&!w.up[0]} {up[1]&&!w.up[1]} going {f.Going.magnitude:0.00}");bool other=f is Ranked r2&&r2.Against!=w.foe;
       w.what=near.magnitude>mine.magnitude?"neighbour pushes"+(w.by&&(w.by.transform.position-f.transform.position).magnitude<.7f?" (the one who struck is at the body)":""):mine.magnitude<.05f?"body stands, foot catches up":(run?"own run":"own walk round the opponent")+(other?", new opponent":"");}
     w.up=up;w.ran=run;
     if(a.Length>4&&w.held&&w.t>.02f&&w.t<.19f&&(f.Going.magnitude>.15f||up[0]&&!w.up[0]||up[1]&&!w.up[1])){var push=(Vector3)typeof(Fighter).GetField("push",BindingFlags.NonPublic|BindingFlags.Instance).GetValue(f);Console.WriteLine($"t {w.t:0.00} {f.GetType().Name} {f.Showing} going {f.Going.magnitude:0.00} push {push.magnitude:0.00} near {f.Nudged.magnitude:0.00} safe {f.Safe} carried {f.Carried} pushed {f.Pushed} planted {Is(f)} lift {up[0]&&!w.up[0]} {up[1]&&!w.up[1]} ran {w.ran}");}
     if(w.t>=.3f){open.RemoveAt(i);hits++;int k=w.held?1:0;in_[k]++;went[k]+=w.path;if(w.path>.02f)far[k]++;if(w.first<.19f)early[k]++;path+=w.path;if(w.path>.02f)moved++;if(!w.moving)stood++;if(w.step){steps++;if(!w.moving)stoodSteps++;why[w.what]=why.GetValueOrDefault(w.what)+1;}}
    }
   }}
  Console.WriteLine($"{a[3]}: {hits} light blows by hand on somebody free to walk. Body goes more than 2 cm in 0.2 s: {100.0*moved/Math.Max(1,hits):0.0} % (mean {100*path/Math.Max(1,hits):0.0} cm). A step begins within 0.3 s: {steps} = {100.0*steps/Math.Max(1,hits):0.0} %; of {stood} who stood still when hit: {stoodSteps}");
   for(int k=0;k<2;k++)if(in_[k]>0)Console.WriteLine($"  {(k==1?"held":"not held")}: {in_[k]} blows; in the first 0.2 s the body goes more than 2 cm {100.0*far[k]/in_[k]:0.0} % (mean {100*went[k]/in_[k]:0.0} cm), a step begins {100.0*early[k]/in_[k]:0.0} %");
  for(int k=0;k<2;k++)if(seen[k]>0)Console.WriteLine($"  {(k==1?"held":"not held")}: another body nearer than 36 cm in {100.0*inside[k]/seen[k]:0.0} % of the pictures, nearer than 20 cm in {100.0*deep[k]/seen[k]:0.0} %");
 foreach(var k in why.OrderByDescending(k=>k.Value))Console.WriteLine($"  {k.Key}: {k.Value} = {100.0*k.Value/Math.Max(1,steps):0.0} %");
 }
}
