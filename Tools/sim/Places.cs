using System;using System.Collections.Generic;using System.Linq;using UnityEngine;
// places: where a team stands (Formation.Stand), for every team there can be: nobody is placed by hand, a column takes three, whoever fights from afar never stands in front; no column gives anything; Evamor takes two of the seven places.
public static partial class Sim{
 static bool Till_(Func<bool> done,int frames){for(int i=0;i<frames;i++){if(done())return true;World.Frame(1/60f);}return done();}
 static void Places_(string[] a){int wrong=0;void Ok(string what,bool good){if(!good)wrong++;Console.WriteLine($"  {what} {(good?"ok":"WRONG")}");}
  string Now(params Job?[] t)=>string.Join(" ",Formation.Stand(t).Select(b=>$"{(b.half==Hero.Half.None?b.job.ToString():b.half.ToString())}:{b.column}"));void Is(string want,params Job?[] t){string got=Now(t);Ok(got,got==want);}
  Is("Warrior:1 Knight:1 Assassin:2 Mage:3 Healer:3",Job.Warrior,Job.Knight,Job.Assassin,Job.Mage,Job.Healer);Is("Warrior:1 Knight:1 Assassin:2 Mage:3 Healer:3 Guard:1 Frost:2",Job.Warrior,Job.Knight,Job.Assassin,Job.Mage,Job.Healer,Job.Guard,Job.Frost);
  Is("Healer:3 Eva:3 Mor:2 Knight:1",Job.Healer,null,Job.Supporter,Job.Knight);Is("Eva:3 Mor:1",Job.Supporter);Is("Assassin:1 Wanderer:2 Healer:3",Job.Assassin,Job.Wanderer,Job.Healer);Is("Mage:3 Healer:3",Job.Mage,Job.Healer);Is("Ranger:3 Mage:3 Healer:3 Eva:2 Mor:1",Job.Ranger,Job.Mage,Job.Healer,Job.Supporter);
  // Every team out of all heroes, the ranger too, in the order of the list and turned round.
  var all=Enum.GetValues<Job>();int teams=0,over=0,odd=0,open=0,order=0;for(int n=1;n<1<<all.Length;n++){var t=all.Where((_,i)=>(n>>i&1)==1).Select(j=>(Job?)j).ToArray();if(t.Sum(j=>Amounts.Places(j.Value))>Amounts.TeamMost)continue;teams++;var at=Formation.Stand(t);
   if(at.Count!=t.Sum(j=>Amounts.Places(j.Value)))odd++;for(int c=1;c<=3;c++){var here=at.Where(b=>b.column==c).ToList();if(here.Count>Formation.Most)over++;if(!here.Select(b=>b.index).SequenceEqual(Enumerable.Range(0,here.Count))||here.Any(b=>b.count!=here.Count))odd++;}
   if(at.Any(b=>b.Kit.Far?b.column==1:b.column==3&&at.Count(x=>!x.Kit.Far)<=2*Formation.Most))odd++;if(at.Any(b=>!b.Kit.Far)&&at.All(b=>b.column!=1))open++;var back=Formation.Stand(t.Reverse().ToArray());for(int c=1;c<=3;c++)if(back.Count(b=>b.column==c)!=at.Count(b=>b.column==c))order++;}
  Ok($"{teams} teams: more than three in a column {over}, in a wrong one {odd}, nobody in front though somebody could {open}, other columns in another order {order}",teams>400&&over+odd+open+order==0);
  // In the fight: everybody stands there when the round begins, and nothing comes from it.
  foreach(var team in new[]{new[]{Job.Warrior,Job.Knight,Job.Assassin,Job.Mage,Job.Healer,Job.Guard,Job.Frost},new[]{Job.Warrior,Job.Supporter,Job.Knight,Job.Mage,Job.Healer,Job.Guard}}){Team_(team);Start(1,true);Hero.Auto=false;Ready();var want=Formation.Stand(Array.ConvertAll(team,j=>(Job?)j));
   int Want(Hero h)=>want.Find(b=>b.place==h.Slot&&b.half==h.half).column;Ok($"on the field: {string.Join(" ",Hero.Team.Select(h=>(h.half==Hero.Half.None?h.job.ToString():h.half.ToString())+":"+h.Column))}",Hero.Team.Count==want.Count&&Hero.Team.All(h=>h.Column==Want(h)));
   Ok("each stands in her place before the round",Till_(()=>Hero.Team.All(h=>(h.transform.position-h.Spot).magnitude<1.2f),300));while(!Arena.Fighting)World.Frame(1/60f);foreach(var h in Hero.Team)h.Leave(1);
   Ok($"no stacks from a column: {string.Join(" ",Hero.Team.Select(h=>h.AttackStacks+"/"+h.DefenseStacks))}",Hero.Team.All(h=>h.DefenseStacks==0&&h.AttackStacks==0||h.AttackStacks==2&&(h.Bows||h.job==Job.Mage)));}          // Eva and Solenne have two by themselves (Slip Away, Out of Reach)
  Console.WriteLine(wrong==0?"places: ok":$"places: {wrong} WRONG");}
}
