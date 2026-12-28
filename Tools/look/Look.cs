// Lays the fire of the game (the real Blaze.cs, Threads.cs, Swing.cs) picture by picture and writes the strips to a file that page.py turns into a page with the real shaders. See README.md.
using System;using System.Collections.Generic;using System.IO;using System.Linq;using System.Reflection;using UnityEngine;
public class Fighter:MonoBehaviour{public struct Strike{public bool basic,heavy;public string pose;public int weight;public float windup;}public bool Right=true,Busy_=true,Stunned=false;public Vector3 Drawn=>default;public void Fists(Vector4 a,Vector4 b){}}
public enum Job{Warrior,Healer}
public class Cloth:MonoBehaviour{}
public class Hero:Fighter{public Job job;public float Flare=1;}
public static class FollowCam{public static float Closeup=>0;public static Quaternion View=Quaternion.Euler(44,0,0);public static Vector3 Near=>View*Vector3.back;}
public static class Areas{public static bool Ready=true;}
public static class Crater{public static Vector3 Shift(Vector3 a)=>Vector3.zero;}
public static class Forge{public static Mesh Head()=>new Mesh();}
public static class Fx{public static void Track(Vector3 a,float b,Color c,Vector3 back=default)=>Footfire.Drop(a,back,b);public static void Tongue(Mesh m,float h,float o,Color c){}public static bool Paused;public static void Indraw(Vector3 a,float b,float c){}}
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
    // The live fire (Pyre.cs) of this picture, for Blaze.shader. The puffs of a burst are sprites and are left out.
    static Pyre Burn;
    static void Live(){Burn=(Pyre)System.Runtime.CompilerServices.RuntimeHelpers.GetUninitializedObject(typeof(Pyre));foreach(var n in new[]{"skin","fire"})typeof(Pyre).GetField(n,BindingFlags.NonPublic|BindingFlags.Instance).SetValue(Burn,System.Runtime.CompilerServices.RuntimeHelpers.GetUninitializedObject(typeof(Material)));typeof(Pyre).GetField("one",BindingFlags.NonPublic|BindingFlags.Static).SetValue(null,Burn);}
    static void Flare(BinaryWriter w,float dt)
    {
        var t=typeof(Pyre);t.GetMethod("Step",BindingFlags.NonPublic|BindingFlags.Static).Invoke(null,new object[]{dt});var v=Get<List<Vector3>>(t,"fv");var uv=Get<List<Vector2>>(t,"fuv");var a=Get<List<Vector4>>(t,"fone");var b=Get<List<Vector4>>(t,"ftwo");var tri=Get<List<int>>(t,"ftri");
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
        const int fps=30,frames=105;using var w=new BinaryWriter(File.Create(file));w.Write(frames);w.Write(fps);Vector3 head=new(0,1.12f,0);HolyArt.Near=FollowCam.Near;HolyArt.Up=FollowCam.View*Vector3.up;float share=1,struck=0;
        for(int i=0;i<frames;i++){float t=i/(float)fps,want=1-.25f*Math.Clamp((int)((t-.2f)/.6f),0,4);if(want<share-.001f)struck=1;share=Mathf.MoveTowards(share,want,1.5f/fps);
            HolyArt.Clear();HolyArt.Barrier(head,3,t,share>0?9:0,share,struck);Holy(w);HolyArt.Clear();HolyArt.Barrier(head,9,t,3.4f-t,1,t<1?0:Mathf.Exp(-7*(t-1)));Holy(w);struck*=Mathf.Exp(-7f/fps);}
        if(bad>0)Console.WriteLine($"WRONG: {bad} values are no numbers");
    }
    // Hit marks on six bodies: a light and a stopping blow without stacks, a strong one, a heavy and a light one of an enemy, a holy one. Left as on main, right as now.
    static void Marks_(string file)
    {
        const int fps=30,frames=16;using var w=new BinaryWriter(File.Create(file));w.Write(frames);w.Write(fps);var view=FollowCam.View;Vector3 right=view*Vector3.right,up=view*Vector3.up,near=FollowCam.Near;
        var set=new (float old,float now,float life,float form,float look,float size)[]{(.36f*.70f,.42f*.84f,.30f,0,0,0),(.39f*.70f,.44f*.84f,.34f,1,0,1),(.48f,.48f,.46f,3,0,2),(.50f,.50f,.52f,4,5,3),(.36f,.42f,.30f,0,5,0),(.39f,.44f,.34f,0,2,1)};
        for(int i=0;i<frames;i++)for(int k=0;k<2;k++)
        {
            w.Write(set.Length*8);w.Write(set.Length*12);float t=(i+.5f)/fps;
            for(int half=0;half<2;half++)for(int n=0;n<set.Length;n++)
            {
                var s=set[n];float age=t/s.life,wide=age>=1?0:k==0?s.old:s.now;var at=new Vector3(-2+.8f*n-.2f,.75f,0)+near*(half==1?.5f:-.3f)+right*(.10f*wide*age);
                for(int c=0;c<4;c++){float x=c<2?-.70f:1.45f,y=c is 0 or 3?-1:1;var p=at+(right*x+up*y)*wide;foreach(var f in new[]{p.x,p.y,p.z,x,y,0,s.form,half,Math.Min(age,1),3.7f+n*5.3f,k==0&&s.look==5?1:s.look,s.size,0})w.Write(f);}
            }
            for(int q=0;q<set.Length*2;q++)foreach(int c in new[]{0,1,2,0,2,3})w.Write((ushort)(q*4+c));
        }
    }
    // Her other lights, two at a time. sanct: one alone (struck once), two side by side; vow: at 66 and at 33 %; shot: the flight, the hit; pulse: a push, her step to another place.
    static void Light(string file,string what)
    {
        const int fps=30;int frames=what=="sanct"?75:what=="vow"?36:what=="shot"?24:18;using var w=new BinaryWriter(File.Create(file));w.Write(frames);w.Write(fps);HolyArt.Near=FollowCam.Near;HolyArt.Up=FollowCam.View*Vector3.up;Vector3 up=Vector3.up;
        for(int i=0;i<frames;i++)for(int k=0;k<2;k++)
        {
            float t=(i+.5f)/fps,left=frames/(float)fps-t;HolyArt.Clear();
            if(what=="sanct"){if(k==0)HolyArt.Sanctuary(default,t,left,t<1?0:Mathf.Exp(-5*(t-1)),Vector3.right,3);else for(int n=0;n<2;n++){HolyArt.Others[0]=new Vector4(n==0?.65f:-.65f,0,0,1);HolyArt.Beside=1;HolyArt.Sanctuary(new Vector3(n==0?-.65f:.65f,0,0),t,left,0,default,3+n);}}
            else if(what=="vow")HolyArt.Vow(default,up*1.05f,k+1,5,t);
            else if(what=="shot"){if(k==0)HolyArt.Bolt(new Vector3(-1.6f+3.6f*t/.8f,.75f,0),Vector3.right,.16f,4,t);else HolyArt.Hit(up*.75f-Vector3.right*.2f,Vector3.right,default,.62f,4,t);}
            else if(k==0)HolyArt.Pulse(default,1,2.4f,4,t);else HolyArt.Blink(new Vector3(-1.4f,0,.3f),new Vector3(1.4f,0,-.3f),4,t);
            Holy(w);
        }
        if(bad>0)Console.WriteLine($"WRONG: {bad} values are no numbers");
    }
    // The swings and thrusts of Slashes.cs. water: Lielle's thrust, slash, thrust one after the other, left in the borrowed fire she has now; fire: Lin's low kick and side kick, left with the threads she has now.
    // The swings and thrusts of this picture, for Slash.shader.
    static void Lash(BinaryWriter w,float dt)
    {
        int m=Slashes.Step(dt,FollowCam.Near);w.Write(Slashes.Count);w.Write(m);for(int v=0;v<Slashes.Count;v++){var p=Slashes.Points[v];foreach(var x in new[]{p.at.x,p.at.y,p.at.z,p.a.x,p.a.y,p.a.z,p.a.w,p.b.x,p.b.y,p.b.z,p.b.w,0,0}){if(float.IsNaN(x)||float.IsInfinity(x))bad++;w.Write(x);}}for(int v=0;v<m;v++)w.Write(Slashes.Order[v]);
    }
    static void Slash(string file,bool water)
    {
        const int fps=60,each=30;int count=water?3:2;using var w=new BinaryWriter(File.Create(file));w.Write(count*each);w.Write(fps);typeof(Threads).GetField("one",BindingFlags.NonPublic|BindingFlags.Static).SetValue(null,Skin());UnityEngine.Random.R=new System.Random(5);
        var who=new GameObject("Hero").AddComponent<Fighter>();who.transform.rotation=Quaternion.LookRotation(Vector3.right);Slashes.Clear();
        for(int n=0;n<count;n++)
        {
            bool straight=water?n!=1:n==1,heavy=n==count-1;Vector3 from=water?new(.10f,.86f,0):new(.02f,.54f,0),tip=water?new(straight?.50f:.42f,.88f,0):straight?new(.60f,.74f,0):new(.54f,.40f,0),joint=water?new(.28f,.88f,0):new(.30f,.60f,0);float roll=water?-52:62;
            var was=new Before(who,from,tip,straight?null:roll,heavy?2:0,1,heavy);
            for(int i=0;i<each;i++)
            {
                Time.frameCount++;Time.deltaTime=1f/fps;Time.time+=1f/fps;
                if(i==3){Slashes.Blow(water?Slashes.Look.Water:Slashes.Look.Fire,who,from,tip,joint,straight?null:roll,heavy,1);if(!water)Swing.Begin(who,from,tip,joint,straight?null:roll,heavy?2:1,1);}
                if(water){if(i>=3)was.Lay((i-3)/(float)fps,true);Dump(w,typeof(Blaze),false);}else{Swing.Step(1f/fps);Sort();Dump(w,typeof(Threads),true);}
                Lash(w,1f/fps);
            }
        }
        if(bad>0)Console.WriteLine($"WRONG: {bad} values are no numbers");
    }
    static void Main(string[] a)
    {
        if(a[1]=="slash"){Slash(a[0],a.Length<3||a[2]!="fire");return;}
        if(a[1] is "beam" or "call"){Beam(a[0],a[1]=="call");return;}if(a[1]=="halo"){Halo(a[0]);return;}if(a[1]=="hits"){Marks_(a[0]);return;}if(a[1] is "sanct" or "vow" or "shot" or "pulse"){Light(a[0],a[1]);return;}
        if(a[1]=="kick"){Film(a);return;}if(a[1]=="lin"){Runs(a);return;}if(a[1]=="burn"){Burns(a);return;}if(a[1]=="steps"){Steps_(a);return;}if(a[1] is "fan" or "fist"){Punches(a);return;}if(a[1]=="slam"){Slams_(a);return;}if(a[1]=="dome"){Domes(a);return;}if(a[1]=="dragon"){Drakes(a);return;}
        // The blows of Lin, one after another: as before on the left (Fx.Arc, Fx.Lance), as now on the right (Swing.cs). The places of chest, hips, fist and foot are read off her key poses, about.
        bool west=a.Length>2&&a[2]=="west";float fire=a.Length>3?float.Parse(a[3],System.Globalization.CultureInfo.InvariantCulture):1;const int fps=30;using var w=new BinaryWriter(File.Create(a[0]));int each=Each,count=a[1]=="all"?Blows.Length:1;w.Write(count*each);w.Write(fps);
        typeof(Threads).GetField("one",BindingFlags.NonPublic|BindingFlags.Static).SetValue(null,Skin());UnityEngine.Random.R=new System.Random(5);
        var who=new GameObject("Lin").AddComponent<Fighter>();who.Right=!west;who.transform.rotation=Quaternion.LookRotation(Vector3.right*(west?-1:1));
        foreach(var blow in Blows)
        {
            if(a[1]!="all"&&a[1]!=blow.name)continue;Vector3 M(Vector3 v)=>new(west?-v.x:v.x,v.y,v.z);Vector3 from=M(blow.from),tip=M(blow.tip),joint=M(blow.joint);var was=new Before(who,from,tip,blow.roll,blow.weight,fire,blow.heavy);Vector2 most=default;
            for(int i=0;i<each;i++)
            {
                Time.frameCount++;Time.deltaTime=1f/fps;Time.time+=1f/fps;
                if(i==Lead)Swing.Begin(who,from,tip,joint,blow.straight?null:blow.roll,blow.heavy?blow.weight:Math.Min(blow.weight,1),fire);
                if(i>=Lead)was.Lay((i-Lead)/(float)fps);
                most.x=Math.Max(most.x,Get<List<Vector3>>(typeof(Blaze),"v").Count);Dump(w,typeof(Blaze),false);Swing.Step(1f/fps);most.y=Math.Max(most.y,Get<List<Vector3>>(typeof(Threads),"v").Count);Sort();Dump(w,typeof(Threads),true);
            }
            Console.WriteLine($"{blow.name}: most corner points before {most.x}, now {most.y}, {most.y/most.x:0.00} of before");
        }
        if(bad>0)Console.WriteLine($"WRONG: {bad} values are no numbers");
    }
    const int Lead=2,Each=Lead+22;
    record Blow(string name,Vector3 from,Vector3 tip,Vector3 joint,float? roll,int weight,bool heavy=false,bool straight=false);
    // x towards the enemy, y up, z away from us, metres.
    static readonly Blow[] Blows={
        new("fronthook",new(.10f,.86f,0),new(.44f,.92f,-.06f),new(.30f,.90f,-.20f),-68,0),
        new("backhook",new(.10f,.84f,0),new(.40f,.90f,.14f),new(.28f,.92f,-.06f),82,0),
        new("middlekick",new(.02f,.54f,0),new(.54f,.68f,0),new(.30f,.68f,0),62,2,true),
        new("jab",new(.08f,.88f,0),new(.50f,.90f,0),new(.28f,.89f,0),null,0,false,true),
        new("liver",new(.10f,.76f,0),new(.44f,.66f,.04f),new(.24f,.58f,-.08f),48,0,false,true),
        new("roundhouse",new(.02f,.54f,0),new(.54f,.68f,0),new(.30f,.68f,0),62,2,true),
        new("knee",new(.10f,.60f,0),new(.40f,.66f,0),new(.20f,.40f,0),20,1),
        new("widepunch",new(.12f,.78f,0),new(.44f,.82f,.14f),new(.30f,.84f,-.06f),82,1,true),
        new("weakpoint",new(.12f,.82f,0),new(.46f,.94f,0),new(.30f,.74f,0),8,2)};
    // The fire of a blow as it was (Fx.Arc and Fx.Lance on the branch before Swing.cs), for the left half.
    class Before
    {
        readonly Vector3 middle,tip,way;readonly float size,life,thin,own,big;readonly Quaternion turn;readonly int weight;readonly float? roll;
        public Before(Fighter f,Vector3 from,Vector3 tip_,float? roll_,int weight_,float fire,bool heavy)
        {
            middle=from;tip=tip_;weight=weight_;roll=roll_;own=UnityEngine.Random.Range(0,50f);var d=tip-from;way=d.normalized;size=d.magnitude*1.02f;thin=Mathf.Lerp(.25f,1,Mathf.Sqrt(fire));
            big=(heavy?.90f+.08f*weight:.62f)*Mathf.Lerp(.2f,1,Mathf.Sqrt(fire));life=roll!=null?weight>0?.36f:.26f:heavy?.32f:.22f;
            if(roll is { } r){var far=Vector3.Cross(f.transform.forward,Vector3.up);far=Vector3.ProjectOnPlane(far,way).normalized;turn=Quaternion.AngleAxis(r*(f.Right?1:-1),way)*Quaternion.LookRotation(far,Vector3.Cross(far,way));}
        }
        Vector3 Spot(float degrees,float r)=>middle+turn*new Vector3(Mathf.Cos(degrees*Mathf.Deg2Rad)*r,Mathf.Sin(degrees*Mathf.Deg2Rad)*r,0);
        public void Lay(float t,bool cold=false)
        {
            if(roll!=null)for(int i=0;i<1+weight&&i<3;i++)
            {
                float age=t-.03f*i,l=.30f;if(age<0||age>=l)continue;float d=-18-24*i,b=age/l,out_=1-(1-b)*(1-b)*(1-b),root=b*b*.80f;var spot=Spot(d,size*.95f);var lean=(Spot(d+40,size)-spot)*.24f;
                for(int k=0;k<9;k++){float s=Mathf.Lerp(root,1,k/8f)*out_;Blaze.P[k]=spot+Vector3.up*.3f*age+(spot-middle).normalized*size*.24f*s+lean*(s*s);}
                Blaze.Strip(9,size*.055f*thin*(1-.35f*b),.04f+.22f*b,1,.8f,i*11,Mathf.InverseLerp(.55f,1,b),cold);
            }
            if(t>=life)return;float a=t/life,go=1-(1-a)*(1-a);
            if(roll!=null)for(int j=(weight>0?2:1)-1;j>=0;j--)
            {
                const int n=24;float head=5-12*j+8*go,far=(weight>0?125-30*j:95)*(1-.70f*go),r=size*(1-.15f*j)*(1+.07f*go);
                for(int k=0;k<n;k++)Blaze.P[k]=Spot(head-far*k/(n-1f),r)+FollowCam.Near*(.05f-.03f*j);
                Blaze.Strip(n,size*thin*((weight>0?.115f:.085f)-.03f*j),.02f+.25f*a,1,1-.2f*j,own+j*9,Mathf.InverseLerp(.30f,1,a),cold);
            }
            else
            {
                float gone=Mathf.InverseLerp(.40f,1,a);var head=tip+way*(big*(.02f+.20f*go));Vector3 u=Vector3.Cross(way,FollowCam.Near).normalized,q_=Vector3.Cross(way,u);
                for(int i=0;i<(big>.8f?2:1);i++){for(int k=0;k<18;k++){float s=k/17f,r=big*(.05f+.24f*s)*(.6f+.6f*go),q=i*Mathf.PI+s*8-t*22;Blaze.P[k]=head-way*(s*big*1.05f)+u*(Mathf.Cos(q)*r)+q_*(Mathf.Sin(q)*r);}Blaze.Strip(18,.055f*big,0,1,.9f,own+i*5,gone,cold);}
                for(int k=0;k<14;k++)Blaze.P[k]=head-way*(k/13f*big*1.15f);Blaze.Strip(14,.125f*big,.02f+.2f*a,1,1,own+20,gone,cold);
            }
        }
    }
    static Threads Held;
    // One film of her body: the stance, a roundhouse with the gathering before it, the stance again, a jab. Left the threads of the blows (Wind.cs, Swing.cs), right the live fire on fists and feet (Flames.cs).
    // The body is a stand-in of bones: its places are written to <frames>.json and page.py hangs dark shapes on them.
    static void Film(string[] a)
    {
        bool west=a.Length>2&&a[2]=="west";float fire=a.Length>3?float.Parse(a[3],System.Globalization.CultureInfo.InvariantCulture):1;const int fps=30,frames=84;Time.captureFramerate=fps;
        using var w=new BinaryWriter(File.Create(a[0]));w.Write(frames);w.Write(fps);Live();Skin();typeof(Threads).GetField("one",BindingFlags.NonPublic|BindingFlags.Static).SetValue(null,Held);UnityEngine.Random.R=new System.Random(5);
        var go=new GameObject("Lin");var body=go.AddComponent<Animator>();var who=go.AddComponent<Hero>();who.Right=!west;go.transform.rotation=Quaternion.LookRotation(Vector3.right*(west?-1:1));
        Transform B(HumanBodyBones b)=>body.GetBoneTransform(b);var flames=go.AddComponent<Flames>();B(HumanBodyBones.Hips);flames.Wake(body);flames.Ruled=true;flames.Lit=fire;
        Vector3 M(float x,float y,float z=0)=>new(west?-x:x,y,z);var json=new System.Text.StringBuilder("[");var most=0;
        // Places of a limb over the seconds: the last one before now and the next one, eased.
        static Vector3 Way((float t,Vector3 at)[] k,float t){int i=0;while(i<k.Length-1&&k[i+1].t<t)i++;if(i==k.Length-1)return k[i].at;float u=Mathf.SmoothStep(0,1,(t-k[i].t)/(k[i+1].t-k[i].t));return Vector3.Lerp(k[i].at,k[i+1].at,u);}
        const float begin=.40f,hit=.72f,jab=1.90f,lands=2.10f;
        var kick=new[]{(0f,M(-.20f,.07f,.08f)),(begin,M(-.20f,.07f,.08f)),(begin+.12f,M(-.30f,.24f,-.08f)),(begin+.22f,M(-.14f,.42f,-.28f)),(hit,M(.54f,.68f,-.02f)),(hit+.22f,M(.52f,.66f,-.02f)),(hit+.46f,M(-.20f,.07f,.08f))};
        var fist=new[]{(0f,M(.20f,.93f,-.08f)),(jab,M(.20f,.93f,-.08f)),(jab+.08f,M(.16f,.90f,-.08f)),(lands,M(.55f,.90f,-.02f)),(lands+.10f,M(.55f,.90f,-.02f)),(lands+.30f,M(.20f,.93f,-.08f))};
        for(int i=0;i<frames;i++)
        {
            float t=i/(float)fps,dt=1f/fps;Time.frameCount++;Time.deltaTime=dt;Time.time+=dt;
            float lean=Mathf.SmoothStep(0,1,(t-begin)/(hit-begin))*(1-Mathf.SmoothStep(0,1,(t-hit-.2f)/.26f));
            Vector3 hips=M(0,.55f),chest=M(.02f-.16f*lean,.80f-.04f*lean),head=M(.05f-.30f*lean,.98f-.08f*lean),foot=Way(kick,t),front=Way(fist,t),back=M(.13f-.20f*lean,.95f-.07f*lean,.12f),stand=M(.14f,.07f,-.06f);
            Vector3 Joint(Vector3 root,Vector3 end,Vector3 out_,float low){var mid=(root+end)*.5f+out_;return end+(mid-end).normalized*low;}
            var knee=Joint(hips,foot,M(.10f,.06f,-.10f),.252f);var knee2=Joint(hips,stand,M(.10f,0,0),.252f);var elbow=Joint(chest,front,M(0,-.12f,-.06f),.171f);var elbow2=Joint(chest,back,M(0,-.12f,.06f),.171f);
            void Put(HumanBodyBones b,Vector3 p)=>B(b).position=p;
            Put(HumanBodyBones.Head,head-Vector3.up*.08f);Put(HumanBodyBones.RightLowerLeg,knee);Put(HumanBodyBones.RightFoot,foot);Put(HumanBodyBones.LeftLowerLeg,knee2);Put(HumanBodyBones.LeftFoot,stand);
            Put(HumanBodyBones.LeftLowerArm,elbow);Put(HumanBodyBones.LeftHand,front);Put(HumanBodyBones.RightLowerArm,elbow2);Put(HumanBodyBones.RightHand,back);
            if(t>=begin&&t<begin+dt){Wind.Begin(who,B(HumanBodyBones.RightFoot),hit-begin,1,fire);}
            if(t>=hit&&t<hit+dt){Wind.Release(who);Swing.Begin(who,hips,foot,knee,62,2,fire);}
            if(t>=lands&&t<lands+dt)Swing.Begin(who,chest,front,elbow,null,0,fire);
            who.Busy_=t>=begin&&t<hit+.5f;
            Transform striking=t>=begin&&t<hit+.22f?B(HumanBodyBones.RightFoot):t>=jab&&t<lands+.22f?B(HumanBodyBones.LeftHand):null;
            flames.Show(striking,.30f+.38f*fire,.26f*fire,false,Color.red);Wind.Step(dt);Swing.Step(dt);most=Math.Max(most,Get<List<Vector3>>(typeof(Threads),"v").Count);Sort();Dump(w,typeof(Threads),true);Flare(w,dt);
            var seg=new List<(Vector3 a,Vector3 b,float r)>{(head,head,.15f),(hips,chest,.11f),(chest,elbow,.050f),(elbow,front,.045f),(chest,elbow2,.050f),(elbow2,back,.045f),(hips,knee,.075f),(knee,foot,.062f),(hips,knee2,.075f),(knee2,stand,.062f),(foot,foot+(foot-knee).normalized*.07f,.055f)};
            json.Append(i>0?",[":"[").Append(string.Join(",",seg.Select(x=>FormattableString.Invariant($"[{x.a.x:0.###},{x.a.y:0.###},{x.a.z:0.###},{x.b.x:0.###},{x.b.y:0.###},{x.b.z:0.###},{x.r:0.###}]")))).Append(']');
        }
        File.WriteAllText(a[0]+".json",json.Append(']').ToString());Console.WriteLine($"kick: most corner points of threads in one picture {most}");
        if(bad>0)Console.WriteLine($"WRONG: {bad} values are no numbers");
    }
    // Lin runs in from the left, stops, kicks and strikes with her fist: the fire of her hands, feet and steps with so many stacks (1 to 12).
    static void Runs(string[] a)
    {
        const int fps=30,frames=96;Time.captureFramerate=fps;float lit=(a.Length>2?int.Parse(a[2]):12)/12f;
        using var w=new BinaryWriter(File.Create(a[0]));w.Write(frames);w.Write(fps);Live();Slashes.Clear();UnityEngine.Random.R=new System.Random(5);
        var go=new GameObject("Lin");var body=go.AddComponent<Animator>();var who=go.AddComponent<Hero>();who.Right=true;go.transform.rotation=Quaternion.LookRotation(Vector3.right);Transform B(HumanBodyBones b)=>body.GetBoneTransform(b);
        const float speed=3.2f,stop=1.05f,begin=1.35f,hit=1.62f,jab=2.15f,lands=2.32f;float X(float t)=>-2.35f+speed*Mathf.Min(t,stop);go.transform.position=new Vector3(X(0),0,0);B(HumanBodyBones.Hips);var flames=go.AddComponent<Flames>();flames.Wake(body);flames.Ruled=true;flames.Lit=lit;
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
            void Put(HumanBodyBones b,Vector3 p)=>B(b).position=p;Put(HumanBodyBones.Head,head-Vector3.up*.08f);Put(HumanBodyBones.RightLowerLeg,knee);Put(HumanBodyBones.RightFoot,foot);Put(HumanBodyBones.LeftLowerLeg,knee2);Put(HumanBodyBones.LeftFoot,stand);Put(HumanBodyBones.LeftLowerArm,elbow);Put(HumanBodyBones.LeftHand,front);Put(HumanBodyBones.RightLowerArm,elbow2);Put(HumanBodyBones.RightHand,back);
            Transform striking=t>=begin&&t<hit+.22f?B(HumanBodyBones.RightFoot):t>=jab&&t<lands+.22f?B(HumanBodyBones.LeftHand):null;
            flames.Show(striking,.30f,.26f,run>.5f,Color.red);Footfire.Step();most=Math.Max(most,Get<List<Vector3>>(typeof(Pyre),"fv").Count);if(t>=hit&&t<hit+dt){Slashes.Blow(Slashes.Look.Fire,who,hips,foot,knee,62,false,lit);flames.Hush();}Lash(w,dt);Flare(w,dt);
            var seg=new List<(Vector3 a,Vector3 b,float r)>{(head,head,.15f),(hips,chest,.11f),(chest,elbow,.050f),(elbow,front,.045f),(chest,elbow2,.050f),(elbow2,back,.045f),(hips,knee,.075f),(knee,foot,.062f),(hips,knee2,.075f),(knee2,stand,.062f)};
            json.Append(i>0?",[":"[").Append(string.Join(",",seg.Select(x=>FormattableString.Invariant($"[{x.a.x:0.###},{x.a.y:0.###},{x.a.z:0.###},{x.b.x:0.###},{x.b.y:0.###},{x.b.z:0.###},{x.r:0.###}]")))).Append(']');
        }
        File.WriteAllText(a[0]+".json",json.Append(']').ToString());Console.WriteLine($"lin: most corner points of fire in one picture {most}");if(bad>0)Console.WriteLine($"WRONG: {bad} values are no numbers");
    }
    // Four enemies that burn: stacks alone, level 1, 3 and 6, from left to right, as stand-ins that sway. Only the new fire: the drops of Fx.Ablaze are drawn with a shader this harness does not have.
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
        var json=new System.Text.StringBuilder("[");var most=0;const float fit=.8f,wideBall=1.2f,high=.45f,mark=1.1f,reach=1.4f;
        for(int i=0;i<frames;i++)
        {
            float t=i/(float)fps,dt=1f/fps;Time.frameCount++;Time.deltaTime=dt;Time.time+=dt;var seg=new List<(Vector3 a,Vector3 b,float r)>();
            for(int n=0;n<3;n++){float q=n*2.1f+.4f;var at=new Vector3(Mathf.Cos(q)*1.25f,0,Mathf.Sin(q));Vector3 M(float y,float u=0)=>at+Vector3.right*u+Vector3.up*y;seg.AddRange(new[]{(M(1.02f),M(1.02f),.14f),(M(.55f),M(.84f),.11f),(M(.53f),M(.05f,-.12f),.065f),(M(.53f),M(.05f,.12f),.065f)});}
            seg.AddRange(new[]{(Vector3.up*.95f,Vector3.up*.95f,.14f),(Vector3.up*.45f,Vector3.up*.75f,.11f),(Vector3.up*.45f,new Vector3(-.2f,.05f,0),.065f),(Vector3.up*.45f,new Vector3(.2f,.05f,0),.065f)});
            float s=t-breaks,r=wideBall*fit;var mid=Vector3.up*(high*fit);var view=FollowCam.View;Vector3 right=view*Vector3.right,top=view*Vector3.up;
            if(s<0)Domefire.Hold(json,Vector3.zero,mark*fit,Mathf.Min(1,t*3.4f),Mathf.Clamp01(1-Mathf.Abs(t-1)*3),true);else if(s<dt&&!calm)Pyre.Burst(Vector3.up*(.7f*fit),8,.40f*fit);Domefire.Step(dt);if(s<.1f){float burn=Mathf.Clamp01(t*3-.5f)*Mathf.Clamp01(1-s*10);for(int n=0;n<15;n++){float odd=Mathf.Repeat(n*.618f+.3f,1),q=Mathf.Lerp(.02f,.98f,(n+(odd-.5f)*.85f*(n%14==0?0:1))/14f)*Mathf.PI,lean=Mathf.Cos(q),tall=(.11f+.30f*odd*odd+.08f+.07f*Mathf.Sin(n*1.7f+Time.time*9))*burn,sway=Mathf.Sin(Time.time*8+n*2.1f)*.05f;for(int k=0;k<6;k++){float u=k/5f,ang=q+(lean*.9f*u+sway*u*u)*tall/r;Blaze.P[k]=mid+(right*Mathf.Cos(ang)+top*Mathf.Sin(ang))*(r*.97f+tall*.42f*(u-.12f));}Thrust.Tongue(6,(.075f+.055f*odd)*(.6f+.4f*burn),n%3==0?.90f:n%3==1?.66f:.48f,n*3,0);}}
            if(s>=0&&!calm){Thrust.Scatter(mid,r,s/.40f,5);float size=.55f*fit;Thrust.Crown(Vector3.zero,reach-.06f*size,size,s/.56f,7,16,mark*.75f*fit,.2f,ring:false);}
            most=Math.Max(most,Get<List<Vector3>>(typeof(Threads),"v").Count);Sort();Dump(w,typeof(Threads),true);Flare(w,dt);
            json.Append(i>0?",[":"[").Append(string.Join(",",seg.Select(x=>FormattableString.Invariant($"[{x.a.x:0.###},{x.a.y:0.###},{x.a.z:0.###},{x.b.x:0.###},{x.b.y:0.###},{x.b.z:0.###},{x.r:0.###}]")))).Append(']');
        }
        File.WriteAllText(a[0]+".json",json.Append(']').ToString());Console.WriteLine($"dome: most corner points of threads in one picture {most}");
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
