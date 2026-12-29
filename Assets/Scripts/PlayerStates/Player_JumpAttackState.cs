using UnityEngine;

public class Player_JumpAttackState : EntityState
{

    private bool groundTouched;
    public Player_JumpAttackState(Player player , StateMachine stateMachine , string stateName) : base (player , stateMachine , stateName)
    {
        
    }


    public override void Enter()
    {
        base.Enter();
        groundTouched = false;

        player.SetVelocity(player.jumpAttackVelocity.x * player.facingDirection , player.jumpAttackVelocity.y); 
    }


    public override void Update()
    {
        base.Update();


        if(player.isGrounded && groundTouched == false)
        {
            groundTouched = true;
            animator.SetTrigger("jumpAttackTrigger");
            player.SetVelocity(0, rb.linearVelocity.y);
        }

        if(triggerCalled && player.isGrounded)
        {
            stateMachine.ChangeState(player.idleState);
        }
    }


    public override void Exit()
    {
        base.Exit();
    }
}


