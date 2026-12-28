using System;using System.Linq;using UnityEngine;
// aimed <seeds>: an ultimate goes where the player sends it. Lin lands at the place, never farther than her reach and never off the field; Lielle strikes the enemy nearest to the finger, not the weakest; a tap still chooses by itself; Celestia cannot be aimed.
public static partial class Sim{
 static void Aimed(string[] a){int bad=0;void Say(string what,bool ok){if(!ok)bad++;Console.WriteLine(what+(ok?" ok":" WRONG"));}int land=0,edge=0,near=0,taps=0,runs=int.Parse(a[1]);float worst=0;
  static void Go(int n){for(int i=0;i<n;i++)World.Frame(1/60f);}
  for(int s=1;s<=runs;s++){Start(s,true);Ready();Arena.Jump(4);Go(420);
   var lin=Hero.Team.First(h=>h.job==Job.Warrior);var lielle=Hero.Team.First(h=>h.job==Job.Assassin);var healer=Hero.Team.First(h=>h.job==Job.Healer);bool low=false;void Nurse(){foreach(var f in Fighter.All)if(f.Alive&&(f is Hero||!low))f.Leave(1);}
   bool Call(Hero h,Vector3? to){for(int i=0;i<900;i++){Nurse();if(h.Alive&&!h.Stunned&&!h.Engrossed&&Fighter.All.Any(f=>f is Foe{Alive:true}))break;World.Frame(1/60f);}h.Fill();if(!h.Ready)return false;int was=Hero.Calls;h.Fill();if(to is {} t)h.Ask(t);else h.Ask();for(int i=0;i<240&&Hero.Calls==was;i++){Nurse();World.Frame(1/60f);}return Hero.Calls>was;}
   if(healer.Aims!=Hero.Aiming.None)Say("Celestia cannot be aimed",false);
   var from=lin.transform.position;var spot=new Vector3(from.x>0?from.x-4:from.x+4,0,.5f);if(Call(lin,spot)){Go(2);var d=lin.Landing-spot;d.y=0;worst=Mathf.Max(worst,d.magnitude);if(d.magnitude<1.6f)land++;}Go(150);
   if(Call(lin,new Vector3(60,0,40))){Go(2);var l=lin.Landing;if(Mathf.Abs(l.x)<=Fighter.Edge&&(l-lin.transform.position).magnitude<9)edge++;}Go(150);
   for(int i=0;i<1500&&(Fighter.All.Count(f=>f is Foe{Alive:true,Safe:false})<2||!lielle.Alive||lielle.Stunned||lielle.Engrossed);i++){Nurse();World.Frame(1/60f);}
   var foes=Fighter.All.OfType<Foe>().Where(f=>f.Alive&&!f.Safe&&Mathf.Abs(f.transform.position.x)<=Fighter.Edge).ToArray();if(foes.Length>1){var want=foes.OrderByDescending(f=>f.Health/f.maxHealth).First();low=true;foreach(var f in foes)f.Leave(f==want?1:.2f);
    Fighter hit=null;Fighter.Landed=(who,by,k)=>{if(by==lielle&&k.great&&hit==null)hit=who;};lielle.Aimed_(want.transform.position,out _,out var told);if(Call(lielle,want.transform.position)){Go(120);if(told==want&&(hit==want||hit==null&&!want.Alive))near++;else Console.WriteLine($"  seed {s}: chosen {told==want}, struck {(hit==null?"nobody":hit==want?"the right one":"another")}, wanted one alive {want.Alive}, safe {want.Safe}, executes {Hero.Executes}, she is alive {lielle.Alive}, casting {lielle.Casting}");}else Console.WriteLine($"  seed {s}: not called, alive {lielle.Alive}, ready {lielle.Ready}");Fighter.Landed=null;low=false;}
   if(Call(lin,null)){Go(2);taps++;}}
  Say($"Lin lands where she is sent: {land} of {runs}, at most {worst:0.0} m beside it",land>=runs*.8);Say($"sent off the field, she stays in reach and on it: {edge} of {runs}",edge>=runs*.8);Say($"Lielle strikes the one the finger is at, not the weakest: {near} of {runs}",near>=runs*.7);Say($"a tap still works: {taps} of {runs}",taps>=runs*.8);
  Console.WriteLine(bad==0?"aimed: ok":$"aimed: {bad} WRONG");}
}
