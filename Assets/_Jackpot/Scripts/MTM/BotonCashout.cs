using UnityEngine;
using UnityEngine.EventSystems;

public class BotonCashout : MonoBehaviour, IMTMTButton, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] CombatStateMachine csm;
    [SerializeField] GameObject hoveredScreen;
    void Start()
    {
        hoveredScreen.SetActive(false);
    }
    public void OnClick()
    {
        csm.EnterEndPhase();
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
