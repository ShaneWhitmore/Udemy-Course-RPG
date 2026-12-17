using UnityEngine;

public abstract class EntityState
{

    protected Player player;

    protected StateMachine stateMachine;
    protected string animBoolName;

    protected Animator animator;

    protected Rigidbody2D rb;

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
        animator.SetBool(animBoolName,true);
    }


    public virtual void Update()
    {
        //run logic of the state here
        //Debug.Log("I update: " + animBoolName);

        animator.SetFloat("yVelocity" , rb.linearVelocity.y);
    }


    public virtual void Exit()
    {
        // called every time we exti state and change to a new one
        animator.SetBool(animBoolName,false);
    }




}
