using UnityEngine;using System;using System.Collections.Generic;using System.IO;using System.Linq;
// "progress": the checks of the saved progress (Assets/Game/ProgressCheck.cs), then real story fights, to see that Arena and Hero do their part.
public static partial class Sim{
 static void Store_(string[] a){
  var dir=Path.Combine(Directory.GetCurrentDirectory(),"progress-check");Directory.CreateDirectory(dir);
  int wrong=ProgressCheck.Run(dir,Console.WriteLine);Amounts.MaxAll=false;          // these fights count saved levels
  void Ok(string what,bool good){if(!good)wrong++;Console.WriteLine($"{(good?"ok   ":"WRONG")} {what}");}
  var fight=Path.Combine(dir,"fight");Directory.CreateDirectory(fight);Progress.Apart(fight);Progress.Clock=()=>new DateTime(2026,12,28,12,0,0);Progress.Reset();
  string ended=null;StoryRun.Ended+=(c,won,got)=>{ended=$"{c} {won}";foreach(var r in got)ended+=$" {r.what} {r.amount}";};
  // One story fight as the screen starts it. lose: Celestia alone with almost no health. Returns how often the file was written, and how many of those times somebody still fought or an enemy was alive.
  (int written,int early,int rounds) Play_(int chapter,bool lose){ended=null;if(!StoryRun.Fight(chapter))return(-1,0,0);if(lose)Progress.Team=new Job?[]{Job.Healer,null,null,null,null};else Progress.Team=new Job?[]{Job.Warrior,Job.Knight,Job.Assassin,Job.Mage,Job.Healer};
   Start(3,false);Ready();int written=0,early=0;float limit=Time.time+600;Action saw=()=>{written++;if(Foe.Left>0||Arena.Coming>0||Arena.Fighting)early++;};
   int before=Progress.Saves;Progress.Changed+=saw;
   while(ended==null&&Time.time<limit){World.Frame(1/60f);if(lose&&Arena.Fighting)foreach(var h in Hero.Team)h.Leave(.0001f);}
   Progress.Changed-=saw;if(Progress.Saves-before!=written)early=99;
   return(written,early,Arena.Round);}
  StoryRun.MarkRead(0);_=Progress.GiftReady;
  var x=Play_(0,true);Ok($"a real fight with a team that falls is lost in round 1 and gives nothing ({ended})",ended=="0 False"&&!StoryRun.Won(0)&&Progress.Coins==Amounts.Coins&&x.written==0);
  x=Play_(0,false);Ok($"chapter 1 is won after 3 rounds ({ended}, round {x.rounds})",ended=="0 True Coins 150"&&x.rounds==3&&StoryRun.Won(0));
  Ok($"the file is written once for each round and never while anybody fights ({x.written} times, {x.early} early)",x.written==3&&x.early==0);
  for(float t=Time.time+8;Time.time<t;)World.Frame(1/60f);Ok("after the last round no other one begins",Arena.Round==3&&Foe.Left==0&&!Arena.Fighting);
  StoryRun.MarkRead(1);x=Play_(1,false);Ok($"chapter 2 is won after 5 rounds, the giant gives books and gems ({ended})",ended=="1 True Coins 500 Gems 10 Books 3"&&x.rounds==5&&x.written==5&&x.early==0);
  Ok($"a story fight is no record of the endless one (best {Arena.Best})",Arena.Best==0);
  // Levels in the fight.
  float Health(Job job){foreach(var h in Hero.Team)if(h.job==job)return h.maxHealth;return 0;} float Grown_(Job job){foreach(var h in Hero.Team)if(h.job==job)return h.Strong(new Fighter.Strike{damage=1}).damage/h.Kit.might;return 0;}
  Start(1,false);Ready();float one=Health(Job.Warrior),two=Health(Job.Healer),blow=Grown_(Job.Warrior);
  Ok("at level 1 a hero has the health and attack of the class",one==Kit.Of(Job.Warrior).health&&two==Kit.Of(Job.Healer).health&&Hero.Team.Count==5);
  Progress.Team=new Job?[]{Job.Warrior,Job.Knight,Job.Assassin,Job.Mage,Job.Healer};while(Progress.Level(Job.Warrior)<5&&Progress.Raise(Job.Warrior));
  Ok("Lin is raised to level 5",Progress.Level(Job.Warrior)==5);
  Ok("who already stands in the fight does not change",Health(Job.Warrior)==one);
  Start(1,false);Ready();Ok($"at level 5: 12 % more health and attack ({Health(Job.Warrior)/one:0.000} {Grown_(Job.Warrior)/blow:0.000}), Celestia not",Math.Abs(Health(Job.Warrior)/one-1.12f)<1e-4f&&Math.Abs(Grown_(Job.Warrior)/blow-1.12f)<1e-4f&&Health(Job.Healer)==two);
  Start(1,true);Ready();Ok("the checks' own teams count level 1",Health(Job.Warrior)==one);
  Playground.Enter(Job.Warrior);Start(1,false);Ready();Ok("the playground counts level 1",Playground.On&&Health(Job.Warrior)==one);Playground.Leave();
  var team=new Job?[]{Job.Healer,null,Job.Warrior,null,null};Progress.Team=team;Start(1,false);Ready();Ok($"the team of the player takes the field ({Hero.Team.Count})",Hero.Team.Count==2&&Hero.Team[0].job==Job.Healer&&Hero.Team[1].job==Job.Warrior);
  // Evamor out of the saved team, as the player gets her: one place, two bodies, and her calls.
  if(Amounts.Evamor){var own=Path.Combine(dir,"sisters");Progress.Apart(own);Directory.CreateDirectory(own);File.WriteAllText(Path.Combine(own,Progress.FileName),"{\"version\":1,\"heroes\":{\"warrior\":{\"level\":1},\"healer\":{\"level\":1},\"supporter\":{\"level\":1}}}");Progress.Reset();
   Progress.Team=new Job?[]{Job.Warrior,Job.Supporter,null,null,Job.Healer};var said=new List<string>();Action<Hero,Voice.Kind> hears=(h,k)=>said.Add(h.Kit.hero+" "+k);Voice.Spoken+=hears;Start(1,false);Ready();
   var e=Hero.Team[1];var m=Hero.Team[^1];Ok($"Evamor of the saved team brings two bodies ({Hero.Team.Count})",Hero.Team.Count==4&&e.half==Hero.Half.Eva&&m.half==Hero.Half.Mor&&e.Joined);
   Run_until(()=>Arena.Fighting);void Fell(Hero h){for(int i=0;i<900&&h.Alive;i++){foreach(var o in Hero.Team)if(o!=h&&o.Alive)o.Leave(1);h.Leave(.001f);if(Fighter.All.OfType<Foe>().FirstOrDefault(f=>f.Alive) is {} foe)h.Hurt(foe,new Fighter.Strike{damage=90,push=0,weight=1},h.transform.position);World.Frame(1/60f);}World.Frame(1/60f);}
   said.Clear();Fell(e);Ok($"Eva falls: she says nothing, Mor calls ({string.Join(", ",said)})",!e.Alive&&m.Alive&&said.Contains("Mor Enter")&&!said.Any(x=>x.EndsWith("Lose")));
   for(int i=0;i<300;i++){foreach(var o in Hero.Team)if(o.Alive)o.Leave(1);World.Frame(1/60f);}said.Clear();e.Rise(.6f);World.Frame(1/60f);World.Frame(1/60f);Ok($"she stands again: both call as one ({string.Join(", ",said)})",e.Joined&&said.Contains("Evamor Back"));
   Fell(m);said.Clear();Fell(e);Ok($"the last one of the two falls ({string.Join(", ",said)})",!e.Alive&&!m.Alive&&said.Contains("Eva Lose"));Voice.Spoken-=hears;}
  // A restart from the pause menu loads the field again while the same fight runs on.
  Progress.Apart(Path.Combine(dir,"again"));StoryRun.Ended+=(c,won,got)=>{ended=$"{c} {won}";foreach(var r in got)ended+=$" {r.what} {r.amount}";};
  void Run_until(Func<bool> done){float limit=Time.time+600;while(!done()&&Time.time<limit)World.Frame(1/60f);}
  StoryRun.MarkRead(0);ended=null;StoryRun.Fight(0);Start(3,false);Ready();Run_until(()=>Arena.Round==3);
  Start(3,false);Ready();Run_until(()=>ended!=null);
  Ok($"restarted in round 3 and won: every round paid once ({ended}, coins {Progress.Coins})",ended=="0 True Coins 150"&&Progress.Coins==Amounts.Coins+150);
  // The screen starts the next fight while the old field still runs for the rest of the picture: the old one must say nothing to it.
  ended=null;Progress.Team=new Job?[]{Job.Healer,null,null,null,null};StoryRun.Fight(0);Start(3,false);Ready();Run_until(()=>Arena.Fighting);
  StoryRun.Fight(0);for(int i=0;i<600;i++){if(Arena.Fighting)foreach(var h in Hero.Team)h.Leave(.0001f);World.Frame(1/60f);}
  Ok($"the fight that is being replaced does not lose the new one ({ended??"nothing said"})",ended==null&&StoryRun.On);StoryRun.Quit();
  Console.WriteLine(wrong==0?"progress and fights: all ok":$"progress and fights: {wrong} WRONG");Progress.Folder=null;Progress.Clock=null;Progress.Reset();
 }
}
