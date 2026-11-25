using UnityEngine.UI;

public class UISlot : InfoDisplayer
{
    public Ranura mySlot;
    Image ranuraSprite;
    Image fichaSprite;

    public void SetMySlot(Ranura slot)
    {
        mySlot = slot;
        //ranuraSprite = mySlot.
        //fichaSprite = mySlot.MiFicha.sprite;
    }

    protected override void ShowInfoPanel()
    {
        curPanel = InfoPanelManager.Instance.ShowPanelOnUIPos(panelPivot, mySlot);
        curPanel = InfoPanelManager.Instance.ShowPanelOnUIPos(panelPivot, mySlot.MiFicha);
        panelShown = true;
    }
    public override void OnTurnDown()
    {
        mouseOver = false;
        panelShown = false;
        elapsed = 0f;
        if (curPanel != null)
            InfoPanelManager.Instance.HideAllPannels();
    }
}