// Lays the fire of the game (the real Blaze.cs, Threads.cs, Pyre.cs, Flames.cs) picture by picture and writes the strips to a file that page.py turns into a page with the real shaders. See README.md.
using System;using System.Collections.Generic;using System.IO;using System.Linq;using System.Reflection;using UnityEngine;
public class Fighter:MonoBehaviour{public struct Strike{public bool basic,heavy;public string pose;public int weight;public float windup;}public bool Right=true,Busy_=true,Stunned=false;public Vector3 Drawn=>default;public void Fists(Vector4 a,Vector4 b){}}
public static class Hits{public enum Look{Fire,Cold,Holy,Seal,Unquiet,Water,Ice,Steel,Night}}
public enum Job{Warrior,Knight,Assassin,Mage,Ranger,Healer,Supporter,Frost,Guard,Wanderer}
public class Cloth:MonoBehaviour{}
public class Hero:Fighter{public enum Half{None,Eva,Mor}public Half half;public Job job;public float Flare=1;public static bool NightBody,KnightBody;}
public static class Glows{public static int New(int n)=>0;public static void Put(int who,UnityEngine.Vector3 at,float reach,UnityEngine.Color tone,float power){}public static void Flash(UnityEngine.Vector3 at,float reach,UnityEngine.Color tone,float power,float life){}}
public static class Quality{public class Set{public float rich=1;}public static readonly Set Now=new();}
public static class FollowCam{public static void Kick(float a,float b=0){}public static Quaternion View=Quaternion.Euler(44,0,0);public static Vector3 Near=>View*Vector3.back;}
public static class Areas{public static bool Ready=true;}
public static class Storm{public static bool On=Environment.GetEnvironmentVariable("STORM")!=null;}          // STORM=1: with the smoke of the new shell
// The pieces of the broken floor under her dome are built by the real code (Clay, cut out of Crater.cs by run.sh); here the calls are only written down, and foot.py draws them.
public partial class Crater{public static bool Dig(Vector3 a,float s,float f)=>true;public static Vector3 Shift(Vector3 a)=>Vector3.zero;public static readonly List<float[]> Floors=new(),Rocks=new();
 public static void Foot(Vector3 at,float size,float age,float back,float heat,float own)=>Floors.Add(new[]{at.x,at.z,size,age,back,heat,own});
 public static void Rock(Vector3 at,Quaternion turn,float size,float back){Vector3 a=turn*new Vector3(size,0,0),b=turn*new Vector3(0,size,0),c=turn*new Vector3(0,0,size);Rocks.Add(new[]{a.x,a.y,a.z,0,b.x,b.y,b.z,0,c.x,c.y,c.z,0,at.x,at.y,at.z,1,back});}
 public static void Written(StringBuilderLike to){to.Add(Floors,Rocks);Floors.Clear();Rocks.Clear();}
 public static string Meshes(params (string,Clay)[] what){string One(Clay c){var t=new System.Text.StringBuilder("{\"v\":[");for(int i=0;i<c.v.Count;i++){var p=c.v[i];var n=c.n[i];var a=c.flat[i];var k=c.kind[i];var q=c.start[i];var e=c.edge[i];if(i>0)t.Append(',');t.Append(string.Join(",",new[]{p.x,p.y,p.z,n.x,n.y,n.z,a.x,a.y,a.z,a.w,k.x,k.y,k.z,k.w,q.x,q.y,q.z,q.w,e.x,e.y}.Select(x=>x.ToString("0.####",System.Globalization.CultureInfo.InvariantCulture))));}return t.Append("],\"t\":[").Append(string.Join(",",c.tri)).Append("]}").ToString();}
  return "{"+string.Join(",",what.Select(w=>"\""+w.Item1+"\":"+One(w.Item2)))+"}";}}
