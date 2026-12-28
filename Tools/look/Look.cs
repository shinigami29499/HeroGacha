// Lays the fire of the game (the real Blaze.cs, Threads.cs, Swing.cs) picture by picture and writes the strips to a file that page.py turns into a page with the real shaders. See README.md.
using System;using System.Collections.Generic;using System.IO;using System.Linq;using System.Reflection;using UnityEngine;
public class Fighter:MonoBehaviour{public struct Strike{public bool basic,heavy;public string pose;public int weight;}public bool Right=true;public Vector3 Drawn=>default;}
public enum Job{Warrior}
public class Hero:Fighter{public Job job;public float Flare=1;}
public static class FollowCam{public static Quaternion View=Quaternion.Euler(44,0,0);public static Vector3 Near=>View*Vector3.back;}
public static class Areas{public static bool Ready=true;}
public static class Crater{public static Vector3 Shift(Vector3 a)=>Vector3.zero;}
public static class Fx{public static bool Paused;public static void Indraw(Vector3 a,float b,float c){}}
public static class Resources{public static T Load<T>(string s) where T:class=>null;}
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
    static void Main(string[] a)
    {
        if(a[1] is "beam" or "call"){Beam(a[0],a[1]=="call");return;}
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
        public void Lay(float t)
        {
            if(roll!=null)for(int i=0;i<1+weight&&i<3;i++)
            {
                float age=t-.03f*i,l=.30f;if(age<0||age>=l)continue;float d=-18-24*i,b=age/l,out_=1-(1-b)*(1-b)*(1-b),root=b*b*.80f;var spot=Spot(d,size*.95f);var lean=(Spot(d+40,size)-spot)*.24f;
                for(int k=0;k<9;k++){float s=Mathf.Lerp(root,1,k/8f)*out_;Blaze.P[k]=spot+Vector3.up*.3f*age+(spot-middle).normalized*size*.24f*s+lean*(s*s);}
                Blaze.Strip(9,size*.055f*thin*(1-.35f*b),.04f+.22f*b,1,.8f,i*11,Mathf.InverseLerp(.55f,1,b));
            }
            if(t>=life)return;float a=t/life,go=1-(1-a)*(1-a);
            if(roll!=null)for(int j=(weight>0?2:1)-1;j>=0;j--)
            {
                const int n=24;float head=5-12*j+8*go,far=(weight>0?125-30*j:95)*(1-.70f*go),r=size*(1-.15f*j)*(1+.07f*go);
                for(int k=0;k<n;k++)Blaze.P[k]=Spot(head-far*k/(n-1f),r)+FollowCam.Near*(.05f-.03f*j);
                Blaze.Strip(n,size*thin*((weight>0?.115f:.085f)-.03f*j),.02f+.25f*a,1,1-.2f*j,own+j*9,Mathf.InverseLerp(.30f,1,a));
            }
            else
            {
                float gone=Mathf.InverseLerp(.40f,1,a);var head=tip+way*(big*(.02f+.20f*go));Vector3 u=Vector3.Cross(way,FollowCam.Near).normalized,q_=Vector3.Cross(way,u);
                for(int i=0;i<(big>.8f?2:1);i++){for(int k=0;k<18;k++){float s=k/17f,r=big*(.05f+.24f*s)*(.6f+.6f*go),q=i*Mathf.PI+s*8-t*22;Blaze.P[k]=head-way*(s*big*1.05f)+u*(Mathf.Cos(q)*r)+q_*(Mathf.Sin(q)*r);}Blaze.Strip(18,.055f*big,0,1,.9f,own+i*5,gone);}
                for(int k=0;k<14;k++)Blaze.P[k]=head-way*(k/13f*big*1.15f);Blaze.Strip(14,.125f*big,.02f+.2f*a,1,1,own+20,gone);
            }
        }
    }
    static Threads Held;
    // Far strips first, as Threads.Bake does it.
    static void Sort(){var sorted=(List<int>)typeof(Threads).GetMethod("Behind",BindingFlags.NonPublic|BindingFlags.Static).Invoke(null,null);var tri=Get<List<int>>(typeof(Threads),"tri");var copy=sorted.ToArray();tri.Clear();tri.AddRange(copy);}
    static Threads Skin(){Held=new Threads();typeof(Threads).GetField("mesh",BindingFlags.NonPublic|BindingFlags.Instance).SetValue(Held,new Mesh());typeof(Threads).GetField("skin",BindingFlags.NonPublic|BindingFlags.Instance).SetValue(Held,System.Runtime.CompilerServices.RuntimeHelpers.GetUninitializedObject(typeof(Material)));return Held;}
}
