using UnityEngine;

public abstract class BossAttack : MonoBehaviour
{
    public bool enchant=false;
    public virtual void Begin()
    {
    }

    public virtual void End() { }

    public abstract void OnBeat(int beat);
}
