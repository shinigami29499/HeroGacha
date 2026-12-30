using UnityEngine;using System;using System.Linq;
// mini <seeds>: the two mini bosses (FoeMini.cs) alone against the team of the game: their skills come, can be stopped and hurt. MINI=0 before "fights" leaves them out, to compare the chapters.
public static partial class Sim{
 static void Mini_(string[] a){int many=int.Parse(a[1]),bad=0;void Say(string what,bool ok){if(!ok)bad++;Console.WriteLine(what+(ok?" ok":" WRONG"));}
  foreach(var (chapter,round) in new[]{(8,5),(62,3)}){Foe.Sweeps=Foe.SweepHits=Foe.Orders_=Foe.Charges=Foe.ChargeHits=Foe.Heats=Foe.MiniStopped=0;int came=0,fell=0;double long_=0,health=0,plain=0;
   for(int s=1;s<=many;s++){Start(s,false);Ready();Trial.Filmed=chapter-1;Trial.Begin();foreach(var h in Hero.Team){h.level=Math.Min(chapter,30);h.maxHealth=h.Kit.health*h.Grown;h.Leave(1);}Hero.Auto=true;Arena.Jump(round);for(int i=0;i<1200&&!(Arena.Round==round&&Arena.Fighting);i++)World.Frame(1/60f);
    var b=Fighter.All.OfType<Foe>().FirstOrDefault(f=>f.Boss!=Foe.Mini.None);if(!b)continue;came++;health+=b.maxHealth;plain+=Fighter.All.OfType<Foe>().Count();float t=0;
    for(int i=0;i<60*120&&Arena.Round==round&&!Hero.Beaten&&b&&b.Alive;i++){World.Frame(1/60f);t+=1/60f;}long_+=t;if(!b||!b.Alive)fell++;Trial.Filmed=-1;}
   Say($"chapter {chapter}, round {round}: the mini boss came {came} of {many}, fell {fell}, stood {long_/Math.Max(1,came):0.0} s with {health/Math.Max(1,came):0} health",came==many&&fell>0);
   if(chapter==8)Say($"  sweeps {Foe.Sweeps} (stopped {Foe.MiniStopped}), heroes hit {Foe.SweepHits}, orders {Foe.Orders_}",Foe.Sweeps>0&&Foe.SweepHits>0&&Foe.Orders_>0);
   else Say($"  charges {Foe.Charges} (stopped {Foe.MiniStopped}), heroes hit {Foe.ChargeHits}, burnt hotter {Foe.Heats}",Foe.Charges>0&&Foe.ChargeHits>0&&Foe.Heats>0);}
  Console.WriteLine(bad==0?"mini: ok":$"mini: {bad} WRONG");}
}
