using UnityEngine;

public class GoldRewardButton : RewardButton
{
    [SerializeField] private int minGold, maxGold;
    public override void GiveReward()
    {
        int randGold = Random.Range(minGold, maxGold + 1);
        //PlayerManager player = Search
        Debug.Log($"You received {randGold} gold!");
        Destroy(gameObject);
    }
    public override void OnButtonCreated() { }
}
