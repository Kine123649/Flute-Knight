using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    public GameObject attackPrefab;
    public Transform attackPoint;
    public PlayerStats stats;
    public GameObject ratePopupPrefab;

    void ShowPopup(BeatResult result)
    {
        GameObject popup = Instantiate(
            ratePopupPrefab,
            transform.position + Vector3.up * 1f,
            Quaternion.identity
        );

        RatePopup bp = popup.GetComponent<RatePopup>();

        switch (result)
        {
            case BeatResult.Perfect:
                bp.Setup("PERFECT", Color.yellow);
                break;

            case BeatResult.Good:
                bp.Setup("GOOD", Color.green);
                break;

            case BeatResult.Miss:
                bp.Setup("MISS", Color.red);
                break;
        }
    }

    public void Attack(Vector3 dir, BeatResult beatResult)
    {
        stats.ApplyBeatResult(beatResult);
        ShowPopup(beatResult);
        dir.Normalize();
        GameObject proj = Instantiate(attackPrefab, attackPoint.position, Quaternion.identity);
        PlayerProjectile p = proj.GetComponent<PlayerProjectile>();
        if (p != null)
            p.dmg = Mathf.Max(stats.currentDamage, 0);
            p.dir=dir;
    }
}
