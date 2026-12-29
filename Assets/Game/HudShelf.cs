/// <summary>How the list of all heroes is sorted and filtered (Teams/confirmed/ui-czn.md, B: "Hero list: sort by level, strength or element, and remember the sorting and the filters"). One new value of the save, "shelf": the sorting, the element and the class.
/// A save without it shows everybody, sorted by level.</summary>
public static partial class Progress
{
    public static (int sort, string element, Job? job) Shelf
    {
        get
        {
            Load(); var p = doc.TryGetValue("shelf", out var s) && s is string text ? text.Split('|') : null; if (p is not { Length: 3 }) return (0, null, null);
            int at = System.Array.IndexOf(keys, p[2]); return (int.TryParse(p[0], out int n) && n is >= 0 and < 3 ? n : 0, p[1] == "" ? null : p[1], at < 0 ? null : (Job)at);
        }
        set { Load(); if (Shelf == value) return; doc["shelf"] = $"{value.sort}|{value.element}|{(value.job is { } j ? keys[(int)j] : "")}"; Keep(); }
    }
}
