using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(menuName = "FluteKnight/Rhythm/Chord Database")]
public class ChordDatabase : ScriptableObject
{
    [Header("All Chords (ID must be unique)")]
    public List<ChordData> chords = new();

    private Dictionary<int, ChordData> lookup;

    // Gọi khi load
    public void Init()
    {
        lookup = new Dictionary<int, ChordData>();

        foreach (var chord in chords)
        {
            if (lookup.ContainsKey(chord.id))
            {
                Debug.LogError($"Duplicate Chord ID: {chord.id}", this);
                continue;
            }
            lookup.Add(chord.id, chord);
        }
    }

    public ChordData GetChord(int id)
    {
        if (lookup == null)
            Init();

        if (lookup.TryGetValue(id, out var chord))
            return chord;

        Debug.LogWarning($"Chord ID {id} not found", this);
        return null;
    }
}
