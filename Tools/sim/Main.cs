using UnityEngine;using System;using System.Collections.Generic;using System.Linq;
public static partial class Sim{
 static MoveSet Moves(){var s=new MoveSet();var l=new List<MoveSet.Move>();void A(string n,float len,float imp=0,float reach=0,float raise=0,float pace=0,float end=0){l.Add(new MoveSet.Move{name=n,length=len,impact=imp,reach=reach,raise=raise,pace=pace,end=end,limb=HumanBodyBones.LeftHand});}
  A("win",4.5f);A("hit7",2.25f,.863f,.375f,.713f);A("hit8",1.1f,.605f,.554f,.488f);A("hit9",2.25f,.647f,.496f,.047f);A("body",1.2f);A("block",1.77f,1.467f);A("hit5",2,.743f,.708f,.427f);A("fall",2.6f);A("react",1.43f);A("dodge",.98f);A("hit6",2.13f,.987f,.713f,.887f);A("hit4",2,.677f,.7f,.477f);A("hit3",2.167f,1.04f,.592f,.44f);A("hit2",2,1.143f,.584f,.91f);A("hit1",1.783f,.493f,.572f,.283f);A("run",.517f,pace:4.396f);A("backhook",1.1f,.32f,.554f,.07f,end:.60f);A("rest",3.27f);A("idle",3.3f);s.gait=Gaits.Load();s.moves=l.ToArray();return s;}
 static T Proto<T>(string n,MoveSet s,float hp)where T:Fighter,new(){var g=new GameObject(n);g.activeSelf=false;g.AddComponent<Animator>();g.AddComponent<CharacterController>();var t=g.AddComponent<T>();t.set=s;t.maxHealth=hp;return t;}
 public static void Start(int seed,bool mixed){World.Reset();SpiritShow.Listen();Fighter.All.Clear();UnityEngine.Random.R=new System.Random(seed);PlayerPrefs.d.Clear();Saved.AtOnce=Environment.GetEnvironmentVariable("ATONCE")=="1";Hero.Plain=false;Hero.Auto=true;Arena.Mixed=mixed;var set=Moves();var g=new GameObject("Arena");g.activeSelf=false;var a=g.AddComponent<Arena>();a.hero=Proto<Hero>("hero",set,100);a.foe=Proto<Foe>("foe",set,110);g.SetActive(true);Ranked.Ended=null;Fighter.Met=null;}
 static float Gap(Fighter a,Fighter b){var d=a.transform.position-b.transform.position;d.y=0;return d.magnitude;}
 class S{public double sum,early;public int n,en;public float min=99;public int shots,blows,frames,sw;public double melee,edge,slow,run;public float longest,runs,shortClose=99,shortOpen=99;public int idle,quick;public int[] bins=new int[8];}
 static void Main(string[] a){Component.Priestess=a.Contains("who=celestia")&&a[0]!="wake";Component.Paladin=a.Contains("who=anselm")&&a[0]!="wake";if(Environment.GetEnvironmentVariable("WATCH") is { } w_)Foe.Watches=w_!="0";
  if(Environment.GetEnvironmentVariable("GOLD")=="0")Foe.Golds=false;if(Environment.GetEnvironmentVariable("GOLD")=="1"){Foe.Golds=true;Foe.GoldTurn=0;}if(Environment.GetEnvironmentVariable("FAR")=="1"){Foe.Fars=true;Foe.GoldTurn=1;}if(Environment.GetEnvironmentVariable("BIG")=="1"){Foe.GoldTurn=1;Foe.Fars=false;}
  if(Environment.GetEnvironmentVariable("BUILD") is { } b_)Builds.Try=int.Parse(b_);
  if(Environment.GetEnvironmentVariable("CRIT")=="1")Fighter.Fateful=true;
  if(Environment.GetEnvironmentVariable("SOLDIERS")=="0")Hero.SoldierBodies=false;          // Anselm's soldiers are only counted, as before their bodies
  if(Environment.GetEnvironmentVariable("LIELLE") is { } l_)LielleMoves.OwnBody=l_!="0";
  if(Environment.GetEnvironmentVariable("MINI")=="0")for(int c_=0;c_<Amounts.Chapters;c_++){Trial.Of(c_).captain=0;Trial.Of(c_).brute=0;}
  if(a[0]=="mini"){Mini_(a);return;}
  if(a[0]=="squad"){Squad_(a);return;}
  if(a[0]=="soldier"){Soldier_(a);return;}
  if(a[0]=="frost"){Frost_(a);return;}
  if(a[0]=="parry"){Parry_(a);return;}if(a[0]=="oath"){Oath_(a);return;}if(a[0]=="captain"){Captain_(a);return;}if(a[0]=="priest"){Priest_(a);return;}if(a[0]=="gourd"){Gourd_(a);return;}
  if(a[0]=="stars"){Stars_(a);return;}
  if(a[0]=="edge"){Edge_(a);return;}
  if(a[0]=="hall"){Hall_();return;}
  if(a[0]=="gone"){Gone_(a);return;}
  if(a[0]=="spent"){Spent_(a);return;}
  if(a[0]=="watch"){LockCheck.Begin();LockCheck.Listen();LockCheck.Loud=true;LockCheck.Told=Console.WriteLine;World.After=LockCheck.Step;Main(a[1..]);foreach(var l in LockCheck.Lines())if(l.StartsWith("aims")||l.Contains("WRONG"))Console.WriteLine(l);return;}
  if(a[0]=="progress"){Store_(a);return;}
  if(a[0]=="film"){Film(a);return;}
  if(a[0]=="blade"){Blade_(a);return;}
  if(a[0]=="poise"){Poise_(a);return;}
  if(a[0]=="spirit"){Spirit_(a);return;}
  if(a[0]=="wolf"){Wolves_(a);return;}
  if(a[0]=="night"&&a.Length>1&&a[1].EndsWith(".bin")){Hands_(a);return;}
  if(a[0]=="night"){Night_(a);return;}
  if(a[0]=="places"){Places_(a);return;}
  if(a[0]=="view"){View_(a);return;}
  if(a[0]=="aimed"){Aimed(a);return;}
  if(a[0]=="fate"){Fate_(a);return;}
  if(a[0]=="parry"){Parry_(a);return;}if(a[0]=="oath"){Oath_(a);return;}if(a[0]=="captain"){Captain_(a);return;}if(a[0]=="priest"){Priest_(a);return;}if(a[0]=="gourd"){Gourd_(a);return;}
  if(a[0]=="frost"){Frost_(a);return;}
  if(a[0]=="evamor"){Evamor_(a);return;}
  if(a[0]=="attacks"){Attacks_(a);return;}
  if(a[0]=="yard"){Yard_(a);return;}
  if(a[0]=="twins"){Twins_(a);return;}
  if(a[0]=="wake"){Wake_(a);return;}
  if(a[0]=="lit"){Lit_(a);return;}
  
  if(a[0]=="guard"){Guard_(a);return;}
  if(a[0]=="why"){Why_(a);return;}
  if(a[0]=="stacks"){Stacks_(a);return;}
  if(a[0]=="straight"){Straight_(a);return;}
  if(a[0]=="chin"){Chin_(a);return;}
  if(a[0]=="lielle"){Lielle_(a);return;}
  if(a[0]=="cues"){Cues_(a);return;}
  if(a[0]=="blow"){Blow_(a);return;}
  if(a[0]=="foes"){Foes_(a);return;}
  if(a[0]=="fights"){Fights_(a);return;}if(a[0]=="cost"){Cost_(a);return;}
  if(a[0]=="feel"){Feel_(a);return;}
  if(a[0]=="classes"){Classes_(a);return;}
  if(a[0]=="vow"){Vow_(a);return;}
  if(a[0]=="cape"){Cape_(a);return;}
  if(a[0]=="coat"){Coat_(a);return;}
  if(a[0]=="braid"){Braid_(a);return;}
  if(a[0]=="axes"){Axes_(a);return;}
  if(a[0]=="katana"){Katana_(a);return;}
  if(a[0]=="keys"){Keys_(a);return;}
  if(a[0]=="strikes"){Strikes_(a);return;}
  if(a[0]=="skirt"){Skirt_(a);return;}
  
  if(a[0]=="draw"){Draw_(a);return;}
  if(a[0]=="robe"){Robe_(a);return;}
  if(a[0]=="clay"){Mud(a[1]);return;}
  if(a[0]=="tough"){Tough(a);return;}
  if(a[0]=="landing"){Landing_(a);return;}
  if(a[0]=="chain"){Chain_(a);return;}
  if(a[0]=="dashm"){DashM(a);return;}
  if(a[0]=="test"){Test();return;}
  if(a[0]=="crowd"){Crowd(a);return;}
  if(a[0]=="locks"){Locks_(a);return;}
  if(a[0]=="held"){HeldM(a);return;}
  if(a[0]=="light"){Light_(a);return;}
  if(a[0]=="aims"){Aims_(a);return;}
  if(a[0]=="afar"){Afar_(a);return;}
  if(a[0]=="firm"){Firm_(a);return;}
  if(a[0]=="leap"){Leap_(a);return;}
  if(a[0]=="rise"){Rise_(a);return;}
  if(a[0]=="play"){Play(a);return;}
  if(a[0]=="moves"){Moves(a);return;}
  if(a[0]=="punch"){Punch(a);return;}
  if(a[0]=="chk"){chkLoud=a.Length>4;int n=a.Length>1?int.Parse(a[1]):30;for(int i=1;i<=n;i++)Chk(i,a.Length<3||a[2]!="lin",a.Length>3?150+i*int.Parse(a[3]):150);return;}
  if(a[0]=="legs"){Legs();return;}
  if(a[0]=="body"){Body(a);return;}
  if(a[0]=="dodge"){Dodge(a);return;}
  if(a[0]=="dome"){Dome(a);return;}
  if(a[0]=="unl"){Unl(a);return;}
  if(a[0]=="tall"){Tall(a);return;}
  if(a[0]=="old"){Old(a);return;}
  if(a[0]=="power"){Power(a);return;}
  if(a[0]=="look"){Look_();return;}
  if(a[0]=="linc"){Lin_(a);return;}
  if(a[0]=="daze"||a[0]=="react"){Daze_(a);return;}
  if(a[0]=="holy"){Holy_(a);return;}
  if(a[0]=="shell"){Shell_(a);return;}
  if(a[0]=="fire"){Fire(a);return;}
  if(a[0]=="cyc"){Cyc(a);return;}
  if(a[0]=="run"){Run_(a);return;}
  if(a[0]=="posture"){Posture(a);return;}
  if(a[0]=="jerk"){Jerk();return;}
  if(a[0]=="cross"){Cross(a);return;}
  if(a.Length>5)Holes=true;string mode=a.Length>0?a[0]:"mixed";int seeds=a.Length>1?int.Parse(a[1]):20;float limit=a.Length>2?float.Parse(a[2]):400;int from=a.Length>3?int.Parse(a[3]):0;
  bool mixed=mode!="lin";var rounds=new List<int>();var times=new List<float>();S[] side={new(),new()};int gotDead=0,got=0,stopHero=0,stopFoe=0,gotHero=0;var each=new List<double>();var eachN=new List<int>();double prevS=0;int prevN=0;
  for(int s=0;s<seeds;s++){Start(s+1+(a.Length>4?int.Parse(a[4]):0),mixed);Ready();if(mode=="check"){Hero.Auto=false;Arena.Jump(3);}if(from>0)Arena.Jump(from);float began=-1;Ranked.Ended=(who,by)=>{if(who is Foe){if(by)stopFoe++;else{bool w=false;foreach(var q in Fighter.All)w|=q is Hero{job:Job.Warrior,Alive:true};if(w)got++;else gotDead++;}}else{if(by)stopHero++;else gotHero++;}};
   var was=new Dictionary<Fighter,bool>();var striking=new HashSet<Fighter>();var at=new Dictionary<Fighter,Vector3>();var state=new Dictionary<Fighter,bool>();var lastHit=new Dictionary<Fighter,float>();var runFrom=new Dictionary<Fighter,float>();var swAt=new Dictionary<Fighter,float>();var place=new Dictionary<Fighter,(Vector3 at,float t)>();var ran=new Dictionary<Fighter,(bool r,float t)>();
   while(!Hero.Beaten&&Time.time<limit){World.Frame(1/60f);if(!Arena.Fighting)continue;if(mode=="check"){if(began<0){began=Time.time;foreach(var q in Fighter.All)if(q is Foe z)z.Drilled=false;}if(Time.time-began>7)break;}
    foreach(var f in Fighter.All){if(f is not Ranked r||!r.Alive)continue;if(!r.Far){continue;}var x=side[r is Hero?0:1];x.frames++;
     float near=99;foreach(var y in Fighter.All)if(y is Ranked{Alive:true}o&&o.Class!=Job.Assassin&&y is Hero!=f is Hero)near=Mathf.Min(near,Gap(f,y));if(near<90){x.sum+=near;x.n++;x.min=Mathf.Min(x.min,near);x.bins[(int)Mathf.Clamp(near,0,7)]++;}
     if(r.Striking){if(striking.Add(f)){x.shots++;if(!r.Shooting())x.blows++;}}else striking.Remove(f);
     var p=f.transform.position;if(Mathf.Abs(p.x)>12.5f)x.edge++;if(r.InClose()){x.melee++;}bool c=r.InClose();if(state.TryGetValue(f,out var w)&&w!=c){x.sw++;if(swAt.TryGetValue(f,out var q0)){float du=Time.time-q0;if(c)x.shortOpen=Mathf.Min(x.shortOpen,du);else x.shortClose=Mathf.Min(x.shortClose,du);}swAt[f]=Time.time;}
     if(r.Striking||r.Stunned||near>90||r is Hero{Casting:true}||!lastHit.ContainsKey(f))lastHit[f]=Time.time;x.longest=Mathf.Max(x.longest,Time.time-lastHit[f]);bool rn=r.Showing=="run";if(!rn||!runFrom.ContainsKey(f))runFrom[f]=Time.time;x.runs=Mathf.Max(x.runs,Time.time-runFrom[f]);
     if(!place.TryGetValue(f,out var pl)||(pl.at-f.transform.position).magnitude>.4f||r.Striking||r.Stunned||near<3.4f||near>90)place[f]=(f.transform.position,Time.time);else if(Time.time-pl.t>3){x.idle++;place[f]=(f.transform.position,Time.time);}
     if(ran.TryGetValue(f,out var rr)&&rr.r!=rn){if(Time.time-rr.t<.4f&&!r.Striking)x.quick++;ran[f]=(rn,Time.time);}else if(!ran.ContainsKey(f))ran[f]=(rn,Time.time);state[f]=c;if(r.Showing=="run")x.run++;
    }
   }
   each.Add(side[0].sum-prevS);eachN.Add(side[0].n-prevN);prevS=side[0].sum;prevN=side[0].n;rounds.Add(Arena.Round);times.Add(Time.time);}
  Console.WriteLine($"{mode}: rounds mean {rounds.Average():0.00} median {rounds.OrderBy(v=>v).ElementAt(rounds.Count/2)} [{string.Join(" ",rounds)}] time {times.Average():0}");
  for(int i=0;i<2;i++){var x=side[i];double m=Math.Max(1,x.frames)/3600.0;Console.WriteLine($"  ranged {(i==0?"heroes":"foes")}: mean gap {x.sum/Math.Max(1,x.n):0.00} min {x.min:0.0} | attacks/min {x.shots/m:0.0} (by hand {x.blows/m:0.0}) | close combat {100.0*x.melee/Math.Max(1,x.frames):0.0}% switches/min {x.sw/m:0.0} | at end of court {100.0*x.edge/Math.Max(1,x.frames):0}% running {100.0*x.run/Math.Max(1,x.frames):0}% | longest without attack {x.longest:0.0}s, run {x.runs:0.0}s, idle {x.idle}, quick changes/min {x.quick/m:0.0}, shortest close {x.shortClose:0.00} open {x.shortOpen:0.00} | gap bins {string.Join(" ",x.bins.Select(b=>(100.0*b/Math.Max(1,x.n)).ToString("0")))}");}
  if(mode=="check")Console.WriteLine("  per run "+string.Join(" ",each.Select((e,i)=>(e/Math.Max(1,eachN[i])).ToString("0.0"))));
  Console.WriteLine($"  dashes of foes: through {got} (warrior dead {gotDead}) stopped {stopFoe}; of heroes: through {gotHero} stopped {stopHero}");}
}
#if OLD
public static class Old{public static bool InClose(this Ranked r)=>false;public static bool Shooting(this Ranked r)=>true;}
#else
public static class New{public static bool InClose(this Ranked r)=>r.Close;public static bool Shooting(this Ranked r)=>!r.ByHand;}
#endif
