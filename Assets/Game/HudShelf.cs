/// <summary>How the list of all heroes is sorted and filtered (Teams/confirmed/ui-czn.md, B: "Hero list: sort by level, strength or element (the elements are gone since 31 December 2026), and remember the sorting and the filters"). One new value of the save, "shelf": the sorting, an empty field (it held the element) and the class.
/// A save without it shows everybody, sorted by level.</summary>
public static partial class Progress
{
    public static (int sort, Job? job) Shelf
    {
        get
        {
            Load(); var p = doc.TryGetValue("shelf", out var s) && s is string text ? text.Split('|') : null; if (p is not { Length: 3 }) return (0, null);
            int at = System.Array.IndexOf(keys, p[2]); return (int.TryParse(p[0], out int n) && n is >= 0 and < 2 ? n : 0, at < 0 ? null : (Job)at);
        }
        set { Load(); if (Shelf == value) return; doc["shelf"] = $"{value.sort}||{(value.job is { } j ? keys[(int)j] : "")}"; Keep(); }
    }
}
