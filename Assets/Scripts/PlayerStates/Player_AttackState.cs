using UnityEngine;

public class Player_AttackState : EntityState
{
    private float attackVelocityTimer;

    private const int firstCombatIndex = 1;

    private int attackDir;
    private int combatIndex = 1;
    private int combatLimit = 3;

    private float lastTimeAttack;
    private bool comboAttackQueued;

    public Player_AttackState(Player player, StateMachine stateMachine, string stateName) : base(player, stateMachine, stateName)
    {
        if (combatLimit != player.attackVelocity.Length)
            combatLimit = player.attackVelocity.Length;
    }

    public override void Enter()
    {
        base.Enter();
        comboAttackQueued = false;

        ResetComboIndexIfNeeded();

        // define attack direction according to input
        attackDir = player.moveInput.x != 0 ? ((int)player.moveInput.x) : player.facingDirection;

        animator.SetInteger("basicAttackIndex", combatIndex);

        GenerateAttackVelocity();
    }

    public override void Update()
    {
        base.Update();

        HandleAttackVelocity();

        

        if (player.playerInputSet.Player.Attack.WasPressedThisFrame())
        {
            QueueNextAttack();
        }

        if (triggerCalled)
        {
            HandleStateExit();
        }
    }

    public override void Exit()
    {
        base.Exit();
        combatIndex++;
        lastTimeAttack = Time.time;
    }

    private void HandleStateExit()
    {
        if (comboAttackQueued)
            {
                animator.SetBool(animBoolName, false);
                player.EnterAttackStateWithDelay();
            }
            else
            {
                stateMachine.ChangeState(player.idleState);
            }
    }

    private void QueueNextAttack()
    {
        if (combatIndex < combatLimit)
        {
            comboAttackQueued = true;
        }
    }


    private void HandleAttackVelocity()
    {
        attackVelocityTimer -= Time.deltaTime;


        if (attackVelocityTimer < 0)
            player.SetVelocity(0, rb.linearVelocity.y);
    }

    private void GenerateAttackVelocity()
    {
        Vector2 attackVelocity = player.attackVelocity[combatIndex - 1];
        attackVelocityTimer = player.attackVelocityDuration;

        player.SetVelocity(attackVelocity.x * attackDir, attackVelocity.y);
    }

    private void ResetComboIndexIfNeeded()
    {
        if (Time.time > lastTimeAttack + player.comboResetTime)
            combatIndex = firstCombatIndex;

        if (combatIndex > combatLimit)
            combatIndex = firstCombatIndex;
    }
}
