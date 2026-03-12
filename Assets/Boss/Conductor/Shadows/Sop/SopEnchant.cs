using UnityEngine;

public class SopEnchant : BossAttack
{
    public BossController controller;
    public BossAttack[] enchantTarget;
    public Animator bossAnimation;
    public int startBeat=36;
    public int endBeat=52;

    public override void OnBeat(int beat)
    {
        if (beat>=startBeat){
            ToggleEnchantAll(true);
        }
        if (beat>=endBeat){
            ToggleEnchantAll(false);
            controller.NextPhase();
        }   
    }
     
    private void ToggleEnchantAll(bool state){
        bossAnimation.SetBool("Attack", state);
        for (int i =0; i<enchantTarget.Length; i++){
            enchantTarget[i].enchant= state;
        }
    }
}
