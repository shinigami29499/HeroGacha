using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Sends enemies in waves.</summary>
public class Arena : MonoBehaviour
{
    public Foe foe;
    int wave;
    static readonly float[] Rows = { 1, -.8f, 1.9f, .1f };                // the hero stands in row 0

    void Awake() { Physics.IgnoreLayerCollision(8, 8); Foe.Left = 0; Foe.Seen = false; }

    IEnumerator Start()
    {
        while (true)
        {
            wave++;
            for (int i = 0; i < Mathf.Min(wave + 1, 4); i++)
            {
                // From both sides in turn, starting outside the picture.
                float side = (i + wave) % 2 == 0 ? -1 : 1, x = (Hero.One ? Hero.One.transform.position.x : 0) + side * (6 + i);
                if (Mathf.Abs(x) > Fighter.Edge) x -= side * 2 * (6 + i);
                var at = new Vector3(x, 0, Rows[i]);
                foe.home = Rows[i];                                               // read when the copy wakes up
                Instantiate(foe, at, Quaternion.LookRotation(Vector3.right * Mathf.Sign((Hero.One ? Hero.One.transform.position.x : 0) - x))).gameObject.SetActive(true);
            }
            yield return new WaitUntil(() => Foe.Left == 0);
            yield return new WaitForSeconds(3);
        }
    }

    public static void Restart() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
}
