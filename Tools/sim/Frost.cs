using System;using System.Collections.Generic;using System.Linq;using UnityEngine;
// frost [seeds] [first seed]: each rule of the second warrior (Design/FROST.md), one after the other, in a real fight that is arranged for it.
public static partial class Sim{
 static void Frost_(string[] a){int seeds=a.Length>1?int.Parse(a[1]):3,first=a.Length>2?int.Parse(a[2]):1;wrongs_=0;
  for(int s=first;s<first+seeds;s++){Console.WriteLine($"seed {s}");Team_(Job.Frost,Job.Warrior,Job.Healer);Start(s,true);Ready();for(int i=0;i<60+(s%30+1)*17||i<3000&&(!Hero.Team[0].Alive||Fighter.All.Count(f=>f is Foe{Alive:true,Giant:false,Safe:false})<4);i++)World.Frame(1/60f);
   var l=Hero.Team[0];var foes=Fighter.All.OfType<Foe>().Where(f=>f.Alive&&!f.Giant).ToList();Hero.Auto=false;Foe.Tame=true;
   void Nurse(){foreach(var h in Hero.Team)if(h.Alive)h.Leave(1);foreach(var f in foes)if(f.Alive)f.Leave(1);}
   void Go(float t,bool nurse=true){for(int i=0;i<t*60;i++){if(nurse)Nurse();World.Frame(1/60f);}}
   void Free(){for(int i=0;i<1200&&(!l.Alive||l.Casting||l.Stunned||l.Safe);i++){Nurse();World.Frame(1/60f);}}
   foreach(var f in foes)f.maxHealth=1e6f;Nurse();var hits=new List<(Fighter f,Fighter by,string name,float damage)>();Fighter.Landed=(f,b,k)=>hits.Add((f,b,k.name,k.damage));
   Rule_("class",l.Class==Job.Warrior&&l.job==Job.Frost&&Mathf.Abs(l.Kit.health-120)<.1f,$"{l.Class}, {l.Kit.health} health");
   // chill and freeze; the enemy is held free of stuns first
   var x=foes[0];Hero.Held=l;Go(3);x.Fresh();x.Chill(l,2);int two=x.ChillStacks;Go(3.8f);int still=x.ChillStacks;Go(.4f);Rule_("chill, time",two>=2&&still>=2&&x.ChillStacks==0||x.ChillStacks>0&&hits.Any(h=>h.by==l),$"{two} stacks, after 3.8 s {still}, after 4.2 s {x.ChillStacks}");
   for(int i=0;i<600&&(x.Dizzy||x.Clearheaded||x.Safe||x.Downed||x.Firm);i++){Nurse();World.Frame(1/60f);}int froze=Fighter.Freezes;x.Chill(l,9);int most=x.ChillStacks;World.Frame(1/60f);bool ice=x.Frozen;float t=0;while(x.Frozen&&t<4){Nurse();World.Frame(1/60f);t+=1/60f;}
   Rule_("freeze",most==5&&ice&&Fighter.Freezes>froze&&t>Defence.Held-.1f&&t<Defence.Held*2,$"{most} stacks, frozen {ice}, {t:0.00} s, barrier {l.LightBarrier:0}");
   x.Chill(l,9);World.Frame(1/60f);Rule_("no second stun at once, the stacks wait",!x.Frozen&&x.ChillStacks==5||x.Dizzy,$"frozen {x.Frozen}, stacks {x.ChillStacks}");Go(6);
   // her plain attacks chill; the damage a second is that of the class
   Hero.Held=null;hits.Clear();foreach(var h in Hero.Team.Skip(1))h.Stand(12);float from=Time.time;int seen=0;for(int i=0;i<600;i++){Nurse();World.Frame(1/60f);seen=Math.Max(seen,foes.Max(f=>f.ChillStacks));}var hers=hits.Where(h=>h.by==l).ToList();Rule_("plain attack",hers.Count>4&&seen>0,$"{hers.Count} hits in 10 s, {string.Join(" ",hers.GroupBy(h=>h.name).Select(g=>g.Key+" x"+g.Count()))}, {hers.Sum(h=>h.damage)/10:0.0} damage a second, most chill {seen}");
   // the skill
   int fetched=0,tried=0;string how="";for(int k=0;k<8;k++){Free();Go(1.5f);Free();var y=foes.Where(f=>f.Alive&&!f.Safe&&!f.Firm&&!f.Downed&&!f.Dashing).OrderByDescending(f=>f.Far).ElementAtOrDefault(k%3);if(y==null)continue;float side=l.transform.position.x>0?-1:1;y.Put(l.transform.position+Vector3.right*side*(2.5f+k%4*.8f));World.Frame(1/60f);var gap=y.transform.position-l.transform.position;gap.y=0;float was=gap.magnitude;hits.Clear();int n0=Hero.Hauled;l.AskHaul();float least=99;for(int i=0;i<54;i++){Nurse();World.Frame(1/60f);var g_=y.transform.position-l.transform.position;g_.y=0;least=Mathf.Min(least,g_.magnitude);}int got=hits.Count(h=>h.name=="haul");tried++;bool mine=hits.Any(h=>h.name=="haul"&&h.f==y);if(got is >0 and <=2&&(!mine||least<=Stats.HandReach))fetched++;how+=$" {was:0.0}>{least:0.0}{(mine?"":"(other)")}";}
   Rule_("skill",tried>4&&fetched>=tried*.7f,$"{fetched} of {tried}, metres before and nearest after:{how}");
   // the ultimate
   Free();Go(2);Free();int k_=0;foreach(var f in foes.Where(f=>f.Alive&&!f.Safe).Take(4)){float an=k_++*1.5f;f.Put(l.transform.position+new Vector3(Mathf.Cos(an),0,Mathf.Sin(an)*.6f)*3);}hits.Clear();int fr=Fighter.Freezes,rings=Hero.FrostRings;l.Fill();l.Ask();bool hurt=false;float cast=0;for(int i=0;i<400&&(Hero.FrostRings==rings||l.Casting);i++){Nurse();float hp=l.Health;World.Frame(1/60f);cast+=1/60f;hurt|=l.Casting&&l.Health<hp-.01f;}
   Rule_("ultimate",Hero.FrostRings==rings+1&&!hurt&&hits.Count(h=>h.name=="frost ring")>4&&Fighter.Freezes>fr,$"{hits.Count(h=>h.name=="frost ring")} hits on {hits.Where(h=>h.name=="frost ring").Select(h=>h.f).Distinct().Count()} enemies, {hits.Where(h=>h.name=="frost ring").Sum(h=>h.damage):0} damage, froze {Fighter.Freezes-fr}, {cast:0.0} s, hurt meanwhile {hurt}");
   // whoever falls chilled breaks
   Free();Go(3);Free();var z=foes.FirstOrDefault(f=>f.Alive&&!f.Safe);var near=foes.FirstOrDefault(f=>f.Alive&&!f.Safe&&f!=z);if(z!=null&&near!=null){int sh=Hero.Shards;near.Put(z.transform.position+Vector3.forward*.8f);hits.Clear();z.Chill(l,2);z.Take(l,new Fighter.Strike{name="test",damage=1e7f},z.transform.position);for(int i=0;i<15;i++)World.Frame(1/60f);Rule_("shards",Hero.Shards==sh+1&&hits.Any(h=>h.name=="ice shards"),$"{Hero.Shards-sh} broke, {hits.Count(h=>h.name=="ice shards")} hit by it");}
   Fighter.Landed=null;Foe.Tame=false;Hero.Held=null;}
  Console.WriteLine(wrongs_==0?"frost: everything ok":$"frost: {wrongs_} WRONG");}}
