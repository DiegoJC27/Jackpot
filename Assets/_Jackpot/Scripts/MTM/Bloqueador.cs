using UnityEngine;

public class Bloqueador : MonoBehaviour, IMTMTButton
{
    public Rueda miRueda;
    public MaquinaTragamonedas mtm;
    [SerializeField] CombatStateMachine csm;


    public void OnClick()
    {
        if (!csm.IsMainPhase())
        {
            return;
        }
        if (mtm.spinning == true)
        {
            Debug.LogWarning("Esta girando");
            return;  
        }
        miRueda.ToggleBlocked();
    }    
}
