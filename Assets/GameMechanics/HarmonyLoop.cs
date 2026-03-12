using System;
using System.Collections.Generic;
using UnityEngine;

public class HarmonyLoop : MonoBehaviour
{
    public int buffBeats = 16;
    public int remainBeats = 0;

    public List<int> stageSequence;
    public ChordAudioMap audioMap;
    public AudioSource suoc;
    public PlayerStats player;

    public List<ChordInstance> fragments = new();
    private bool isBuffActive = false;
    public HarmonyUI callUI;

    public Action OnLoopChanged;
    public Action OnLoopCompleted;
    private int streak=0;

    public void AddFragment(ChordInstance fragment)
    {
        if (isBuffActive) return;
        if (fragments.Count >= stageSequence.Count) return;

        fragments.Add(fragment);
        callUI.showColor(fragment.data.id, fragments.Count-1);
        OnLoopChanged?.Invoke();

        if (fragments.Count == stageSequence.Count)
        {
            ActivateHarmony();
            remainBeats = buffBeats;
            RhythmClock.Instance.OnBeat += PlayChord;
            OnLoopCompleted?.Invoke();
        }
    }

    private void ActivateHarmony()
    {
        isBuffActive = true;
        Debug.Log("Active, Loop:");
        for (int i=0; i<stageSequence.Count; i++)
        {
            ChordInstance chord = fragments[i];
            Debug.Log(chord.data.displayName);
            player.ApplyBuff(
                chord.data.id,
                chord.data.buffValue,
                buffBeats*RhythmClock.Instance.BeatInterval
            );

            if (chord.data.id!=stageSequence[i])
            {
                player.ApplyDebuff(
                    chord.data.id,
                    chord.data.debuffValue,
                    buffBeats*RhythmClock.Instance.BeatInterval,
                    chord.isClear
                );
            }
            else{
                streak++;
            }
        }
        if (streak == stageSequence.Count){
            player.fullLoop=true;
        }

    }

    private void PlayChord(int beatCount)
    {
        if (beatCount % 2 != 0) return;

        if (remainBeats <= 0)
        {
            isBuffActive = false;
            RhythmClock.Instance.OnBeat -= PlayChord;
            fragments.Clear();
            callUI.clearColor();
            player.fullLoop=false;
            return;
        }

        remainBeats -= 2;

        int chordIndex = (beatCount/2) % stageSequence.Count;
        suoc.PlayOneShot(
            audioMap.GetClip(fragments[chordIndex].data.id)
        );
    }

    private void OnDisable()
    {
        if (RhythmClock.Instance != null)
            RhythmClock.Instance.OnBeat -= PlayChord;
    }

}
