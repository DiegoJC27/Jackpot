using UnityEngine;
using UnityEngine.Events;

public class EventHub : MonoBehaviour
{
    public static EventHub Instance { get; private set; }
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            Instance = this;
            //DontDestroyOnLoad(this.gameObject);
        }
    }

    public UnityEvent OnCombatStart;
    public UnityEvent OnCombatEnd;
    public UnityEvent OnPlayerDie;
    public UnityEvent OnOpenSlotRewardScreen;
}
