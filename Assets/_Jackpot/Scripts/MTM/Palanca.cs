using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;

public class Palanca : MonoBehaviour, IMTMTButton, IPointerEnterHandler, IPointerExitHandler
{
    public MaquinaTragamonedas mtm;
    [SerializeField] PlayerController player;
    [SerializeField] CombatStateMachine csm;
    [SerializeField] GameObject hoveredScreen;

    [Header("Sonidos")]
    [SerializeField] AudioClip insertChip;
    void Start()
    {
        hoveredScreen.SetActive(false);
    }
    public void OnClick()
    {
        if (player.GetCurTokens() <= 0)
        {
            return;
        }
        if (mtm.spinning)
        {
            return;
        }
        if (!csm.IsMainPhase())
        {
            return;
        }
        player.UpdateTokens(-1);
        AudioManager.Instance.PlaySound(insertChip);
        mtm.Spin();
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
