using UnityEngine;
using System.Collections.Generic;

public class SlotRewardGenerator : MonoBehaviour
{
    [SerializeField] List<Ranura> ranurasPool;
    [SerializeField] List<Ficha> fichasPool;
    [SerializeField] List<SwapableSlot> slots;

    [SerializeField] Transform rewardsPivot;

    public List<GameObject> curSlotReward = new List<GameObject>();
    public void GenerateReward()
    {
        foreach(SwapableSlot slot in slots)
        {
            int randFicha = Random.Range(0, fichasPool.Count);
            int randRanura = Random.Range(0, ranurasPool.Count);

            GameObject ficObj = Instantiate(fichasPool[randFicha].gameObject, rewardsPivot);
            GameObject ranObj = Instantiate(ranurasPool[randRanura].gameObject, rewardsPivot);
            ranObj.GetComponent<Ranura>().SetFichaContenida(ficObj.GetComponent<Ficha>());
            ficObj.transform.SetParent(ranObj.transform, false);

            curSlotReward.Add(ranObj);
            slot.Slot.SetMySlot(ranObj.GetComponent<Ranura>());
        }
    }

    public void ClearRewards(GameObject avoid)
    {
        if (avoid != null && curSlotReward.Contains(avoid))
        {             
            curSlotReward.Remove(avoid);
        }

        foreach(GameObject slot in curSlotReward)
        {
            slot.GetComponent<Ranura>().OnRemove();
        }
        curSlotReward = new List<GameObject>();
    }
}
