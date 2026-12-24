using UnityEngine;

public class Player_AttackState : Player_IdleState
{
    private float attackVelocityTimer;

    private const int firstCombatIndex = 1;
    private int combatIndex = 1;
    private int combatLimit = 3;

    private float lastTimeAttack;

    public Player_AttackState(Player player, StateMachine stateMachine, string stateName) : base(player, stateMachine, stateName)
    {
        if(combatLimit != player.attackVelocity.Length)
            combatLimit = player.attackVelocity.Length;
    }

    public override void Enter()
    {
        base.Enter();

        RestCombatIndexIfNeeded();

        animator.SetInteger("basicAttackIndex" , combatIndex);

        GenerateAttackVelocity();
    }

    public override void Update()
    {
        base.Update();

        HandleAttackVelocity();

        // handle collision logic for enemies

        if (triggerCalled)
            stateMachine.ChangeState(player.idleState);
    }

    public override void Exit()
    {
        base.Exit();

        lastTimeAttack = Time.time;

        combatIndex++;
    }


    private void HandleAttackVelocity()
    {
        attackVelocityTimer -= Time.deltaTime;


        if (attackVelocityTimer <= 0)
            player.SetVelocity(0, rb.linearVelocity.y);
    }

    private void GenerateAttackVelocity()
    {
        Vector2 attackVelocity = player.attackVelocity[combatIndex -1];
        attackVelocityTimer = player.attackVelocityDuration;

        player.SetVelocity(attackVelocity.x * player.facingDirection, attackVelocity.y);
    }

    private void RestCombatIndexIfNeeded()
    {   
        float currentTime = Time.time;

        if(currentTime - lastTimeAttack > player.comboResetTime)
            combatIndex = firstCombatIndex;
        if(combatIndex > combatLimit)
            combatIndex = firstCombatIndex;
    }
    

}
