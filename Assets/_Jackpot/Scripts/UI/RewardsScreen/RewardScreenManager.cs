using UnityEngine;

public class RewardScreenManager : MonoBehaviour
{
    [SerializeField] private GameObject rewardScreen;
    [SerializeField] private RewardsManager rewardsManager;
    private void Start()
    {
        rewardScreen.SetActive(false);
        EventHub.Instance.OnCombatEnd.AddListener(Appear);
        EventHub.Instance.OnCombatStart.AddListener(Disappear);
    }

    public void Appear() 
    {
        rewardScreen.SetActive(true);
        if (!rewardsManager.isActiveAndEnabled)
        {
            Debug.Log("No esta activo rewards mnager");
            return;
        }
        rewardsManager.ShowRewards();
        //EventHub.Instance.OnRewardScreenOpen?.Invoke();
    }

    public void Disappear()
    {
        rewardScreen.SetActive(false);
    }
}
