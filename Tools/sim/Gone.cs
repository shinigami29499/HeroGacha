using System;using System.Collections.Generic;using System.Linq;using UnityEngine;
// gone <fights> [picture of the first error, all its lines]: a living enemy that somebody fights disappears about every .8 s, as when the player asks for fewer enemies in the playground. No hero may throw or stand there without a new opponent.
public static partial class Sim{
 static void Gone_(string[] a){int fights=a.Length>1?int.Parse(a[1]):12,taken=0,late=0,chances=0;var where=new Dictionary<string,int>();
  for(int s=1;s<=fights;s++){if(s%2==0)Team_(Job.Warrior,Job.Warrior,Job.Knight,Job.Assassin,Job.Healer);else Team_(Job.Warrior,Job.Warrior,Job.Mage,Job.Ranger,Job.Healer);Start(s,true);Ready();var dice=new System.Random(s);float next=1;var waits=new Dictionary<Hero,float>();
   while(!Hero.Beaten&&Time.time<150){
    if(Arena.Fighting&&(next-=1/60f)<0){var held=Fighter.All.OfType<Foe>().Where(f=>f.Alive&&Fighter.All.Any(o=>o is Ranked r&&r.Against==f)).ToList();if(held.Count>0){UnityEngine.Object.Destroy(held[dice.Next(held.Count)].gameObject);taken++;next=.3f+(float)dice.NextDouble();}}
    try{World.Frame(1/60f);}catch(Exception e){var x=e;while(x.InnerException!=null)x=x.InnerException;var lines=(x.StackTrace??"").Split('\n').Select(l=>l.Trim()).Where(l=>!l.Contains("Component.get_transform")).ToArray();string at=x.GetType().Name+" "+(lines.Length>0?System.Text.RegularExpressions.Regex.Replace(lines[0],@"\(.*?\)| in .*[\\/]"," "):"");where[at]=where.GetValueOrDefault(at)+1;if(a.Length>2&&where[at]==1)Console.WriteLine(x.Message+"\n"+string.Join("\n",lines.Take(9)));}
    // a hero who can choose has somebody again after half a second; a dash is finished first
    bool any=Arena.Fighting&&Fighter.All.Any(f=>f is Foe&&f.Alive);foreach(var h in Hero.Team){bool none=any&&h.Alive&&!h.Stunned&&!h.Casting&&!h.Dashing&&!h.Against;float w=waits[h]=none?waits.GetValueOrDefault(h)+1/60f:0;if(any)chances++;if(w>1){late++;waits[h]=0;if(a.Length>2)Console.WriteLine($"  {h.job} without one at {Time.time:0.0}: shows {h.Showing}, lies {h.Lying}, guards {h.Guarding}, dashes {h.Dashing}, safe {h.Safe}, enemies {string.Join(", ",Fighter.All.Where(f=>f is Foe&&f.Alive).Select(f=>f.name+(f.Safe?" safe":"")))}");}}}
   if(Time.time<3)Console.WriteLine($"fight {s} ended at once");}
  foreach(var w in where.OrderByDescending(x=>x.Value))Console.WriteLine($"  {w.Value} times {w.Key}");
  Console.WriteLine($"gone: {taken} living enemies taken away in {fights} fights, errors {where.Values.Sum()} {(taken>fights*10&&where.Count==0?"ok":"WRONG")}, a hero without an opponent for a second: {late} times {(late==0?"ok":"WRONG")}");}
}
