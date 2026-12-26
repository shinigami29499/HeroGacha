using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Puts the team of five on the field and sends minions in rounds without end. Every round brings more and stronger ones, every fifth a giant.</summary>
public class Arena : MonoBehaviour
{
    public Foe foe; public Hero hero;
    const int Crowd = 8;                              // so many stand on the field at once; the rest comes as others fall
    public static int Round { get; private set; } public static int Coming { get; private set; }       // Coming: how many of this round are still to come
    public static float Began { get; private set; } = -9;                                              // when the round began, unscaled
    public static int Best { get => PlayerPrefs.GetInt("best round", 0); private set => PlayerPrefs.SetInt("best round", value); }
    /// <summary>Only for checks: a test is not a record.</summary>
    public static void Forget(int before) => Best = before;
    /// <summary>Only for checks: the next round is a later one.</summary>
    public static void Jump(int round) => Round = Mathf.Max(Round, round - 1);
    static readonly float[] Rows = { 1.6f, -1.5f, 2.6f, .2f, -.7f, 2.1f, .9f, -2f };
    static readonly Job[] Team = { Job.Warrior, Job.Warrior, Job.Warrior, Job.Warrior, Job.Warrior };       // five times Lin, until the owner has designed more heroes
    static readonly Vector2[] Places = { new(.6f, .2f), new(1.7f, 1.4f), new(1.6f, -1.2f), new(-1.1f, 1.5f), new(-1.2f, -1.2f) };

    void Awake()
    {
        Physics.IgnoreLayerCollision(8, 8); Foe.Left = 0; Foe.Seen = false; Round = 0; Coming = 0; Hero.Clear();
        for (int i = 0; i < Team.Length; i++)
        {
            var h = Instantiate(hero, new Vector3(Places[i].x, 0, Places[i].y), Quaternion.LookRotation(Vector3.right)); h.name = "Lin " + (i + 1); h.job = Team[i]; h.home = Places[i].y + i; h.gameObject.SetActive(true);
        }
        Hero.One = Hero.Team[0];
    }

    IEnumerator Start()
    {
        yield return new WaitForSeconds(.6f);
        while (true)
        {
            Round++; Began = Time.unscaledTime; if (Round > Best) Best = Round;
            Coming = Mathf.Min(4 + Round * 2, 40); bool giant = Round % 5 == 0; Foe.Hard = Mathf.Pow(1.12f, Round - 1); Foe.Fury = 2.5f * Mathf.Pow(1.10f, Round - 1); int sent = 0;
            while (Coming > 0 || Foe.Left > 0)
            {
                if (Coming > 0 && Foe.Left < Mathf.Min(Crowd, 4 + Round) && !Hero.Beaten) { Send(sent++, giant); giant = false; Coming--; yield return new WaitForSeconds(.22f); }
                else yield return null;
            }
            foreach (var h in Hero.Team) h.Heal(h.maxHealth * .25f);
            yield return new WaitForSeconds(2.4f);
        }
    }

    void Send(int i, bool giant)
    {
        // From both sides in turn, starting outside the picture.
        float mid = Hero.One ? Hero.One.transform.position.x : 0, side = (i + Round) % 2 == 0 ? -1 : 1, x = mid + side * (7.5f + i % 3);
        if (Mathf.Abs(x) > Fighter.Edge) x -= side * 2 * (7.5f + i % 3);
        var f = Instantiate(foe, new Vector3(x, 0, Rows[i % Rows.Length]), Quaternion.LookRotation(Vector3.right * Mathf.Sign(mid - x)));
        f.home = Rows[i % Rows.Length] + i; f.maxHealth = foe.maxHealth * Foe.Hard * (giant ? 6 : 1); f.Thrower = !giant && Round > 1 && i % 4 == 3; if (giant) { f.Giant = true; f.transform.localScale = Vector3.one * 1.45f; } f.gameObject.SetActive(true);
    }

    public static void Restart() { Fx.Paused = false; SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); }
}
