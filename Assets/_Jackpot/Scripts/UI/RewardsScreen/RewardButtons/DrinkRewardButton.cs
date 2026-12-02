using UnityEngine;

public class DrinkRewardButton : RewardButton
{
    //[SerializeField] private int minGold, maxGold;
    public override void GiveReward()
    {
       Debug.Log("Obtines un trago");
    }
    public override void OnButtonCreated() { }
}
