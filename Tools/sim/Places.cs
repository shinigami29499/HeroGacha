using System;using System.Linq;using UnityEngine;
// places [seeds]: what the three columns give (Formation, Hero.Holds), one rule after the other: defense in the first, shared by all who stand there, attack in the second, mana in the third, the last two only behind somebody who stands.
public static partial class Sim{
 static void Places_(string[] a){int seeds=a.Length>1?int.Parse(a[1]):4,wrong=0;void Ok(string what,bool good){if(!good)wrong++;Console.WriteLine($"  {what} {(good?"ok":"WRONG")}");}
  int Of(Hero h,Fighter.Trait t){int with=t==Fighter.Trait.Attack?h.AttackStacks:h.DefenseStacks;Formation.Gives=false;int without=t==Fighter.Trait.Attack?h.AttackStacks:h.DefenseStacks;Formation.Gives=true;return with-without;}
  float Mana(Hero h,bool gives){Formation.Gives=gives;typeof(Hero).GetProperty("Power",System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance).SetValue(h,0f);float sum=0;for(int i=0;i<30;i++){foreach(var q in Fighter.All.ToArray())if(q.Alive)q.Leave(1);float was=h.Power;World.Frame(1/60f);float d=h.Power-was;if(d>0&&d<.0055f)sum+=d;}Formation.Gives=true;return sum;}
  for(int s=1;s<=seeds;s++){Console.WriteLine("seed "+s);Team_(Job.Warrior,Job.Warrior,Job.Warrior,Job.Warrior,Job.Healer);Start(s,true);Hero.Auto=false;Ready();for(int i=0;i<5;i++)Formation.Put(i,Hero.Team[i].job,new[]{1,2,2,1,3}[i]);foreach(var h in Hero.Team)h.Column=Formation.Of(h.Place,h.job);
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
  }Console.WriteLine(wrong==0?"places: ok":$"places: {wrong} WRONG");}
}
