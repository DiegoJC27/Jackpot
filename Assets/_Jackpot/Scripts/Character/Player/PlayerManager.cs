using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerManager : CharacterManager
{
    [SerializeField] private RunOverviewPanel runOverviewPanel;

    private int gold = 0;
    public int Gold => gold;

    private void Start()
    {
        if (runOverviewPanel == null)
        {
            Debug.LogError("RunOverviewPanel reference is not assigned in PlayerManager.");
            return;
        }
        runOverviewPanel.UpdateCurLifeText(CurHP);
        runOverviewPanel.UpdateMaxLifeText(MaxHP);
        runOverviewPanel.UpdateGoldText(Gold);
    }

   
    public override void SetCurHP(int hp)
    {
        base.SetCurHP(hp);
        runOverviewPanel.UpdateCurLifeText(CurHP);
    }

    public override void SetMaxHP(int hp)
    {
        base.SetMaxHP(hp);
        runOverviewPanel.UpdateMaxLifeText(MaxHP);
    }

    public void UpdateGold(int gains)
    {
        gold += gains;
        runOverviewPanel.UpdateGoldText(Gold);
    }
}
