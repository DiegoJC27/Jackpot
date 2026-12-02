using UnityEngine;
using UnityEngine.Rendering;

public class SlotSwapHandler : MonoBehaviour
{
    SwapableSlot slotToAdd;
    SwapableSlot slotToSwap;
    [SerializeField] bool canSwap = false;
    [SerializeField] SlotRewardGenerator slotRewardGenerator;
    [SerializeField] SlotRewardScreenManager slotRewardScreenManager;
    [SerializeField] GameObject ConfirmSwapButton;
    public static SlotSwapHandler instance {  get; private set; }
    private void Awake()
    {
        if(instance != null && instance != this)
        {
            Destroy(this);
            return;
        }
        instance = this;
    }

    public void SelectASlot(SwapableSlot nslot)
    {
        if (nslot.isToAdd) 
        {
            if (slotToAdd == nslot) 
            { 
                slotToAdd.OnDeselect();
                slotToAdd = null;
                return;
            }
            if (slotToAdd != null) slotToAdd.OnDeselect();
            slotToAdd = nslot;
            slotToAdd.OnSelect();
        }
        else
        {
            if (slotToAdd == nslot)
            {
                slotToAdd.OnDeselect();
                slotToAdd = null;
                return;
            }
            if (slotToSwap != null) slotToSwap.OnDeselect();
            slotToSwap = nslot;
            slotToSwap.OnSelect();
        }

        if (slotToSwap != null && slotToAdd != null)
        {
            ConfirmSwapButton.SetActive(true);
            canSwap = true;
        }

        else
        {
            ConfirmSwapButton.SetActive(false);
            canSwap = false;
        }
    }
    public void ConfirmSwap()
    {
        if (canSwap)
        {
            slotToSwap.Slot.miRanura.miRueda.SwapSlots(slotToAdd.Slot.miRanura, slotToSwap.Slot.miRanura);
            slotRewardGenerator.ClearRewards(slotToAdd.Slot.miRanura.gameObject);
            slotToAdd.OnDeselect();
            slotToSwap.OnDeselect();
            slotToSwap = null;
            slotToAdd = null;
            canSwap = false;
            slotRewardScreenManager.OnCloseRewardScreen();
        }
            ConfirmSwapButton.SetActive(false);
    }

    public void DenySlotSwap()
    {
        //implementar forma de dar dinero
        slotRewardGenerator.ClearRewards(null);
        if(slotToSwap != null)
        {
            slotToAdd.OnDeselect();
            slotToAdd = null;
        }
        if(slotToSwap != null)
        {
            slotToSwap.OnDeselect();
            slotToSwap = null;
        }
        canSwap = false;
        slotRewardScreenManager.OnCloseRewardScreen();
        ConfirmSwapButton.SetActive(false);
    }
}