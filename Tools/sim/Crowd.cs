using UnityEngine;using System;
// crowd <fights> <seconds> <lin|mixed>: how far feet slide because neighbours push, see CrowdCheck.cs.
public static partial class Sim{public static void Crowd(string[] a){int n=int.Parse(a[1]);float limit=float.Parse(a[2]);CrowdCheck.Begin();CrowdCheck.Loud=a.Length>4;CrowdCheck.Told=Console.WriteLine;int rounds=0;for(int s=1;s<=n;s++){Start(s,a[3]!="lin");Ready();while(!Hero.Beaten&&Time.time<limit){World.Frame(1/60f);CrowdCheck.Step();}rounds+=Arena.Round;}Console.WriteLine($"{a[3]}, rounds {rounds/(float)n:0.00}, {CrowdCheck.Tell()}");}}
