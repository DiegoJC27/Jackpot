using UnityEngine;
using UnityEngine.EventSystems;

public class Bloqueador : MonoBehaviour, IMTMTButton, IPointerEnterHandler, IPointerExitHandler
{
    public Rueda miRueda;
    public MaquinaTragamonedas mtm;
    [SerializeField] CombatStateMachine csm;
    [SerializeField] GameObject hoveredScreen;

    void Start()
    {
        hoveredScreen.SetActive(false);
    }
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
    public void OnPointerEnter(PointerEventData eventData)
    {
        hoveredScreen.SetActive(true);
    }
    public void OnPointerExit(PointerEventData eventData)
    {
        hoveredScreen.SetActive(false);

    }
}
