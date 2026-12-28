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
        /// <summary>Running only: ground speed in metres a second at which the feet do not slide.</summary>
        public float pace;
        /// <summary>Second in the clip where the hitting limb is drawn in most, before the hit: the raised pose.</summary>
        public float raise;
        /// <summary>Degrees the body is turned towards us when it faces right, so that the limb stretches exactly along the fight line.</summary>
        public float turn;
        /// <summary>Played as its mirror image, because the recorded side would show her back.</summary>
        public bool swap;
        /// <summary>Only for a cut of a recording: the second where the move is over (0: a whole recording). raise is then where it begins. A cut is seen as recorded, with no key pose over it.</summary>
        public float end;
    }

    public Move[] moves = Array.Empty<Move>();
    /// <summary>The recorded run as the key poses count, see Runner.</summary>
    public Gait gait = new();

    // A plain loop: it is asked every picture, and Array.Find with the name would give out memory each time.
    public Move Find(string name) { foreach (var m in moves) if (m.name == name) return m; return null; }
}
