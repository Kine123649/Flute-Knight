using UnityEngine;
using System;

public enum BeatResult
{
    Perfect,
    Good,
    Miss
}

public class RhythmClock : MonoBehaviour
{
    public static RhythmClock Instance;

    public float bpm = 70f;
    public float perfectWindow = 0.04f;
    public float goodWindow = 0.10f;

    private double songDspStartTime;
    public int beatIndex;

    public float BeatInterval => 60f / bpm;
    public float strongBeat=4;

    public event System.Action<int> OnBeat;

    
    private void Awake()
    {
        Instance = this;
    }

    public void StartClock(double dspStartTime)
    {
        songDspStartTime = dspStartTime;
        beatIndex = -1;
    }

    private void Update()
    {
        if (songDspStartTime <= 0) return;

        double songTime = AudioSettings.dspTime - songDspStartTime;
        int currentBeat = Mathf.FloorToInt((float)(songTime / BeatInterval));

        if (currentBeat > beatIndex)
        {
            beatIndex = currentBeat;
            OnBeat?.Invoke(beatIndex);
        }
    }

    public BeatResult EvaluateBeat()
    {
        double songTime = AudioSettings.dspTime - songDspStartTime;
        double beatFloat = songTime / BeatInterval;

        int nearest = Mathf.RoundToInt((float)beatFloat);
        double delta = Math.Abs(songTime - nearest * BeatInterval);

        if (delta < perfectWindow) return BeatResult.Perfect;
        if (delta < goodWindow) return BeatResult.Good;
        return BeatResult.Miss;
    }
}
