using UnityEngine;

public class BassAttack : BossAttack
{
    public GameObject projectilePrefab;
    public Transform firePoint;
    public Animator bossAnimation;
    public BattleManager battleManager;

    private int[] sequence;

    public override void Begin()
    {
        base.Begin();
        sequence = new int[] { 1,6,4,5 };
    }

    public override void OnBeat(int beat)
    {
        if (sequence == null || sequence.Length == 0 || beat<=4) return;
        int index = (beat / 2) % sequence.Length;
        bossAnimation.SetTrigger("AttackInstant");
        Fire(sequence[index]);
        battleManager.CheckSongEnd(beat);
    }
     
    private void LateUpdate(){
        FaceFirePoint();
    }

    void FaceFirePoint()
    {
        Vector3 dir = firePoint.position - gameObject.transform.position;

        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

        gameObject.transform.rotation = Quaternion.Euler(0,0,angle+90);
    }

    void Fire(int chordId)
    {
        var go = Instantiate(projectilePrefab, gameObject.transform.position, Quaternion.identity);
        BassProjectile scale = go.GetComponent<BassProjectile>();
        if (enchant == true){
            scale.growth = true ;
        }
        scale.Init(firePoint.position - gameObject.transform.position, chordId);
    }
}
