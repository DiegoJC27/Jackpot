using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using UnityEngine.Rendering;
public class RuedaDisplayer : MonoBehaviour
{
    [SerializeField] Rueda ruedaToDisplay;
    [SerializeField] List<UISlot> UISlots = new List<UISlot>();
    [SerializeField] GameObject UISlotPrefab;
    const int INITIAL_SLOTS = 5;

    private void Start()
    {
        for(int i = UISlots.Count; i < INITIAL_SLOTS; i++)
        {
            GameObject slot = Instantiate(UISlotPrefab, this.transform);
            UISlots.Add(slot.GetComponent<UISlot>());
            slot.SetActive(false);
        }

        DisplayRueda();
    }
    public void DisplayRueda()
    {
        if(ruedaToDisplay.ranuras.Count > UISlots.Count)
        {
            for (int i = UISlots.Count; i < ruedaToDisplay.ranuras.Count; i++)
            {
                GameObject slot = Instantiate(UISlotPrefab, this.transform);
                UISlots.Add(slot.GetComponent<UISlot>());
                slot.SetActive(false);
            }
        }

        foreach(Ranura ranura in ruedaToDisplay.ranuras)
        {
            foreach(UISlot slot in UISlots)
            {
                if (slot.gameObject.activeSelf) continue;
                
                slot.SetMySlot(ranura);
                slot.gameObject.SetActive(true);
                break;
            }
        }
    }

    public void SetRuedaToDisplay(Rueda rueda)
    {
        if(rueda == null) { 
            Debug.LogWarning("La rueda a enseñar es null");
            return; 
        }
        ruedaToDisplay = rueda;
    }
}