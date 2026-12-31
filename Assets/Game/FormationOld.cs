/// <summary>Only until the team page is built on Formation.Stand: what the old HudTeam.cs still calls, so that the game compiles. Nothing can be moved with it. The Interface lead deletes this file together with the last use.</summary>
public static partial class Formation
{
    public const int Mor = Amounts.TeamMost; public const int FrontStacks = 0, MiddleStacks = 0; public const float BackMana = 0;
    public static int Of(int place, Job job) { var team = Progress.Team; if (place != Mor) team[place] = job; foreach (var b in Stand(team)) if (place == Mor ? b.half == Hero.Half.Mor : b.place == place && b.half != Hero.Half.Mor) return b.column; return 0; }
    public static bool Allowed(Job job, int column, int place = 0) => job == Job.Supporter ? place == Mor ? column is 2 or 3 : column is 1 or 2 : Kit.Of(job).Far ? column is 2 or 3 : column is 1 or 2;
    public static bool Fits(int place, Job job, int column) => Allowed(job, column, place);
    public static int[] Saved() => new int[0]; public static void Restore(int[] all) { }
    public static bool Put(int place, Job job, int column) => false; public static bool Swap(int a, int b) => false;
}
public partial class Hero { public int Berth => half == Half.Mor ? Formation.Mor : Slot; }
