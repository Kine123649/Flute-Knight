using UnityEngine;

public class SopProjectile : BossProjectile
{
    public float blinkSpeed = 15f;
    public float minAlpha = 0.2f;
    public float maxAlpha = 1f;
    public GameObject smallProjectilePrefab;
    public int projectileCount = 8;

    private bool exploded = false;
    float timer = 0f;
    float startSpeed;

    public override void Init(Vector2 direction, int chord, float lifeSpan){
        base.Init(direction, chord, lifeSpan+3);
        this.lifeSpan=lifeSpan;
        startSpeed = speed;
        Invoke(nameof(Explode), lifeSpan);
    }

    protected override void Update()
    {
        timer += Time.deltaTime;

        float delta_t = timer / lifeSpan;
        speed = Mathf.Lerp(startSpeed, 0, delta_t);

        // blink
        float t = (Mathf.Sin(Time.time * blinkSpeed) + 1f) / 2f;
        float alpha = Mathf.Lerp(minAlpha, maxAlpha, t);

        Color c = sr.color;
        c.a = alpha;
        sr.color = c;

        base.Update();
    }

    void Explode()
    {
        if (exploded) return;
        exploded = true;

        float angleStep = 360f / projectileCount;

        for (int i = 0; i < projectileCount; i++)
        {
            float angle = angleStep * i * Mathf.Deg2Rad;

            Vector2 dir = new Vector2(
                Mathf.Cos(angle),
                Mathf.Sin(angle)
            );

            GameObject b = Instantiate(
                smallProjectilePrefab,
                transform.position,
                Quaternion.identity
            );
            b.GetComponent<BassProjectile>().Init(dir, Random.Range(1,8));
        }
        Destroy(gameObject);
    }
}