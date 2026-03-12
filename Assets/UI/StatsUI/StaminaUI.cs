using UnityEngine;
using UnityEngine.UI;
public class StaminaUI : MonoBehaviour
{
    public PlayerStats stats;
    public Image[] staminaNodes;
    public Image[] emptySlot;

    void Update()
    {
        for (int i = 0; i < staminaNodes.Length; i++)
        {
            staminaNodes[i].enabled = i < stats.currentStamina;
            emptySlot[i].enabled = i>= stats.currentStamina;
        }
    }
}