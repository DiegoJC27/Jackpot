using UnityEngine;
public class SwapableSlot : MonoBehaviour
{
    private bool selected;
    public bool IsSelected => selected;

    public UISlot Slot => slot;
    [SerializeField] private UISlot slot;
    public bool isToAdd; //flase = esta en la rueda del player. true = es de las que se puede añadir
    [SerializeField] GameObject selectedScreen;

    void Start()
    {
        if (slot == null)
            slot = gameObject.GetComponent<UISlot>();
        //if(selectedScreen == null)
        //{
        //    Debug.Log("Aqui");
        //}
        //selectedScreen.SetActive(false);
    }

    public void OnSelect()
    {
        selected = true;
        selectedScreen.SetActive(true);
    }

    public void OnDeselect()
    {
        selected = false;
        selectedScreen.SetActive(false);
    }

    public void OnClick()
    {
        SlotSwapHandler.instance.SelectASlot(this);
    }
}
