using System;using System.IO;using System.Linq;
// tones [folder]: writes every calculated sound as a wave file and measures it: length, loudest point, how much of it lies above 4000 Hz (shrill) and above 350 Hz (what the loudspeaker of a phone can play), whether it begins and ends without a click, and the time to calculate it.
public static partial class Sim{
 static void Tones_(string[] a){string dir=a.Length>1?a[1]:"tones";Directory.CreateDirectory(dir);int wrong=0;var all=System.Diagnostics.Stopwatch.StartNew();
  foreach(Tones.Kind k in Enum.GetValues<Tones.Kind>()){var w=System.Diagnostics.Stopwatch.StartNew();var s=Tones.Make(k);double ms=w.Elapsed.TotalMilliseconds;float peak=s.Max(Math.Abs);double sum=0,high=0,phone=0,centre=0;int n=2048;
   for(int at=0;at<s.Length;at+=n/2){for(int f=1;f<n/2;f+=f<64?1:4){double re=0,im=0;for(int i=0;i<n&&at+i<s.Length;i++){double x=s[at+i]*(.5-.5*Math.Cos(2*Math.PI*i/n)),p=2*Math.PI*f*i/n;re+=x*Math.Cos(p);im+=x*Math.Sin(p);}double e=(re*re+im*im)*(f<64?1:4),hz=f*(double)Tones.Rate/n;sum+=e;centre+=e*hz;if(hz>4000)high+=e;if(hz>350)phone+=e;}}
   bool good=peak<=.71f&&high/sum<.02&&phone/sum>.3&&Math.Abs(s[0])<.02f&&Math.Abs(s[^1])<.001f&&!s.Any(float.IsNaN);if(!good)wrong++;
   Console.WriteLine($"  {k,-9} {s.Length/(float)Tones.Rate:0.00} s, loudest {peak:0.00}, centre {centre/sum,5:0} Hz, above 4000 Hz {100*high/sum:0.0} %, for a phone (above 350 Hz) {100*phone/sum:0} %, begins {s[0]:0.000}, ends {s[^1]:0.000}, {ms:0.0} ms {(good?"ok":"WRONG")}");
   using var o=new BinaryWriter(File.Create(Path.Combine(dir,k+".wav")));o.Write("RIFF"u8);o.Write(36+s.Length*2);o.Write("WAVEfmt "u8);o.Write(16);o.Write((short)1);o.Write((short)1);o.Write(Tones.Rate);o.Write(Tones.Rate*2);o.Write((short)2);o.Write((short)16);o.Write("data"u8);o.Write(s.Length*2);foreach(float v in s)o.Write((short)(Math.Clamp(v,-1,1)*32767));}
  Console.WriteLine(wrong==0?"tones: ok":$"tones: {wrong} WRONG");}
}
