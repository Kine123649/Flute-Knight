using UnityEngine;

public class PlayerParry : MonoBehaviour
{
    public float parryRadius = 1.5f;
    public HarmonyLoop harmonyLoop;
    public LayerMask projectileLayer;
    public ChordDatabase db;
    public PlayerStats stats;
    public GameObject ratePopupPrefab;

        void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, parryRadius);
    }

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

    public void AttemptParry(BeatResult beatResult)
    {
        stats.ApplyBeatResult(beatResult);
        ShowPopup(beatResult);
        Collider2D[] hits = Physics2D.OverlapCircleAll(
            transform.position,
            parryRadius,
            projectileLayer
        );

        foreach (var hit in hits)
        {
            BossProjectile proj = hit.GetComponent<BossProjectile>();
            if (proj == null) continue;

            switch (beatResult)
            {
                case BeatResult.Perfect:
                    harmonyLoop.AddFragment(
                        new ChordInstance(db.GetChord(proj.chordId), true)
                    );
                    Debug.Log("Perfect, Collect "+proj.chordId);
                    Destroy(proj.gameObject);
                    return;

                case BeatResult.Good:
                    harmonyLoop.AddFragment(
                        new ChordInstance(db.GetChord(proj.chordId), false)
                    );
                    Debug.Log("Good, Collect "+proj.chordId);
                    Destroy(proj.gameObject);
                    return;

                case BeatResult.Miss:
                    Destroy(proj.gameObject);
                    return;
            }
        }
    }
    
}
