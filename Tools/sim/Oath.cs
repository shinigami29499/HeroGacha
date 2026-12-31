using System;using System.Collections.Generic;using System.Linq;using UnityEngine;
// oath [seeds] [first seed]: each rule of Reinhart (HeroOath.cs), one after the other, in a real fight that is arranged for it.
public static partial class Sim{
 static void Oath_(string[] a){int seeds=a.Length>1?int.Parse(a[1]):3,first=a.Length>2?int.Parse(a[2]):1;wrongs_=0;
  var k=Kit.Of(Job.Guard);
  Rule_("class",k.Class==Job.Knight&&k.hero=="Reinhart"&&k.block>0&&Amounts.Built.Contains(Job.Guard),$"{k.Class}, {k.health} health, {k.block*100:0}% block");
  for(int s=first;s<first+seeds;s++){Console.WriteLine($"seed {s}");Team_(Job.Guard,Job.Warrior,Job.Healer);Start(s,true);Ready();for(int i=0;i<60+(s%30+1)*17||i<3000&&(!Hero.Team[0].Alive||Fighter.All.Count(f=>f is Foe{Alive:true,Giant:false,Safe:false})<4);i++)World.Frame(1/60f);
   var l=Hero.Team[0];var foes=Fighter.All.OfType<Foe>().Where(f=>f.Alive&&!f.Giant).ToList();Hero.Auto=false;Foe.Tame=true;
   void Nurse(){foreach(var h in Hero.Team)if(h.Alive)h.Leave(1);foreach(var f in foes)if(f.Alive)f.Leave(1);}
   void Go(float t){for(int i=0;i<t*60;i++){Nurse();World.Frame(1/60f);}}
   void Free(){for(int i=0;i<1200&&(!l.Alive||l.Casting||l.Stunned||l.Safe);i++){Nurse();World.Frame(1/60f);}}
   foreach(var f in foes)f.maxHealth=1e6f;Nurse();var hits=new List<(Fighter f,Fighter by,string name)>();Fighter.Landed=(f,b,x)=>hits.Add((f,b,x.name));
   // plain attacks: the last blow weakens
   foreach(var h in Hero.Team.Skip(1))h.Stand(14);int r0=Hero.Rims;bool weak=false;for(int i=0;i<900;i++){Nurse();World.Frame(1/60f);weak|=foes.Any(f=>f.AttackStacks<0);}var his=hits.Where(h=>h.by==l).ToList();
   Rule_("plain attack",his.Count>4&&Hero.Rims>r0&&weak,$"{his.Count} hits in 15 s, {Hero.Rims-r0} last blows, attack of an enemy lowered {weak}");
   // the skill
   Free();Go(2);Free();var near=foes.Where(f=>f.Alive&&!f.Safe).Take(3).ToList();int n_=0;foreach(var f in near)f.Put(l.transform.position+new Vector3(Mathf.Cos(n_*2),0,Mathf.Sin(n_++*2)));int st=Hero.Stood;l.AskStand();float shell=0;bool drawn=false;for(int i=0;i<90;i++){Nurse();World.Frame(1/60f);shell=Mathf.Max(shell,l.LightBarrier);drawn|=near.All(f=>!f.Alive||f.Against==l);}
   Rule_("skill",Hero.Stood==st+1&&shell>0&&drawn,$"barrier {shell:0}, all three against him {drawn}");
   // the passive: once, then it rests
   Free();Go(Hero.OathRest+1);Free();var ally=Hero.Team[1];ally.Stand(0);int o0=Hero.Oaths;for(int i=0;i<600&&Hero.Oaths==o0;i++){if(l.Alive)l.Leave(1);ally.Leave(Hero.OathLow*.5f);World.Frame(1/60f);}bool came=Hero.Oaths==o0+1;for(int i=0;i<300;i++){ally.Leave(Hero.OathLow*.5f);if(l.Alive)l.Leave(1);World.Frame(1/60f);}
   Rule_("passive",came&&Hero.Oaths==o0+1,$"came {came}, {Hero.Oaths-o0} time in {Hero.OathRest-7:0} s more than none");
   // the ultimate
   Free();Go(5);Free();int q=0;foreach(var f in foes.Where(f=>f.Alive&&!f.Safe).Take(3))f.Put(l.transform.position+new Vector3(Mathf.Cos(q*2),0,Mathf.Sin(q++*2))*1.8f);hits.Clear();int w=Hero.Walls;l.Fill();l.Ask();bool hurt=false;float least=0;for(int i=0;i<400&&(Hero.Walls==w||l.Casting);i++){Nurse();float was=l.Health;World.Frame(1/60f);hurt|=l.Casting&&l.Health<was-.01f;least=Mathf.Max(least,Hero.Team.Where(h=>h.Alive).Min(h=>h.LightBarrier));}
   int met=hits.Where(h=>h.name=="unbroken").Select(h=>h.f).Distinct().Count();Rule_("ultimate",Hero.Walls==w+1&&met>0&&!hurt&&least>0&&hits.Count(h=>h.name=="unbroken")==met,$"{met} enemies hit once each, least barrier {least:0}, hurt meanwhile {hurt}");
   // the class: walks, takes less when hurt, cleanses once, answers a block
   Free();Go(10);Free();var foe=foes.First(f=>f.Alive);
   Rule_("walk",l.Walks&&!Hero.Team[1].Walks,$"knight walks {l.Walks}, warrior walks {Hero.Team[1].Walks}");
   float Cost(float life){l.Leave(life);float was=l.Health;l.Take(foe,new Fighter.Strike{damage=10,weight=1},l.transform.position);float d=was-l.Health;l.Leave(1);return d;}
   for(int i=0;i<1200&&(l.LightBarrier>0||l.Casting||l.Safe);i++){Nurse();World.Frame(1/60f);}float full=Cost(1),low=Cost(Hero.KnightLow);
   Rule_("reduction",full>0&&Mathf.Abs(low/full-(1-Hero.KnightMost))<.03f,$"{full:0.00} at full health, {low:0.00} at {Hero.KnightLow*100:0}%");
   void Frames(int n,float life){for(int i=0;i<n;i++){l.Leave(life);World.Frame(1/60f);}}
   Frames((int)(Hero.KnightRest*60)+10,1);l.Grant(Fighter.Source.IronRim,foe,Fighter.Trait.Attack,-2,30);int c0=Hero.Steeled;Frames(2,.19f);bool cleansed=Hero.Steeled==c0+1&&l.AttackStacks>=0;Frames(2,1);Frames(2,.19f);
   Rule_("cleanse",cleansed&&Hero.Steeled==c0+1,$"cleansed {cleansed}, {Hero.Steeled-c0} time within the rest");
   Free();Go(2);Free();foe.Put(l.transform.position+new Vector3(1.2f,0,0));int q0=Hero.Answered;hits.Clear();l.Fend(foe);for(int i=0;i<40;i++){Nurse();World.Frame(1/60f);}
   Rule_("counter",Hero.Answered==q0+1&&hits.Any(h=>h.name=="riposte"&&h.f==foe),$"{Hero.Answered-q0} counter after a block");
   Fighter.Landed=null;Foe.Tame=false;Hero.Held=null;}
  Console.WriteLine(wrongs_==0?"oath: everything ok":$"oath: {wrongs_} WRONG");}}
