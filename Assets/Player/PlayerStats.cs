using System.Collections;
using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    [Header("Combat Stats")]
    public float baseDamage = 1;
    public float currentDamage = 1;
    public float baseMoveSpeed = 5f;
    public float currentMoveSpeed;

    [Header("HP")]
    public int maxHP = 4;
    public int currentHP;

    [Header("Stamina")]
    public int maxStamina = 4;
    public int currentStamina;
    public int staminaRegen=1;

    public bool fullLoop;
    public bool isStunned = false;
    public float invincibleTime = 0.5f;
    public BattleManager bm;

    private bool isInvincible = false;
    private int beatCounter = 0;
    SpriteRenderer sr;

    private void Awake()
    {
        currentDamage = baseDamage;
        currentHP = maxHP;
        currentStamina = maxStamina;
        currentMoveSpeed= baseMoveSpeed;
        sr = transform.GetChild(0).GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        if (RhythmClock.Instance != null)
            RhythmClock.Instance.OnBeat += OnBeat;
    }

    private void OnDisable()
    {
        if (RhythmClock.Instance != null)
            RhythmClock.Instance.OnBeat -= OnBeat;
    }

    // =========================================
    // STAMINA SYSTEM
    // =========================================

    public bool CanSpendStamina(int cost)
    {
        return currentStamina >= cost;
    }

    public void SpendStamina(int cost)
    {
        currentStamina -= cost;
        currentStamina = Mathf.Clamp(currentStamina, 0, maxStamina);
    }

    public void GainStamina(int amount)
    {
        currentStamina += amount;
        currentStamina = Mathf.Clamp(currentStamina, 0, maxStamina);
    }

    private void OnBeat(int beatIndex)
    {
        beatCounter++;

        // Passive regen mỗi 4 beat
        if (beatCounter >= 4)
        {
            beatCounter = 0;
            GainStamina(Mathf.Max(staminaRegen,0));
        }
    }

    public void ApplyBeatResult(BeatResult result)
    {
        switch (result)
        {
            case BeatResult.Perfect:
                GainStamina(2);
                break;

            case BeatResult.Good:
                GainStamina(1);
                break;

            case BeatResult.Miss:
                break;
        }
    }

    // =========================================
    // BUFF / DEBUFF
    // =========================================

    public void ApplyDebuff(int id, float buffValue, float duration, bool isClear)
    {
        if (isClear) return;

        switch (id)
        {
            case 5:
            case 7:
                SpendStamina(1);
                staminaRegen -= (int)buffValue;
                StartCoroutine(RemoveEffectAfterTime(() => staminaRegen += (int)buffValue, duration));
                break;

            case 6:
            case 1:
                currentMoveSpeed = Mathf.Max(0, currentMoveSpeed - buffValue);
                StartCoroutine(RemoveEffectAfterTime(() => currentMoveSpeed = baseMoveSpeed, duration));
                break;

            case 2:
            case 4:
                currentDamage -= buffValue;
                StartCoroutine(RemoveEffectAfterTime(() => currentDamage = baseDamage, duration));
                break;
            case 3:
                break;
        }
    }

    public void ApplyBuff(int id, float buffValue, float duration)
    {
        switch (id)
        {
            case 5:
            case 7:
                currentDamage += buffValue;
                StartCoroutine(RemoveEffectAfterTime(() => currentDamage = baseDamage, duration));
                break;

            case 3:
                currentMoveSpeed += buffValue;
                StartCoroutine(RemoveEffectAfterTime(() => currentMoveSpeed = baseMoveSpeed, duration));
                break;

            case 4:
            case 2:
                currentHP = Mathf.Min(maxHP, currentHP + (int)buffValue);
                break;

            case 1:
            case 6:
                staminaRegen += (int)buffValue;
                StartCoroutine(RemoveEffectAfterTime(() => staminaRegen -= (int)buffValue, duration));
                break;
        }
    }

    private IEnumerator RemoveEffectAfterTime(System.Action removeAction, float time)
    {
        yield return new WaitForSeconds(time);
        removeAction.Invoke();
    }

    // =========================================
    // HP
    // =========================================

    public void TakeDamage(int dmg)
    {
        if (isInvincible) return;
        currentHP -= dmg;
        if (currentHP <= 0)
        {
            Die();
            return;
        }
        StartCoroutine(HitRoutine());
    }

    IEnumerator HitRoutine()
    {
        isInvincible = true;

        gameObject.layer = LayerMask.NameToLayer("Invincible");

        yield return StartCoroutine(HitFlash());

        yield return new WaitForSeconds(invincibleTime);

        gameObject.layer = LayerMask.NameToLayer("Player");

        isInvincible = false;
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

    void Die()
    {
        bm.EndStage();
    }
}