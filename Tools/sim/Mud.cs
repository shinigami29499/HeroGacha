using System;using System.IO;using System.Globalization;using System.Linq;using UnityEngine;
// clay <file>: writes the two meshes of the crater (Crater.Clay) for Tools/look/crater.py. Every point: place 3, normal 3, tangent 4, uv 4, uv2 4, uv3 2.
public static partial class Sim{
 static void Mud(string to){string One(Crater.Clay c){string F(float x)=>x.ToString("0.####",CultureInfo.InvariantCulture);var all=new System.Text.StringBuilder("{\"v\":[");
   for(int i=0;i<c.v.Count;i++){var v=c.v[i];var n=c.n[i];var a=c.flat[i];var k=c.kind[i];var s=c.start[i];var e=c.edge[i];if(i>0)all.Append(',');all.Append(string.Join(",",new[]{v.x,v.y,v.z,n.x,n.y,n.z,a.x,a.y,a.z,a.w,k.x,k.y,k.z,k.w,s.x,s.y,s.z,s.w,e.x,e.y}.Select(F)));}
   return all.Append("],\"t\":[").Append(string.Join(",",c.tri)).Append("]}").ToString();}
  var g=Crater.Clay.Ground();var st=Crater.Clay.Stones();File.WriteAllText(to,$"{{\"ground\":{One(g)},\"stones\":{One(st)}}}");Console.WriteLine($"ground {g.v.Count} points, {g.tri.Count/3} triangles; stones {st.v.Count} points, {st.tri.Count/3} triangles");}
}
