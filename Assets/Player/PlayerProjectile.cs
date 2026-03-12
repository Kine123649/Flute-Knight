using UnityEngine;

public class PlayerProjectile : MonoBehaviour
{
    public float speed = 6f;
    public float dmg=3;
    public Vector3 dir;
    void Update()
    {
        transform.Translate(dir * speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        BossStats b = other.GetComponentInParent<BossStats>();
        Debug.Log("Hit: " + other.name);
        
        if (b == null)
        Debug.Log("BossStats not found!");
        if (b!=null){
            b.TakeDamage(dmg);
            Destroy(gameObject);
        }
    }
}
