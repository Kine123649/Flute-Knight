using UnityEngine;
public class ChordInstance
{
    public ChordData data;
    public bool isClear;

    public ChordInstance(ChordData data, bool isClear){
        this.data=data;
        this.isClear=isClear;
    }
}