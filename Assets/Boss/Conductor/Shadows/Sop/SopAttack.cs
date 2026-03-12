using UnityEngine;

public class SopAttack : BossAttack
{
    public BossController controller;
    public GameObject projectilePrefab;
    public Transform firePoint;
    public Animator bossAnimation;
    public int count=0;
    public int amount;
    public int projectThicknessAdd;

    public override void OnBeat(int beat)
    {
        count++;
        bossAnimation.SetTrigger("AttackInstant");
        Fire(count);
        if (count>=amount){
            controller.NextPhase();
            count=0;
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

    void Fire(int count)
    {
        var go = Instantiate(projectilePrefab, gameObject.transform.position, Quaternion.identity);
        SopProjectile scale = go.GetComponent<SopProjectile>();
        scale.projectileCount += projectThicknessAdd;
        scale.Init(firePoint.position - gameObject.transform.position, 8, (amount-count+1)*RhythmClock.Instance.BeatInterval);
    }
}
