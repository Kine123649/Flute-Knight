using UnityEngine;
using System.Collections;
public class BossStats : MonoBehaviour
{
    public float maxHealth = 999;
    public float currentHealth;
    public BattleManager battleManager;
    public SpriteRenderer sr;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    IEnumerator HitFlash()
    {
        for (int i = 0; i < 4; i++)
        {
            sr.enabled = false;
            yield return new WaitForSeconds(0.05f);

            sr.enabled = true;
            yield return new WaitForSeconds(0.05f);
        }
    }

    public void TakeDamage(float dmg)
    {
        HitFlash();
        battleManager.AddDamage((int)dmg);
        currentHealth -= dmg;
    }
}
