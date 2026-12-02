using UnityEngine;

public class AmuletRewardButton : RewardButton
{
    //[SerializeField] private int minGold, maxGold;
    public override void GiveReward()
    {
       Debug.Log("Obtines un amuleto");
    }
    public override void OnButtonCreated() { }
}
