using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using UnityEngine.Rendering;
using UnityEngine.InputSystem;
public class RuedaDisplayer : MonoBehaviour
{
    [SerializeField] Rueda ruedaToDisplay;
    [SerializeField] List<UISlot> UISlots = new List<UISlot>();
    [SerializeField] GameObject UISlotPrefab;
    const int INITIAL_SLOTS = 4;

    private void Start()
    {
        for(int i = UISlots.Count; i < INITIAL_SLOTS; i++)
        {
            GameObject slot = Instantiate(UISlotPrefab, this.transform);
            UISlots.Add(slot.GetComponent<UISlot>());
            slot.SetActive(false);
        }
    }

    private void Update()
    {
        if (Keyboard.current.kKey.wasPressedThisFrame)
            DisplayRueda();
        else if (Keyboard.current.jKey.wasPressedThisFrame)
            StopDisplaying();

    }
    public void DisplayRueda()
    {
        gameObject.SetActive(true);
        if(ruedaToDisplay.ranuras.Count > UISlots.Count)
        {
            for (int i = UISlots.Count; i < ruedaToDisplay.ranuras.Count; i++)
            {
                GameObject slot = Instantiate(UISlotPrefab, this.transform);
                UISlots.Add(slot.GetComponent<UISlot>());
                slot.SetActive(false);
            }
        }

        for (int i = 0; i < ruedaToDisplay.ranuras.Count; i++)
        {
            UISlots[i].gameObject.SetActive(true);
            UISlots[i].SetMySlot(ruedaToDisplay.ranuras[i]);
        }
    }

    public void StopDisplaying()
    {
        for (int i = 0; i < UISlots.Count; i++)
        {
            UISlots[i].gameObject.SetActive(false);
        }
        gameObject.SetActive(false);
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