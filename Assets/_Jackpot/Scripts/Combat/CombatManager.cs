using UnityEngine;

public class CombatManager : MonoBehaviour
{
    [SerializeField] PlayerController player;
    EnemyController enemy;
    
    [SerializeField] CombatStateMachine csm;
    [SerializeField] CombatSelector combatSelector;

    [SerializeField] GameObject combatLosecreen;
    [SerializeField] GameObject combatUIs;

    private int level = 1;
    public int Level => level;
    [SerializeField] RunOverviewPanel runOverviewPanel;

    private void Start()
    {
        if (combatSelector == null) combatSelector = GetComponent<CombatSelector>();

        combatLosecreen.SetActive(false);
        
        StartCombat();
    }
    public void StartCombat()
    {
        //combatRewardsScreen.SetActive(false);
        runOverviewPanel.UpdateLevelText(level);
        level++;

        combatUIs.SetActive(true);
       
        EventHub.Instance.OnCombatStart?.Invoke();
        enemy = combatSelector.InstantiateRandomEnemy();
        csm.SetEnemy(enemy);
        csm.EnterEnemyPhase();
    }
    public void ResolvePlayerDamage()
    {
        enemy.RecibeDamage(player.CurDamage);
        if (enemy.CurHP <= 0)
        {
            OnEndCombat();
            csm.FinishCombat();
            //combatRewardsScreen.SetActive(true);
        }
    }
    public void ResolveEnemyDamage()
    {
        player.RecibeDamage(enemy.CurDamage);
        if (player.CurHP <= 0)
        {
            OnEndCombat();
            csm.FinishCombat();
            combatLosecreen.SetActive(true);
        }
    }

    void OnEndCombat()
    {
        if (enemy != null)
            enemy.DestroyMySelf();
        combatUIs.SetActive(false);
    }
    public void ResetCombatStats()
    {
        player.ResetCombatStats();
        enemy.ResetCombatStats();
    }
}
