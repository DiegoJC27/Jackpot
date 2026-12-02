using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Rueda : MonoBehaviour
{
    public List<Ranura> ranuras;
    public Ranura ranuraSelected { get; private set; }
    public int ranuraIndex;
    public bool bloqueado = false;
    public MaquinaTragamonedas MTM;
    public GameObject lockIndicator;

    public bool Locked => locked;
    public bool locked = false;

    [Header("Sounds")]
    [SerializeField] AudioClip wheelRoll;
    [SerializeField] AudioClip wheelLock;
    [SerializeField] AudioClip wheelUnlock;
    private void Start()
    {
        foreach(Ranura ranura in ranuras)
        {
            ranura.InitializeRanura(this);
        }
    }
    public IEnumerator SpinFor(float timeToSpin)
    {
        float elapsedTime = 0;
        ranuraIndex = Random.Range(0,ranuras.Count);
        while (timeToSpin > elapsedTime)
        {
            ranuras[ranuraIndex].OnTurnDown();
            ranuras[ranuraIndex].gameObject.SetActive(false);
            ranuraIndex++;
            if (ranuraIndex % ranuras.Count == 0 && ranuraIndex != 0)
                ranuraIndex = 0;
            ranuras[ranuraIndex].gameObject.SetActive(true);
            yield return new WaitForSeconds(0.15f);
            AudioManager.Instance.PlaySound(wheelRoll);
            elapsedTime += 0.15f;
        }
        ranuraSelected = ranuras[ranuraIndex];
        MTM.OnStopSpinning();
    }

    public void SwapSlots(Ranura add, Ranura remove)
    {
        if (!ranuras.Contains<Ranura>(remove))
        {
            Debug.LogError("Se intenta quitar una ranura que no existe en la rueda");
            return;
        }
        if(add == null)
        {
            Debug.LogError("SeIntnta añadir una ranura que es nula");
            return;
        }
        if(remove == null)
        {
            Debug.LogError("SeIntnta quitar una ranura que es nula");
            return;
        }
        ranuras.Remove(remove);
        remove.OnRemove();
        ranuras.Add(add);
        add.InitializeRanura(this);
        add.transform.SetParent(transform, false);
    }
    public  void ToggleBlocked()
    {
        if(Locked) return;
        bloqueado = !bloqueado;
        lockIndicator.SetActive(bloqueado);

        if(bloqueado) AudioManager.Instance.PlaySound(wheelUnlock);
        else AudioManager.Instance.PlaySound(wheelLock);
    }
    public  void SetBlocked(bool block)
    {
        if(Locked) return;
        
        if (bloqueado != block) {
            if (bloqueado) AudioManager.Instance.PlaySound(wheelUnlock);
            else AudioManager.Instance.PlaySound(wheelLock);
        }
        
        bloqueado = block;
        lockIndicator.SetActive(bloqueado);
    }
    public void Unlock() { 
        locked = false; 
        lockIndicator.SetActive(locked);
    }
    public void Lock() { 
        locked = true; 
        lockIndicator.SetActive(locked);
    }
}
