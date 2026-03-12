using UnityEngine;

public class StageStarter : MonoBehaviour
{
    public MusicManager music;
    public RhythmClock rhythm;

    private void Start()
    {
        double dspStartTime = AudioSettings.dspTime + 1f;

        music.PlayStageMusic(dspStartTime);
        rhythm.StartClock(dspStartTime);
    }
}
