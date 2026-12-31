using System;using System.Collections.Generic;using System.Linq;using UnityEngine;
// parry [seeds] [first seed]: each rule of Severine (Design/SEVERINE.md), one after the other, in a real fight that is arranged for it.
public static partial class Sim{
 static void Parry_(string[] a){int seeds=a.Length>1?int.Parse(a[1]):3,first=a.Length>2?int.Parse(a[2]):1;wrongs_=0;
  for(int s=first;s<first+seeds;s++){Console.WriteLine($"seed {s}");Team_(Job.Knight,Job.Warrior,Job.Healer);Start(s,true);Ready();for(int i=0;i<60+(s%30+1)*17||i<3000&&(!Hero.Team[0].Alive||Fighter.All.Count(f=>f is Foe{Alive:true,Giant:false,Safe:false})<4);i++)World.Frame(1/60f);
   var l=Hero.Team[0];var foes=Fighter.All.OfType<Foe>().Where(f=>f.Alive&&!f.Giant).ToList();Hero.Auto=false;Foe.Tame=true;
   void Nurse(){foreach(var h in Hero.Team)if(h.Alive)h.Leave(1);foreach(var f in foes)if(f.Alive)f.Leave(1);}
   void Go(float t){for(int i=0;i<t*60;i++){Nurse();World.Frame(1/60f);}}
   void Free(){for(int i=0;i<1200&&(!l.Alive||l.Casting||l.Stunned||l.Safe);i++){Nurse();World.Frame(1/60f);}}
   Foe Any()=>foes.FirstOrDefault(f=>f.Alive&&!f.Safe&&!f.Dashing&&!f.Downed)??foes.First(f=>f.Alive);
   foreach(var f in foes)f.maxHealth=1e6f;Nurse();var hits=new List<(Fighter f,Fighter by,string name,float damage)>();Fighter.Landed=(f,b,k)=>hits.Add((f,b,k.name,k.damage));
   Rule_("class",l.Class==Job.Knight&&l.Kit.hero=="Severine"&&l.Kit.block>0,$"{l.Class}, {l.Kit.health} health, {l.Kit.block*100:0}% parry");
   // plain attacks
   foreach(var h in Hero.Team.Skip(1))h.Stand(14);for(int i=0;i<600;i++){Nurse();World.Frame(1/60f);}var hers=hits.Where(h=>h.by==l).ToList();Rule_("plain attack",hers.Count>4,$"{hers.Count} hits in 10 s, {string.Join(" ",hers.GroupBy(h=>h.name).Select(g=>g.Key+" x"+g.Count()))}, {hers.Sum(h=>h.damage)/10:0.0} damage a second");
   // a parry by hand: no damage, a cut back, less defense for the attacker, more for her
   Free();Go(1);Free();var x=Any();x.Put(l.transform.position+Vector3.right*(l.transform.position.x>0?-1:1)*1.2f);hits.Clear();int r0=Hero.Ripostes,c0=l.Resolve;float hp=l.Health;l.Fend(x);bool whole=l.Health>=hp;Go(.3f);bool cut=hits.Any(h=>h.by==l&&h.f==x&&h.name=="riposte");
   Rule_("parry by hand",whole&&cut&&Hero.Ripostes==r0+1&&(l.Resolve==Mathf.Min(Hero.ResolveMost,c0+1)||c0+1>=Hero.ResolveMost&&l.Resolve==0),$"cut back {cut}, parries gathered {l.Resolve}, defense of the attacker {x.DefenseStacks}, hers {l.DefenseStacks}");
   bool none=false;for(int k=0;k<5&&!none;k++){Free();Go(1);Free();r0=Hero.Ripostes;l.Fend(Any(),true,true);Go(.3f);none=Hero.Ripostes==r0;}Rule_("parry of a shot",none,"no cut back");          // again if somebody else struck her by hand in that moment
   // three parries: one drawn cut, then none before three more
   Free();int d0=Hero.DrawnCuts;for(int k=0;k<6&&l.Resolve<Hero.ResolveMost&&Hero.DrawnCuts==d0;k++){l.Fend(Any());Go(.1f);}bool ready=l.Resolve==Hero.ResolveMost||Hero.DrawnCuts>d0;float w=0;while(Hero.DrawnCuts==d0&&w<8){Nurse();World.Frame(1/60f);w+=1/60f;}int left=l.Resolve;Rule_("drawn cut",ready&&Hero.DrawnCuts==d0+1&&left==0,$"after {w:0.0} s, {left} parries left");
   // the skill: they fight only her, she parries more often
   Free();Go(5);Free();var near=foes.Where(f=>f.Alive&&!f.Safe).Take(3).ToList();int n_=0;foreach(var f in near)f.Put(l.transform.position+new Vector3(Mathf.Cos(n_),0,Mathf.Sin(n_++))*(Hero.StanceWide*.8f));int st=Hero.Stances;l.AskStance();float held=0;bool all=false;for(int i=0;i<360;i++){Nurse();World.Frame(1/60f);if(l.Stancing){if(held==0)near=near.Where(f=>(f.transform.position-l.transform.position).magnitude<Hero.StanceWide).ToList();held+=1/60f;all|=near.Count>0&&near.All(f=>!f.Alive||f.Against==l);}}
   Rule_("skill",Hero.Stances==st+1&&held>Hero.StanceTime-.1f&&held<Hero.StanceTime+.5f&&all,$"held {held:0.00} s, all three against her {all}");
   // the ultimate: the line, the barrier of everybody, no damage meanwhile
   Free();Go(2);Free();float side=l.transform.position.x>0?-1:1;int q=0;foreach(var f in foes.Where(f=>f.Alive&&!f.Safe).Take(3))f.Put(l.transform.position+Vector3.right*side*(1.5f+q++*1.6f));hits.Clear();int sv=Hero.Severs;l.Fill();l.Ask();bool hurt=false;float cast=0,shell=0;for(int i=0;i<400&&(Hero.Severs==sv||l.Casting);i++){Nurse();float was=l.Health;World.Frame(1/60f);cast+=1/60f;hurt|=l.Casting&&l.Health<was-.01f;shell=Mathf.Max(shell,Hero.Team.Where(h=>h.Alive).Min(h=>h.LightBarrier));}
   int met=hits.Where(h=>h.name=="sever").Select(h=>h.f).Distinct().Count();Rule_("ultimate",Hero.Severs==sv+1&&met>0&&!hurt&&shell>0&&hits.Count(h=>h.name=="sever")==met,$"{met} enemies cut once each, {hits.Where(h=>h.name=="sever").Sum(h=>h.damage):0} damage, least barrier {shell:0}, {cast:0.0} s, hurt meanwhile {hurt}");
   Fighter.Landed=null;Foe.Tame=false;Hero.Held=null;}
  Console.WriteLine(wrongs_==0?"parry: everything ok":$"parry: {wrongs_} WRONG");}}
