using UnityEngine;
using System.Collections;

public class Strike : MonoBehaviour
{
    public GameObject effect;
    CapsuleCollider2D col;

    void Start()
    {
        col = GetComponent<CapsuleCollider2D>();
        col.enabled = false;
    }
    
    public void Attack(float duration)
    {
        col.enabled = true;
        StartCoroutine(SpawnEffect(duration-0.2f));
        Destroy(transform.parent.gameObject, duration);
    }

    IEnumerator SpawnEffect(float duration)
    {
        float timer = 0;

        while (timer < duration)
        {
            int count = Random.Range(2, 5); // spawn 2-4 effect

            for (int i = 0; i < count; i++)
            {
                StartCoroutine(SpawnOne());
            }

            float wait = Random.Range(0.1f, 0.2f);
            timer += wait;

            yield return new WaitForSeconds(wait);
        }
    }

    IEnumerator SpawnOne()
    {
        yield return new WaitForSeconds(Random.Range(0f, 0.05f));

        Vector2 offset = Random.insideUnitCircle * 1.25f;

        Instantiate(effect, transform.position + (Vector3)offset, Quaternion.identity);
    }
    
    private void OnTriggerStay2D(Collider2D other)
    {
        PlayerStats p = other.GetComponent<PlayerStats>();
        if (p != null)
        {
            p.TakeDamage(1);
        }
    }
}
