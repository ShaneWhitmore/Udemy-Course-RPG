using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class Player : MonoBehaviour
{

    public Animator animator { get; private set; }

    public Rigidbody2D rb { get; private set; }

    private StateMachine stateMachine;

    public PlayerInputSet playerInputSet { get; private set; }

    public Player_IdleState idleState { get; private set; }
    public Player_MoveState moveState { get; private set; }
    public Player_JumpState jumpState { get; private set; }
    public Player_FallState fallState { get; private set; }
    public Player_WallSlideState wallSlideState { get; private set; }

    public Player_WallJumpState wallJumpState { get; private set; }

    public Player_DashState dashState { get; private set; }

    public Player_AttackState attackState { get; private set; }

    public Player_JumpAttackState jumpAttackState { get; private set; }

    public Vector2 moveInput { get; private set; }

    private bool facingRight = true;


    [Header("Movement Details")]
    public float moveSpeed;
    public float jumpForce = 5f;

    public float inAirMoveMultiplier = 0.7f;
    public float wallSlideSlowMultiplier = 0.7f;

    public float dashDuration = 0.4f;


    public float dashSpeed = 6f;

    public int facingDirection { get; private set; } = 1;

    public Vector2 wallJumpDirection;

    [Header("Attack Velocity")]
    public Vector2[] attackVelocity;
    public Vector2 jumpAttackVelocity;
    public float attackVelocityDuration = 0.1f;

    public float comboResetTime = 1f;

    private Coroutine queuedAttackCo;


    [Header("Colission Detection")]
    [SerializeField] private float groundCheckDistance;
    [SerializeField] private float wallCheckDistance;
    [SerializeField] private LayerMask whatIsGround;
    [SerializeField] private Transform primaryWallCheck;
    [SerializeField] private Transform secondaryWallCheck;

    public bool isGrounded { get; private set; }
    public bool wallDetected { get; private set; }




    private void Awake()
    {
        animator = GetComponentInChildren<Animator>();
        rb = GetComponent<Rigidbody2D>();

        stateMachine = new StateMachine();

        playerInputSet = new PlayerInputSet();

        idleState = new Player_IdleState(this, stateMachine, "idle");
        moveState = new Player_MoveState(this, stateMachine, "move");
        jumpState = new Player_JumpState(this, stateMachine, "jumpFall");
        fallState = new Player_FallState(this, stateMachine, "jumpFall");
        wallSlideState = new Player_WallSlideState(this, stateMachine, "wallSlide");
        wallJumpState = new Player_WallJumpState(this, stateMachine, "jumpFall");
        dashState = new Player_DashState(this, stateMachine, "dash");
        attackState = new Player_AttackState(this, stateMachine, "attack");
        jumpAttackState = new Player_JumpAttackState(this, stateMachine, "jumpAttack");

    }

    private void OnEnable()
    {
        playerInputSet.Enable();

        playerInputSet.Player.Movement.performed += ctx => moveInput = ctx.ReadValue<Vector2>();
        playerInputSet.Player.Movement.canceled += ctx => moveInput = Vector2.zero;

    }
    private void OnDisable()
    {
        playerInputSet.Disable();
    }

    private void Start()
    {
        stateMachine.Initialize(idleState);
    }

    private void Update()
    {
        HandleCollisionDetection();
        stateMachine.UpdateActiveState();
    }

    public void CallAnimationTrigger()
    {
        stateMachine.currentState.CallAnimationTrigger();
    }

    public void SetVelocity(float xVel, float yVel)
    {
        rb.linearVelocity = new Vector2(xVel, yVel);
        HandleFlip(xVel);
    }

    private void HandleFlip(float xVel)
    {
        if (xVel > 0 && !facingRight)
        {
            Flip();
        }
        else if (xVel < 0 && facingRight)
        {
            Flip();
        }
    }

    public void Flip()
    {
        transform.Rotate(0, 180, 0);
        facingRight = !facingRight;
        facingDirection = facingDirection * -1;
    }



    private void HandleCollisionDetection()
    {
        isGrounded = Physics2D.Raycast(transform.position, Vector2.down, groundCheckDistance, whatIsGround);
        wallDetected = Physics2D.Raycast(primaryWallCheck.position, Vector2.right * facingDirection, wallCheckDistance, whatIsGround) 
                        && Physics2D.Raycast(secondaryWallCheck.position, Vector2.right * facingDirection, wallCheckDistance, whatIsGround);
        

        Debug.Log("isGrounded");
    }

    public void EnterAttackStateWithDelay()
    {
        if (queuedAttackCo != null)
            StopCoroutine(queuedAttackCo);

        queuedAttackCo = StartCoroutine(EnterAttackStateWithDelayCo());
    }

    private IEnumerator EnterAttackStateWithDelayCo()
    {
        yield return new WaitForEndOfFrame();
        stateMachine.ChangeState(attackState);
    }



    void OnDrawGizmos()
    {
        Gizmos.DrawLine(transform.position, transform.position + new Vector3(0, -groundCheckDistance, 0));
        Gizmos.DrawLine(primaryWallCheck.position, primaryWallCheck.position + new Vector3(wallCheckDistance * facingDirection, 0, 0));
        Gizmos.DrawLine(secondaryWallCheck.position, secondaryWallCheck.position + new Vector3(wallCheckDistance * facingDirection, 0, 0));

    }
}
