using UnityEngine;

public class Player_GroundedState : EntityState
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public Player_GroundedState(Player player , StateMachine stateMachine , string stateName) : base (player , stateMachine , stateName)
    {
    
    }
    void Start()
    {
        
    }

    public override void Update()
    {
        base.Update();

        if(rb.linearVelocity.y < 0 && !player.isGrounded)
        {
            stateMachine.ChangeState(player.fallState);
        }

        if(player.playerInputSet.Player.Jump.WasPressedThisFrame())
        {
            stateMachine.ChangeState(player.jumpState);
        }

        if(player.playerInputSet.Player.Attack.WasPressedThisFrame())
        {
            stateMachine.ChangeState(player.attackState);
        }    
    }
}
