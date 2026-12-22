using UnityEngine;

public class Player_AttackState : Player_IdleState
{
    public Player_AttackState( Player player, StateMachine stateMachine , string stateName) : base (player, stateMachine , stateName)
    {
        
    }

    public override void Enter()
    {
        base.Enter();
    }

    public override void Update()
    {
        base.Update();
    }
    
}
