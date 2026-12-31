using System;using System.Collections.Generic;using System.Linq;using UnityEngine;
// stacks [seeds]: the rules of attack and defense in stacks (Assets/Game/Stacks.cs), one by one, with five Lins and without the columns, so that nobody else gives any.
public static partial class Sim{
 static void Heat_(Hero h,int n){var ends=(float[])typeof(Hero).GetField("ends",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance).GetValue(h);for(int i=0;i<ends.Length;i++)ends[i]=i<n?Time.time+4:0;}          // Rising Flame as after so many hits
 static void Stacks_(string[] a){Formation.Gives=false;int seeds=a.Length>1?int.Parse(a[1]):4,wrong=0;void Ok(string what,bool good){if(!good)wrong++;Console.WriteLine($"  {what} {(good?"ok":"WRONG")}");}
  bool Is(double x,double y,double e=.0005)=>Math.Abs(x-y)<e;const Fighter.Trait At=Fighter.Trait.Attack,De=Fighter.Trait.Defense;
  for(int s=1;s<=seeds;s++){Console.WriteLine("seed "+s);Team_(Job.Warrior,Job.Warrior,Job.Warrior,Job.Warrior,Job.Warrior);Start(s,false);Ready();Hero.Auto=false;Arena.Jump(3);Run_until(()=>Arena.Fighting);
   var f=Fighter.All.OfType<Foe>().First(x=>x.Alive&&!x.Giant&&x.job==Job.Warrior);Hero h=Hero.Team[0],g=Hero.Team[1];foreach(var q in Hero.Team){q.Leave(1);Heat_(q,0);}f.maxHealth*=50;f.Leave(1);          // so that no blow of the others ends the check
   
   var list=new Fighter.State[Fighter.MostStates];Fighter.State[] Signs(Fighter who)=>list.Take(who.States(list)).Where(q=>q.what>=Fighter.Mark.AttackUp).ToArray();
   void Go(float t){for(float u=0;u<t;u+=1/60f){foreach(var q in Fighter.All.ToArray())if(q.Alive)q.Leave(1);World.Frame(1/60f);}}
   // what one stack is worth, on the damage itself
   float whole=f.Open,own=h.Open;f.Grant(Fighter.Source.DefenseBreak,h,De,-3,4);h.Grant(Fighter.Source.Riposte,g,De,5,4);h.Grant(Fighter.Source.DragonBlessing,g,At,3,4);
   Ok($"3 defense down: {f.Open/whole:0.00} of a hit, 5 defense up: {h.Open/own:0.00} after the {(1-h.Kit.soak)*100:0} % of the class, 3 attack up: {h.Dealt:0.00}",Is(f.Open/whole,1.3)&&Is(h.Open/own,.5)&&Is(own,h.Kit.soak)&&Is(h.Dealt,1.3));
   float was=f.Health;f.Take(h,new Fighter.Strike{damage=10,push=0},f.transform.position);float lost=was-f.Health;f.Leave(1);Ok($"a hit of 10 takes {lost:0.00}",Is(lost,10*whole*1.3*1.3,.01));
   var sf=Signs(f);var sh=Signs(h);Ok($"signs: {string.Join(", ",sf.Concat(sh).Select(q=>$"{q.what} {q.count} {q.left:0.0}/{q.full:0.0} s"))}",sf.Length==1&&sf[0].what==Fighter.Mark.DefenseDown&&sf[0].count==3&&sh.Any(q=>q.what==Fighter.Mark.AttackUp)&&sh.Any(q=>q.what==Fighter.Mark.DefenseUp&&q.count==5));
   // renewing, adding, cancelling
   f.Cleanse();f.Grant(Fighter.Source.DefenseBreak,h,De,-3,2);Go(1);f.Grant(Fighter.Source.DefenseBreak,h,De,-3,2);int same=f.DefenseStacks;Go(1.5f);int held=f.DefenseStacks;Go(.7f);int gone=f.DefenseStacks;Ok($"the same skill of the same hero renews: {same}, still {held} after 2.5 s, {gone} after 3.2 s",same==-3&&held==-3&&gone==0);
   f.Grant(Fighter.Source.DefenseBreak,h,De,-3,4);f.Grant(Fighter.Source.DefenseBreak,g,De,-2,2);int two=f.DefenseStacks;f.Grant(Fighter.Source.Riposte,f,De,2,1);int left=f.DefenseStacks;Go(1.2f);int back=f.DefenseStacks;Go(1);int one=f.DefenseStacks;Ok($"two givers add up to {two}, 2 up leaves {left}, each portion leaves by itself: {back}, then {one}",two==-5&&left==-3&&back==-5&&one==-3);
   f.Cleanse();f.Grant(Fighter.Source.DefenseBreak,h,De,-2,4);f.Grant(Fighter.Source.Riposte,f,De,2,4);Ok($"2 up and 2 down: {f.DefenseStacks}, no sign",f.DefenseStacks==0&&Signs(f).Length==0);
   // limits
   f.Cleanse();f.Grant(Fighter.Source.Riposte,f,De,0,0);float bare=f.Open;f.Grant(Fighter.Source.Riposte,f,De,90,4);f.Grant(Fighter.Source.Howl,f,At,90,4);int du=f.DefenseStacks,au=f.AttackStacks;float walled=f.Open/bare,most_=f.Dealt;f.Grant(Fighter.Source.Riposte,f,De,-90,4);f.Grant(Fighter.Source.Howl,f,At,-90,4);int dd=f.DefenseStacks,ad=f.AttackStacks;Ok($"limits: attack {au} and {ad}, defense {du} and {dd}; a hit keeps {walled:0.00} under full defense, deals {f.Dealt:0.00} to {most_:0.00}",au==10&&ad==-10&&du==10&&dd==-10&&Is(walled,.1)&&Is(f.Dealt,.1)&&Is(most_,2));
   // cleanse
   f.Cleanse();bool clean=f.DefenseStacks==0&&f.AttackStacks==0;f.Grant(Fighter.Source.Riposte,f,De,1,4);f.Grant(Fighter.Source.DefenseBreak,h,De,-3,4);f.Weaken(g,3);bool had=f.Cleanse();Ok($"cleanse takes the bad ones only: {f.DefenseStacks} defense, {f.AttackStacks} attack",clean&&had&&f.DefenseStacks==1&&f.AttackStacks==0&&!f.Cleanse());f.Grant(Fighter.Source.Riposte,f,De,0,0);
   // burn and bleed stay as they are
   float Withers(bool strong){f.Cleanse();h.Grant(Fighter.Source.DragonBlessing,g,At,strong?10:0,9);f.Grant(Fighter.Source.DefenseBreak,h,De,strong?-6:0,9);float sum=0;Fighter.Withered=(w,b,m,k)=>{if(w==f&&k is Texts.Kind.Bleed)sum+=m;};f.Bleed(h,2);for(int i=0;i<60;i++){foreach(var q in Hero.Team)q.Leave(1);f.Leave(1);World.Frame(1/60f);}Fighter.Withered=null;return sum;}
   float calm=Withers(false),wild=Withers(true);h.Grant(Fighter.Source.DragonBlessing,g,At,0,0);f.Cleanse();Ok($"bleed takes {calm:0.0} a second without and {wild:0.0} with stacks",Is(calm,wild,.4)&&calm>1);
   // Lin: one stack a hit, five at most, each with its own 4 s
   f.Cleanse();h.Leave(1);Heat_(h,0);Hero.Held=h;          // she strikes nothing of her own meanwhile
   void Lands(){var m=typeof(Hero).GetMethod("Kindled",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance);m.Invoke(h,null);}
   Lands();int first=h.Stacks;Go(2);Lands();int second=h.Stacks;Go(2.2f);int older=h.Stacks;Go(2);int none=h.Stacks;Ok($"a hit gives {first}, another 2 s later {second}; 4.2 s after the first {older}, 6.2 s after it {none}",first==1&&second==2&&older==1&&none==0);
   for(int i=0;i<5;i++){Lands();Go(.5f);}int five=h.Stacks;Lands();Go(1.7f);int after=h.Stacks;Ok($"five hits {five}; a sixth renews nothing: {after} after the first ran out",five==5&&after==4);
   Heat_(h,0);for(int i=0;i<900&&h.DefenseStacks!=0;i++){foreach(var q in Hero.Team)q.Leave(1);World.Frame(1/60f);}          // a Sanctuary of Celestia from before is over
   Hero.Held=null;h.Leave(1);Heat_(h,5);int flame=h.AttackStacks;h.Leave(.2f);int both=h.AttackStacks,guard=h.DefenseStacks;h.Grant(Fighter.Source.DragonBlessing,g,At,3,4);h.Grant(Fighter.Source.Sanctuary,g,De,5,4);int most=h.AttackStacks,shield=h.DefenseStacks;Heat_(h,0);h.Leave(1);int rest=h.AttackStacks,rest2=h.DefenseStacks;
   Ok($"Lin: 5 stacks {flame}, at 20 % health {both} attack and {guard} defense, with blessing and Sanctuary {most} and {shield}, without her own {rest} and {rest2}",flame==0&&both==4&&guard==4&&most==7&&shield==9&&rest==3&&rest2==5);
   h.Leave(.01f);h.Take(f,new Fighter.Strike{damage=9999,push=0},h.transform.position);bool down=!h.Alive&&h.AttackStacks==0;h.Rise(1,false);Ok($"whoever falls and comes back has none ({h.AttackStacks}, {h.DefenseStacks})",down&&h.AttackStacks==0&&h.DefenseStacks==0);}
  Console.WriteLine(wrong==0?"stacks: ok":$"stacks: {wrong} WRONG");}
}
