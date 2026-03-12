using UnityEngine;

public class PillarAttack : BossAttack
{
    public GameObject prepareAndAttackPrefab;
    public Transform firePoint;
    public Animator bossAnimation;


    public override void Begin()
    {
        base.Begin();
    }

    public override void OnBeat(int beat)
    {
        if (beat>=20 && beat%2==0){
            bossAnimation.SetBool("Attack", true);
            SummonPillar();
        }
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

    void SummonPillar()
    {   
        Vector2 offset = Random.insideUnitCircle * 3;
        var pNA = Instantiate(prepareAndAttackPrefab, firePoint.position + (Vector3)offset, Quaternion.identity);
        if (enchant){
            pNA.transform.localScale *= 1.5f;
        }
        pNA.transform.GetChild(0).GetComponent<PrepareAndAttack>().Init(RhythmClock.Instance.BeatInterval * 2);
        
    }
}
