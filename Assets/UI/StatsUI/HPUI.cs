using UnityEngine;
using UnityEngine.UI;
public class HPUI : MonoBehaviour
{
    public PlayerStats stats;
    public Image[] hpNodes;
    public Image[] emptySlot;

    void Update()
    {
        for (int i = 0; i < hpNodes.Length; i++)
        {
            hpNodes[i].enabled = i < stats.currentHP;
            emptySlot[i].enabled = i >= stats.currentHP;
        }
    }
}