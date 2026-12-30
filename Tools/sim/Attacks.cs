using System;using System.Linq;using UnityEngine;
// attacks [seeds]: what each basic attack does besides its damage (HeroAttack.cs), in real fights left to AUTO, each hero beside a warrior and a healer. A line is WRONG when the effect never showed.
public static partial class Sim{
 static void Attacks_(string[] a){int seeds=a.Length>1?int.Parse(a[1]):4;wrongs_=0;
  var seen=new int[12];var names="Lin: last blow burns those around,Celestia: the healed ally gets a barrier,Lielle: more damage on the one she strikes,Nashira: a star on full night stars weakens,Severine: barrier after her last blow,Isveig: last blow chills those around,Eva: defense stacks down,Mor: attack stacks down,wolf: third bite bleeds more,angel with the spear: wide blow weakens,angel with the bow: the arrow of light stuns,shots count as basic attacks".Split(',');
  var teams=new[]{new[]{Job.Warrior,Job.Healer,Job.Assassin},new[]{Job.Mage,Job.Knight,Job.Frost},new[]{Job.Supporter,Job.Warrior,Job.Healer}};
  foreach(var team in teams)for(int s=1;s<=seeds;s++){Team_(team);Start(s,true);
   Fighter.Landed=(f,b,k)=>{if(f is not Foe||b is not Hero h)return;if(k.basic&&k.name!="hit3"&&h.job is Job.Mage)seen[11]++;if(k.basic&&h.Form==Form.Wolf&&k.weight==2)seen[8]++;if(k.basic&&k.name=="arrow of light")seen[10]++;};
   for(int i=0;i<60*240;i++){World.Frame(1/60f);if(i%6!=0)continue;
    foreach(var h in Hero.Team)if(h.job==Job.Healer&&h.Alive)foreach(var o in Hero.Team)if(o!=h&&o.Alive&&o.LightBarrier>0&&o.LightBarrier<=o.maxHealth*Celeste.ThirdShell+.01f)seen[1]++;
    foreach(var f in Fighter.All)if(f is Foe{Alive:true}){if(f.Left(Fighter.Source.Blind)>0)seen[3]++;if(f.Left(Fighter.Source.UnseenStep)>0)seen[6]++;if(f.Left(Fighter.Source.FollowMyArrow)>0&&f.AttackStacks<0)seen[7]++;if(f.Left(Fighter.Source.Sweep)>0)seen[9]++;}}
   Fighter.Landed=null;}
  seen[0]=Hero.Blazes;seen[2]=Hero.Waves;seen[4]=Hero.Bulwarks;seen[5]=Hero.Frosts;
  for(int i=0;i<seen.Length;i++)Rule_(names[i],seen[i]>0,$"{seen[i]}");
  Console.WriteLine($"{wrongs_} WRONG");}
}
