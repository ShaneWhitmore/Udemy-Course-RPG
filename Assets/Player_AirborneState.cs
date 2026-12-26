using Unity.VisualScripting;
using UnityEngine;

public class Player_AirborneState : EntityState
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public Player_AirborneState(Player player, StateMachine stateMachine , string stateName) : base (player, stateMachine , stateName)
    {
        
    }
    public override void Update()
    {
        base.Update();

        if(player.moveInput.x != 0)
        {
            player.SetVelocity(player.moveInput.x * (player.moveSpeed * player.inAirMoveMultiplier), rb.linearVelocity.y);
        }

        if(player.playerInputSet.Player.Attack.WasPressedThisFrame())
        {
            stateMachine.ChangeState(player.jumpAttackState);
        }
    }
}
