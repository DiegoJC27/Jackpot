using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
public class SlotRewardScreenManager : MonoBehaviour
{
    [SerializeField] GameObject slotRewardScreen;
    [SerializeField] SlotRewardGenerator slotRewardGenerator;
    [SerializeField] List<RuedaDisplayer> ruedaDisplayers;
    [SerializeField] RewardScreenManager rewardScreenManager;

    private void Start()
    {
        slotRewardScreen.SetActive(false);
        EventHub.Instance.OnOpenSlotRewardScreen.AddListener(OnOpenRewardScreen);
    }

    public void OnOpenRewardScreen()
    {
        slotRewardScreen.SetActive(true);
        slotRewardGenerator.GenerateReward();
        foreach(var displayer in ruedaDisplayers)
        {
            displayer.DisplayRueda();
        }
        rewardScreenManager.ViewRewardScreen(false);
    }

    public void OnCloseRewardScreen()
    {
        slotRewardScreen.SetActive(false);
        foreach (var displayer in ruedaDisplayers)
        {
            displayer.StopDisplaying();
        }
        rewardScreenManager.ViewRewardScreen(true);
    }
}
