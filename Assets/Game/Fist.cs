using UnityEngine;

/// <summary>The bare fists of a hero who strikes with them, closed in code instead of by the recording: four fingers rolled in, the thumb across them and not standing off (owner, 29 December 2026, with a picture of her thumb sticking out).
/// To be made while the body still stands in its rest pose, arms out to the sides, palms down. The ways of the thumb are the Model lead's, the same as in the preview of the model.</summary>
public class Fist
{
    // How each joint of a finger bends in, degrees; and where the three bones of the left thumb point, seen from the hand: x to her right, y up, z ahead. The right hand is the mirror image.
    static readonly float[] Curl = { 80, 96, 60 };
    static readonly Vector3[] Across = { new(-.80f, -.50f, .24f), new(-.66f, -.36f, -.62f), new(-.05f, .05f, -1) };

    readonly Transform[] hand = new Transform[2]; readonly Quaternion[] handRest = new Quaternion[2];
    readonly Transform[,] finger = new Transform[2, 15]; readonly Quaternion[,] shut = new Quaternion[2, 15]; readonly bool[,] known = new bool[2, 15];          // shut: the turn of each bone in the closed fist while the hand is in its rest pose

    public Fist(Animator a)
    {
        var back = Quaternion.Inverse(a.transform.rotation);
        for (int i = 0; i < 2; i++)
        {
            hand[i] = a.GetBoneTransform(i == 0 ? HumanBodyBones.LeftHand : HumanBodyBones.RightHand); if (!hand[i]) continue; handRest[i] = back * hand[i].rotation;
            var from = i == 0 ? HumanBodyBones.LeftThumbProximal : HumanBodyBones.RightThumbProximal; for (int k = 0; k < 15; k++) finger[i, k] = a.GetBoneTransform(from + k);
            for (int k = 0; k < 15; k++)
            {
                if (!finger[i, k]) continue; Quaternion turn;
                if (k < 3)
                {
                    int m = Mathf.Min(k, 1); if (!finger[i, m] || !finger[i, m + 1]) continue; var goal = Across[k]; if (i == 1) goal.x = -goal.x;          // the last bone has no tip to measure: it lies in line with the one before it
                    turn = Quaternion.FromToRotation(back * (finger[i, m + 1].position - finger[i, m].position), goal);
                }
                else { float sum = 0; for (int j = 0; j <= k % 3; j++) sum += Curl[j]; turn = Quaternion.AngleAxis(i == 0 ? sum : -sum, Vector3.forward); }
                shut[i, k] = turn * (back * finger[i, k].rotation); known[i, k] = true;
            }
        }
    }

    /// <summary>Closes one hand. much: 0 as the fingers are .. 1 a whole fist.</summary>
    public void Close(bool left, float much)
    {
        int i = left ? 0 : 1; if (much <= 0 || !hand[i]) return; var stands = hand[i].rotation * Quaternion.Inverse(handRest[i]);
        for (int k = 0; k < 15; k++) if (known[i, k] && finger[i, k]) finger[i, k].rotation = Quaternion.Slerp(finger[i, k].rotation, stands * shut[i, k], much);
    }
}
