using UnityEngine;

public class RewardsManager : MonoBehaviour
{
    [SerializeField] RewardButtonFactory goldButtonFactory;
    //[SerializeField] RewardButtonFactory amuletButtonFactory;
    //[SerializeField] RewardButtonFactory drinkButtonFactory;
    [SerializeField] RewardButtonFactory slotButtonFactory;

    //float drinkChance = 0.4f;
    public void ShowRewards()
    {
        //GameObject goldButton = goldButtonFactory.CreateRewardButton();
        //goldButton.transform.SetParent(transform, false);
        //goldButton.GetComponent<RewardButton>().OnButtonCreated();

        //condición de creación de bebida
        //if(Random.value < drinkChance) {
        //    //drinkButtonFactory.CreateRewardButton();
        //}
        //else {
        //    drinkChance += 0.1f;
        //}

        GameObject slotButton = slotButtonFactory.CreateRewardButton(); 
        slotButton.transform.SetParent(transform, false);
        slotButton.GetComponent<RewardButton>().OnButtonCreated();

        //Condición de creación de amuleto
        //amuletButtonFactory.CreateRewardButton();
    }
}
