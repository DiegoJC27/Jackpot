using UnityEngine;
public enum ColoresRanura
{
    verde,
    rojo,
    azul
}
public abstract class Ranura : InfoDisplayer
{
    public Ficha MiFicha => fichaContenida;
    [SerializeField] private Ficha fichaContenida;
    [SerializeField ]protected ColoresRanura colorRanura;
    public ColoresRanura ColorRanura => colorRanura;
    public Rueda miRueda;
    public Sprite sprite;

    protected CharacterController myCharacter;

    [Header("Sounds")]
    [SerializeField] AudioClip bonusSound;
    public void InitializeRanura(Rueda rueda) 
    {  
        if(rueda == null)
        {
            Debug.LogError("La rueda que se intenta asignar es nula");
            return;
        }
        miRueda = rueda;
        if (fichaContenida == null)
        {
            fichaContenida = GetComponentInChildren<Ficha>();
            if (fichaContenida == null)
                Debug.LogError("La ficha contenida en la ranura es nula");
        }
        fichaContenida.SetMyCharacter(miRueda.MTM.MyCharacter);
        myCharacter = miRueda.MTM.MyCharacter;
        fichaContenida.SetMyRanura(this);
    }
    protected virtual void Start()
    {
        if(fichaContenida == null)
        {
            fichaContenida = GetComponentInChildren<Ficha>();
            if(fichaContenida == null)
                Debug.LogError("La ficha contenida en la ranura es nula");
        }
    }

    public void SetFichaContenida(Ficha ficha)
    {
        if(ficha == null)
        {
            Debug.LogError("Se intnta añadir una ficha nula");
            return;
        }

        fichaContenida = ficha;
        fichaContenida.SetMyRanura(this);
    }
    public virtual void CheckBonusCondition()
    {
        if (miRueda.MTM.AllSlotsSameColor()) { 
            GainBonus();
        }
    }
    protected virtual void GainBonus()
    {
        AudioManager.Instance.PlaySound(bonusSound);
    }

    public override void OnTurnDown()
    {
        base.OnTurnDown();
        if (fichaContenida != null)
        {
            fichaContenida.OnTurnDown();
        }
    }

    public void OnRemove()
    {
        MiFicha.OnRemove();
        fichaContenida = null;
        miRueda = null;
        Destroy(gameObject);
    }

}
