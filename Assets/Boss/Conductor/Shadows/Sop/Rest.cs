using UnityEngine;

public class Rest : BossAttack
{
    public int amountRest;
    public BossController controller;
    private int count=0;

    public override void Begin()
    {
    count = 0;
    }
    public override void OnBeat(int beat){
        count++;
        if (count>=amountRest){
            controller.NextPhase();
        }
    }
}
