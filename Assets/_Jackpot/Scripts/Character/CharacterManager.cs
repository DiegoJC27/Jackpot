using UnityEngine;

public class CharacterManager : MonoBehaviour
{
    public int MaxHP => maxHP;
    [SerializeField] protected int maxHP;
    public int CurHP => curHP;
    [SerializeField] protected int curHP;    
    public MaquinaTragamonedas MTM => mtm;
    [SerializeField] protected MaquinaTragamonedas mtm;

    private void Awake()
    {
        if(mtm == null)
            mtm = GetComponentInChildren<MaquinaTragamonedas>();
        if(mtm == null)
            Debug.LogError("No se ha asignado la referencia a MaquinaTragamonedas en el CharacterManager.");
    }
    public virtual void SetCurHP(int hp)
    {
        curHP = hp;
    }
    public virtual void SetMaxHP(int hp)
    {
        maxHP = hp;
    }
}
