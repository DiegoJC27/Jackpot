using UnityEngine;

public class SlotRewardButton : RewardButton
{
    //[SerializeField] private int minGold, maxGold;
    public override void GiveReward()
    {
        EventHub.Instance.OnOpenSlotRewardScreen.Invoke();
        Destroy(gameObject);
    }
    public override void OnButtonCreated() { }
}
