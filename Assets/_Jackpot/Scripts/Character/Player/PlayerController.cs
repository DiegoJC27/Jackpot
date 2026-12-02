using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : CharacterController
{    
    [SerializeField] int maxTokens;
    [SerializeField] int curTokens;
    [SerializeField] PlayerTokensUI pTokensUI;

    [SerializeField] protected MaquinaTragamonedas maquinaTragamonedas;

    [SerializeField] private bool cheatsActive = true;

    protected override void Start()
    {
        if (charManager == null)
            charManager = GetComponent<PlayerManager>();
        
        base.Start();

        pTokensUI.UpdateCurTokens(curTokens);
        pTokensUI.UpdateMaxTokens(maxTokens);
    }
    private void Update()
    {
        if (cheatsActive)
        {
            if (Keyboard.current.tKey.wasPressedThisFrame)
                UpdateDamage(20);
        }
    }
    public int GetCurTokens() { return curTokens; }
    public int GetMaxTokens() { return maxTokens; }   
    public void UpdateTokens(int tokensPlus)
    {
        curTokens += tokensPlus;
        pTokensUI.UpdateCurTokens(curTokens);
    }
    public override void StartNewTurn()
    {
        curTokens = maxTokens;
        pTokensUI.UpdateCurTokens(curTokens);
        base.StartNewTurn();
    }
}
