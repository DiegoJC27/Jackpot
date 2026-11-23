using UnityEngine;

public class EnemyPhase : CombatState
{
    public EnemyPhase(CombatStateMachine csm) : base(csm) { }
    
    protected override void OnEnter()
    {
        stateMachine.Enemy.StartNewTurn();
        stateMachine.Enemy.mtm.OnWheelsStopSpinning += OnWheelsStopSpinning;
    }
    protected override void OnUpdate()
    {
    }
    protected override void OnExit()
    {
        
    }

    private void OnWheelsStopSpinning()
    {
        stateMachine.Enemy.mtm.OnWheelsStopSpinning -= OnWheelsStopSpinning;
        stateMachine.Enemy.ResolveMTM();
        stateMachine.EnterPlayerTurn();
    }
}
