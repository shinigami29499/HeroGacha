using System;using System.Collections.Generic;using System.Linq;using UnityEngine;
// spent [fights]: whole fights with two of Lielle: does every ultimate and every skill of hers end in a blow that lands or is met, or does she get it back? Whoever it was meant for may fall to somebody else first.
public static partial class Sim{
 static void Spent_(string[] a){int fights=a.Length>1?int.Parse(a[1]):12,calls=0,hit=0,back=0,fell=0,met=0,lost=0,stabs=0,struck=0,again=0,gone=0,other=0;double time=0;var why=new Dictionary<string,int>();
  for(int s=1;s<=fights;s++){Team_(Job.Warrior,Job.Assassin,Job.Healer,Job.Warrior,Job.Assassin);Start(s,true);Ready();var hers=Hero.Team.Where(h=>h.job==Job.Assassin).ToArray();var casts=new bool[2];var great=new bool[2];var dash=new bool[2];var stab=new int[2];var single=new bool[2];
   Fighter.Landed=(who,by,k)=>{for(int i=0;i<2;i++)if(by==hers[i]){if(k.great)great[i]=true;else if(k.single)single[i]=true;}};
   while(!Hero.Beaten&&Time.time<200){World.Frame(1/60f);for(int i=0;i<2;i++){var h=hers[i];
     if(h.Casting&&!casts[i]){casts[i]=true;great[i]=false;calls++;}
     else if(!h.Casting&&casts[i]){casts[i]=false;if(great[i])hit++;else if(!h.Alive)fell++;else if(h.Power>=.99f)back++;else{lost++;string w=h.Chosen is Foe f?(f.Alive?f.Safe?"it cannot be hit":"it stands":"it has fallen"):"nobody chosen";why[w]=why.GetValueOrDefault(w)+1;}}
     bool on=h.Piercing||h.Thrusting&&!h.Casting;if(on&&!dash[i]){dash[i]=true;stab[i]=0;single[i]=false;stabs++;}else if(dash[i]&&!on&&++stab[i]>6){dash[i]=false;if(single[i])struck++;else if(!h.Alive)gone++;else if(h.Wait<=.2f)again++;else other++;}}}
   time+=Time.time;}
  Fighter.Landed=null;
  Console.WriteLine($"spent: {time:0} s of fight; ultimate {calls} times: struck {hit}, given back {back}, she fell {fell}, spent for nothing {lost} ({string.Join(", ",why.Select(q=>$"{q.Key} {q.Value}"))}) {(lost<=calls*.01?"ok":"WRONG")}");
  Console.WriteLine($"spent: skill {stabs} times: struck {struck}, ready again {again}, she fell {gone}, without a hit {other} ({100.0*other/Math.Max(1,stabs):0} %, blocked and evaded ones among them)");}
}
