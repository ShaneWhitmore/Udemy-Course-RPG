using UnityEngine;

public class Player_WallSlideState : EntityState
{
    public Player_WallSlideState(Player player, StateMachine stateMachine, string stateName) : base(player, stateMachine, stateName)
    {

    }



    public override void Update()
    {
        base.Update();

        HandleWallSlide();

        if(player.playerInputSet.Player.Jump.WasPressedThisFrame())
            stateMachine.ChangeState(player.wallJumpState);


        if (player.isGrounded)
        {
            stateMachine.ChangeState(player.idleState);

            if(player.facingDirection != player.moveInput.x)
                player.Flip();
        }

        // if(player.moveInput.x != 0)
        // {
        //     stateMachine.ChangeState(player.fallState);
        // }

        if(!player.wallDetected)
        {
            stateMachine.ChangeState(player.fallState);
        }
    }

    private void HandleWallSlide()
    {
        if (player.moveInput.y < 0)
        {
            player.SetVelocity(player.moveInput.x, rb.linearVelocity.y);
        }
        else
        {
            player.SetVelocity(player.moveInput.x, rb.linearVelocity.y * player.wallSlideSlowMultiplier);
        }
    }


}
