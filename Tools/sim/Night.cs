using System;using System.IO;using System.Linq;using UnityEngine;
// night [fights] [first seed offset]: the first story fight is Lin's alone (Trial.Rule.alone). Whoever is in the player's team, one Lin stands there, in the column of her first place, and the saved team and columns stay as they are; a round begun again keeps her health; the other chapters take the whole team. Then whole fights on AUTO: what a new player gets to see of her.
public static partial class Sim{
 static void Night_(string[] a){int n=a.Length>1?int.Parse(a[1]):16,from=a.Length>2?int.Parse(a[2]):0,wrong=0;void Ok(string what,bool good){if(!good)wrong++;Console.WriteLine($"  {what} {(good?"ok":"WRONG")}");}
  var own=Path.Combine(Directory.GetCurrentDirectory(),"night-check");Directory.CreateDirectory(own);Progress.Apart(own);Progress.Mark("read",0);
  string Say(Job?[] t)=>string.Join(" ",t.Take(5).Select(j=>j?.ToString()[..1]??"-"));Job? W=Job.Warrior,H=Job.Healer;
  void Begin(int chapter,Job?[] team,int[] columns,int seed){Progress.Team=team;StoryRun.Quit();if(!StoryRun.Fight(chapter))throw new Exception("not open "+chapter);Keep_=true;Start(seed,false);Keep_=false;Formation.Restore(columns);Ready();for(int i=0;i<3;i++)World.Frame(1/60f);}
  foreach(var (team,columns,column) in new[]{(new[]{W,Job.Frost,Job.Knight,Job.Assassin,H},new[]{1,1,1,2,3},1),(new[]{W,Job.Frost,Job.Knight,Job.Assassin,H},new[]{2,1,1,1,3},2),(new[]{H,null,null,W,null},new[]{3,0,0,2,0},2),(new[]{H,Job.Mage,null,null,null},new[]{3,3,0,0,0},1),(new Job?[]{null,null,null,null,H},new[]{0,0,0,0,3},1)}){
   Begin(0,team,columns,1);Ok($"team {Say(team)} in {string.Join(" ",columns)}: {string.Join(" ",Hero.Team.Select(h=>h.job+" in column "+h.Column))}, at level {Hero.One.level}, the team kept {Say(Progress.Team)}",Hero.Team.Count==1&&Hero.One==Hero.Team[0]&&Hero.One.job==Job.Warrior&&Hero.One.Column==column&&Hero.One.level==Progress.Level(Job.Warrior)&&Progress.Team.Take(5).SequenceEqual(team)&&Formation.Saved().Take(5).SequenceEqual(columns));}
  // A round begins again.
  Begin(0,new[]{W,Job.Frost,Job.Knight,Job.Assassin,H},new[]{1,1,1,2,3},2);while(Arena.Round<2&&Hero.One.Alive){if(Arena.Fighting&&Hero.One.Health>Hero.One.maxHealth*.4f)Hero.One.Leave(.4f);World.Frame(1/60f);}float life=Hero.One.Health/Hero.One.maxHealth;Arena.Redo();Keep_=true;Start(3,false);Keep_=false;Ready();Ok($"round 2 again: {Hero.Team.Count} hero, {100*Hero.One.Health/Hero.One.maxHealth:0} % health, {100*life:0} % when it began",Hero.Team.Count==1&&Math.Abs(Hero.One.Health/Hero.One.maxHealth-life)<.02f);
  // The next chapter.
  Progress.Mark("won",0);Progress.Mark("read",1);Begin(1,new[]{W,Job.Frost,Job.Knight,Job.Assassin,H},new[]{1,1,1,2,3},1);Ok($"the next chapter takes the whole team, {Hero.Team.Count}",Hero.Team.Count==5&&Hero.Team.Count(h=>h.job==Job.Healer)==1);
  // Whole fights: her dome, her steps aside and her ultimate.
  int won=0,domes=0,asides=0,calls=0,once=0;for(int s=1;s<=n;s++){string end=null;Action<int,bool,System.Collections.Generic.IReadOnlyList<Reward>> told=(c,w,_)=>end=w?"won":"lost";StoryRun.Ended+=told;Begin(0,new[]{W,Job.Frost,Job.Knight,Job.Assassin,H},new[]{1,1,1,2,3},s+from);var h=Hero.One;int c0=Hero.Calls,d=0,e=0;bool up=false,off=false;
   while(end==null&&Time.time<300){World.Frame(1/60f);if(h.Guarding&&!up)d++;up=h.Guarding;if(h.Evades&&!off)e++;off=h.Evades;}StoryRun.Ended-=told;if(end=="won")won++;domes+=d;asides+=e;calls+=Hero.Calls-c0;if(d>0&&e>0&&Hero.Calls>c0)once++;}
  Ok($"AUTO, {n} fights: won {won}, in each {domes/(float)n:0.0} domes, {asides/(float)n:0.0} steps aside, {calls/(float)n:0.0} ultimates; all three seen in {once}",won>=n*.95f&&once>=n*.8f);
  StoryRun.Quit();Console.WriteLine(wrong==0?"night: ok":$"night: {wrong} WRONG");}
}
