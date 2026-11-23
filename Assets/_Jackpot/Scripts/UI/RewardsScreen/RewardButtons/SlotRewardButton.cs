using UnityEngine;

public class SlotRewardButton : RewardButton
{
    //[SerializeField] private int minGold, maxGold;
    public override void GiveReward()
    {
       Debug.Log("Aparece la slot reward screen");
    }
    public override void OnButtonCreated() { }
}
