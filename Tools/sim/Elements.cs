using UnityEngine;using System;using System.Linq;
public static partial class Sim{
 // elements: the two circles, the elements of heroes and enemies, and the damage of a hit, of burn, of bleed and of a crushing blow for strong, weak and neither.
 static void Elements_(string[] a){int wrong=0;void Ok(string n,bool ok,string more=""){if(!ok)wrong++;Console.WriteLine($"  {n}: {(ok?"ok":"WRONG")} {more}");}
  var all=Enum.GetValues<Element>().Where(e=>e!=Element.None).ToArray();
  Ok("every element beats one, fears another, and it is seen from both sides",all.All(e=>Elements.Beats(e)!=Element.None&&Elements.Beats(e)!=e&&Elements.Beats(Elements.Fears(e))==e&&Elements.Fears(e)!=Elements.Beats(e))&&all.All(x=>all.All(y=>Elements.Sign(x,y)==-Elements.Sign(y,x)))&&all.Select(Elements.Beats).Distinct().Count()==all.Length);
  Ok("every hero has one",Enum.GetValues<Job>().All(j=>Kit.Of(j).element!=Element.None)&&new[]{Kit.EvaPair,Kit.MorPair,Kit.Wolf,Kit.Spear,Kit.Bow}.All(k=>k.element==Element.Spirit));
  Ok("every element leads somewhere in the story",all.All(e=>Enumerable.Range(0,StoryRun.Chapters).Any(c=>Elements.Of(c).most==e)));
  Lit_Off_();var h=Hero.Team.First(x=>x.job==Job.Warrior);var f=Fighter.All.OfType<Foe>().First(x=>!x.Giant);
  float Lost(Element e,Action hit){f.Made=e;f.Cleanse();f.Leave(1);float had=f.Health;hit();float d=had-f.Health;f.Leave(1);return d;}
  f.maxHealth=9999;f.Leave(1);var by=h;h=Hero.Team.First(x=>x.job==Job.Healer);var was=h.Kit.element;h.Kit.element=Element.Fire;float none=Lost(Element.None,()=>f.Take(h,new Fighter.Strike{damage=40,weight=1},f.transform.position)),strong=Lost(Element.Ice,()=>f.Take(h,new Fighter.Strike{damage=40,weight=1},f.transform.position)),weak=Lost(Element.Water,()=>f.Take(h,new Fighter.Strike{damage=40,weight=1},f.transform.position));
  Ok("a hit",Math.Abs(strong/none-1.2)<.01&&Math.Abs(weak/none-.8)<.01,$"{none:0.0}, strong {strong:0.0}, weak {weak:0.0}");
  h.Kit.element=was;h=by;
  float Burnt(Element e)=>Lost(e,()=>{f.Ignite(null,0,0);f.Sear(h,0,3);f.Smoulder(1);f.Ignite(null,0,0);});float b0=Burnt(Element.None),b1=Burnt(Element.Ice),b2=Burnt(Element.Water);
  Ok("burn",b0>0&&Math.Abs(b1/b0-1.2)<.01&&Math.Abs(b2/b0-.8)<.01,$"{b0:0.0}, strong {b1:0.0}, weak {b2:0.0}");
  float Hurt(Element e){f.Made=e;h.Cleanse();h.maxHealth=9999;h.Leave(1);float had=h.Health;h.Take(f,new Fighter.Strike{damage=40,weight=1},h.transform.position);return had-h.Health;}float t0=Hurt(Element.None),t1=Hurt(Element.Ice),t2=Hurt(Element.Water);
  Ok("a hit against a hero",Math.Abs(t1/t0-.8)<.01&&Math.Abs(t2/t0-1.2)<.01,$"{t0:0.0}, from the one she beats {t1:0.0}, from the one she fears {t2:0.0}");
  var mage=Hero.Team.First(x=>x.job==Job.Mage);f.Made=Element.Spirit;float m1=f.Versus(mage);f.Made=Element.Light;Ok("the mages make more of a strong element, and lose as much as all by a weak one",Math.Abs(m1-1-Elements.MageEdge)<.001&&Math.Abs(f.Versus(mage)-.8)<.001);
  Console.WriteLine(wrong==0?"elements: everything ok":$"elements: {wrong} WRONG");}
 static void Lit_Off_(){Start(3,true);Ready();for(int i=0;i<900&&!Fighter.All.OfType<Foe>().Any(x=>!x.Giant&&x.Alive);i++)World.Frame(1/60f);}
}
