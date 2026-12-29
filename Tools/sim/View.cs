using System;using System.Linq;using UnityEngine;
// view [seeds]: who stands outside the picture when a round begins. The middle, width and zoom of the picture are worked out as FollowCam does it, for every hero as the leader, in rounds 1 to 6 from a fresh start. Once without the rule for the beginning of a round (Arena.Between), once with it.
public static partial class Sim{
 static void View_(string[] a){int seeds=int.Parse(a[1]);foreach(bool both in new[]{false,true})foreach(float aspect in new[]{1.778f,2.2f}){var text="";int all=0;
  for(int lead=0;lead<5;lead++){int rounds=0,bad=0;float low=9,high=-9;
   for(int s=1;s<=seeds;s++)for(int r=1;r<=6;r++){Team_(Job.Knight,Job.Warrior,Job.Assassin,Job.Mage,Job.Healer);Start(s,true);Ready();Hero.Auto=false;Hero.One=Hero.Team[lead];Arena.Jump(r);Vector3 mid=Hero.One.transform.position;float wide=0,room=1;
    for(int i=0;i<900&&!Arena.Fighting;i++){World.Frame(1/60f);wide=Mathf.Lerp(wide,Arena.Round>0?1:0,1-Mathf.Exp(-14/60f));var hero=Hero.One;var sum=hero.transform.position*3;float n=3,spread=0;
     foreach(var h in Hero.Team)if(h!=hero&&h.Alive){sum+=h.transform.position*.5f;n+=.5f;spread=Mathf.Max(spread,Mathf.Abs(h.transform.position.x-hero.transform.position.x),1.5f*Mathf.Abs(h.transform.position.z-hero.transform.position.z));}
     foreach(var f in Fighter.All)if(f is Foe&&f.Alive&&(f.transform.position-hero.transform.position).magnitude<5){sum+=f.transform.position*.4f;n+=.4f;}
     sum/=n;if(both&&Arena.Between is{} between)sum.x=between;mid=Vector3.Lerp(mid,sum,1-Mathf.Exp(-4.5f/60));room=Mathf.Lerp(room,1+.42f*Mathf.InverseLerp(2.6f,7.5f,spread),1-Mathf.Exp(-1.5f/60));}
    rounds++;float tall=4.7f*room*(1+.22f*wide);bool any=false;foreach(var f in Fighter.All)if(f.Alive){var d=f.transform.position-(mid+Vector3.back*.62f+Vector3.up*.38f)+Vector3.up*.7f;float c=.7193f,q=.6947f,deep=12+d.z*c-d.y*q,up=d.z*q+d.y*c,x=d.x/deep*12/(tall/2*aspect),y=up/deep*12/(tall/2);low=Math.Min(low,x);high=Math.Max(high,x);any|=Math.Abs(x)>1||Math.Abs(y)>1;}
    if(any)bad++;}
   all+=bad;text+=$" | {Hero.Team[lead].job} {bad} of {rounds}, sideways {low:0.00} to {high:0.00}";}
  Console.WriteLine($"{(both?"as it is now":"without Arena.Between")}, picture {aspect:0.00}: outside in {all}{text}");}}
}
