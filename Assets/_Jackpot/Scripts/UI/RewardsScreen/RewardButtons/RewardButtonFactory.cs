using UnityEngine;

public class RewardButtonFactory : MonoBehaviour
{
    [SerializeField] protected GameObject rewardButtonPrefab;
    public GameObject CreateRewardButton()
    {
        GameObject buttonInstance = Instantiate(rewardButtonPrefab);
        return buttonInstance;
    }
}