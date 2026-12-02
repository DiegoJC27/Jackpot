using UnityEngine;
using UnityEngine.UI;

public class UISlot : InfoDisplayer
{
    public Ranura miRanura;
    [SerializeField] Image ranuraSprite;
    [SerializeField] Image fichaSprite;

    public void SetMySlot(Ranura slot)
    {
        miRanura = slot;
        ranuraSprite.sprite = miRanura.sprite;
        fichaSprite.sprite = miRanura.MiFicha.sprite;
    }

    protected override void ShowInfoPanel()
    {
        curPanel = InfoPanelManager.Instance.ShowPanelOnUIPos(panelPivot, miRanura);
        curPanel = InfoPanelManager.Instance.ShowPanelOnUIPos(panelPivot, miRanura.MiFicha);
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