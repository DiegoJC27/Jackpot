using UnityEngine;

public class RewardsManager : MonoBehaviour
{
    [SerializeField] RewardButtonFactory goldButtonFactory;
    //[SerializeField] RewardButtonFactory amuletButtonFactory;
    //[SerializeField] RewardButtonFactory drinkButtonFactory;
    [SerializeField] RewardButtonFactory slotButtonFactory;

    float drinkChance = 0.4f;
    public void ShowRewards()
    {
        Debug.Log("ShowRewards");
        GameObject goldButton = goldButtonFactory.CreateRewardButton();
        goldButton.transform.SetParent(transform, false);
        goldButton.GetComponent<RewardButton>().OnButtonCreated();

        //condición de creación de bebida
        //if(Random.value < drinkChance) {
        //    //drinkButtonFactory.CreateRewardButton();
        //}
        //else {
        //    drinkChance += 0.1f;
        //}

        slotButtonFactory.CreateRewardButton(); 

        //Condición de creación de amuleto
        //amuletButtonFactory.CreateRewardButton();
    }
}
