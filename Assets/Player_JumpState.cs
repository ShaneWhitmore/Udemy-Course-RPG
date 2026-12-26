using UnityEngine;

public class Player_JumpState : Player_AirborneState
{

    public Player_JumpState(Player player , StateMachine statemachine , string stateName) : base(player, statemachine , stateName)
    {
        
    }    
    void Start()
    {
        
    }

    public override void Enter()
    {
        base.Enter();

        // increase yVelocity

        player.SetVelocity(rb.linearVelocity.x , player.jumpForce);
    }

    public override void Update()
    {
        base.Update();

        if(rb.linearVelocity.y < 0 && stateMachine.currentState != player.jumpAttackState)
        {
            stateMachine.ChangeState(player.fallState);
        }

    }
}
