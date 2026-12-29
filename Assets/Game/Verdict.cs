/// <summary>Only for checks: the word a check writes behind what it has measured.</summary>
public static class Verdict
{
    public static string Say(bool ok) => ok ? "ok" : "WRONG";
}
