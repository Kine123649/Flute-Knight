using UnityEngine;

public class BassProjectile : BossProjectile
{
    public float growScale = 4f;
    public bool growth=false;
    public override void Init(Vector2 direction, int chord, float lifeSpan=5f)
    {
        base.Init(direction, chord, lifeSpan);
        if (growth)
        {
            transform.localScale *= growScale;
        }
    }
}
