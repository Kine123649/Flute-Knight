using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class BattleManager : MonoBehaviour
{
    public int damageGoal = 100;
    public int currentDamage = 0;
    public int endBeat = 128;
    public GameObject endPannel;
    public AudioSource music;
    public GameObject ingamePannel;

    bool finished = false;

    public void AddDamage(int amount)
    {
        if (finished) return;

        currentDamage += amount;
    }

    public void CheckSongEnd(int beat)
    {
        if (finished) return;

        if (beat >= endBeat)
        {
            finished = true;
            EndStage();
        }
    }

    public void EndStage()
    {
        RhythmClock.Instance.enabled = false;
        Time.timeScale = 0f;
        music.Stop();
        ingamePannel.SetActive(false);
        endPannel.SetActive(true);
            if (currentDamage >= damageGoal && finished)
            {
                Win();
            }
            else{
                Lose();
            }       
    }

    IEnumerator Return()
    {
        yield return new WaitForSecondsRealtime(2f);
        SceneManager.LoadScene("MainMenu");
        Time.timeScale = 1f;
    }

    public void Win()
    {
        finished = true;
        endPannel.transform.GetChild(0).gameObject.SetActive(true);
        StartCoroutine(Return());
    }

    public void Lose()
    {
        finished = true;
        endPannel.transform.GetChild(1).gameObject.SetActive(true);
        StartCoroutine(Return());
    }
}