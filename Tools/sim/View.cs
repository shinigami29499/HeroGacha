using System;using System.Linq;using UnityEngine;
// view [seeds]: who stands outside the picture when a round begins. The middle, width and zoom of the picture are worked out as FollowCam does it, for every hero as the leader, in rounds 1 to 6 from a fresh start; the ones who follow from beside the court are not counted. Once without the rule for the beginning of a round (Arena.Between), once with it.
public static partial class Sim{
 static void View_(string[] a){int seeds=int.Parse(a[1]);
  // The whole court within 1.25 pictures, on every shape of screen a phone or a PC has.
  foreach(float aspect in new[]{1.6f,1.778f,2f,2.167f,2.2f,2.4f}){float h=CourtView.High(aspect),wide=2*(Fighter.Edge+CourtView.Beyond),most=h*(1+CourtView.Apart)*(1+CourtView.Begins);Console.WriteLine($"picture {aspect:0.00}: {h:0.00} m high, at most {most:0.00}; the court is {wide/(h*aspect):0.00} pictures wide {(wide/(h*aspect)<=1.2501f&&h>=4.7f&&most<=8.1f?"ok":"WRONG")}");}
  Among(seeds);
foreach(bool both in new[]{false,true})foreach(float aspect in new[]{1.778f,2.2f}){var text="";int all=0;
  for(int lead=0;lead<5;lead++){int rounds=0,bad=0;float low=9,high=-9;
   for(int s=1;s<=seeds;s++)for(int r=1;r<=6;r++){Team_(Job.Knight,Job.Warrior,Job.Assassin,Job.Mage,Job.Healer);Start(s,true);Ready();Hero.Auto=false;Hero.One=Hero.Team[lead];Arena.Jump(r);Vector3 mid=Hero.One.transform.position;float wide=0,room=1;
    for(int i=0;i<900&&!Arena.Fighting;i++){World.Frame(1/60f);wide=Mathf.Lerp(wide,Arena.Round>0?1:0,1-Mathf.Exp(-14/60f));var hero=Hero.One;var sum=hero.transform.position*3;float n=3,spread=0;
     foreach(var h in Hero.Team)if(h!=hero&&h.Alive){sum+=h.transform.position*.5f;n+=.5f;spread=Mathf.Max(spread,Mathf.Abs(h.transform.position.x-hero.transform.position.x),1.5f*Mathf.Abs(h.transform.position.z-hero.transform.position.z));}
     foreach(var f in Fighter.All)if(f is Foe&&f.Alive&&(f.transform.position-hero.transform.position).magnitude<5){sum+=f.transform.position*.4f;n+=.4f;}
     sum/=n;if(both&&Arena.Between is{} between)sum.x=between;{float h_=CourtView.High(aspect)*room,s_=Mathf.Max(0,Fighter.Edge+CourtView.Beyond-h_/2*aspect);sum.x=Mathf.Clamp(sum.x,-s_,s_);}mid=Vector3.Lerp(mid,sum,1-Mathf.Exp(-4.5f/60));room=Mathf.Lerp(room,1+CourtView.Apart*Mathf.InverseLerp(2.6f,7.5f,spread),1-Mathf.Exp(-1.5f/60));}
    rounds++;float tall=CourtView.High(aspect)*room*(1+CourtView.Begins*wide);bool any=false;foreach(var f in Fighter.All)if(f.Alive&&!(f is Foe&&f.transform.position.x>Fighter.Edge+.1f)){var d=f.transform.position-(mid+Vector3.back*.62f+Vector3.up*.38f)+Vector3.up*.7f;float c=.7193f,q=.6947f,deep=12+d.z*c-d.y*q,up=d.z*q+d.y*c,x=d.x/deep*12/(tall/2*aspect),y=up/deep*12/(tall/2);low=Math.Min(low,x);high=Math.Max(high,x);any|=Math.Abs(x)>1||Math.Abs(y)>1;}
    if(any)bad++;}
   all+=bad;text+=$" | {Hero.Team[lead].job} {bad} of {rounds}, sideways {low:0.00} to {high:0.00}";}
  Console.WriteLine($"{(both?"as it is now":"without Arena.Between")}, picture {aspect:0.00}: outside in {all}{text}");}}
 // Whole fights on AUTO: nobody leaves the court, whoever comes later walks in from beside it and arrives, how wide the fights are.
 static void Among(int seeds){int wrong=0,entered=0;float slow=0,most=0;double sum=0;long n=0;int far=0;for(int s=1;s<=seeds;s++){Team_(Job.Warrior,Job.Warrior,Job.Assassin,Job.Supporter,Job.Healer);Start(s,true);Ready();Hero.Auto=true;var since=new System.Collections.Generic.Dictionary<Foe,float>();
  for(int i=0;i<60*70;i++){foreach(var h in Hero.Team)if(h.Alive&&h.Health<h.maxHealth*.3f)h.Leave(.6f);World.Frame(1/60f);float left=99,right=-99;foreach(var f in Fighter.All)if(f.Alive){float x=f.transform.position.x;if(Mathf.Abs(x)>f.Bound+.01f||f is Hero&&Mathf.Abs(x)>Fighter.Edge+.01f)wrong++;if(f is Foe o&&Arena.Fighting){if(Mathf.Abs(x)>Fighter.Edge+.1f){since.TryGetValue(o,out float t);since[o]=t+1/60f;slow=Mathf.Max(slow,since[o]);}else if(since.Remove(o))entered++;}if(Mathf.Abs(x)<=Fighter.Edge+.1f){left=Mathf.Min(left,x);right=Mathf.Max(right,x);}}if(Arena.Fighting&&right>left){sum+=right-left;n++;most=Mathf.Max(most,right-left);if(right-left>CourtView.High(1.778f)*1.778f)far++;}}}
  Console.WriteLine($"fights: outside of the court without leave {wrong} {(wrong==0?"ok":"WRONG")}, {entered} walked in later, the slowest in {slow:0.0} s {(entered>0&&slow<4?"ok":"WRONG")}; the fighters stand {sum/Math.Max(1,n):0.0} m apart in the middle, at most {most:0.0}, wider than one picture of 16:9 in {100f*far/Math.Max(1,n):0} % of the time");}
}
