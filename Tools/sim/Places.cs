using System;using System.Linq;using UnityEngine;
// places [seeds]: what the three columns give (Formation, Hero.Holds), one rule after the other: defense in the first, shared by all who stand there, attack in the second, mana in the third, the last two only behind somebody who stands.
public static partial class Sim{
 static void Places_(string[] a){int seeds=a.Length>1?int.Parse(a[1]):4,wrong=0;void Ok(string what,bool good){if(!good)wrong++;Console.WriteLine($"  {what} {(good?"ok":"WRONG")}");}
  int Of(Hero h,Fighter.Trait t){int with=t==Fighter.Trait.Attack?h.AttackStacks:h.DefenseStacks;Formation.Gives=false;int without=t==Fighter.Trait.Attack?h.AttackStacks:h.DefenseStacks;Formation.Gives=true;return with-without;}
  float Mana(Hero h,bool gives){Formation.Gives=gives;typeof(Hero).GetProperty("Power",System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance).SetValue(h,0f);float sum=0;for(int i=0;i<30;i++){foreach(var q in Fighter.All.ToArray())if(q.Alive)q.Leave(1);float was=h.Power;World.Frame(1/60f);float d=h.Power-was;if(d>0&&d<.0055f)sum+=d;}Formation.Gives=true;return sum;}
  for(int s=1;s<=seeds;s++){Console.WriteLine("seed "+s);Team_(Job.Warrior,Job.Warrior,Job.Warrior,Job.Warrior,Job.Healer);Start(s,true);Hero.Auto=false;Ready();Formation.Restore(new[]{1,2,2,1,3});foreach(var h in Hero.Team)h.Column=Arena.Stands(h.Slot);
   Hero front=Hero.Team[0],mid=Hero.Team[1],other=Hero.Team[2],second=Hero.Team[3],back=Hero.Team[4];while(!Arena.Fighting)World.Frame(1/60f);foreach(var h in Hero.Team)h.Leave(1);
   Ok($"first column, two of them: each {Of(front,Fighter.Trait.Defense)} defense, {Of(front,Fighter.Trait.Attack)} attack",Of(front,Fighter.Trait.Defense)==Formation.FrontStacks/2&&Of(second,Fighter.Trait.Defense)==Formation.FrontStacks/2&&Of(front,Fighter.Trait.Attack)==0);
   Ok($"second column: {Of(mid,Fighter.Trait.Defense)} defense, {Of(mid,Fighter.Trait.Attack)} attack",Of(mid,Fighter.Trait.Defense)==0&&Of(mid,Fighter.Trait.Attack)==Formation.MiddleStacks);
   Ok($"third column: {Of(back,Fighter.Trait.Defense)} defense, {Of(back,Fighter.Trait.Attack)} attack",Of(back,Fighter.Trait.Defense)==0&&Of(back,Fighter.Trait.Attack)==0);
   float more=Mana(back,true)/Math.Max(1e-6f,Mana(back,false));Ok($"third column: {more:0.00} times the mana",Math.Abs(more-1-Formation.BackMana)<.06f);
   void Fall(Hero h)=>h.Take(Fighter.All.OfType<Foe>().First(f=>f.Alive),new Fighter.Strike{damage=9999,push=0},h.transform.position);
   Fall(front);Ok($"one of two in front has fallen: the second column still has {Of(mid,Fighter.Trait.Attack)}, who is left in front {Of(second,Fighter.Trait.Defense)} defense, she herself {front.DefenseStacks}",Of(mid,Fighter.Trait.Attack)==Formation.MiddleStacks&&Of(second,Fighter.Trait.Defense)==Formation.FrontStacks&&front.DefenseStacks==0);
   Fall(second);Ok($"nobody left in front: the second column has {Of(mid,Fighter.Trait.Attack)}, the third still holds behind it {back.Holds}",Of(mid,Fighter.Trait.Attack)==0&&back.Holds);
   Fall(mid);Fall(other);Ok($"nobody left before the third: holds {back.Holds}",!back.Holds);
   front.Rise(1,false);Ok($"the front is raised: {Of(front,Fighter.Trait.Defense)} defense, the third holds {back.Holds}",Of(front,Fighter.Trait.Defense)==Formation.FrontStacks&&back.Holds);
  }
  // At most three in a column, whoever stands in the team and whatever was saved.
  var jobs=new Job?[]{null,Job.Warrior,Job.Assassin,Job.Healer};int teams=0,over=0,odd=0,lost=0,moved=0;var had=Formation.Saved();
  for(int n=0;n<1024;n++){var t=new Job?[5];for(int i=0,x=n;i<5;i++,x/=4)t[i]=jobs[x%4];for(int m=0;m<1024;m+=n%7+1){var c=new int[5];for(int i=0,x=m;i<5;i++,x/=4)c[i]=x%4;Formation.Restore(c);var at=Formation.Lay(t);teams++;
    for(int k=1;k<=3;k++)if(at.Count(q=>q==k)>Formation.Most)over++;for(int i=0;i<5;i++){if(t[i]is{}j?!Formation.Allowed(j,at[i]):at[i]!=0)odd++;if(t[i]is{}q&&Formation.Allowed(q,c[i])&&at[i]!=c[i]&&at.Count(v=>v==c[i])<Formation.Most)lost++;}}}
  Ok($"{teams} teams with saved columns: more than three {over}, in a wrong column {odd}, moved without need {lost}",over+odd+lost==0);
  var usual=new Job?[]{Job.Warrior,Job.Warrior,Job.Warrior,Job.Warrior,Job.Healer};string Now()=>string.Join(" ",Formation.Lay(Progress.Team));Formation.Restore(new int[5]);Progress.Team=usual;Ok($"the usual team stands {Now()}",Now()=="1 1 1 2 3");
  Ok("a fourth one is refused, and so is a class that may not stand there",!Formation.Fits(3,Job.Warrior,1)&&!Formation.Put(3,Job.Warrior,1)&&!Formation.Put(4,Job.Healer,1)&&Now()=="1 1 1 2 3");
  Ok($"one steps back, nobody else moves",Formation.Put(0,Job.Warrior,2)&&Now()=="2 1 1 2 3");Ok("then there is room",Formation.Fits(3,Job.Warrior,1)&&Formation.Put(3,Job.Warrior,1)&&Now()=="2 1 1 1 3");
  Ok($"two exchange their columns ({Now()})",Formation.Swap(0,1)&&Now()=="1 2 1 1 3");Ok("not if one of them may not stand there",!Formation.Swap(0,4)&&Now()=="1 2 1 1 3"&&!Formation.Swap(2,2));
  Progress.Team=new Job?[]{Job.Warrior,null,Job.Warrior,Job.Healer,null};Formation.Restore(new[]{2,1,1,3,0});Start(1,false);Ready();Ok($"an empty place moves nobody's column ({string.Join(" ",Hero.Team.Select(h=>h.Column))})",string.Join(" ",Hero.Team.Select(h=>h.Column))=="1 1 3");
  Formation.Restore(new[]{2,1,1,3,0});for(int i=0;i<3;i++)World.Frame(1/60f);Ok($"a change between the rounds counts at once ({string.Join(" ",Hero.Team.Select(h=>h.Column))})",string.Join(" ",Hero.Team.Select(h=>h.Column))=="2 1 3");
  var warriors=new Job?[]{Job.Warrior,Job.Healer,null,Job.Healer,null};Progress.Team=warriors;Formation.Restore(new[]{1,3,0,3,0});Ok("two in one column exchange their places",Formation.Swap(1,3)&&Now()=="1 3 0 3 0");Progress.Team=usual;Formation.Restore(had);
  // The same as the part "columns" of the play check in Unity (Autopilot.cs), with its team of five classes.
  var five=new Job?[]{Job.Knight,Job.Warrior,Job.Assassin,Job.Mage,Job.Healer};foreach(var (c,want) in new[]{(new[]{3,0,0,0,1},"1 1 2 3 3"),(new[]{2,2,2,2,3},"2 2 2 3 3"),(new[]{2,2,1,2,3},"2 2 1 2 3"),(new int[5],"1 1 2 3 3")}){Formation.Restore(c);string got=string.Join(" ",Formation.Lay(five));Ok($"five classes, chosen {string.Join(" ",c)}: stand {got}",got==want);}Formation.Restore(new int[5]);
  Console.WriteLine(wrong==0?"places: ok":$"places: {wrong} WRONG");}
}
