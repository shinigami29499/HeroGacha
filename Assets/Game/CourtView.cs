using UnityEngine;

/// <summary>How much of the court the picture of a fight shows (owner, 29 December 2026: "less battle ground", "i want all to be viewable in 1.25 of screen point", "zoom battle default further so it does not look too far but also enough to cover"). Only numbers, so that the simulator counts with the same ones as FollowCam and CamDrag.</summary>
public static class CourtView
{
    /// <summary>Metres the picture may show past the sides of the court.</summary>
    public const float Beyond = .5f;
    /// <summary>The whole court is at most so many pictures wide.</summary>
    public const float Screens = 1.25f;
    /// <summary>Metres the picture is high by itself on a screen of this shape: 5.85 at 16:9. At least 5.2, which is more than the 4.7 of before also on a long phone, and at most 6.6, so that nobody gets too small on a narrow screen.</summary>
    public static float High(float aspect) => Mathf.Clamp(2 * (Fighter.Edge + Beyond) / (Screens * aspect), 5.2f, 6.6f);
    /// <summary>The part it grows by when the team stands far apart, and when a round begins. Little: the usual picture shows nearly all of the court.</summary>
    public const float Apart = .12f, Begins = .10f;
}
