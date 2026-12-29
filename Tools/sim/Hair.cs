// The hair of the game (Sway.cs, copied by run.sh as RealSway) without Unity: a small stand-in for the maths and lists its job is written with. Only draw uses it.
using System;using UnityEngine;
namespace Unity.Burst{public class BurstCompileAttribute:Attribute{public bool CompileSynchronously;}}
namespace Unity.Collections{public enum Allocator{Persistent}public class ReadOnlyAttribute:Attribute{}
 public struct NativeArray<T>{T[] a;public NativeArray(int n,Allocator k){a=new T[n];}public T this[int i]{get=>a[i];set=>a[i]=value;}public int Length=>a.Length;public bool IsCreated=>a!=null;public void Dispose()=>a=null;}}
namespace Unity.Jobs{public interface IJob{void Execute();}public static class Jobs_{public static void Run<T>(this T j)where T:struct,IJob=>j.Execute();}}
namespace Unity.Mathematics{
 public struct float3{public float x,y,z;public float3(float a,float b,float c){x=a;y=b;z=c;}public static float3 zero=>default;
  public static implicit operator float3(Vector3 v)=>new(v.x,v.y,v.z);public static implicit operator Vector3(float3 v)=>new(v.x,v.y,v.z);
  public static float3 operator+(float3 a,float3 b)=>new(a.x+b.x,a.y+b.y,a.z+b.z);public static float3 operator-(float3 a,float3 b)=>new(a.x-b.x,a.y-b.y,a.z-b.z);public static float3 operator-(float3 a)=>new(-a.x,-a.y,-a.z);
  public static float3 operator*(float3 a,float k)=>new(a.x*k,a.y*k,a.z*k);public static float3 operator*(float k,float3 a)=>a*k;public static float3 operator/(float3 a,float k)=>a*(1/k);}
 public struct quaternion{public float x,y,z,w;public quaternion(float a,float b,float c,float d){x=a;y=b;z=c;w=d;}public static implicit operator quaternion(Quaternion q)=>new(q.x,q.y,q.z,q.w);public static implicit operator Quaternion(quaternion q)=>new(q.x,q.y,q.z,q.w);
  public static quaternion AxisAngle(float3 a,float r)=>new(a.x*MathF.Sin(r/2),a.y*MathF.Sin(r/2),a.z*MathF.Sin(r/2),MathF.Cos(r/2));}
 public struct float4x4{public Matrix4x4 m;public static implicit operator float4x4(Matrix4x4 a)=>new(){m=a};}
 public static class math{public const float PI=MathF.PI;public static float exp(float a)=>MathF.Exp(a);public static float sin(float a)=>MathF.Sin(a);public static float sqrt(float a)=>MathF.Sqrt(a);public static float abs(float a)=>MathF.Abs(a);public static float max(float a,float b)=>MathF.Max(a,b);public static float min(float a,float b)=>MathF.Min(a,b);public static float atan2(float a,float b)=>MathF.Atan2(a,b);
  public static float saturate(float a)=>Math.Clamp(a,0,1);public static float lerp(float a,float b,float t)=>a+(b-a)*t;public static float3 lerp(float3 a,float3 b,float t)=>a+(b-a)*t;public static float dot(float3 a,float3 b)=>a.x*b.x+a.y*b.y+a.z*b.z;public static float lengthsq(float3 a)=>dot(a,a);public static float length(float3 a)=>MathF.Sqrt(dot(a,a));
  public static float3 cross(float3 a,float3 b)=>new(a.y*b.z-a.z*b.y,a.z*b.x-a.x*b.z,a.x*b.y-a.y*b.x);public static float3 transform(float4x4 m,float3 p)=>m.m.MultiplyPoint3x4(p);public static quaternion mul(quaternion a,quaternion b)=>(Quaternion)a*(Quaternion)b;public static float3 mul(quaternion q,float3 v)=>(Quaternion)q*(Vector3)v;
  public static quaternion conjugate(quaternion q)=>new(-q.x,-q.y,-q.z,q.w);public static quaternion normalize(quaternion q){float n=1/MathF.Sqrt(q.x*q.x+q.y*q.y+q.z*q.z+q.w*q.w);return new(q.x*n,q.y*n,q.z*n,q.w*n);}}}
public partial class RealSway{public void Over(PlainCloth c){if(c.Cape!=null)cloak=c;}const bool Proving=false;void Prove(){}float wasX;Vector3 fwd;
 RealCloth cape_;public void Begin(Animator b,Cloth stand,RealCloth cape){gameObject=b.gameObject;Start();robe=stand;cape_=cape;wasX=transform.position.x;fwd=transform.forward;}public void Hang(){LateUpdate();wasX=transform.position.x;fwd=transform.forward;}
 /// every piece of the long hair: where it ends
 public System.Collections.Generic.IEnumerable<Vector3> Ends(){foreach(var s in strands)if(s.tail)foreach(var p in s.now)yield return p;}}
