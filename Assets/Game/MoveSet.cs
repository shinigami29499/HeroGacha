using System;
using UnityEngine;

/// <summary>What the setup measured in every recorded move. The fight reads its timing from here.</summary>
public class MoveSet : ScriptableObject
{
    [Serializable]
    public class Move
    {
        public string name;
        public float length;
        /// <summary>Second in the clip where hand or foot is stretched furthest: the hit.</summary>
        public float impact;
        /// <summary>Body part that hits, as a humanoid bone.</summary>
        public HumanBodyBones limb;
        /// <summary>Distance from hips to that body part at the hit, in metres.</summary>
        public float reach;
    }

    public Move[] moves = Array.Empty<Move>();

    public Move Find(string name) => Array.Find(moves, m => m.name == name);
}
