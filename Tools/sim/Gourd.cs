using System;using System.Collections.Generic;using System.Linq;using UnityEngine;
// gourd [seeds] [first seed]: each rule of Suyin (HeroGourd.cs), one after the other, in a real fight that is arranged for it.
public static partial class Sim{
 static void Gourd_(string[] a){int seeds=a.Length>1?int.Parse(a[1]):3,first=a.Length>2?int.Parse(a[2]):1;wrongs_=0;
  var k=Kit.Of(Job.Wanderer);
  Rule_("class",k.Class==Job.Assassin&&k.hero=="Suyin"&&Amounts.Built.Contains(Job.Wanderer),$"{k.Class}, {k.health} health");
  for(int s=first;s<first+seeds;s++){Console.WriteLine($"seed {s}");Team_(Job.Wanderer,Job.Warrior,Job.Healer);Start(s,true);Ready();for(int i=0;i<60+(s%30+1)*17||i<3000&&(!Hero.Team[0].Alive||Fighter.All.Count(f=>f is Foe{Alive:true,Giant:false,Safe:false})<4);i++)World.Frame(1/60f);
   var l=Hero.Team[0];var foes=Fighter.All.OfType<Foe>().Where(f=>f.Alive&&!f.Giant).ToList();Hero.Auto=false;Foe.Tame=true;
   void Nurse(){foreach(var h in Hero.Team)if(h.Alive)h.Leave(1);foreach(var f in foes)if(f.Alive)f.Leave(1);}
   void Go(float t){for(int i=0;i<t*60;i++){Nurse();World.Frame(1/60f);}}
   void Free(){for(int i=0;i<1200&&(!l.Alive||l.Casting||l.Stunned||l.Safe);i++){Nurse();World.Frame(1/60f);}}
   void Round(float far){int q=0;foreach(var f in foes.Where(f=>f.Alive&&!f.Safe).Take(3))f.Put(l.transform.position+new Vector3(Mathf.Cos(q*2),0,Mathf.Sin(q++*2))*far);}
   foreach(var f in foes)f.maxHealth=1e6f;Nurse();var hits=new List<(Fighter f,Fighter by,string name)>();Fighter.Landed=(f,b,x)=>hits.Add((f,b,x.name));
   // plain attacks: only the target, the last blow opens its guard
   foreach(var h in Hero.Team.Skip(1))h.Stand(14);int m0=Hero.Measures;bool open=false;for(int i=0;i<900;i++){Nurse();World.Frame(1/60f);open|=foes.Any(f=>f.DefenseStacks<0);}var hers=hits.Where(h=>h.by==l).ToList();
   Rule_("plain attack",hers.Count>4&&Hero.Measures>m0&&open,$"{hers.Count} hits in 15 s, {Hero.Measures-m0} last blows, defense of an enemy lowered {open}");
   // the skill: all close are cut once and silenced
   Free();Go(2);Free();Round(1f);hits.Clear();int d0=Hero.Draws;l.AskDraw();bool hurt=false,quiet=false;for(int i=0;i<60;i++){Nurse();float was=l.Health;World.Frame(1/60f);hurt|=l.Casting&&l.Health<was-.01f;quiet|=foes.Any(f=>f.Silenced);}
   int cut=hits.Where(h=>h.name=="draw").Select(h=>h.f).Distinct().Count();Rule_("skill",Hero.Draws==d0+1&&cut>=2&&quiet&&!hurt,$"{cut} enemies cut, silenced {quiet}, hurt meanwhile {hurt}");
   // the passive: more on an enemy busy with somebody else
   Free();Go(2);var ally=Hero.Team[1];ally.Stand(0);int b0=Hero.Backs;for(int i=0;i<900&&Hero.Backs==b0;i++){Nurse();if(i%60==0)foreach(var f in foes)if(f.Alive)f.Drawn_(ally,1.5f);World.Frame(1/60f);}
   Rule_("passive",Hero.Backs>b0,$"{Hero.Backs-b0} deeper hits");
   // the ultimate
   Free();Go(5);Free();Round(1.6f);hits.Clear();int c0=Hero.Crosses;l.Fill();l.Ask();hurt=false;for(int i=0;i<400&&(Hero.Crosses==c0||l.Casting);i++){Nurse();float was=l.Health;World.Frame(1/60f);hurt|=l.Casting&&l.Health<was-.01f;}
   var crossed=hits.Where(h=>h.name=="cross").GroupBy(h=>h.f).ToList();Rule_("ultimate",Hero.Crosses==c0+1&&crossed.Count>0&&crossed.Max(g=>g.Count())==Hero.CrossCuts&&!hurt,$"{crossed.Count} enemies, most cuts on one {(crossed.Count>0?crossed.Max(g=>g.Count()):0)}, hurt meanwhile {hurt}");
   Fighter.Landed=null;Foe.Tame=false;Hero.Held=null;}
  Console.WriteLine(wrongs_==0?"gourd: everything ok":$"gourd: {wrongs_} WRONG");}}
