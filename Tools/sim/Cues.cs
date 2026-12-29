using System;using System.Collections.Generic;using System.IO;using System.Linq;using UnityEngine;
// cues [fights]: the list in Design/sound.md against Cues.cs, how often each sound is asked for in whole fights, whether every sound of the fight is reached, and the limit on the sum of all sounds.
public static partial class Sim{
 static void Cues_(string[] a){int wrong=0,fights=a.Length>1?int.Parse(a[1]):6;string Say(bool ok){if(!ok)wrong++;return ok?"ok":"WRONG";}
  Console.WriteLine($"cues: one row for each, in the same order {Say(Cues.All.Length==Enum.GetValues<Cue>().Length&&Cues.All.Select((r,i)=>(int)r.cue==i).All(x=>x))}, every number usable {Say(Cues.All.All(r=>r.variants>0&&r.level<=0&&r.gap>0&&r.rank is >=0 and <=3&&r.longest>0))}");
  var root=new DirectoryInfo(Environment.CurrentDirectory);while(root!=null&&!Directory.Exists(Path.Combine(root.FullName,"Design")))root=root.Parent;string bad="";
  var list=File.ReadAllLines(Path.Combine(root.FullName,"Design","sound.md")).Where(l=>l.StartsWith("| `")).Select(l=>l.Split('|').Select(x=>x.Trim()).ToArray()).GroupBy(c=>c[1].Trim('`')).ToDictionary(g=>g.Key,g=>g.First());var inv=System.Globalization.CultureInfo.InvariantCulture;
  foreach(var r in Cues.All)if(!list.TryGetValue(r.cue.ToString(),out var c)||c[4]!=r.longest.ToString(inv)||c[5]!=r.level.ToString(inv)||c[6]!=r.variants.ToString(inv))bad+=" "+r.cue;Console.WriteLine($"cues: Design/sound.md says the same, {list.Count} sounds, {Cues.All.Sum(r=>r.variants)} recordings{(bad==""?"":"; not"+bad)} {Say(bad==""&&list.Count==Cues.All.Length)}");
  Sound.Played.Clear();double time=0;var busy=new List<int>();int was=0;
  for(int s=1;s<=fights;s++){if(s%2==0)Team_(Job.Warrior,Job.Assassin,Job.Healer,Job.Warrior);else Team_(Job.Warrior,Job.Warrior,Job.Assassin,Job.Healer);Start(s,true);Ready();while(!Hero.Beaten&&Time.time<200){int from=Sound.Played.Values.Sum();World.Frame(1/60f);was+=Sound.Played.Values.Sum()-from;if(Time.frameCount%60==0){busy.Add(was);was=0;}}time+=Time.time;}
  foreach(var r in Cues.All)Console.WriteLine($"  {r.cue,-18} {Sound.Played.GetValueOrDefault(r.cue)/time*60,6:0.0} a minute");
  var never=Cues.All.Select(r=>r.cue).Where(c=>!Sound.Played.ContainsKey(c)&&c is not(Cue.Press or Cue.Reward or Cue.LevelUp or Cue.Joined or Cue.Victory)).ToList();busy.Sort();
  Console.WriteLine($"cues: {time:0} s of fight, in one second usually {busy[busy.Count/2]}, one second in twenty {busy[busy.Count*19/20]} or more, at most {busy[^1]}; never asked for: {(never.Count==0?"none":string.Join(", ",never))} {Say(never.Count==0)}");
  foreach(float volume in new[]{.6f,.8f,1f}){var r=new System.Random(1);const int rate=32000;var two=new float[rate*40];for(int n=0;n<900;n++){int at=r.Next(rate*20-rate/2),tall=r.Next(80,900);float loud=.2f+.6f*(float)r.NextDouble();for(int i=0;i<rate/2;i++){float x=loud*volume*Mathf.Exp(-i/3000f)*Mathf.Sin(6.2832f*tall*i/rate);two[2*(at+i)]+=x;two[2*(at+i)+1]+=x;}}
   float before=two.Max(Math.Abs),held=0;var calm=two.Select(x=>Math.Clamp(x,-.5f,.5f)).ToArray();var same=(float[])calm.Clone();for(int at=0;at<two.Length;at+=2048){var part=two[at..Math.Min(two.Length,at+2048)];Cues.Hold(part,2,rate,ref held);part.CopyTo(two,at);}held=0;Cues.Hold(same,2,rate,ref held);float after=two.Max(Math.Abs);
   Console.WriteLine($"  limit, volume {volume*100:0} %: loudest {before:0.00} becomes {after:0.00}, quiet moments unchanged {Say(before>1&&after<=Cues.Limit+.0001f&&same.SequenceEqual(calm))}");}
  Console.WriteLine(wrong==0?"cues: all ok":$"cues: {wrong} WRONG");}
}
