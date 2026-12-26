using UnityEngine;

/// <summary>The renders from before the drawings, for heroes that have none. The Hud loads Resources/OldPictures only when it needs one, so they take no memory otherwise.</summary>
public class OldPictures : ScriptableObject { public Texture faces, skills; }
