using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "ChordAudioMap", menuName = "FluteKnight/ChordAudioMap")]
public class ChordAudioMap : ScriptableObject
{
    public string key; // "C", "G", etc.

    [System.Serializable]
    public class ChordAudio
    {
        public int id; // I, ii, iii, ...
        public AudioClip harmonyClip;
    }

    public ChordAudio[] chords; // 7 chord max

    public AudioClip GetClip(int chordId)
    {
        var chordAudio = System.Array.Find(chords, c => c.id == chordId);
        if (chordAudio == null) return null;
        return chordAudio.harmonyClip;
    }
}
