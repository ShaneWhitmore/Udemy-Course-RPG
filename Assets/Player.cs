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

    public Vector2 moveInput { get; private set; }

    private bool facingRight = true;


    [Header("Movement Details")]
    public float moveSpeed;
    public float jumpForce = 5f;

    public float inAirMoveMultiplier = 0.7f;


    [Header("Colission Detection")]
    [SerializeField] private float groundCheckDistance;
    [SerializeField] private LayerMask whatIsGround;
    public bool isGrounded {get ; private set;}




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

    private void Flip()
    {
        transform.Rotate(0, 180, 0);
        facingRight = !facingRight;
    }



    private void HandleCollisionDetection()
    {
        isGrounded = Physics2D.Raycast(transform.position, Vector2.down , groundCheckDistance , whatIsGround);        
        Debug.Log("isGrounded");
    }



    void OnDrawGizmos()
    {
        Gizmos.DrawLine(transform.position , transform.position + new Vector3( 0, -groundCheckDistance , 0));
    }
}
