using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Sends enemies in waves.</summary>
public class Arena : MonoBehaviour
{
    public Foe foe;
    int wave;

    void Awake() { Foe.Left = 0; Foe.Seen = false; }

    IEnumerator Start()
    {
        while (true)
        {
            wave++;
            for (int i = 0; i < Mathf.Min(wave, 3); i++)
            {
                var at = Quaternion.Euler(0, 120 * i + 40 * wave, 0) * Vector3.forward * 6;
                Instantiate(foe, at, Quaternion.LookRotation(-at)).gameObject.SetActive(true);
            }
            yield return new WaitUntil(() => Foe.Left == 0);
            yield return new WaitForSeconds(3);
        }
    }

    public static void Restart() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
}
