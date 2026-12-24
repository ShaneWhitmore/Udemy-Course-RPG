using UnityEngine;

public abstract class EntityState
{

    protected Player player;

    protected StateMachine stateMachine;
    protected string animBoolName;

    protected Animator animator;

    protected Rigidbody2D rb;

    protected float stateTimer;

    protected bool triggerCalled;

    public EntityState(Player player, StateMachine stateMachine, string animeBoolName)
    {
        this.player = player;
        this.stateMachine = stateMachine;
        this.animBoolName = animeBoolName;

        animator = player.GetComponentInChildren<Animator>();
        rb = player.rb;
    }


    public virtual void Enter()
    {
        animator.SetBool(animBoolName, true);
        triggerCalled = false;
    }


    public virtual void Update()
    {
        //run logic of the state here
        //Debug.Log("I update: " + animBoolName);

        stateTimer -= Time.deltaTime;
        animator.SetFloat("yVelocity", rb.linearVelocity.y);

        if (player.playerInputSet.Player.Dash.WasPressedThisFrame() && CanDash())
            stateMachine.ChangeState(player.dashState);


        if (player.isGrounded)
        {
            if (player.playerInputSet.Player.Attack.WasPressedThisFrame())
            {
                stateMachine.ChangeState(player.attackState);
            }
        }

    }


    public virtual void Exit()
    {
        // called every time we exti state and change to a new one
        animator.SetBool(animBoolName, false);
    }

    public void CallAnimationTrigger()
    {
        triggerCalled = true;   
    }


    private bool CanDash()
    {
        if (player.wallDetected)
        {
            return false;
        }

        if (stateMachine.currentState == player.dashState)
            return false;


        return true;
    }

}
