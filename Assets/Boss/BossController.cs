using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class BossController : MonoBehaviour
{
    public BossAttack[] phases;
    private int currentPhase = 0;
    

    private void Start()
    {
        if (phases.Length > 0)
        phases[currentPhase].Begin();
        RhythmClock.Instance.OnBeat += HandleBeat;
    }
    private void OnDisable()
    {
        RhythmClock.Instance.OnBeat -= HandleBeat;
    }

    void HandleBeat(int beat)
    {
        phases[currentPhase].OnBeat(beat);
    }

    public void NextPhase()
    {
        phases[currentPhase].End();
        currentPhase++;
        if (currentPhase < phases.Length)
            phases[currentPhase].Begin();
    }
}
