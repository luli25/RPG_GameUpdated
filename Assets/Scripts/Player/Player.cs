using UnityEngine;
using UnityEngine.InputSystem;

public class Player : Entity
{
    public Player_IdleState idleState { get; private set; }
    public Player_MoveState moveState { get; private set; }
    public Player_JumpState jumpState { get; private set; }
    public Player_FallState fallState { get; private set; }
    public Player_DashState dashState { get; private set; }

    public Vector2 moveInput { get; private set; }
    public PlayerInputSet playerInput { get; private set; }

    [Header("Movement details")]
    public float moveSpeed;
    public float jumpForce = 5f;
    public float coyoteTime = 0.12f;
    public float jumpBufferTime = 0.15f;
    private float jumpBufferCounter;
    
    public bool jumpBuffered => jumpBufferCounter > 0f;

    public void ConsumeJumpBuffer() => jumpBufferCounter = 0;

    [Range(0, 1)]
    public float inAirMoveSpeed = 0.7f;
    
    [Header("Dash details")]
    public float dashSpeed = 14f;
    public float dashDuration = 0.18f;
    public float dashCooldown = 0.35f;

    private float lastDashEndTime = -999f;

    public bool airDashAvailable { get; private set; } = true;

    public bool CanDash() => Time.time >= lastDashEndTime + dashCooldown;
    public void StartDashCooldown() => lastDashEndTime = Time.time;
    public void ConsumeAirDash() => airDashAvailable = false;
    public void ResetAirDash() => airDashAvailable = true;

    protected override void Awake()
    {
        base.Awake();

        playerInput = new PlayerInputSet();

        idleState = new Player_IdleState(this, stateMachine, "isIdle");
        moveState = new Player_MoveState(this, stateMachine, "isRunning");
        jumpState = new Player_JumpState(this, stateMachine, "jumpFall");
        fallState = new Player_FallState(this, stateMachine, "jumpFall");
        dashState = new Player_DashState(this, stateMachine, "isDashing");
    }

    protected override void Update()
    {
        HandleJumpBuffer();
        base.Update();
    }

    private void OnEnable()
    {
        playerInput.Enable();

        playerInput.Player.Movement.performed += OnMovementPerformed;
        playerInput.Player.Movement.canceled += OnMovementCanceled;
    }

    private void OnDisable()
    {
        playerInput.Player.Movement.performed -= OnMovementPerformed;
        playerInput.Player.Movement.canceled -= OnMovementCanceled;
        
        playerInput.Disable();
    }

    private void Start()
    {
        stateMachine.Initialize(idleState);
    }
    
    private void OnMovementPerformed(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    private void OnMovementCanceled(InputAction.CallbackContext context)
    {
        moveInput = Vector2.zero;
    }

    private void HandleJumpBuffer()
    {
        jumpBufferCounter -= Time.deltaTime;
        
        if (playerInput.Player.Jump.WasPressedThisFrame())
        {
            jumpBufferCounter = jumpBufferTime;
        }
    }
}