using UnityEngine;

public class RewardScreenManager : MonoBehaviour
{
    [SerializeField] private GameObject rewardScreen;
    [SerializeField] private RewardsManager rewardsManager;
    private void Start()
    {
        rewardScreen.SetActive(false);
        EventHub.Instance.OnCombatEnd.AddListener(OnAppear);
        EventHub.Instance.OnCombatStart.AddListener(Disappear);
    }

    public void OnAppear() 
    {
        rewardScreen.SetActive(true);
        if (!rewardsManager.isActiveAndEnabled)
        {
            Debug.Log("No esta activo rewards mnager");
            return;
        }
        rewardsManager.ShowRewards();
    }

    public void ViewRewardScreen(bool active)
    {
        rewardScreen.SetActive(active);
    }
    public void Disappear()
    {
        rewardScreen.SetActive(false);
    }
}
