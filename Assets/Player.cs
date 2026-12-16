using Unity.VisualScripting;
using UnityEngine;

public class Player : MonoBehaviour
{

    public Animator animator { get; private set; }

    public Rigidbody2D rb {get; private set;}

    private StateMachine stateMachine;

    private PlayerInputSet playerInputSet;

    public Player_IdleState idleState { get; private set; }
    public Player_MoveState moveState { get; private set; }

    public Vector2 moveInput { get; private set; }

    private bool facingRight = true;


    [UnitHeaderInspectable("Movement Details")]
    public float moveSpeed = 2f;

    private void Awake()
    {
        animator = GetComponentInChildren<Animator>();
        rb = GetComponent<Rigidbody2D>();

        stateMachine = new StateMachine();

        playerInputSet = new PlayerInputSet();

        idleState = new Player_IdleState(this, stateMachine, "idle");
        moveState = new Player_MoveState(this, stateMachine, "move");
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
        stateMachine.UpdateActiveState();
    }

    public void SetVelocity(float xVel , float yVel)
    {
        rb.linearVelocity = new Vector2(xVel, yVel);
        HandleFlip(xVel);
    }

    private void HandleFlip(float xVel)
    {
        if(xVel > 0 && !facingRight)
        {
            Flip();
        }
        else if( xVel < 0 && facingRight)
        {
            Flip();
        }
    }

    private void Flip()
    {
        transform.Rotate(0,180,0);
        facingRight = !facingRight;
    }
}
