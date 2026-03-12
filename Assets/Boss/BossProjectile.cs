using UnityEngine;

public class BossProjectile : MonoBehaviour
{
    public float speed = 8f;
    public int chordId;
    public Vector2 dir;
    public float lifeSpan;

    protected SpriteRenderer sr;

    protected Color[] chordColors = new Color[]
    {
        new Color(1f, 1f, 1f, 0.8f),
        new Color(1f,0.3f,0.3f),
        new Color(1f,0.6f,0.2f),
        new Color(1f,1f,0.3f),
        new Color(0.3f,1f,0.3f),
        new Color(0.3f,0.8f,1f),
        new Color(0.6f,0.3f,1f),
        new Color(1f,0.3f,1f),
        new Color(0,0,0)
    };

    protected virtual void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    public virtual void Init(Vector2 direction, int chord, float lifeSpan=5f)
    {
        dir = direction.normalized;
        chordId = chord;

        if (chordId >= 0 && chordId <= 8)
            sr.color = chordColors[chordId];
        else
            sr.color = Color.white;

        Destroy(gameObject, lifeSpan);
    }

    protected virtual void Update()
    {
        transform.Translate(dir * speed * Time.deltaTime);
    }

    protected virtual void OnTriggerEnter2D(Collider2D col)
    {
        PlayerStats player = col.GetComponent<PlayerStats>();
        if (player != null)
        {
            player.TakeDamage(1);
            Destroy(gameObject);
        }
    }
}