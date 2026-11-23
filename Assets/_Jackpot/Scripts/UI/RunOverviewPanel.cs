using UnityEngine;
using TMPro;
public class RunOverviewPanel : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI curHealthText;
    [SerializeField] private TextMeshProUGUI maxHealthText;
    [SerializeField] private TextMeshProUGUI goldText;
    [SerializeField] private TextMeshProUGUI curLevelText;

    public void UpdateCurLifeText(int curhp)
    {
        curHealthText.text = curhp.ToString();
    }
    public void UpdateMaxLifeText(int maxhp)
    {
        maxHealthText.text = maxhp.ToString();
    }
    public void UpdateLevelText(int lvl)
    {
        curLevelText.text = lvl.ToString();
    }
    public void UpdateGoldText(int gold)
    {
        goldText.text = gold.ToString();
    }
}
