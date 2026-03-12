using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public PlayerStats stats;      
    public PlayerAttack attackComponent;
    public PlayerParry parryComponent;
    public Animator playerAnimator;
    public int staminaToAtk = 2;
    public int staminaToParry = 2;
    public Transform boss;
    public Transform sprite;

    private void Update()
    {
        if (stats.isStunned)
            return;
        HandleMovement();
        HandleAttackInput();
        HandleParryInput();
    }
    private void LateUpdate()
    {
        FaceBoss();
    }

    private void HandleMovement()
    {
        Vector2 move = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        move.Normalize();
        if (move.x!=0 || move.y!=0){
            playerAnimator.SetBool("move", true);
        }
        else {
            playerAnimator.SetBool("move", false);
        }
        transform.Translate(move * stats.currentMoveSpeed * Time.deltaTime); 
    }

    private void HandleAttackInput()
    {
        if (Input.GetKeyDown(KeyCode.K))
            if (stats.currentStamina<staminaToAtk) {
                Debug.Log("Out of Stamina");
                return;
            }
            else{
                stats.currentStamina-=staminaToAtk;
                BeatResult beatResult = RhythmClock.Instance.EvaluateBeat();
                playerAnimator.SetTrigger("cast");
                Vector3 dir = boss.position - gameObject.transform.position;
                if (stats.fullLoop){
                    attackComponent.Attack(dir, beatResult);
                    attackComponent.Attack(dir, beatResult);
                }
                attackComponent.Attack(dir, beatResult);
            }
    }

    private void HandleParryInput()
    {
        if (Input.GetKeyDown(KeyCode.LeftShift))
            if (stats.currentStamina<staminaToParry) {
                Debug.Log("Out of Stamina");
                return;
            }
            else{
                BeatResult beatResult = RhythmClock.Instance.EvaluateBeat();
                stats.currentStamina-=staminaToParry;
                parryComponent.AttemptParry(beatResult);
                playerAnimator.SetTrigger("cast");
            }
    }

    void FaceBoss()
    {
        Vector3 dir = boss.position - sprite.position;

        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

        sprite.rotation = Quaternion.Euler(0,0,angle+90);
    }
}
