using UnityEditor;
using UnityEngine;

public class Player_FallState : Player_AirborneState
{
    
    public Player_FallState(Player player , StateMachine stateMachine , string stateName) : base (player, stateMachine , stateName)
    {
        
    }
    
    
    void Start()
    {
        
    }


    public override void Enter()
    {
        base.Enter();


    }

    public override void Update()
    {
        base.Update();
    
        // if player detects ground below , go to idle state

        if(player.isGrounded)
        {
            stateMachine.ChangeState(player.idleState);
        }
    }

}
