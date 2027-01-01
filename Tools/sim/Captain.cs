using System;using System.Collections.Generic;using System.Linq;using UnityEngine;
// captain [seeds] [first seed]: each rule of Anselm (HeroCaptain.cs), one after the other, in a real fight that is arranged for it.
public static partial class Sim{
 static void Captain_(string[] a){int seeds=a.Length>1?int.Parse(a[1]):3,first=a.Length>2?int.Parse(a[2]):1;wrongs_=0;Offer_(Job.Captain);Offer_(Job.Priest);
  var k=Kit.Of(Job.Captain);
  Rule_("class",k.Class==Job.Knight&&k.hero=="Anselm"&&k.health>300&&k.block>.4f&&k.Own!=null,$"{k.Class}, {k.health} health, {k.block*100:0}% block");
  for(int s=first;s<first+seeds;s++){Console.WriteLine($"seed {s}");Team_(Job.Captain,Job.Warrior,Job.Priest,Job.Healer);Start(s,true);Ready();for(int i=0;i<60+(s%30+1)*17||i<3000&&(!Hero.Team[0].Alive||Fighter.All.Count(f=>f is Foe{Alive:true,Giant:false,Safe:false})<4);i++)World.Frame(1/60f);
   var cap=Hero.Team.Find(h=>h.job==Job.Captain);var war=Hero.Team.Find(h=>h.job==Job.Warrior);var pri=Hero.Team.Find(h=>h.job==Job.Priest);var tan=Hero.Team.Find(h=>h.job==Job.Healer);
   var foes=Fighter.All.OfType<Foe>().Where(f=>f.Alive&&!f.Giant).ToList();Hero.Auto=false;Foe.Tame=true;foreach(var f in foes)f.maxHealth=1e6f;
   if(cap==null||war==null||pri==null||tan==null){Console.WriteLine("  a hero is missing, not judged");continue;}
   void Nurse(){foreach(var h in Hero.Team)if(h.Alive){h.Leave(1);h.Unshell();}foreach(var f in foes)if(f.Alive)f.Leave(1);}
   void Go(float t){for(int i=0;i<t*60;i++){Nurse();World.Frame(1/60f);}}
   void Quiet(){foreach(var h in Hero.Team){h.Stand(30);}Go(.5f);}
   var by=foes[0];var blow=new Fighter.Strike{damage=40,weight=1,great=true};
   // loss of the one who is struck and of the captain, over six blows through the real path (no blocking: the shield is used up by Fend only)
   (float own,float cap_) Lose(Hero who,int n){float w0=who.Health,c0=cap.Health;for(int i=0;i<n;i++){Nurse();who.Leave(1);cap.Leave(1);w0=who.Health;c0=cap.Health;Hero.Plain=true;who.Hurt(by,blow,who.Drawn);Hero.Plain=false;World.Frame(1/60f);}return(w0-who.Health,c0-cap.Health);}
   Quiet();
   float ow=0,oc=0;for(int i=0;i<12;i++){var (x,y)=Lose(war,1);ow+=x;oc+=y;}
   float part=oc/Mathf.Max(.001f,ow+oc);
   Rule_("he takes a part for another hero",oc>0&&part>.15f&&part<.5f,$"the warrior lost {ow:0}, he {oc:0}: {part*100:0}% of it");
   float pw=0,pc=0;for(int i=0;i<12;i++){var (x,y)=Lose(pri,1);pw+=x;pc+=y;}
   Rule_("he takes all that would hit Celestia",pc>0&&pw<.5f,$"Celestia lost {pw:0}, he {pc:0}");
   Fighter.Landed=null;Foe.Tame=false;Hero.Held=null;}
  // the last ally: a fight of three, the healer is brought down
  Team_(Job.Captain,Job.Warrior,Job.Healer);Start(first,true);Ready();for(int i=0;i<400;i++)World.Frame(1/60f);{var cap=Hero.Team.Find(h=>h.job==Job.Captain);var war=Hero.Team.Find(h=>h.job==Job.Warrior);var tan=Hero.Team.Find(h=>h.job==Job.Healer);Hero.Auto=false;Foe.Tame=true;var foes=Fighter.All.OfType<Foe>().Where(f=>f.Alive&&!f.Giant).ToList();foreach(var f in foes)f.maxHealth=1e6f;var by=foes[0];
   void Nurse(){foreach(var h in Hero.Team)if(h.Alive){h.Leave(1);}foreach(var f in foes)if(f.Alive)f.Leave(1);}
   Fighter.Strike big=new Fighter.Strike{damage=1e6f,weight=1,great=true};for(int i=0;i<10&&tan.Alive;i++){Hero.Plain=true;tan.Hurt(by,big,tan.Drawn);Hero.Plain=false;for(int j=0;j<100;j++){foreach(var f in foes)if(f.Alive)f.Leave(1);World.Frame(1/60f);}}
   if(tan.Alive||!war.Alive||!cap.Alive)Console.WriteLine("  the healer could not be brought down, last ally not judged");
   else{cap.Leave(1);war.Leave(1);float w0=war.Health,c0=cap.Health;for(int i=0;i<12;i++){cap.Leave(1);war.Leave(1);w0=war.Health;c0=cap.Health;Hero.Plain=true;war.Hurt(by,new Fighter.Strike{damage=40,weight=1,great=true},war.Drawn);Hero.Plain=false;World.Frame(1/60f);if(war.Health<w0-.01f)break;}
    float lw=w0-war.Health,lc=c0-cap.Health;Rule_("the last ally takes nothing, he takes it all",lw<.01f&&lc>0,$"the warrior lost {lw:0}, he {lc:0}");
    for(int i=0;i<8&&cap.Alive;i++){Hero.Plain=true;cap.Hurt(by,big,cap.Drawn);Hero.Plain=false;for(int j=0;j<100;j++){foreach(var f in foes)if(f.Alive)f.Leave(1);World.Frame(1/60f);}}for(int j=0;j<10;j++){foreach(var f in foes)if(f.Alive)f.Leave(1);World.Frame(1/60f);}
    if(cap.Alive)Console.WriteLine("  he could not be brought down, not judged");else{float got=0;for(int i=0;i<8&&got<=0;i++){war.Leave(1);for(int j=0;j<30;j++)World.Frame(1/60f);war.Leave(1);w0=war.Health;Hero.Plain=true;war.Hurt(by,new Fighter.Strike{damage=40,weight=1,great=true},war.Drawn);Hero.Plain=false;got=w0-war.Health;}Rule_("when he has fallen the ally is hurt again",got>0,$"the warrior lost {got:0}");}}
  }
  // the ultimate and the company: a fresh fight, the numbers alone
  Team_(Job.Captain,Job.Warrior,Job.Healer);Start(first,true);Ready();var c2=Hero.Team.Find(h=>h.job==Job.Captain);Hero.Auto=false;Foe.Tame=true;
  for(int u=1;u<=5;u++){if(u==4)Console.WriteLine($"  company before the fourth use: {c2.Company.Count} soldiers, {c2.Company.Count(x=>!x.alive)} down");int p0=Hero.CapPlanted;c2.Fill();c2.Ask();int after=0;for(int i=0;i<900&&after<100;i++){if(Hero.CapPlanted>p0)after++;foreach(var h in Hero.Team)if(h.Alive)h.Leave(1);foreach(var f in Fighter.All)if(f is Foe{Alive:true})f.Leave(1);World.Frame(1/60f);}
   if(u==3)Rule_("company after the third use",c2.Company.Count==10&&c2.Company.Count(x=>x.rank==Hero.Rank_.Captain)==1&&c2.Company.Count(x=>x.rank==Hero.Rank_.Mage)>0,$"{c2.Company.Count} soldiers, {c2.Company.Count(x=>x.rank==Hero.Rank_.Captain)} captain");
   if(u==1)Rule_("company after the first use",c2.Company.Count==3&&c2.Company.All(x=>x.rank is Hero.Rank_.Sword or Hero.Rank_.Spear),$"{c2.Company.Count} soldiers, spears planted {Hero.CapPlanted}, power {c2.Power:0.0}");
   if(u==2)Rule_("company after the second use",c2.Company.Count==5&&c2.Company.Any(x=>x.rank==Hero.Rank_.Mage),$"{c2.Company.Count} soldiers, spears planted {Hero.CapPlanted}, power {c2.Power:0.0}");
   if(u==3){c2.Fall_(0);c2.Fall_(8);c2.Fall_(9);c2.Fall_(4);}
   if(u==4){bool rose=c2.Company.Count(x=>!x.alive)==1&&c2.Company[4].alive&&!c2.Company[0].alive;Rule_("the fourth use raises three, highest rank first",rose||false,$"{c2.Company.Count(x=>!x.alive)} still down; captain up {c2.Company[9].alive}, mage up {c2.Company[8].alive}, sword 0 up {c2.Company[0].alive}");}}
  var b3=Hero.Plant_(3);var b6=Hero.Plant_(6);Rule_("the buff grows after the third use",b6.guard>b3.guard&&b6.shell>b3.shell&&Hero.Plant_(99).guard==Hero.PlantGuardMost&&Hero.Plant_(99).shell<=Hero.PlantShellMost+.001f,$"use 3: {b3.guard} stacks, {b3.shell*100:0}%; use 6: {b6.guard} stacks, {b6.shell*100:0}%");
  // the bodies of the soldiers: called onto the court, they fight, enemies hurt them, they fall and the fourth use raises them (Follower.cs); the company follows the bodies
  {Team_(Job.Captain,Job.Warrior,Job.Healer);Start(first,true);Ready();for(int i=0;i<400;i++)World.Frame(1/60f);var cp=Hero.Team.Find(h=>h.job==Job.Captain);Hero.Auto=false;int team0=Hero.Team.Count;
   Follower[] Men()=>Fighter.All.OfType<Follower>().Where(f=>f.Alive).ToArray();
   void Step(float sec,bool nurse){for(int i=0;i<sec*60;i++){foreach(var h in Hero.Team)if(h.Alive)h.Leave(1);if(nurse)foreach(var m in Men())m.Leave(1);World.Frame(1/60f);}}
   void Plant(){int p0=Hero.CapPlanted;cp.Fill();cp.Ask();for(int i=0;i<600&&Hero.CapPlanted==p0;i++)World.Frame(1/60f);Step(1.6f,true);}
   bool InStep(){for(int i=0;i<cp.Company.Count;i++){var b=i<cp.Troop.Count?cp.Troop[i]:null;if(!b){if(cp.Company[i].alive)return false;continue;}if(b.Alive!=cp.Company[i].alive)return false;}return true;}
   Plant();var m1=Men();Rule_("first use puts three soldiers on the court",m1.Length==3&&cp.Company.Count==3&&m1.All(m=>m.Camp<0&&m.owner==cp)&&Hero.Team.Count==team0&&InStep(),$"{m1.Length} bodies, company {cp.Company.Count}, team {Hero.Team.Count} of {team0}, in step {InStep()}");
   Plant();Rule_("second use: five",Men().Length==5&&cp.Company.Count==5&&InStep(),$"{Men().Length} bodies");
   Plant();var m3=Men();Rule_("third use: ten, one of them the captain, each rank in its body",m3.Length==10&&m3.Count(m=>m.rank==Hero.Rank_.Captain)==1&&m3.Count(m=>m.rank==Hero.Rank_.Mage)==4&&InStep()&&Enumerable.Range(0,10).All(i=>cp.Troop[i].rank==cp.Company[i].rank),$"{m3.Length} bodies, {m3.Count(m=>m.rank==Hero.Rank_.Captain)} captain, {m3.Count(m=>m.rank==Hero.Rank_.Mage)} mages");
   var sword=m3.First(m=>m.rank==Hero.Rank_.Sword);var mage=m3.First(m=>m.rank==Hero.Rank_.Mage);var spear=m3.First(m=>m.rank==Hero.Rank_.Spear);var chief=m3.First(m=>m.rank==Hero.Rank_.Captain);var knight=Kit.Of(Job.Knight);
   Rule_("health is a share of a knight's",About_(sword.maxHealth,.30f*knight.health*cp.Grown,.5)&&About_(mage.maxHealth,.16f*knight.health*cp.Grown,.5)&&About_(chief.maxHealth,.60f*knight.health*cp.Grown,.5),$"sword {sword.maxHealth:0.0}, spear {spear.maxHealth:0.0}, mage {mage.maxHealth:0.0}, captain {chief.maxHealth:0.0}; blows {sword.hit:0.00}, {spear.hit:0.00}, {mage.hit:0.00}, {chief.hit:0.00}");
   // a real fight: the heroes stand by, the soldiers and the enemies fight; one sword is nearly down
   int sh=0,fh=0,hs=0,sd=0,blows0=Follower.Blows,shots0=Follower.Shots,falls0=Follower.Falls;Fighter.Landed=(who,by,st)=>{if(by is Follower&&who is Foe)sh++;if(by is Foe&&who is Follower)fh++;if(by is Hero&&who is Follower)hs++;if(by is Follower&&who is Hero)sd++;};
   sword.Leave(.15f);float far0=Fighter.All.OfType<Foe>().Count(f=>f.Alive);Step(40,false);Fighter.Landed=null;
   Rule_("the soldiers hit enemies, by hand and the mages from afar",sh>0&&Follower.Blows>blows0&&Follower.Shots>shots0,$"{sh} hits on enemies, {Follower.Blows-blows0} blows, {Follower.Shots-shots0} shots");
   Rule_("enemies hit the soldiers and one falls",fh>0&&Follower.Falls>falls0&&cp.Company.Count(x=>!x.alive)>0,$"{fh} hits on soldiers, {Follower.Falls-falls0} fell, {cp.Company.Count(x=>!x.alive)} down");
   Rule_("no hero hurts a soldier, no soldier a hero",hs==0&&sd==0,$"{hs} hero blows on soldiers, {sd} soldier blows on heroes");
   Rule_("the company follows the bodies",InStep()&&cp.Company.Count==10,$"in step {InStep()}, {cp.Company.Count(x=>!x.alive)} down of {cp.Company.Count}");
   // the fourth use raises three of the fallen, the highest rank first
   cp.Fall_(0);cp.Fall_(3);cp.Fall_(8);cp.Fall_(9);Step(.2f,false);int d0=cp.Company.Count(x=>!x.alive);var downRanks=cp.Company.Select((x,i)=>(x,i)).Where(t=>!t.x.alive).OrderByDescending(t=>t.x.rank).Take(3).Select(t=>t.i).ToList();int ret0=Follower.Returns;
   Plant();int d1=cp.Company.Count(x=>!x.alive);bool hi=downRanks.All(i=>cp.Company[i].alive&&cp.Troop[i]&&cp.Troop[i].Alive);var back=downRanks.Select(i=>cp.Troop[i]).Where(b=>b).ToList();
   Rule_("the fourth use brings three back, highest rank first, with full health",d0-d1==3&&hi&&InStep()&&Follower.Returns-ret0==3&&back.All(b=>b.Health>b.maxHealth*.9f&&b.Camp<0),$"{d0} down, {d1} down after, {Follower.Returns-ret0} returned, alive {hi}, in step {InStep()}");
   Fighter.Landed=null;}
  // no counter after a block
  Team_(Job.Captain,Job.Warrior,Job.Healer);Start(first,true);Ready();for(int i=0;i<400;i++)World.Frame(1/60f);var c3=Hero.Team.Find(h=>h.job==Job.Captain);Hero.Auto=false;Foe.Tame=true;var foe3=Fighter.All.OfType<Foe>().First(f=>f.Alive&&!f.Giant);int q0=Hero.Answered;for(int i=0;i<6;i++){c3.Fend(foe3,true,false);for(int j=0;j<90;j++)World.Frame(1/60f);}
  Rule_("no counter after a block",Hero.Answered==q0,$"{Hero.Answered-q0} counters in six blocks");
  Console.WriteLine(wrongs_==0?"captain: everything ok":$"captain: {wrongs_} WRONG");}
 // priest [seeds]: Tansy's Rejuvenation and new ultimate, Celestia's ultimate for the whole team (Celeste.cs, HolyHero.cs).
 static void Priest_(string[] a){int first=a.Length>2?int.Parse(a[2]):1;wrongs_=0;Offer_(Job.Priest);
  var t=Kit.Of(Job.Healer);var c=Kit.Of(Job.Priest);
  Rule_("class",t.hero=="Tansy"&&t.second==Kit.Second.Herbs&&c.hero=="Celestia"&&c.Class==Job.Healer&&c.second==Kit.Second.Sanctuary&&c.Own!=null,$"{t.hero} {t.second}, {c.hero} {c.Class} {c.second}");
  Fighter.Strike big=new Fighter.Strike{damage=1e6f,weight=1,great=true};
  Hero Fresh(Job main,params Job[] rest){Team_(new[]{main}.Concat(rest).ToArray());Start(first,true);Ready();for(int i=0;i<400;i++)World.Frame(1/60f);Hero.Auto=false;Foe.Tame=true;foreach(var f in Fighter.All.OfType<Foe>())f.maxHealth=1e6f;foreach(var h in Hero.Team)h.Stand(90);return Hero.Team.Find(h=>h.job==main);}
  void Calm(float sec,Action each=null,bool still=false){bool was=Hero.Plain;Hero.Plain=was||still;for(int i=0;i<sec*60;i++){foreach(var f in Fighter.All.OfType<Foe>())if(f.Alive)f.Leave(1);each?.Invoke();World.Frame(1/60f);}Hero.Plain=was;}
  void Down(Hero h,Fighter by){for(int i=0;i<10&&h.Alive;i++){Hero.Plain=true;h.Hurt(by,big,h.Drawn);Hero.Plain=false;Calm(1.5f);}}
  // Rejuvenation: stacks with their own times, 5 health a second each
  {Fresh(Job.Knight,Job.Warrior);Hero.Plain=true;var war=Hero.Team.Find(h=>h.job==Job.Knight);float x5=Celeste.Rejuv*Kit.Of(Job.Healer).healing;war.Leave(.4f);float h0=war.Health;war.Rejuvenate(1);Calm(2,null,true);float got1=war.Health-h0;war.Rejuvenate(1);int two=war.Rejuvenated;Calm(1.2f,null,true);float h1=war.Health;Calm(2,null,true);float got2=war.Health-h1;
   Rule_("Rejuvenation: 5 a second for each stack",two==2&&Mathf.Abs(got1-2*x5)<x5*.4f&&got2>got1*1.4f&&got2<got1*2.4f,$"one stack 2 s: {got1:0.0} (want {2*x5:0.0}), two stacks 2 s: {got2:0.0} (want {4*x5:0.0})");
   Calm(2,null,true);int left=war.Rejuvenated;Calm(3,null,true);int gone=war.Rejuvenated;Rule_("each stack runs out by itself",left==1&&gone==0,$"stacks: {two} then {left} then {gone}");
   for(int i=0;i<9;i++)war.Rejuvenate(1);Rule_("at most "+Celeste.RejuvMost+" stacks",war.Rejuvenated==Celeste.RejuvMost,$"{war.Rejuvenated} stacks after nine"); Hero.Plain=false;}
  // Tansy's ultimate: nobody rises, nobody is healed outright, everybody gets the buff
  {var tan=Fresh(Job.Healer,Job.Warrior,Job.Knight);var kn=Hero.Team.Find(h=>h.job==Job.Warrior);var war=Hero.Team.Find(h=>h.job==Job.Knight);var by=Fighter.All.OfType<Foe>().First(f=>f.Alive);Down(kn,by);war.Leave(.5f);float w0=war.Health;int b0=Hero.Brews;tan.Pray(true);Calm(.2f,null,true);float w1=war.Health;Calm(1.5f,null,true);
   Rule_("Tansy's ultimate: no revival, no outright heal",!kn.Alive&&Hero.Brews==b0+1&&w1-w0<5,$"the knight alive {kn.Alive}, the warrior {w0:0} to {w1:0}");
   Rule_("Tansy's ultimate: Rejuvenation, defense stacks and a barrier for all",war.Rejuvenated>=Celeste.BrewRejuv&&war.LightBarrier>0&&war.DefenseStacks>=Celeste.ScreenStacks,$"{war.Rejuvenated} stacks of Rejuvenation, barrier {war.LightBarrier:0}, {war.DefenseStacks} defense stacks");}
  // Celestia's ultimate: every fallen ally returns, every ally who stands is healed
  {var pri=Fresh(Job.Priest,Job.Warrior,Job.Knight,Job.Healer);var war=Hero.Team.Find(h=>h.job==Job.Warrior);var kn=Hero.Team.Find(h=>h.job==Job.Knight);var tan=Hero.Team.Find(h=>h.job==Job.Healer);var by=Fighter.All.OfType<Foe>().First(f=>f.Alive);Down(kn,by);Down(war,by);tan.Leave(.3f);float t0=tan.Health;int r0=Hero.Returns;pri.Pray(true);Calm(5);
   Rule_("Celestia's ultimate raises every fallen ally",kn.Alive&&war.Alive&&Hero.Returns==r0+2,$"knight {kn.Alive}, warrior {war.Alive}, {Hero.Returns-r0} returns");
   Rule_("and heals every ally who stands",tan.Health-t0>=tan.maxHealth*Celeste.TeamMend*.9f,$"Tansy {t0:0} to {tan.Health:0} of {tan.maxHealth:0}");}
  // Tansy as a supporter: class label, and Spare Tonic (every third attack: one random stack of attack, attack speed or defense on all allies, each with its own time)
  {Rule_("Tansy is a supporter, Celestia a healer",t.Class==Job.Supporter&&t.Far&&t.reach>=Stats.LongRange&&c.Class==Job.Healer,$"{t.hero} {t.Class} reach {t.reach}, {c.hero} {c.Class}");
   var tan=Fresh(Job.Healer,Job.Knight,Job.Warrior);Hero.Auto=true;Hero.Plain=false;int t0=Hero.Thirds;var k0=(int[])tan.Tonics.Clone();int most=0,seen=0;var kinds=new int[3];var ally=Hero.Team.Find(h=>h.job==Job.Knight);int ends=0;
   for(int i=0;i<120*60;i++){foreach(var f in Fighter.All.OfType<Foe>())if(f.Alive)f.Leave(1);foreach(var h in Hero.Team)if(h.Alive)h.Leave(1);World.Frame(1/60f);if(i%6==0){int n=ally.AttackStacks+ally.SpeedStacks+ally.DefenseStacks;most=Mathf.Max(most,n);}}
   int thirds=Hero.Thirds-t0;for(int i=0;i<3;i++)kinds[i]=tan.Tonics[i]-k0[i];int given=kinds.Sum();
   Rule_("Spare Tonic: one stack for every third attack, of every kind",thirds>=10&&given==thirds&&kinds.All(x=>x>0),$"{thirds} third attacks, {given} stacks given: attack {kinds[0]}, speed {kinds[1]}, defense {kinds[2]}");
   Rule_("every ally gets them, and they pile up with a time of their own",most>=3,$"the knight had {most} stacks at most");
   Hero.Auto=false;Hero.Plain=true;for(int i=0;i<(int)((Celeste.TonicTime+1.5f)*60);i++){foreach(var f in Fighter.All.OfType<Foe>())if(f.Alive)f.Leave(1);World.Frame(1/60f);}
   Rule_("each stack runs out by itself",ally.AttackStacks+ally.SpeedStacks+ally.DefenseStacks==0,$"{ally.AttackStacks+ally.SpeedStacks+ally.DefenseStacks} stacks left {Celeste.TonicTime+1.5f:0.0} s after the last");Hero.Plain=false;}
  Console.WriteLine(wrongs_==0?"priest: everything ok":$"priest: {wrongs_} WRONG");}
}
