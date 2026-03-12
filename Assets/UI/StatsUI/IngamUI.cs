using TMPro;
using UnityEngine;

public class BattleUI : MonoBehaviour
{
    public BattleManager battle;
    public PlayerStats player;

    public TMP_Text atkText;
    public TMP_Text speedText;
    public TMP_Text objectiveDmgText;
    public TMP_Text objectiveTimeText;
    public TMP_Text mpRegenText;

    void Update()
    {
        UpdateObjective();
    }

    string ToSpriteNumber(int num)
    {
        string s = num.ToString();
        string result = "";

        foreach (char c in s)
        {
            result += "<sprite=" + c + ">";
        }

        return result;
    }

    void UpdateObjective()
    {
        objectiveDmgText.text =   ToSpriteNumber(battle.currentDamage) + " / " + ToSpriteNumber(battle.damageGoal);
        objectiveTimeText.text = ToSpriteNumber(RhythmClock.Instance.beatIndex) + " / " + ToSpriteNumber(battle.endBeat);
    }
}