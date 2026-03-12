using UnityEngine;

public class PlayerBeatCue : MonoBehaviour
{
    public GameObject beatRingPrefab;
    public int cueEveryBeats = 4;     
    public float cueBeatsEarly = 1f;  

    private void Start()
    {
        RhythmClock.Instance.OnBeat += OnBeat;
    }

    private void OnDisable()
    {
        if (RhythmClock.Instance != null)
            RhythmClock.Instance.OnBeat -= OnBeat;
    }

    void OnBeat(int beatCount)
    {
        int targetBeat = beatCount + Mathf.RoundToInt(cueBeatsEarly);

        if (targetBeat % cueEveryBeats != 0)
            return;

        SpawnRing();
    }

    void SpawnRing()
    {
        GameObject ring = Instantiate(
            beatRingPrefab,
            transform.position,
            Quaternion.identity,
            transform
        );

        BeatRing ringScript = ring.GetComponent<BeatRing>();
        ringScript.Init(RhythmClock.Instance.BeatInterval * cueBeatsEarly);
    }
}