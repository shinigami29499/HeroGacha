using System;using System.IO;using System.Collections.Generic;using System.Linq;using UnityEngine;
// blow [seeds]: the rules of the crushing blow, one by one. fights <endless|0..7> <fights> <never|auto|well|none> [level]: whole fights, played in one of three ways.
// never: the phone lies on the table. auto: AUTO. well: a player who keeps one ultimate ready for a crushing blow, taps .6 s after it begins, points at walkers and uses the other ultimates at once.
public static partial class Sim{
 static void Blow_(string[] a){int seeds=a.Length>1?int.Parse(a[1]):4,wrong=0;void Ok(string what,bool good){if(!good)wrong++;Console.WriteLine($"  {what} {(good?"ok":"WRONG")}");}
  for(int s=1;s<=seeds;s++){Console.WriteLine("seed "+s);
   (Foe f,Hero h) Set(int round=3){Start(s,false);Ready();Hero.Auto=false;Arena.Jump(round);Run_until(()=>Arena.Fighting);var f=Fighter.All.OfType<Foe>().First(x=>x.Alive&&x.job==Job.Warrior&&!x.Giant);var h=Hero.Team[0];h.Fresh();return(f,h);}
   void Near(Foe f,Hero h){h.Put(f.transform.position+Vector3.left*1.2f);}
   var(f,h)=Set();Near(f,h);f.AskCrush();float t=0,safe=0;foreach(var q in Hero.Team)q.Leave(1);int hit0=Foe.Crushed;var life=Hero.Team.ToDictionary(q=>q,q=>1f);bool stopped=false;var gap=new Dictionary<Hero,float>();while(f.Alive&&Foe.Crushed==hit0&&t<4){foreach(var q in Hero.Team)gap[q]=Gap(q,f);foreach(var q in Hero.Team)q.Leave(1);f.Leave(1);World.Frame(1/60f);t+=1/60f;stopped|=f.Crushing<0&&Foe.Crushed==hit0;}
   var inside=Hero.Team.Where(q=>gap[q]<Foe.CrushWide-.15f&&!q.Casting).ToList();var lost=inside.Select(q=>1-q.Health/q.maxHealth).ToList();var outside=Hero.Team.Where(q=>gap[q]>Foe.CrushWide+.15f).ToList();
   Ok($"lands {t:0.00} s after it began, blows and stuns do not stop it",Math.Abs(t-Foe.CrushWind)<.12f&&!stopped);Ok($"{inside.Count} inside lose {string.Join(" ",lost.Select(x=>(100*x).ToString("0")))} % (Lin {100*Foe.CrushPart:0}, half under Sanctuary), {outside.Count} outside nothing",inside.Count>0&&inside.Zip(lost,(q,x)=>q.job==Job.Healer||q.Sheltered?x>.1f:x>Foe.CrushPart-.03f&&x<Foe.CrushPart+.12f).All(x=>x)&&outside.All(q=>q.Health>q.maxHealth*.6f));
   Ok($"they are knocked down ({inside.Count(q=>q.Stunned)} of {inside.Count})",inside.Count(q=>q.Stunned)>=inside.Count-1);
   // the dome and a step aside do not help
   (f,h)=Set();Near(f,h);f.AskCrush();for(int i=0;i<130;i++){foreach(var q in Hero.Team)q.Leave(1);f.Leave(1);World.Frame(1/60f);}typeof(Hero).GetMethod("Raise",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance,new[]{typeof(Fighter)}).Invoke(h,new object[]{f});for(int i=0;i<40&&f.Crushing>=0;i++){foreach(var q in Hero.Team)q.Leave(1);World.Frame(1/60f);}Ok($"under her dome Lin loses it too ({100*(1-h.Health/h.maxHealth):0} %)",Gap(h,f)>=Foe.CrushWide||h.Sheltered||h.Health<h.maxHealth*.65f);
   // an ultimate interrupts it
   (f,h)=Set();h.Put(f.transform.position+Vector3.left*4);f.AskCrush();for(int i=0;i<36;i++){f.Leave(1);World.Frame(1/60f);}h.Fill();h.Ask();int had=Foe.Interrupts;float power=-1,tt=0;bool dazed=false,cracked=false;while(tt<2.6f&&Foe.Interrupts==had){f.Leave(1);World.Frame(1/60f);tt+=1/60f;}dazed=f.Dizzy;cracked=f.Cracked;
   Ok($"an ultimate tapped .6 s after the start interrupts it {tt:0.00} s later, stunned {dazed}, takes more damage {cracked}",Foe.Interrupts==had+1&&dazed&&cracked&&f.Crushing<0);
   for(int i=0;i<60&&h.Casting;i++)World.Frame(1/60f);Ok($"mana for it: {h.Power:0.00}",h.Power>=Foe.CrushMana-.01f&&h.Power<Foe.CrushMana+.2f);
   // two at once: never
   Start(s,false);Ready();Arena.Jump(12);int most=0;float over=0;int began=Foe.Crushes;for(int i=0;i<60*60&&!Hero.Beaten;i++){foreach(var q in Hero.Team)if(q.Alive)q.Leave(1);World.Frame(1/60f);most=Math.Max(most,Fighter.All.OfType<Foe>().Count(x=>x.Crushing>=0));}
   Ok($"never two at once ({most}), {Foe.Crushes-began} in a minute of round 12",most<=1&&Foe.Crushes-began is >2 and <9);}
  Console.WriteLine(wrong==0?"crushing blow: ok":$"crushing blow: {wrong} WRONG");}

