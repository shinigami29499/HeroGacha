# window.ps1 <out.png>: saves a picture of the Unity window of this project only, never the desktop
param([string]$Out = "E:/Project/HeroGacha/Logs/window.png")
Add-Type -ReferencedAssemblies System.Drawing @'
using System; using System.Drawing; using System.Runtime.InteropServices;
public static class Win {
  [StructLayout(LayoutKind.Sequential)] public struct R { public int L, T, Rt, B; }
  [DllImport("user32.dll")] public static extern bool SetProcessDPIAware();
  [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr h, out R r);
  [DllImport("user32.dll")] public static extern bool IsIconic(IntPtr h);
  [DllImport("user32.dll")] public static extern bool PrintWindow(IntPtr h, IntPtr dc, uint f);
  public static string Shot(IntPtr h, string path) {
    SetProcessDPIAware(); R r; GetWindowRect(h, out r);
    if (IsIconic(h)) return "minimised";
    using (var b = new Bitmap(r.Rt - r.L, r.B - r.T)) {
      using (var g = Graphics.FromImage(b)) { var dc = g.GetHdc(); PrintWindow(h, dc, 2); g.ReleaseHdc(dc); }
      b.Save(path); return b.Width + "x" + b.Height + " at " + r.L + "," + r.T;
    }
  }
}
'@
$p = Get-Process Unity -ErrorAction SilentlyContinue | Where-Object { $_.MainWindowTitle -like '*HeroGacha*' } | Select-Object -First 1
if (-not $p) { "no Unity window for HeroGacha"; exit 1 }
$p.MainWindowTitle
[Win]::Shot($p.MainWindowHandle, $Out)
