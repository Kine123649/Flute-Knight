using UnityEngine;

[CreateAssetMenu(menuName = "FluteKnight/Rhythm/Chord")]
public class ChordData : ScriptableObject
{
    [Header("Identity")]
    public int id;                 // 1–7
    public string displayName;     // I, ii, iii, IV, V, vi, vii°

    [Header("Effect")]
    public float buffValue;
    public float debuffValue;

    [Header("Visual")]
    public Color visualCue;
}
