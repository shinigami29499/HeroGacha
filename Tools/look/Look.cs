// Lays the fire of the game (the real Blaze.cs, Threads.cs, Whirl.cs) picture by picture and writes the strips to a file that page.py turns into a page with the real shaders. See README.md.
using System;using System.Collections.Generic;using System.IO;using System.Linq;using System.Reflection;using UnityEngine;
public class Fighter:MonoBehaviour{}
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
    // The holy beam of Celeste's third attack from one place to another; before it the small light that flew there. Same shader, so both sides use it.
    static void Holy(BinaryWriter w)
    {
        int n=HolyArt.Bake();w.Write(HolyArt.Count);w.Write(n);for(int i=0;i<HolyArt.Count;i++){var p=HolyArt.Points[i];float[] f={p.at.x,p.at.y,p.at.z,p.a.x,p.a.y,p.a.z,p.a.w,p.b.x,p.b.y,p.b.z,p.b.w,0,0};foreach(var x in f){if(float.IsNaN(x)||float.IsInfinity(x))bad++;w.Write(x);}}for(int i=0;i<n;i++)w.Write(HolyArt.Order[i]);HolyArt.Clear();
    }
    static void Beam(string file)
    {
        const int fps=30;int frames=48;using var w=new BinaryWriter(File.Create(file));w.Write(frames);w.Write(fps);Vector3 her=new(-2.6f,1.0f,.5f),ally=new(1.6f,0,-.6f),up=Vector3.up,near=FollowCam.Near;HolyArt.Near=near;HolyArt.Up=FollowCam.View*Vector3.up;const float own=11.3f,was=.55f;
        for(int i=0;i<frames;i++){float t=i/(float)fps;for(int k=0;k<2;k++){float lands=k==0?was:HolyArt.RayLands;HolyArt.Clear();if(k==0){if(t<was)HolyArt.Mote(her,ally+up*.80f+near*.38f,own,t/was);}else HolyArt.Ray(her,ally+up*.72f,own,t);if(t>=lands)HolyArt.Flower(ally+up*.80f+near*.38f,(near+up*.5f).normalized,.46f,own,(t-lands)/1.05f);HolyArt.Shine(ally,own,t-lands+HolyArt.ShineLead);Holy(w);}}
        if(bad>0)Console.WriteLine($"WRONG: {bad} values are no numbers");
    }
    static void Main(string[] a)
    {
        if(a[1]=="beam"){Beam(a[0]);return;}
        float leap=float.Parse(a[1],System.Globalization.CultureInfo.InvariantCulture);bool cut=a.Length>2&&a[2]=="cut";const int fps=30;int frames=(int)((leap+.7f)*fps);using var w=new BinaryWriter(File.Create(a[0]));w.Write(frames);w.Write(fps);
        typeof(Threads).GetField("one",BindingFlags.NonPublic|BindingFlags.Static).SetValue(null,Skin());var now=new Whirl();var old=new WhirlOld();var who=new Fighter();UnityEngine.Random.R=new System.Random(5);
        for(int i=0;i<frames;i++)
        {
            Time.frameCount++;Time.deltaTime=1f/fps;Time.time+=1f/fps;float u=i/(leap*fps);bool on=u<(cut?.6f:1);if(on){WhirlOld.Go(who,Vector3.zero,2.8f,u);Whirl.Go(who,Vector3.zero,2.8f,u);}
            Call(old,"LateUpdate");Dump(w,typeof(Blaze),false);Call(now,"LateUpdate");Dump(w,typeof(Threads),true);
        }
        if(bad>0)Console.WriteLine($"WRONG: {bad} values are no numbers");
    }
    static Threads Skin(){var t=new Threads();typeof(Threads).GetField("skin",BindingFlags.NonPublic|BindingFlags.Instance).SetValue(t,System.Runtime.CompilerServices.RuntimeHelpers.GetUninitializedObject(typeof(Material)));return t;}
}
