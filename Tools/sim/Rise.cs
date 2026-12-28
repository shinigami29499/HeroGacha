using System;using System.Collections.Generic;using System.IO;using UnityEngine;
// "rise": a hero falls, lies, and is called back by Return to Light while BodyCheck watches, as it does all through touch.
public static partial class Sim{
 static void Rise_(string[] a){for(int s=int.Parse(a[1]);s<int.Parse(a[2]);s++){Start(s+1,a[3]!="lin");Ready();Hero.Plain=true;Hero.Auto=false;BodyCheck.Begin();
  void Step(){foreach(var f in Fighter.All)if(f.Alive)f.Leave(1);World.Frame(1/60f);Texts.Step(1/60f);BodyCheck.Step();}
  for(int i=0;i<150+20*(s%10);i++)Step();var down=Hero.Team.Find(h=>h.Alive&&h!=Hero.One&&h.job==(s%2==0?Job.Assassin:Job.Warrior));down.Take(down,new Fighter.Strike{damage=99999,push=4,freeze=.05f,heavy=true},down.transform.position+Vector3.up*.6f);
  for(int i=0;i<60*6;i++)Step();var l=new StringWriter();BodyCheck.Tell(l);string lies=l.ToString().Split('\n')[0];
  Holy.Return(down,2.4f,f=>((Hero)f).Rise(.5f,false));for(int i=0;i<60*4;i++)Step();l=new StringWriter();BodyCheck.Tell(l);Console.WriteLine($"{s} {down.job}, lying: {lies.Trim()}\n{s} after the call: {l.ToString().Split('\n')[0].Trim()}, alive {down.Alive}");}}
}