public class StringBuilderLike{readonly System.Text.StringBuilder t=new("[");public void Add(List<float[]> floors,List<float[]> rocks){string All(List<float[]> l)=>string.Join(",",l.Select(f=>"["+string.Join(",",f.Select(x=>x.ToString("0.####",System.Globalization.CultureInfo.InvariantCulture)))+"]"));if(t.Length>1)t.Append(',');t.Append("{\"f\":[").Append(All(floors)).Append("],\"r\":[").Append(All(rocks)).Append("]}");}public string Done()=>t+"]";}
public static class Forge{public static Mesh Head()=>new Mesh();}
public static class Fx{public const float BallWide=1.20f,BallHigh=.45f,BallMark=1.10f;public static void Track(Vector3 a,float b,Color c,Vector3 back=default)=>Footfire.Drop(a,back,b);public static void Tongue(Mesh m,float h,float o,Color c){}public static bool Paused;public static void Indraw(Vector3 a,float b,float c){}}
public static class Resources{public static T Load<T>(string s) where T:class=>null;}
public class Texture2D:UnityEngine.Object{}
public static class More{public static void SetTexture(this Material m,string s,Texture2D t){}}
public static class Debug{public static void LogWarning(object o){}}
public static class Look
{
    static T Get<T>(Type t,string n)=>(T)t.GetField(n,BindingFlags.NonPublic|BindingFlags.Static).GetValue(null);
    static void Call(object o,string n){try{o.GetType().GetMethod(n,BindingFlags.NonPublic|BindingFlags.Instance).Invoke(o,null);}catch(TargetInvocationException e){throw e.InnerException;}}
    static void Dump(BinaryWriter w,Type t,bool three)
    {
        var v=Get<List<Vector3>>(t,"v");var uv=Get<List<Vector2>>(t,"uv");var a=Get<List<Vector2>>(t,three?"own":"more");var b=three?Get<List<Vector2>>(t,"run"):null;var c=Get<List<Color>>(t,"c");var tri=Get<List<int>>(t,"tri");
        w.Write(v.Count);w.Write(tri.Count);for(int i=0;i<v.Count;i++){float[] f={v[i].x,v[i].y,v[i].z,uv[i].x,uv[i].y,a[i].x,a[i].y,three?b[i].x:0,three?b[i].y:0,c[i].r,c[i].g,c[i].b,c[i].a};foreach(var x in f){if(float.IsNaN(x)||float.IsInfinity(x))bad++;w.Write(x);}}foreach(int i in tri)w.Write((ushort)i);
        t.GetMethod("Clear",BindingFlags.NonPublic|BindingFlags.Static).Invoke(null,null);
    }
    static int bad;
    // The live fire (Pyre.cs) of this picture, for Blaze.shader.
    static Pyre Burn;
    static void Live(){Burn=(Pyre)System.Runtime.CompilerServices.RuntimeHelpers.GetUninitializedObject(typeof(Pyre));typeof(Pyre).GetField("fire",BindingFlags.NonPublic|BindingFlags.Instance).SetValue(Burn,System.Runtime.CompilerServices.RuntimeHelpers.GetUninitializedObject(typeof(Material)));typeof(Pyre).GetField("one",BindingFlags.NonPublic|BindingFlags.Static).SetValue(null,Burn);}
    static void Flare(BinaryWriter w,float dt)
    {
        var t=typeof(Pyre);t.GetMethod("Step",BindingFlags.NonPublic|BindingFlags.Static).Invoke(null,new object[]{dt});var v=Get<List<Vector3>>(t,"fv");var uv=Get<List<Vector2>>(t,"fuv");var a=Get<List<Vector4>>(t,"fone");var b=Get<List<Vector4>>(t,"ftwo");var tri=Get<List<int>>(t,"under").Concat(Get<List<int>>(t,"ftri")).ToList();
        w.Write(v.Count);w.Write(tri.Count);for(int i=0;i<v.Count;i++){float[] f={v[i].x,v[i].y,v[i].z,uv[i].x,uv[i].y,a[i].x,a[i].y,a[i].z,a[i].w,b[i].x,b[i].y,b[i].z,b[i].w};foreach(var x in f){if(float.IsNaN(x)||float.IsInfinity(x))bad++;w.Write(x);}}foreach(int i in tri)w.Write((ushort)i);
        t.GetMethod("Clear",BindingFlags.NonPublic|BindingFlags.Static).Invoke(null,null);
    }
    // The heals of Celestia: left the one of every third attack, right the one of Return to Light on somebody who stands; with 'call' left her call and right the way of the one who comes back.
    static void Holy(BinaryWriter w)
    {
        int n=HolyArt.Bake();w.Write(HolyArt.Count);w.Write(n);for(int i=0;i<HolyArt.Count;i++){var p=HolyArt.Points[i];float[] f={p.at.x,p.at.y,p.at.z,p.a.x,p.a.y,p.a.z,p.a.w,p.b.x,p.b.y,p.b.z,p.b.w,0,0};foreach(var x in f){if(float.IsNaN(x)||float.IsInfinity(x))bad++;w.Write(x);}}for(int i=0;i<n;i++)w.Write(HolyArt.Order[i]);HolyArt.Clear();
    }
    static void Beam(string file,bool call)
    {
        const int fps=30;int frames=call?90:48;using var w=new BinaryWriter(File.Create(file));w.Write(frames);w.Write(fps);Vector3 at=new(1.6f,0,-.6f),up=Vector3.up;HolyArt.Near=FollowCam.Near;HolyArt.Up=FollowCam.View*Vector3.up;const float own=11.3f;
        for(int i=0;i<frames;i++){float t=i/(float)fps;for(int k=0;k<2;k++){HolyArt.Clear();if(!call)HolyArt.Heal(at,own,t,k==1);else if(k==0)HolyArt.Call(at,at+up*1.5f,own,t,1.55f);else HolyArt.Return(at,at+up*(.5f+HolyArt.Height(t)),own,t);Holy(w);}}
        if(bad>0)Console.WriteLine($"WRONG: {bad} values are no numbers");
    }
    // Her barrier: left one that is used up blow by blow, right one that stays whole and is struck once.
    static void Halo(string file)
    {
        const int fps=30,frames=105;using var w=new BinaryWriter(File.Create(file));w.Write(frames);w.Write(fps);Vector3 feet=default,staff=new(-.8f,1.3f,.1f);HolyArt.Near=FollowCam.Near;HolyArt.Up=FollowCam.View*Vector3.up;float share=1,struck=0;
        for(int i=0;i<frames;i++){float t=i/(float)fps,want=1-.25f*Math.Clamp((int)((t-.2f)/.6f),0,4);if(want<share-.001f)struck=1;share=Mathf.MoveTowards(share,want,1.5f/fps);
            HolyArt.Clear();HolyArt.Barrier(feet,staff,3,t,share>0?9:0,share,struck,false,HolyArt.Iced);Holy(w);HolyArt.Clear();HolyArt.Barrier(feet,staff,9,t,3.4f-t,1,t<1?0:Mathf.Exp(-7*(t-1)),false,HolyArt.Steeled);Holy(w);struck*=Mathf.Exp(-7f/fps);}
        if(bad>0)Console.WriteLine($"WRONG: {bad} values are no numbers");
    }
    // Hit marks on six bodies: a light and a stopping blow without stacks, a strong one, a heavy and a light one of an enemy, a holy one. Left as on main, right as now.
    static void Marks_(string file)
    {
        const int fps=30,frames=16;using var w=new BinaryWriter(File.Create(file));w.Write(frames);w.Write(fps);var view=FollowCam.View;Vector3 right=view*Vector3.right,up=view*Vector3.up,near=FollowCam.Near;
        var set=new (float old,float now,float life,float form,float look,float size)[]{(.36f*.70f,.42f*.84f,.30f,0,0,0),(.39f*.70f,.44f*.84f,.34f,1,0,1),(.48f,.48f,.46f,3,0,2),(.50f,.50f,.52f,4,4,3),(.36f,.42f,.30f,0,4,0),(.39f,.44f,.34f,0,2,1)};bool crit=Environment.GetEnvironmentVariable("CRIT")!=null;if(crit)set=new[]{(.48f,.52f,.46f,1f,0f,2f),(.8f,.8f,.36f,0,0,6),(.48f,.52f,.46f,0,2,2),(.8f,.8f,.36f,0,2,6),(.48f,.52f,.46f,3,1,2),(.8f,.8f,.36f,0,1,6),(.42f,.42f,.30f,0,0,0)};          // CRIT=1: critical blows of fire, light and cold, a usual one last
        if(Environment.GetEnvironmentVariable("WATER")!=null)set=new[]{(.36f,.42f,.30f,0f,5f,0f),(.39f,.44f,.34f,1,5,1),(.48f,.48f,.46f,3,5,2),(.8f,.8f,.36f,0,5,6),(.36f,.42f,.30f,0,4,0),(.36f,.42f,.30f,0,1,0)};if(Environment.GetEnvironmentVariable("WATER")=="2")for(int i=0;i<6;i++)set[i]=(.39f,.44f,.32f,0,new[]{1f,4,5}[i%3],0);          // WATER=2: only straight light blows of lightning, enemy and water: no pair of tongues may look like an arrowhead. WATER=1: Lielle light, stopping, strong and critical, then an enemy and lightning beside her
        for(int i=0;i<frames;i++)for(int k=0;k<2;k++)
        {
            w.Write(set.Length*8);w.Write(set.Length*12);float t=(i+.5f)/fps;
            for(int half=0;half<2;half++)for(int n=0;n<set.Length;n++)
            {
                var s=set[n];float age=t/s.life,wide=age>=1?0:k==0?s.old:s.now;var at=new Vector3(crit?-1.95f+1.25f*(n/2):-2+.8f*n-.2f,.75f,0)+near*(half==1?.5f:-.3f)+right*(.10f*wide*age);
                for(int c=0;c<4;c++){float x=c<2?-.70f:1.45f,y=c is 0 or 3?-1:1;var p=at+(right*x+up*y)*wide;foreach(var f in new[]{p.x,p.y,p.z,x,y,0,s.form,half,Math.Min(age,1),3.7f+n*5.3f,k==0&&s.look==4?1:s.look,s.size,0})w.Write(f);}
            }
            for(int q=0;q<set.Length*2;q++)foreach(int c in new[]{0,1,2,0,2,3})w.Write((ushort)(q*4+c));
        }
    }
    // Her other lights, two at a time. sanct: one alone (struck once), two side by side; vow: at 66 and at 33 %; shot: the flight, the hit; pulse: a push, her step to another place. screen: Third Remedy on one body, Herb Screen on three.
    static void Light(string file,string what)
    {
        const int fps=30;int frames=what=="sanct"?75:what=="vow"?36:what=="shot"?24:what=="screen"?33:18;using var w=new BinaryWriter(File.Create(file));w.Write(frames);w.Write(fps);HolyArt.Near=FollowCam.Near;HolyArt.Up=FollowCam.View*Vector3.up;Vector3 up=Vector3.up;
        for(int i=0;i<frames;i++)for(int k=0;k<2;k++)
        {
            float t=(i+.5f)/fps,left=frames/(float)fps-t;HolyArt.Clear();
            if(what=="sanct"){if(k==0)HolyArt.Sanctuary(default,t,left,t<1?0:Mathf.Exp(-5*(t-1)),Vector3.right,3);else for(int n=0;n<2;n++){HolyArt.Others[0]=new Vector4(n==0?.65f:-.65f,0,0,1);HolyArt.Beside=1;HolyArt.Sanctuary(new Vector3(n==0?-.65f:.65f,0,0),t,left,0,default,3+n);}}
            else if(what=="screen"){if(k==0)HolyArt.Blessed(default,1.4f,3,t+.5f,3,false);else for(int n=0;n<3;n++)HolyArt.Screen(new Vector3(1.3f*(n-1),0,.3f*(n%2)),4+n,t);}
            else if(what=="vow")HolyArt.Vow(default,new Vector3(-.8f,1.3f,.1f),k+1,5,t);
            else if(what=="shot"){if(k==0)HolyArt.Bolt(new Vector3(-1.6f+3.6f*t/.8f,.75f,0),Vector3.right,.16f,4,t);else HolyArt.Hit(up*.75f-Vector3.right*.2f,Vector3.right,default,.62f,4,t);}
            else if(k==0)HolyArt.Pulse(default,1,2.4f,4,t);else HolyArt.Blink(new Vector3(-1.4f,0,.3f),new Vector3(1.4f,0,-.3f),4,t);
            Holy(w);
        }
        if(bad>0)Console.WriteLine($"WRONG: {bad} values are no numbers");
    }
    // The swings and thrusts of this picture, for Slash.shader.
    static void Lash(BinaryWriter w,float dt)
    {
        int m=Slashes.Step(dt,FollowCam.Near);w.Write(Slashes.Count);w.Write(m);for(int v=0;v<Slashes.Count;v++){var p=Slashes.Points[v];foreach(var x in new[]{p.at.x,p.at.y,p.at.z,p.a.x,p.a.y,p.a.z,p.a.w,p.b.x,p.b.y,p.b.z,p.b.w,0,0}){if(float.IsNaN(x)||float.IsInfinity(x))bad++;w.Write(x);}}for(int v=0;v<m;v++)w.Write(Slashes.Order[v]);
    }
    // The effects of Isveig (ice), Amarante (steel) and Solenne (night): Crafts.cs on the right, nothing on the left. One hero and the enemies stand as dark figures.
    // ice-swing, ice-hit (usual, then heavy), ice-haul, ice-ring (two turns and the crash), ice-break (a freeze, then the break); steel-swing (cuts and the drawn cut), steel-hit, steel-parry (parry and the cut back), steel-stance, steel-sever; night-stars, night-hit, night-dark, night-fall.
    static void Crafted(string file,string scene)
    {
        const int fps=30;var near=FollowCam.Near;Crafts.Clear();UnityEngine.Random.R=new System.Random(5);
        Transform At(Vector3 p){var t=new GameObject("at").transform;t.position=p;return t;}
        var her=At(new(-1.2f,0,0));var hand=At(new(-.9f,.95f,0));Vector3 h=her.position;Vector3[] foes={new(.2f,0,0),new(1.6f,0,.8f),new(1.4f,0,-.9f)};var marks=foes.Select(At).ToArray();
        var R=Vector3.right;var U=Vector3.up;Vector3 chest=h+U*.85f,foe=foes[0]+U*.75f;
        var craft=scene.StartsWith("ice")?Hits.Look.Ice:scene.StartsWith("steel")?Hits.Look.Steel:Hits.Look.Night;
        var list=new List<(float at,Action act)>();void On(float at,Action act)=>list.Add((at,act));
        // A sweep from behind over the top to the front, as a right hand strikes it.
        void Swing(bool heavy){var u=(R+U*.05f).normalized;var v=(Vector3.down*.55f+Vector3.forward*-.83f).normalized;Crafts.Swing(craft,chest,u,v,heavy?1.05f:.95f,heavy,null);}
        float seconds=2;bool gather=false;
        switch(scene)
        {
            case "ice-swing":case "night-swing":On(.1f,()=>Swing(false));On(.7f,()=>Swing(true));On(1.3f,()=>Crafts.Thrust(craft,chest,foe,true));break;
            case "ice-hit":case "night-hit":case "steel-hit":seconds=2.4f;On(.1f,()=>Crafts.Hit(craft,foe-R*.2f,R,1));On(.8f,()=>Crafts.Hit(craft,foe-R*.2f,R,2));On(1.6f,()=>Crafts.Guard(craft,h+U*.9f+R*.4f,-R,true));break;
            case "ice-haul":seconds=1.4f;On(.1f,()=>{Crafts.Haul(hand,marks[1],foes[1],.35f,false,1);Crafts.Haul(hand,marks[2],foes[2],.35f,false,-1);});On(.45f,()=>{Crafts.Haul(hand,marks[1],foes[1],.45f,true,1);Crafts.Haul(hand,marks[2],foes[2],.45f,true,-1);});break;
            case "ice-ring":seconds=2.4f;On(.05f,()=>Crafts.RingBegins(h,4,1.0f));On(.3f,()=>Crafts.Turn(her,h,4,.34f,0));On(.64f,()=>Crafts.Turn(her,h,4,.34f,1));On(.98f,()=>Crafts.Crash(h,4,.3f));break;
            case "ice-break":seconds=2.2f;On(.1f,()=>Crafts.Frozen(foes[0],1,7));On(.5f,()=>Crafts.Chilled(foes[1],5));On(.9f,()=>Crafts.Chilled(foes[2],3));On(1.3f,()=>{Crafts.End(7);Crafts.Shatter(foes[0],2.5f,.12f);});break;
            case "steel-swing":seconds=2.2f;On(.1f,()=>Swing(false));On(.7f,()=>Swing(true));On(1.3f,()=>Crafts.DrawnCut(h,R,3.2f));break;
            case "steel-parry":On(.2f,()=>Crafts.Parry(h+R*.45f+U*.95f,R));On(.32f,()=>Crafts.Riposte(h,R,2.2f,75));On(1.1f,()=>Crafts.Parry(h+R*.45f+U*.95f,R));break;
            case "steel-stance":seconds=2.4f;On(.1f,()=>Crafts.Stance(h,4.5f,.35f));On(.45f,()=>Crafts.Guarding(her,1.6f,9));break;
            case "steel-sever":seconds=2.4f;On(.1f,()=>Crafts.Sheathe(h,h+R*6,1.3f,.6f));On(.7f,()=>{Crafts.Sever(h,h+R*6,1.3f);Crafts.Covered(h,.2f);});break;
            case "night-stars":On(.05f,()=>{Crafts.Pointing(hand.position);Crafts.Falls(foes[0],.45f,1);});On(.5f,()=>Crafts.StarLands(foes[0],1.1f));On(1,()=>{foreach(var f in foes)Crafts.Falls(f,.45f,.85f);});On(1.45f,()=>{foreach(var f in foes)Crafts.StarLands(f,1);});break;
            case "night-dark":seconds=2.6f;On(.05f,()=>{Crafts.Pointing(hand.position);Crafts.Seeds(new(.9f,0,0),.35f);});On(.4f,()=>Crafts.Draws(new(.9f,0,0),3,1.5f));On(1.9f,()=>Crafts.Collapses(new(.9f,0,0),1.6f));break;
            case "night-fall":seconds=2.6f;On(.05f,()=>Crafts.Night(new(1,0,0),4.5f,.6f,11));On(.65f,()=>Crafts.Bursts(foes[0],3));On(.77f,()=>Crafts.Bursts(foes[1],2));On(.89f,()=>Crafts.Bursts(foes[2],1));On(1.7f,()=>{Crafts.End(11);Crafts.Dawn(new(1,0,0),4.5f);});break;
            case "night-rise":case "ice-rise":case "steel-rise":On(.1f,()=>Crafts.Rise(craft,h));break;
            default:Console.WriteLine("no such scene: "+scene);return;
        }
        int frames=(int)(seconds*fps),most=0;using var w=new BinaryWriter(File.Create(file));w.Write(frames);w.Write(fps);var json=new System.Text.StringBuilder("[");var sw=new System.Diagnostics.Stopwatch();
        for(int i=0;i<frames;i++)
        {
            float dt=1f/fps,t=i*dt;Time.frameCount++;Time.deltaTime=dt;Time.time+=dt;foreach(var (at,act) in list)if((int)Math.Round(at*fps)==i)act();
            if(scene=="ice-haul"&&t>.45f){marks[1].position=Vector3.Lerp(foes[1],h+R*1.2f+Vector3.forward*.4f,(t-.45f)/.4f);marks[2].position=Vector3.Lerp(foes[2],h+R*1.2f-Vector3.forward*.4f,(t-.45f)/.4f);}
            sw.Start();int m=Crafts.Step(dt,near);sw.Stop();most=Math.Max(most,Crafts.Count);
            w.Write(0);w.Write(0);w.Write(Crafts.Count);w.Write(m);for(int v=0;v<Crafts.Count;v++){var p=Crafts.Points[v];foreach(var x in new[]{p.at.x,p.at.y,p.at.z,p.uv.x,p.uv.y,0,0,p.how.x,p.how.y,p.tone.r,p.tone.g,p.tone.b,p.tone.a}){if(float.IsNaN(x)||float.IsInfinity(x))bad++;w.Write(x);}}for(int v=0;v<m;v++)w.Write(Crafts.Order[v]);
            var seg=new List<string>();foreach(var at in new[]{her.position,marks[0].position,marks[1].position,marks[2].position}){Vector3 M(float y,float u=0)=>at+Vector3.right*u+Vector3.up*y;foreach(var (a,b,r) in new[]{(M(1.02f),M(1.02f),.14f),(M(.55f),M(.84f),.11f),(M(.53f),M(.05f,-.14f),.065f),(M(.53f),M(.05f,.14f),.065f),(M(.80f),M(.62f,.26f),.05f)})seg.Add(FormattableString.Invariant($"[{a.x:0.###},{a.y:0.###},{a.z:0.###},{b.x:0.###},{b.y:0.###},{b.z:0.###},{r:0.###}]"));}
            json.Append(i>0?",[":"[").Append(string.Join(",",seg)).Append(']');
        }
        File.WriteAllText(file+".json",json.Append(']').ToString());Console.WriteLine($"{scene}: most corner points in one picture {most} of {Crafts.Room}; still alive at the end: {Crafts.Live}; {sw.Elapsed.TotalMilliseconds/frames:0.00} ms a picture");
        if(bad>0)Console.WriteLine($"WRONG: {bad} values are no numbers");
    }
    // Lielle's ultimate: she crouches on the right, is gone, comes out behind the target and dashes through it, the blow landing as she passes. Left slot: what Slash.shader draws (today's heavy thrust, all there was), right slot: the water of Deluge.cs. "before" is slot 0 alone, "after" both (near.py ... 2).
    static void Ult(string file)
    {
        const int fps=30,frames=81,appear=10,wind=10,blow=19;using var w=new BinaryWriter(File.Create(file));w.Write(frames);w.Write(fps);UnityEngine.Random.R=new System.Random(5);
        var who=new GameObject("Hero").AddComponent<Fighter>();who.transform.rotation=Quaternion.LookRotation(Vector3.right);Slashes.Clear();Deluge.Clear();
        Vector3 start=new(2.3f,0,-.7f),behind=new(-.95f,0,0),foe=default;var json=new System.Text.StringBuilder("[");int snare=0,most=0;
        void Man(List<string> seg,Vector3 at,float low,float way){Vector3 M(float y,float u=0)=>at+Vector3.right*(u*way)+Vector3.up*(y*low);foreach(var (a,b,r) in new[]{(M(1.02f),M(1.02f),.14f),(M(.55f),M(.84f),.11f),(M(.53f),M(.05f,-.14f),.065f),(M(.53f),M(.05f,.14f),.065f),(M(.80f),M(.62f,.26f),.05f)})seg.Add(FormattableString.Invariant($"[{a.x:0.###},{a.y:0.###},{a.z:0.###},{b.x:0.###},{b.y:0.###},{b.z:0.###},{r:0.###}]"));}
        for(int i=0;i<frames;i++)
        {
            float dt=1f/fps;Time.frameCount++;Time.deltaTime=dt;Time.time+=dt;var her=i<appear?start:behind;float go=i<blow?.5f*Mathf.Pow(Mathf.InverseLerp(blow-4,blow,i),2):.5f+.5f*(1-Mathf.Pow(1-Mathf.InverseLerp(blow,blow+7,i),2));if(i>=appear)her=Vector3.Lerp(behind,new Vector3(1.35f,0,0),go)+Vector3.back*(Mathf.Sin(go*Mathf.PI)*.34f);who.transform.position=her;
            if(i==3)Deluge.Gather(start);
            if(i==wind)snare=Deluge.Snare(foe,Vector3.right);
            if(i>wind&&i<blow)Deluge.Hold(snare,foe);
            if(i==blow){Slashes.Blow(Slashes.Look.Water,who,her+new Vector3(.10f,.86f,0),her+new Vector3(.50f,.88f,0),her+new Vector3(.28f,.88f,0),null,true,1);Deluge.Burst(foe,Vector3.right,false);}
            Lash(w,dt);
            int m=Deluge.Step(dt,FollowCam.Near);most=Math.Max(most,Deluge.Count);w.Write(Deluge.Count);w.Write(m);for(int v=0;v<Deluge.Count;v++){var p=Deluge.Points[v];foreach(var x in new[]{p.at.x,p.at.y,p.at.z,p.a.x,p.a.y,p.a.z,p.a.w,p.b.x,p.b.y,p.b.z,p.b.w,0,0}){if(float.IsNaN(x)||float.IsInfinity(x))bad++;w.Write(x);}}for(int v=0;v<m;v++)w.Write(Deluge.Order[v]);
            var seg=new List<string>();Man(seg,foe,1,1);if(i<8||i>=appear)Man(seg,her,i>=3&&i<8?.72f:1,i<appear?-1:1);json.Append(i>0?",[":"[").Append(string.Join(",",seg)).Append(']');
        }
        File.WriteAllText(file+".json",json.Append(']').ToString());Console.WriteLine($"deluge: most corner points in one picture {most}; still alive at the end: {Deluge.Live}");
        // Given up in the wind-up (nobody holds the rings any more): they must be gone soon.
        Deluge.Clear();Deluge.Snare(foe,Vector3.right);for(int i=0;i<12;i++)Deluge.Step(1f/fps,FollowCam.Near);Console.WriteLine(Deluge.Live==0?"rings let go: gone":"WRONG: rings left hanging");
        if(bad>0)Console.WriteLine($"WRONG: {bad} values are no numbers");
    }
    static void Slash(string file,bool water)
    {
        const int fps=60,each=30;int count=water?3:2;using var w=new BinaryWriter(File.Create(file));w.Write(count*each);w.Write(fps);UnityEngine.Random.R=new System.Random(5);
        var who=new GameObject("Hero").AddComponent<Fighter>();who.transform.rotation=Quaternion.LookRotation(Vector3.right);Slashes.Clear();
        for(int n=0;n<count;n++)
        {
            bool straight=water?n!=1:n==1,heavy=n==count-1;Vector3 from=water?new(.10f,.86f,0):new(.02f,.54f,0),tip=water?new(straight?.50f:.42f,.88f,0):straight?new(.60f,.74f,0):new(.54f,.40f,0),joint=water?new(.28f,.88f,0):new(.30f,.60f,0);float roll=water?-52:62;
            for(int i=0;i<each;i++)
            {
                Time.frameCount++;Time.deltaTime=1f/fps;Time.time+=1f/fps;
                if(i==3){Slashes.Blow(water?Slashes.Look.Water:Slashes.Look.Fire,who,from,tip,joint,straight?null:roll,heavy,1);}
w.Write(0);w.Write(0);
                Lash(w,1f/fps);
            }
        }
        if(bad>0)Console.WriteLine($"WRONG: {bad} values are no numbers");
    }
    // The swirls of fire round somebody who is healed or made stronger (Fx.Wind): one figure in the middle.
    static void Bless(string[] a)
    {
        const int fps=30,frames=36;Time.captureFramerate=fps;using var w=new BinaryWriter(File.Create(a[0]));w.Write(frames);w.Write(fps);Live();UnityEngine.Random.R=new System.Random(5);var json=new System.Text.StringBuilder("[");
        for(int i=0;i<frames;i++)
        {
            Time.frameCount++;Time.deltaTime=1f/fps;Time.time+=1f/fps;float t=i/(float)fps,k=i/(float)frames;var foot=Vector3.zero;
            for(int j=0;j<3;j++)Blaze.Spiral(foot,1.5f,.52f,.36f,.06f,j*2.094f+t*7,.9f,.065f,1,.9f,5+j*5,Mathf.InverseLerp(.65f,1,k),default,Mathf.Max(0,k*1.5f-.6f),Mathf.Min(1,k*3));
            Dump(w,typeof(Blaze),false);Flare(w,1f/fps);json.Append(i>0?",[]":"[]");
        }
        File.WriteAllText(a[0]+".json",json.Append(']').ToString());
    }
    static void Main(string[] a)
    {
        if(a[1]=="crafts"){Crafted(a[0],a[2]);return;}if(a[1]=="slash"){Slash(a[0],true);return;}if(a[1]=="deluge"){Ult(a[0]);return;}
        if(a[1] is "beam" or "call"){Beam(a[0],a[1]=="call");return;}if(a[1]=="halo"){Halo(a[0]);return;}if(a[1]=="hits"){Marks_(a[0]);return;}if(a[1] is "sanct" or "screen" or "vow" or "shot" or "pulse"){Light(a[0],a[1]);return;}
        if(a[1]=="fight"){Fight(a);return;}if(a[1]=="bless"){Bless(a);return;}if(a[1]=="lin"){Runs(a);return;}if(a[1]=="burn"){Burns(a);return;}if(a[1]=="cold"){Colds(a);return;}if(a[1]=="steps"){Steps_(a);return;}if(a[1] is "fan" or "fist"){Punches(a);return;}if(a[1]=="slam"){Slams_(a);return;}if(a[1]=="dome"){Domes(a);return;}if(a[1]=="rim"){float reach=a.Length>2?float.Parse(a[2],System.Globalization.CultureInfo.InvariantCulture):2.2f;File.WriteAllText(a[0]+".clay.json",Crater.Meshes(("rim",Crater.Clay.Rim(reach,(int)Math.Round(Math.Clamp(reach*6,8,24))))));Console.WriteLine($"rim of {reach} m");return;}if(a[1]=="dragon"){Drakes(a);return;}
        Console.WriteLine("no such picture: "+a[1]);
    }
    static Threads Held;
    // Her real attack 1, attack 2 or run with so many stacks, as the simulation of the fight played it (Tools/sim/run.sh film, see run.sh): fight <stacks 1..12> <Attack 1|Attack 2|Run> [left]. Two pictures in one: the marks of the hits (HitShape.hlsl, slot 0) and the live fire (slot 1); near.py shows both with 2.
    static void Fight(string[] a)
    {
        const int fps=30;float lit=int.Parse(a[2])/12f;string scene=(a[3]=="run"?"Run":"Attack "+a[3])+", "+(a.Length>4?a[4]:"right");
        var lines=File.ReadAllLines(Path.Combine(Path.GetDirectoryName(Path.GetFullPath(a[0])),"blows.txt")).Where(l=>l.StartsWith(scene+"|")).Select(l=>l.Split('|')).ToArray();if(a[3]=="run")lines=lines.TakeWhile(l=>l[2]!="hit").ToArray();if(lines.Length==0){Console.WriteLine("not filmed: "+scene);return;}
        static Vector3[] Read(string t){var n=t.Split(' ',StringSplitOptions.RemoveEmptyEntries).Select(x=>float.Parse(x,System.Globalization.CultureInfo.InvariantCulture)).ToArray();return Enumerable.Range(0,n.Length/3).Select(k=>new Vector3(n[k*3],n[k*3+1],n[k*3+2])).ToArray();}
        var her=lines.Select(l=>Read(l[3])).ToArray();var his=lines.Select(l=>Read(l[4])).ToArray();int count=lines.Length;float middle=a[3]=="run"?her[count/2][0].x:(her[0][0].x+his[0][0].x)/2,deepest=her[0][0].z;var off=new Vector3(-middle,0,-deepest);foreach(var p in her.Concat(his))for(int k=0;k<p.Length;k++)p[k]+=off;
        // Which limb strikes: the one that reaches farthest at the hit, from the beginning of the blow until a little after it (Hero.Burn).
        var limbs=new[]{8,11,14,18};var strikes=new int[count];for(int i=0;i<count;i++)if(lines[i][2]=="hit"){var h=her[i];float way=Mathf.Sign(his[i][0].x-h[0].x);int best=limbs.OrderByDescending(k=>(h[k].x-h[0].x)*way+(k>11?.12f:0)).First();for(int k=Math.Max(0,i-16);k<Math.Min(count,i+28);k++)if(strikes[k]==0||k<=i)strikes[k]=best;}
        using var w=new BinaryWriter(File.Create(a[0]));w.Write(count/2);w.Write(fps);Live();UnityEngine.Random.R=new System.Random(5);Time.captureFramerate=60;
        var go=new GameObject("Lin");var body=go.AddComponent<Animator>();var who=go.AddComponent<Hero>();who.Right=true;Transform B(HumanBodyBones b)=>body.GetBoneTransform(b);B(HumanBodyBones.Hips);var bones=new[]{(HumanBodyBones.Head,5),(HumanBodyBones.LeftLowerArm,7),(HumanBodyBones.LeftHand,8),(HumanBodyBones.RightLowerArm,10),(HumanBodyBones.RightHand,11),(HumanBodyBones.LeftLowerLeg,13),(HumanBodyBones.LeftFoot,14),(HumanBodyBones.LeftToes,15),(HumanBodyBones.RightLowerLeg,17),(HumanBodyBones.RightFoot,18),(HumanBodyBones.RightToes,19)};
        float size=(her[0][8]-her[0][7]).magnitude/.231f;Vector3 Knuckle(Vector3 wrist,Vector3 elbow)=>wrist+(wrist-elbow).normalized*(.071f*size);
        void Pose(Vector3[] p){go.transform.position=new Vector3(p[0].x,0,p[0].z);foreach(var (b,k) in bones)B(b).position=p[k];B(HumanBodyBones.LeftMiddleProximal).position=Knuckle(p[8],p[7]);B(HumanBodyBones.RightMiddleProximal).position=Knuckle(p[11],p[10]);}
        Pose(her[0]);var flames=go.AddComponent<Flames>();flames.Wake(body);flames.Ruled=true;flames.Lit=lit;var json=new System.Text.StringBuilder("[");int most=0,puffs=0;var marks=new List<(Vector3 at,Vector3 way,float wide,float life,float form,float size,float own,int born)>();Vector3 right=FollowCam.View*Vector3.right,up=FollowCam.View*Vector3.up,near=FollowCam.Near;
        for(int i=0;i<count;i++)
        {
            Time.frameCount++;Time.deltaTime=1/60f;Time.time+=1/60f;var p=her[i];Pose(p);float speed=i>0?(p[0]-her[i-1][0]).magnitude*60:0;
            if(lines[i][2]=="hit"){var tip=p[strikes[i]];var way=new Vector3(Mathf.Sign(his[i][0].x-p[0].x),0,0);bool heavy=strikes[i]>11;var chest=his[i][3];var at=new Vector3(chest.x-way.x*.16f,Mathf.Clamp(tip.y,.35f,1),chest.z);float more=Mathf.Lerp(.84f,1,Mathf.Sqrt(lit));marks.Add((at,way,(heavy?.48f:.42f)*more,heavy?.46f:.32f,heavy?3:1,heavy?2:0,marks.Count*7.3f+2.1f,i));Pyre.Puffs(at,way,heavy?.46f:.30f,heavy?4:2,lit);}
            flames.Show(strikes[i]>0?B(bones.First(b=>b.Item2==strikes[i]).Item1):null,.30f,.26f,strikes[i]>0||speed>1.5f,Color.red);Footfire.Step();most=Math.Max(most,Get<List<Vector3>>(typeof(Pyre),"fv").Count);puffs=Math.Max(puffs,Pyre.Smoking);
            if(i%2==0){typeof(Pyre).GetMethod("Step",BindingFlags.NonPublic|BindingFlags.Static).Invoke(null,new object[]{1/60f});typeof(Pyre).GetMethod("Clear",BindingFlags.NonPublic|BindingFlags.Static).Invoke(null,null);continue;}
            if(i/2>=count/2)break;var on=marks.Where(m=>(i-m.born)/60f<m.life).ToArray();w.Write(on.Length*8);w.Write(on.Length*12);
            for(int half=0;half<2;half++)foreach(var m in on){float age=(i-m.born)/60f/m.life;var mid=m.at+m.way*(.10f*m.wide*age)+near*(half==1?1.1f:-.4f)*0;for(int c=0;c<4;c++){float x=c<2?-.70f:1.45f,y=c is 0 or 3?-1:1;var v=mid+(right*(m.way.x*x)+up*(m.way.x*y))*m.wide;foreach(var f in new[]{v.x,v.y,v.z,x,y,half==1?-1.1f:.4f,m.form,half,age,m.own,0,m.size,0})w.Write(f);}}
            for(int q=0;q<on.Length*2;q++)foreach(int c in new[]{0,1,2,0,2,3})w.Write((ushort)(q*4+c));
            Flare(w,1/60f);
            var seg=new List<(Vector3 a,Vector3 b,float r,int mark)>();void Man(Vector3[] b,int mark){float s=size;foreach(var (x,y,r) in new[]{(0,1,.13f),(1,3,.13f),(3,4,.07f),(6,7,.055f),(7,8,.045f),(9,10,.055f),(10,11,.045f),(12,13,.085f),(13,14,.055f),(16,17,.085f),(17,18,.055f)})seg.Add((b[x],b[y],r*s,mark));var top=b[5]+(b[5]-b[4]).normalized*(.10f*s);seg.Add((top,top,.19f*s,mark));}
            Man(p,0);Man(his[i],2);foreach(var (hand,low) in new[]{(8,7),(11,10)}){var d=(p[hand]-p[low]).normalized;seg.Add((p[hand]+d*(.030f*size),p[hand]+d*(.066f*size),.045f*size,1));}
            foreach(var (foot,low,toe) in new[]{(14,13,15),(18,17,19)}){var shin=(p[foot]-p[low]).normalized;var toes=(p[toe]-p[foot]).normalized;var down=Vector3.ProjectOnPlane(shin,toes).normalized;var sole=toes*.865f-down*.5f;down=toes*.5f+down*.865f;var at=p[foot]+down*(.058f*size);seg.Add((at-sole*(.03f*size),at+sole*(.115f*size),.054f*size,1));}
            json.Append(i>1?",[":"[").Append(string.Join(",",seg.Select(x=>FormattableString.Invariant($"[{x.a.x:0.###},{x.a.y:0.###},{x.a.z:0.###},{x.b.x:0.###},{x.b.y:0.###},{x.b.z:0.###},{x.r:0.###},{x.mark}]")))).Append(']');
        }
        File.WriteAllText(a[0]+".json",json.Append(']').ToString());Console.WriteLine($"{scene}, {a[2]} stacks: {count/2} pictures, most corner points {most}, most puffs {puffs}, hits at {string.Join(' ',marks.Select(m=>m.born/2))}");if(bad>0)Console.WriteLine($"WRONG: {bad} values are no numbers");
    }
    // Lin runs in from the left, stops, kicks and strikes with her fist: the fire of her hands, feet and steps with so many stacks (1 to 12).
    static void Runs(string[] a)
    {
        const int fps=30,frames=96;Time.captureFramerate=fps;float lit=(a.Length>2?int.Parse(a[2]):12)/12f;var spin=Quaternion.AngleAxis(a.Length>3?float.Parse(a[3]):0,Vector3.up);
        using var w=new BinaryWriter(File.Create(a[0]));w.Write(frames);w.Write(fps);Live();UnityEngine.Random.R=new System.Random(5);
        var go=new GameObject("Lin");var body=go.AddComponent<Animator>();var who=go.AddComponent<Hero>();who.Right=true;go.transform.rotation=Quaternion.LookRotation(Vector3.right);Transform B(HumanBodyBones b)=>body.GetBoneTransform(b);
        const float speed=3.2f,stop=1.05f,begin=1.35f,hit=1.62f,jab=2.15f,lands=2.32f;float X(float t)=>-2.35f+speed*Mathf.Min(t,stop);go.transform.position=new Vector3(X(0),0,0);B(HumanBodyBones.Hips);var flames=go.AddComponent<Flames>();foreach(var b in new[]{HumanBodyBones.LeftLowerArm,HumanBodyBones.RightLowerArm,HumanBodyBones.LeftLowerLeg,HumanBodyBones.RightLowerLeg})B(b).position=Vector3.zero;B(HumanBodyBones.LeftHand).position=B(HumanBodyBones.RightHand).position=new Vector3(0,.171f,0);B(HumanBodyBones.LeftFoot).position=B(HumanBodyBones.RightFoot).position=new Vector3(0,.275f,0);flames.Wake(body);flames.Ruled=true;flames.Lit=lit;
        static Vector3 Way((float t,Vector3 at)[] k,float t){int i=0;while(i<k.Length-1&&k[i+1].t<t)i++;if(i==k.Length-1)return k[i].at;float u=Mathf.SmoothStep(0,1,(t-k[i].t)/(k[i+1].t-k[i].t));return Vector3.Lerp(k[i].at,k[i+1].at,u);}
        static Vector3 M(float x,float y,float z=0)=>new(x,y,z);var json=new System.Text.StringBuilder("[");int most=0;
        var kick=new[]{(0f,M(-.20f,.07f,.08f)),(begin,M(-.20f,.07f,.08f)),(begin+.13f,M(-.14f,.42f,-.28f)),(hit,M(.54f,.68f,-.02f)),(hit+.18f,M(.52f,.66f,-.02f)),(hit+.42f,M(-.20f,.07f,.08f))};
        var fist=new[]{(0f,M(.20f,.93f,-.08f)),(jab,M(.20f,.93f,-.08f)),(jab+.08f,M(.05f,.88f,-.10f)),(lands,M(.55f,.90f,-.02f)),(lands+.12f,M(.55f,.90f,-.02f)),(lands+.34f,M(.20f,.93f,-.08f))};
        for(int i=0;i<frames;i++)
        {
            float t=i/(float)fps,dt=1f/fps,run=1-Mathf.SmoothStep(0,1,(t-stop+.05f)/.16f),lean=Mathf.SmoothStep(0,1,(t-begin)/(hit-begin))*(1-Mathf.SmoothStep(0,1,(t-hit-.2f)/.26f)),q=t*17;Time.frameCount++;Time.deltaTime=dt;Time.time+=dt;var at=new Vector3(X(t),0,0);go.transform.position=at;
            Vector3 Leg(float p)=>M(.34f*Mathf.Cos(p),.09f+.26f*Mathf.Max(0,-Mathf.Sin(p)),0);Vector3 Arm(float p,float z)=>M(.10f+.26f*Mathf.Cos(p),.74f+.10f*Mathf.Cos(p),z);
            Vector3 hips=at+M(0,.55f),chest=at+M(.02f+.12f*run-.16f*lean,.80f-.04f*lean),head=at+M(.05f+.18f*run-.30f*lean,.98f-.03f*run-.08f*lean),foot=at+Vector3.Lerp(Way(kick,t),Leg(q)+M(0,0,.07f),run),stand=at+Vector3.Lerp(M(.14f,.07f,-.06f),Leg(q+Mathf.PI)+M(0,0,-.07f),run),front=at+Vector3.Lerp(Way(fist,t),Arm(q,-.17f),run),back=at+Vector3.Lerp(M(.13f-.20f*lean,.95f-.07f*lean,.12f),Arm(q+Mathf.PI,.17f),run);
            Vector3 Joint(Vector3 root,Vector3 end,Vector3 out_,float low){var mid=(root+end)*.5f+out_;return end+(mid-end).normalized*low;}
            var knee=Joint(hips,foot,M(.12f,.06f,-.06f),.252f);var knee2=Joint(hips,stand,M(.12f,0,0),.252f);var elbow=Joint(chest,front,M(-.10f*run,-.12f,-.06f),.171f);var elbow2=Joint(chest,back,M(-.10f*run,-.12f,.06f),.171f);
            void Put(HumanBodyBones b,Vector3 p)=>B(b).position=spin*p;go.transform.position=spin*at;go.transform.rotation=spin*Quaternion.LookRotation(Vector3.right);
            // Her real fist and shoe, measured on the model: painted pink, no pixel of them may show.
            const float size=.74f;Vector3 Knuckle(Vector3 wrist,Vector3 elbow_)=>wrist+(wrist-elbow_).normalized*(.071f*size);Vector3 Toe(Vector3 ankle,Vector3 knee_){var shin=(ankle-knee_).normalized;var ahead=Vector3.ProjectOnPlane(Vector3.right,shin).normalized;return ankle+(ahead*.107f+shin*.062f)*size;}
            Put(HumanBodyBones.Head,head-Vector3.up*.08f);Put(HumanBodyBones.RightLowerLeg,knee);Put(HumanBodyBones.RightFoot,foot);Put(HumanBodyBones.LeftLowerLeg,knee2);Put(HumanBodyBones.LeftFoot,stand);Put(HumanBodyBones.LeftLowerArm,elbow);Put(HumanBodyBones.LeftHand,front);Put(HumanBodyBones.RightLowerArm,elbow2);Put(HumanBodyBones.RightHand,back);Put(HumanBodyBones.LeftMiddleProximal,Knuckle(front,elbow));Put(HumanBodyBones.RightMiddleProximal,Knuckle(back,elbow2));Put(HumanBodyBones.RightToes,Toe(foot,knee));Put(HumanBodyBones.LeftToes,Toe(stand,knee2));
            Transform striking=t>=begin&&t<hit+.22f?B(HumanBodyBones.RightFoot):t>=jab&&t<lands+.22f?B(HumanBodyBones.LeftHand):null;
            flames.Show(striking,.30f,.26f,run>.5f,Color.red);Footfire.Step();most=Math.Max(most,Get<List<Vector3>>(typeof(Pyre),"fv").Count);Dump(w,typeof(Blaze),false);Flare(w,dt);
            var seg=new List<(Vector3 a,Vector3 b,float r)>{(head,head,.15f),(hips,chest,.11f),(chest,elbow,.050f),(elbow,front,.045f),(chest,elbow2,.050f),(elbow2,back,.045f),(hips,knee,.075f),(knee,foot,.045f),(hips,knee2,.075f),(knee2,stand,.045f)};
            int plain=seg.Count;foreach(var (wrist,low) in new[]{(front,elbow),(back,elbow2)}){var d=(wrist-low).normalized;seg.Add((wrist+d*(.030f*size),wrist+d*(.066f*size),.045f*size));}
            foreach(var (ankle,low) in new[]{(foot,knee),(stand,knee2)}){var d=Toe(ankle,low)-ankle;var ahead=Vector3.ProjectOnPlane(Vector3.right,(ankle-low).normalized).normalized;var sole=ankle+(ankle-low).normalized*(.058f*size);seg.Add((sole+ahead*(.007f*size),sole+ahead*(.155f*size),.054f*size));}
            for(int n=0;n<seg.Count;n++)seg[n]=(spin*seg[n].a,spin*seg[n].b,seg[n].r);
            json.Append(i>0?",[":"[").Append(string.Join(",",seg.Select((x,n)=>FormattableString.Invariant($"[{x.a.x:0.###},{x.a.y:0.###},{x.a.z:0.###},{x.b.x:0.###},{x.b.y:0.###},{x.b.z:0.###},{x.r:0.###},{(n>=plain?1:0)}]")))).Append(']');
        }
        File.WriteAllText(a[0]+".json",json.Append(']').ToString());Console.WriteLine($"lin: most corner points of fire in one picture {most}");if(bad>0)Console.WriteLine($"WRONG: {bad} values are no numbers");
    }
    // Four enemies that burn: stacks alone, level 1, 3 and 6, from left to right, as stand-ins that sway. Only the new fire: the drops of Fx.Ablaze are drawn with a shader this harness does not have.
    // The flames of a giant blow, as Fx.Hit throws them: of an enemy on the left, of Lielle (water) on the right, one stand-in under each.
    static void Colds(string[] a)
    {
        const int fps=30,frames=20;Time.captureFramerate=fps;using var w=new BinaryWriter(File.Create(a[0]));w.Write(frames);w.Write(fps);Live();Skin();typeof(Threads).GetField("one",BindingFlags.NonPublic|BindingFlags.Static).SetValue(null,Held);UnityEngine.Random.R=new System.Random(5);
        var json=new System.Text.StringBuilder("[");var fly=typeof(Blaze).GetMethod("Fly",BindingFlags.NonPublic|BindingFlags.Static);
        for(int i=0;i<frames;i++)
        {
            Time.frameCount++;Time.deltaTime=1f/fps;Time.time+=1f/fps;var seg=new List<string>();
            for(int n=0;n<2;n++){float x=n==0?-1.1f:1.1f;Cool cold=n==0?Cool.Enemy:Cool.Water;if(i==0){Blaze.Burst(new Vector3(x,.75f,-.2f),Vector3.right,8,1,.46f,cold);Blaze.Wall(new Vector3(x,.03f,0),.15f,1.3f,.34f,13,.46f,cold);}foreach(var q in new[]{(1.02f,1.02f,.14f),(.55f,.84f,.11f),(.05f,.53f,.065f)})seg.Add(FormattableString.Invariant($"[{x},{q.Item1},0,{x},{q.Item2},0,{q.Item3}]"));}
            fly.Invoke(null,new object[]{1f/fps});Dump(w,typeof(Blaze),false);Flare(w,1f/fps);json.Append(i>0?",[":"[").Append(string.Join(",",seg)).Append(']');
        }
        File.WriteAllText(a[0]+".json",json.Append(']').ToString());
    }
    // Two stand-ins run, one across the picture and one slantwise towards us, and leave their prints. "side": seen level from the side.
    static void Steps_(string[] a)
    {
        const int fps=30,frames=54;Time.captureFramerate=fps;if(a.Length>2&&a[2]=="side")FollowCam.View=Quaternion.identity;
        using var w=new BinaryWriter(File.Create(a[0]));w.Write(frames);w.Write(fps);Live();Skin();typeof(Threads).GetField("one",BindingFlags.NonPublic|BindingFlags.Static).SetValue(null,Held);UnityEngine.Random.R=new System.Random(5);
        var from=new[]{new Vector3(-1.7f,0,.35f),new Vector3(-.2f,0,1.3f)};var way=new[]{new Vector3(1,0,0),new Vector3(.75f,0,-.66f).normalized};var last=new[]{from[0],from[1]};var left=new bool[2];
        var json=new System.Text.StringBuilder("[");var most=0;
        for(int i=0;i<frames;i++)
        {
            float dt=1f/fps;Time.frameCount++;Time.deltaTime=dt;Time.time+=dt;var seg=new List<(Vector3 a,Vector3 b,float r)>();
            for(int n=0;n<2;n++)
            {
                var at=from[n]+way[n]*(2.6f*Mathf.Min(i*dt,1.1f));
                if((at-last[n]).magnitude>.42f){left[n]=!left[n];if(!Footfire.Drop(at-way[n]*.1f+Vector3.Cross(way[n],Vector3.up)*(left[n]?.09f:-.09f),-way[n],1))Console.WriteLine("WRONG: a step leaves nothing");last[n]=at;}
                Vector3 M(float y,float u=0)=>at+way[n]*u+Vector3.up*y;float s=.14f*Mathf.Sin(i*dt*13);
                seg.AddRange(new[]{(M(1.02f,.08f),M(1.02f,.08f),.14f),(M(.55f),M(.84f,.06f),.11f),(M(.53f),M(.05f,s),.065f),(M(.53f),M(.07f,-s),.065f)});
            }
            Dump(w,typeof(Blaze),false);Footfire.Step();most=Math.Max(most,Get<List<Vector3>>(typeof(Pyre),"fv").Count);Flare(w,dt);
            json.Append(i>0?",[":"[").Append(string.Join(",",seg.Select(x=>FormattableString.Invariant($"[{x.a.x:0.###},{x.a.y:0.###},{x.a.z:0.###},{x.b.x:0.###},{x.b.y:0.###},{x.b.z:0.###},{x.r:0.###}]")))).Append(']');
        }
        File.WriteAllText(a[0]+".json",json.Append(']').ToString());Console.WriteLine($"steps: most corner points of fire for all prints in one picture {most}");
    }
    // The wide punch ("fan") or the giant fist with its wake and burst ("fist"), with three stand-ins where enemies would be. The fist itself is a mesh and cannot be drawn here. "side": seen level.
    static void Punches(string[] a)
    {
        const int fps=30,frames=30;Time.captureFramerate=fps;if(a.Length>2&&a[2]=="side")FollowCam.View=Quaternion.identity;
        using var w=new BinaryWriter(File.Create(a[0]));w.Write(frames);w.Write(fps);Live();Skin();typeof(Threads).GetField("one",BindingFlags.NonPublic|BindingFlags.Static).SetValue(null,Held);
        var json=new System.Text.StringBuilder("[");var most=0;Vector3 from=new(-1.5f,0,0),dir=Vector3.right;bool fan=a[1]=="fan";
        var stand=fan?new[]{new Vector3(-.2f,0,.1f),new Vector3(.7f,0,.9f),new Vector3(.8f,0,-.8f)}:new[]{new Vector3(1.4f,0,0),new Vector3(.3f,0,.5f),new Vector3(1.9f,0,-.3f)};
        for(int i=0;i<frames;i++)
        {
            float t=i/(float)fps,dt=1f/fps;Time.frameCount++;Time.deltaTime=dt;Time.time+=dt;var seg=new List<(Vector3 a,Vector3 b,float r)>();
            foreach(var at in stand){Vector3 M(float y,float u=0)=>at+Vector3.right*u+Vector3.up*y;seg.AddRange(new[]{(M(1.02f),M(1.02f),.14f),(M(.55f),M(.84f),.11f),(M(.53f),M(.05f,-.12f),.065f),(M(.53f),M(.05f,.12f),.065f)});}
            seg.AddRange(new[]{(from+Vector3.up*1.02f,from+Vector3.up*1.02f,.14f),(from+Vector3.up*.53f,from+Vector3.up*.86f,.11f),(from+Vector3.up*.53f,from+new Vector3(-.2f,.05f,0),.065f),(from+Vector3.up*.53f,from+new Vector3(.2f,.05f,0),.065f)});
            float start=4*dt,s=t-start;
            if(fan&&s>=0&&s<.52f){float k=Mathf.Min(1,s/.22f),go=1-(1-k)*(1-k);Thrust.Fan(from,dir,55,Mathf.Lerp(.45f,3,go),Mathf.SmoothStep(.4f,1,k*3),Mathf.InverseLerp(.22f,.52f,s),7);for(int n=0;n<3;n++){var to=stand[n]+Vector3.up*.7f;if(s>.12f)Thrust.Spray(to,(stand[n]-from).normalized,.95f,(s-.12f)/.46f,3+n);}}
            if(!fan&&s>=0){const float fly=.4f;float k=Mathf.Min(1,s/fly),go=1-(1-k)*(1-k);var way=dir*3;var at=from+dir*.75f+Vector3.up*.78f+way*go;if(s<.34f)Thrust.Spray(from+dir*.75f+Vector3.up*.78f,dir,.7f,s/.34f,11);if(s<fly+.1f)Thrust.Wake(at,dir,1.05f*Mathf.SmoothStep(.35f,1,k*5),Mathf.Min(2.4f,.5f+way.magnitude*go),s,Mathf.InverseLerp(fly,fly+.1f,s),5);else Thrust.Spray(from+dir*.75f+Vector3.up*.78f+way+dir*.2f,dir,1.55f,(s-fly-.1f)/.5f,9);}
            Dump(w,typeof(Blaze),false);most=Math.Max(most,Get<List<Vector3>>(typeof(Threads),"v").Count);Sort();Dump(w,typeof(Threads),true);
            json.Append(i>0?",[":"[").Append(string.Join(",",seg.Select(x=>FormattableString.Invariant($"[{x.a.x:0.###},{x.a.y:0.###},{x.a.z:0.###},{x.b.x:0.###},{x.b.y:0.###},{x.b.z:0.###},{x.r:0.###}]")))).Append(']');
        }
        File.WriteAllText(a[0]+".json",json.Append(']').ToString());Console.WriteLine($"{a[1]}: most corner points of threads in one picture {most}");
    }
    // The slam of her dragon with eight stand-ins round it: ground wave, pillar, three small ones, as Fx.Slammed and Fx.After call them. The dragon itself is a mesh and is not drawn.
    static void Slams_(string[] a)
    {
        const int fps=30,frames=54;Time.captureFramerate=fps;if(a.Length>2&&a[2]=="side")FollowCam.View=Quaternion.identity;
        using var w=new BinaryWriter(File.Create(a[0]));w.Write(frames);w.Write(fps);Live();Skin();typeof(Threads).GetField("one",BindingFlags.NonPublic|BindingFlags.Static).SetValue(null,Held);
        var json=new System.Text.StringBuilder("[");var most=0;Vector3 foot=new(0,.03f,0);
        for(int i=0;i<frames;i++)
        {
            float t=i/(float)fps,dt=1f/fps;Time.frameCount++;Time.deltaTime=dt;Time.time+=dt;var seg=new List<(Vector3 a,Vector3 b,float r)>();
            for(int n=0;n<8;n++){float q=n*.785f+.3f,d=n%2==0?1.1f:2.2f;var at=new Vector3(Mathf.Cos(q)*d,0,Mathf.Sin(q)*d*.8f);Vector3 M(float y,float u=0)=>at+Vector3.right*u+Vector3.up*y;seg.AddRange(new[]{(M(1.02f),M(1.02f),.14f),(M(.55f),M(.84f),.11f),(M(.53f),M(.05f,-.12f),.065f),(M(.53f),M(.05f,.12f),.065f)});}
            float s=t-3*dt;
            if(s>=0){Thrust.Crown(foot,2.9f,1,s/.72f,7);float k=s/1.35f;if(k<1){float up=1-Mathf.Pow(1-Mathf.Min(1,k*2.4f),3),power=up*(1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.45f,1,k)));Thrust.Pillar(foot,3.3f*(.35f+.65f*up),.85f,s,power,5);}
                float small=s-.42f*1.35f;if(small>0&&small<.62f)for(int n=0;n<3;n++){var spot=foot+new Vector3((n-1)*1.75f,0,n==1?1.1f:-.55f);float b=small/.62f;Thrust.Pillar(spot,1.1f,.31f,small,Mathf.Min(1,.3f+b*5)*(1-Mathf.SmoothStep(0,1,(b-.4f)/.6f)),9+n,6);Thrust.Crown(spot,.62f,.36f,b,12+n,9);}}
            Dump(w,typeof(Blaze),false);most=Math.Max(most,Get<List<Vector3>>(typeof(Threads),"v").Count);Sort();Dump(w,typeof(Threads),true);
            json.Append(i>0?",[":"[").Append(string.Join(",",seg.Select(x=>FormattableString.Invariant($"[{x.a.x:0.###},{x.a.y:0.###},{x.a.z:0.###},{x.b.x:0.###},{x.b.y:0.###},{x.b.z:0.###},{x.r:0.###}]")))).Append(']');
        }
        File.WriteAllText(a[0]+".json",json.Append(']').ToString());Console.WriteLine($"slam: most corner points of threads in one picture {most}");
    }
    // Her dome that breaks: flames on its edge (the plates are a mesh and are not drawn), then the tongues that fly and the ring that runs out to the reach of the rule (a second ring of dim points at 1.4 m is not drawn). calm: it goes out at the end of its time, nothing bursts. shell.py adds the ball itself.
    static void Domes(string[] a)
    {
        const int fps=30,frames=132;const float breaks=1.6f;bool calm=a.Length>2&&a[2]=="calm";Time.captureFramerate=fps;if(a.Length>2&&a[2]=="side")FollowCam.View=Quaternion.identity;
        using var w=new BinaryWriter(File.Create(a[0]));w.Write(frames);w.Write(fps);Live();Skin();typeof(Threads).GetField("one",BindingFlags.NonPublic|BindingFlags.Static).SetValue(null,Held);
        var json=new System.Text.StringBuilder("[");var floor=new StringBuilderLike();var most=0;const float fit=.8f,wideBall=1.2f,high=.45f,mark=1.1f,reach=1.4f;
        for(int i=0;i<frames;i++)
        {
            float t=i/(float)fps,dt=1f/fps;Time.frameCount++;Time.deltaTime=dt;Time.time+=dt;var seg=new List<(Vector3 a,Vector3 b,float r)>();
            for(int n=0;n<3;n++){float q=n*2.1f+.4f;var at=new Vector3(Mathf.Cos(q)*1.25f,0,Mathf.Sin(q));Vector3 M(float y,float u=0)=>at+Vector3.right*u+Vector3.up*y;seg.AddRange(new[]{(M(1.02f),M(1.02f),.14f),(M(.55f),M(.84f),.11f),(M(.53f),M(.05f,-.12f),.065f),(M(.53f),M(.05f,.12f),.065f)});}
            seg.AddRange(new[]{(Vector3.up*.95f,Vector3.up*.95f,.14f),(Vector3.up*.45f,Vector3.up*.75f,.11f),(Vector3.up*.45f,new Vector3(-.2f,.05f,0),.065f),(Vector3.up*.45f,new Vector3(.2f,.05f,0),.065f)});
            float s=t-breaks,r=wideBall*fit;var mid=Vector3.up*(high*fit);var view=FollowCam.View;Vector3 right=view*Vector3.right,top=view*Vector3.up;
            if(s<0)Domefire.Hold(json,Vector3.zero,mark*fit,Mathf.Min(1,t*3.4f),Mathf.Clamp01(1-Mathf.Abs(t-1)*3),true);else if(s<dt&&!calm&&!Storm.On)Pyre.Burst(Vector3.up*(.7f*fit),8,.40f*fit);Domefire.Step(dt);Crater.Written(floor);if(s<.1f&&!Storm.On){float burn=Mathf.Clamp01(t*3-.5f)*Mathf.Clamp01(1-s*10);for(int n=0;n<15;n++){float odd=Mathf.Repeat(n*.618f+.3f,1),q=Mathf.Lerp(.02f,.98f,(n+(odd-.5f)*.85f*(n%14==0?0:1))/14f)*Mathf.PI,lean=Mathf.Cos(q),tall=(.11f+.30f*odd*odd+.08f+.07f*Mathf.Sin(n*1.7f+Time.time*9))*burn,sway=Mathf.Sin(Time.time*8+n*2.1f)*.05f;for(int k=0;k<6;k++){float u=k/5f,ang=q+(lean*.9f*u+sway*u*u)*tall/r;Blaze.P[k]=mid+(right*Mathf.Cos(ang)+top*Mathf.Sin(ang))*(r*.97f+tall*.42f*(u-.12f));}Thrust.Tongue(6,(.075f+.055f*odd)*(.6f+.4f*burn),n%3==0?.90f:n%3==1?.66f:.48f,n*3,0);}}
            if(s>=0&&!calm){if(Storm.On)Domefire.Scraps(mid,r,s/.40f,5);else Thrust.Scatter(mid,r,s/.40f,5);float size=.55f*fit;if(Storm.On)Domefire.Blast(Vector3.zero,mark*.8f*fit,reach,fit,s/.56f,7);else Thrust.Crown(Vector3.zero,reach-.06f*size,size,s/.56f,7,16,mark*.75f*fit,.2f,ring:false);}
            most=Math.Max(most,Get<List<Vector3>>(typeof(Threads),"v").Count);Sort();Dump(w,typeof(Threads),true);Flare(w,dt);
            json.Append(i>0?",[":"[").Append(string.Join(",",seg.Select(x=>FormattableString.Invariant($"[{x.a.x:0.###},{x.a.y:0.###},{x.a.z:0.###},{x.b.x:0.###},{x.b.y:0.###},{x.b.z:0.###},{x.r:0.###}]")))).Append(']');
        }
        File.WriteAllText(a[0]+".json",json.Append(']').ToString());File.WriteAllText(a[0]+".foot.json",floor.Done());File.WriteAllText(a[0]+".clay.json",Crater.Meshes(("foot",Crater.Clay.Foot()),("rock",Crater.Clay.Rock())));Console.WriteLine($"dome: most corner points of threads in one picture {most}");
    }
    // Her dragon on the way Fx.After leads it, out of the hole in a widening circle. Its body and head are meshes: a dark stand-in lies along the way of the head.
    static void Drakes(string[] a)
    {
        const int fps=30,frames=42;Time.captureFramerate=fps;if(a.Length>2&&a[2]=="side")FollowCam.View=Quaternion.identity;
        using var w=new BinaryWriter(File.Create(a[0]));w.Write(frames);w.Write(fps);Live();Skin();typeof(Threads).GetField("one",BindingFlags.NonPublic|BindingFlags.Static).SetValue(null,Held);
        var json=new System.Text.StringBuilder("[");var most=0;var drake=new Dragon();var path=new List<Vector3>();
        for(int i=0;i<frames;i++)
        {
            float t=i/(float)fps,dt=1f/fps;Time.frameCount++;Time.deltaTime=dt;Time.time+=dt;var seg=new List<(Vector3 a,Vector3 b,float r)>();
            float s=t,life=1.35f,up=s/life,q=s*8.5f+5,r=(.78f+.25f*up)*Mathf.SmoothStep(0,1,s/.2f);var head=new Vector3(Mathf.Cos(q)*r,.15f+(3.3f*.75f+1.0f)*Mathf.SmoothStep(0,1,up*1.05f),Mathf.Sin(q)*r);
            drake.Go(head);drake.Draw(null,.155f,6,Mathf.InverseLerp(.72f,1,up));path.Add(head);float far=0;
            for(int k=path.Count-1;k>0&&far<5;k--){far+=(path[k]-path[k-1]).magnitude;seg.Add((path[k],path[k-1],.15f*(1-far/7)));}
            Dump(w,typeof(Blaze),false);most=Math.Max(most,Get<List<Vector3>>(typeof(Threads),"v").Count);Sort();Dump(w,typeof(Threads),true);
            json.Append(i>0?",[":"[").Append(string.Join(",",seg.Select(x=>FormattableString.Invariant($"[{x.a.x:0.###},{x.a.y:0.###},{x.a.z:0.###},{x.b.x:0.###},{x.b.y:0.###},{x.b.z:0.###},{x.r:0.###}]")))).Append(']');
        }
        File.WriteAllText(a[0]+".json",json.Append(']').ToString());Console.WriteLine($"dragon: most corner points of threads in one picture {most}");
    }
    static void Burns(string[] a)
    {
        const int fps=30,frames=60;Time.captureFramerate=fps;
        using var w=new BinaryWriter(File.Create(a[0]));w.Write(frames);w.Write(fps);Live();Skin();typeof(Threads).GetField("one",BindingFlags.NonPublic|BindingFlags.Static).SetValue(null,Held);UnityEngine.Random.R=new System.Random(5);
        int[] level={0,1,3,6};var who=new Animator[4];for(int n=0;n<4;n++){who[n]=new GameObject("Foe"+n).AddComponent<Animator>();who[n].GetBoneTransform(HumanBodyBones.Hips);}
        var json=new System.Text.StringBuilder("[");var most=0;
        for(int i=0;i<frames;i++)
        {
            float t=i/(float)fps,dt=1f/fps;Time.frameCount++;Time.deltaTime=dt;Time.time+=dt;var seg=new List<(Vector3 a,Vector3 b,float r)>();
            for(int n=0;n<4;n++)
            {
                float x=-1.35f+.9f*n,sway=.025f*Mathf.Sin(t*5+n);Vector3 M(float u,float y,float z=0)=>new(x+u,y,z);
                Vector3 hips=M(sway,.55f),chest=M(sway*2,.82f),head=M(sway*2.4f,1.02f),hipL=M(sway-.08f,.53f),hipR=M(sway+.08f,.53f),kneeL=M(-.14f,.30f),kneeR=M(.14f,.30f),footL=M(-.17f,.05f),footR=M(.17f,.05f),
                    armL=M(sway*2-.13f,.84f),armR=M(sway*2+.13f,.84f),elbowL=M(-.24f,.68f),elbowR=M(.24f,.68f),handL=M(-.18f,.80f,-.14f),handR=M(.18f,.80f,-.14f);
                void Put(HumanBodyBones b,Vector3 p)=>who[n].GetBoneTransform(b).position=p;
                Put(HumanBodyBones.Hips,hips);Put(HumanBodyBones.Head,head-Vector3.up*.08f);Put(HumanBodyBones.LeftUpperLeg,hipL);Put(HumanBodyBones.RightUpperLeg,hipR);Put(HumanBodyBones.LeftLowerLeg,kneeL);Put(HumanBodyBones.RightLowerLeg,kneeR);Put(HumanBodyBones.LeftFoot,footL);Put(HumanBodyBones.RightFoot,footR);
                Put(HumanBodyBones.LeftUpperArm,armL);Put(HumanBodyBones.RightUpperArm,armR);Put(HumanBodyBones.LeftLowerArm,elbowL);Put(HumanBodyBones.RightLowerArm,elbowR);Put(HumanBodyBones.LeftHand,handL);Put(HumanBodyBones.RightHand,handR);
                if(i%4==0&&!Alight.Feed(who[n].transform,level[n]))Console.WriteLine("WRONG: a body does not burn");
                seg.AddRange(new[]{(head,head,.14f),(hips,chest,.11f),(armL,armR,.06f),(armL,elbowL,.05f),(elbowL,handL,.045f),(armR,elbowR,.05f),(elbowR,handR,.045f),(hipL,kneeL,.075f),(kneeL,footL,.06f),(hipR,kneeR,.075f),(kneeR,footR,.06f)});
            }
            Dump(w,typeof(Blaze),false);Alight.Step(dt);most=Math.Max(most,Get<List<Vector3>>(typeof(Pyre),"fv").Count);Flare(w,dt);
            json.Append(i>0?",[":"[").Append(string.Join(",",seg.Select(x=>FormattableString.Invariant($"[{x.a.x:0.###},{x.a.y:0.###},{x.a.z:0.###},{x.b.x:0.###},{x.b.y:0.###},{x.b.z:0.###},{x.r:0.###}]")))).Append(']');
        }
        File.WriteAllText(a[0]+".json",json.Append(']').ToString());Console.WriteLine($"burn: most corner points of fire for four bodies in one picture {most}");
        if(bad>0)Console.WriteLine($"WRONG: {bad} values are no numbers");
    }
    // Far strips first, as Threads.Bake does it.
    static void Sort(){var sorted=(List<int>)typeof(Threads).GetMethod("Behind",BindingFlags.NonPublic|BindingFlags.Static).Invoke(null,null);var tri=Get<List<int>>(typeof(Threads),"tri");var copy=sorted.ToArray();tri.Clear();tri.AddRange(copy);}
    static Threads Skin(){Held=new Threads();typeof(Threads).GetField("mesh",BindingFlags.NonPublic|BindingFlags.Instance).SetValue(Held,new Mesh());typeof(Threads).GetField("skin",BindingFlags.NonPublic|BindingFlags.Instance).SetValue(Held,System.Runtime.CompilerServices.RuntimeHelpers.GetUninitializedObject(typeof(Material)));return Held;}
}
