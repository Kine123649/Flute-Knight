using UnityEngine;
using UnityEngine.Audio;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance;

    public AudioSource musicSource;
    public AudioClip stageMusic;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }
    public void PlayStageMusic(double dspStartTime)
    {
        musicSource.clip = stageMusic;
        musicSource.PlayScheduled(dspStartTime);
    }
}