 class F_{public bool won;public float round,time,low=1;public int begun,stopped,landed,ults;public List<float> each=new();}
 static F_ One_(int seed,int chapter,string how,int level,float limit=900){Foe.Crushes=Foe.Interrupts=Foe.Crushed=Foe.CrushedHeroes=0;string end=null;Action<int,bool,IReadOnlyList<Reward>> told=(c,w,_)=>end=w?"won":"lost";
  var own=Path.Combine(Directory.GetCurrentDirectory(),"fights-check");Directory.CreateDirectory(own);Progress.Apart(own);if(chapter>=0){for(int c=0;c<=chapter;c++){Progress.Mark("read",c);if(c<chapter)Progress.Mark("won",c);}StoryRun.Quit();StoryRun.Ended+=told;if(!StoryRun.Fight(chapter))throw new Exception("not open "+chapter);}else StoryRun.Quit();
  Keep_=true;Start(seed,false);Keep_=false;Ready();var o=new F_();Hero.Auto=how=="auto";foreach(var h in Hero.Team){h.level=level;h.maxHealth=h.Kit.health*h.Grown;h.Leave(1);}
  int calls=Hero.Calls;float began=-1,since=0;bool on=false;var rnd=new System.Random(seed);
  while(end==null&&!Hero.Beaten&&Time.time<limit){World.Frame(1/60f);if(Arena.Fighting&&!on){on=true;began=Time.time;}if(!Arena.Fighting&&on){on=false;o.each.Add(Time.time-began);}
   if(!on)continue;foreach(var h in Hero.Team)o.low=Math.Min(o.low,h.Alive?h.Health/h.maxHealth:0);
   if(how!="well")continue;var c=Foe.Crusher;since=c?since+1/60f:0;var full=Hero.Team.Where(h=>h.Alive&&h.Ready&&!h.Casting&&h.job!=Job.Healer).ToList();
   if(c&&since>.6f&&c.Crushing<.5f&&!Hero.Team.Any(h=>h.Casting&&h.job!=Job.Healer)){var best=full.Where(h=>!h.Stunned&&Gap(h,c)<8).OrderBy(h=>Gap(h,c)).FirstOrDefault();if(best)best.Ask();}
   else if(!c&&full.Count>=(Arena.Round>=Trial.Now.crushFrom?2:1)&&Foe.Left>2&&(int)(Time.time*60)%30==0)full[0].Ask();
   foreach(var h in Hero.Team)if(h.Alive&&h.Ready&&h.job==Job.Healer&&Celeste.Worth(h))h.Ask();
   if(Trial.Now.through>0&&(int)(Time.time*60)%45==0&&!Hero.Wanted){var w=Fighter.All.OfType<Foe>().Where(f=>f.Alive&&f.Passer).OrderBy(f=>(f.transform.position-Trial.Light).magnitude).FirstOrDefault();if(w)Hero.PointAt(w);}}
  o.won=end=="won";o.round=Arena.Round;o.time=Time.time;o.begun=Foe.Crushes;o.stopped=Foe.Interrupts;o.landed=Foe.Crushed;o.ults=Hero.Calls-calls;if(chapter>=0)StoryRun.Ended-=told;StoryRun.Quit();return o;}
 static bool Keep_;static void Run_until(Func<bool> done){float limit=Time.time+600;while(!done()&&Time.time<limit)World.Frame(1/60f);}
 static void Fights_(string[] a){int chapter=a[1]=="endless"?-1:int.Parse(a[1]),n=int.Parse(a[2]);foreach(var part in (Environment.GetEnvironmentVariable("TUNE")??"").Split(";",StringSplitOptions.RemoveEmptyEntries)){var f=typeof(Trial.Rule).GetField(part.Split("=")[0]);f.SetValue(Trial.Of(chapter),Convert.ChangeType(part.Split("=")[1],f.FieldType,System.Globalization.CultureInfo.InvariantCulture));}int level=a.Length>4?int.Parse(a[4]):1;foreach(string how in a[3]=="all"?new[]{"never","auto","well"}:new[]{a[3]}){var g=Enumerable.Range(1+(a.Length>5?int.Parse(a[5]):0),n).Select(s=>One_(s,chapter,how,level)).ToList();
   Console.WriteLine($"{(chapter<0?"endless":"chapter "+(chapter+1)),-10} level {level,2} {how,-5} | {(chapter<0?$"falls in round {g.Average(x=>x.round):0.0} ({g.Min(x=>x.round)}-{g.Max(x=>x.round)})":$"won {100.0*g.Count(x=>x.won)/n,3:0} %, ends in round {g.Average(x=>x.round):0.0}")} | lowest hero {100*g.Average(x=>x.low),3:0} % | a round {(g.SelectMany(x=>x.each).DefaultIfEmpty(0).Average()),4:0} s | ultimates {g.Average(x=>x.ults),4:0.0} | crushing blows {g.Average(x=>x.begun),4:0.0}, interrupted {g.Average(x=>x.stopped),4:0.0}, landed {g.Average(x=>x.landed),4:0.0}");}}
}
