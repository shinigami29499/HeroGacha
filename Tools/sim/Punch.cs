using System;using System.Collections.Generic;using UnityEngine;
// Lin blocks a blow by chance and punches back: seconds from the block until the punch reaches the dummy.
public static partial class Sim{static void Punch(string[] a){var all=new List<string>();for(int s=int.Parse(a[1]);s<int.Parse(a[2]);s++){Playground.Enter(Job.Warrior);Start(s+1,false);Ready();for(int i=0;i<90;i++)World.Frame(1/60f);
 var star=Hero.Team[0];Foe foe=null;foreach(var f in Fighter.All)if(f is Foe d)foe=d;float blocked=-1,hit=-1;var was=Fighter.Landed;Fighter.Landed=(f,by,x)=>{was?.Invoke(f,by,x);if(f==foe&&by==star&&hit<0)hit=Time.time;};
 star.Expect(Hero.Fate.Block);foe.Do(Foe.Order.Blow,star);for(int i=0;i<600&&hit<0;i++){World.Frame(1/60f);Texts.Step(1/60f);if(blocked<0&&star.Warding)blocked=Time.time;}Fighter.Landed=was;all.Add(FormattableString.Invariant($"{(hit<0||blocked<0?-1:hit-blocked):0.000}"));}
 Console.WriteLine("block to punch, s: "+string.Join(" ",all));}}
