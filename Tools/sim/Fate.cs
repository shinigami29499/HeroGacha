using System;using System.Collections.Generic;using UnityEngine;
// fate <first seed> <seeds> [seconds]: a blow in close combat knows at its start whether it will be critical for the one it is aimed at. Real fights with every class: what was settled is what lands,
// nobody is critical more or less often than its chance (assassins may be, they have certain ones), and nothing that flies or falls carries a fate.
public static partial class Sim{
 static void Fate_(string[] a){int from=int.Parse(a[1]),many=int.Parse(a[2]),bad=0;float len=a.Length>3?float.Parse(a[3]):120;var all=new SortedDictionary<string,int[]>();var luck=typeof(Fighter).GetProperty("Lucky",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance);var odds=new Dictionary<string,double>();
  for(int s=from;s<from+many;s++){Start(s,true);Ready();Fighter.Landed=(who,by,k)=>{if(who==by||k.damage<=0||k.kind!=Texts.Kind.Plain)return;string n=by is Hero h?h.job.ToString():by is Foe{job:Job.Assassin}?"enemy Assassin":"enemy";if(!all.TryGetValue(n,out var c))all[n]=c=new int[7];
     if(k.fate==0){c[0]++;if(k.critical)c[1]++;return;}if(k.art!=Fighter.Art.None||k.shot){c[6]++;return;}c[2]++;if(k.critical)c[3]++;if(k.fate>0)c[4]++;if((k.fate>0)!=k.critical)c[5]++;odds[n]=odds.GetValueOrDefault(n)+(((float often,float times))luck.GetValue(by)).often;};
   for(int i=0;i<len*60&&!Hero.Beaten;i++)World.Frame(1/60f);}
  Fighter.Landed=null;
  foreach(var (n,c) in all){double want=c[2]>0?odds.GetValueOrDefault(n)/c[2]:0,got=c[2]>0?c[3]/(double)c[2]:0,noise=3.3*Math.Sqrt(want*(1-want)/Math.Max(1,c[2]));bool own=n.EndsWith("Assassin"),fair=own||Math.Abs(got-want)<=noise+.005,kept=c[5]<=(own?c[2]*.05:0),none=c[6]==0;if(!fair||!kept||!none)bad++;
   Console.WriteLine($"{n}: {c[2]} blows by hand, critical {got*100:0.0} % (chance {want*100:0.0}){(fair?"":" WRONG")}, foreseen {c[4]}, landed otherwise, by a certainty that came later, {c[5]}{(kept?"":" WRONG")}; without a fate {c[0]}, critical {c[1]}; flying with a fate {c[6]}{(none?"":" WRONG")}");}
  Console.WriteLine(bad==0?"fate: ok":$"fate: {bad} WRONG");}
}
