using System;using System.IO;using System.Collections.Generic;using UnityEngine;
// The demo playground: every button of both heroes (PlayCheck.One). Loading a scene does nothing here, so each hero gets a new field.
public static partial class Sim{static void Play(string[] a){for(int s=int.Parse(a[1]);s<int.Parse(a[2]);s++)foreach(var who in new[]{Job.Warrior,Job.Healer}){Playground.Enter(who);Start(s+1,false);Ready();for(int i=0;i<10;i++)World.Frame(1/60f);
 var l=new StringWriter();var st=new Stack<System.Collections.IEnumerator>();st.Push(PlayCheck.One(l));int c=0;while(st.Count>0&&c++<60000){if(!st.Peek().MoveNext()){st.Pop();continue;}if(st.Peek().Current is System.Collections.IEnumerator e){st.Push(e);continue;}World.Frame(1/60f);Texts.Step(1/60f);}
 if(a.Length>3)Console.Write($"--- {s} {who}\n{l}");else foreach(var x in l.ToString().Split('\n'))if(x.Contains("WRONG"))Console.WriteLine($"{s} {x}");}}}
