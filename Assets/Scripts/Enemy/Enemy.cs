using UnityEngine;

public class Enemy : Entity
{
    public Enemy_IdleState idleState { get; private set; }
    public Enemy_MoveState moveState { get; private set; }

    [Header("Movement details")]
    public float moveSpeed = 1.5f;
    public float idleTime = 1.5f;

    [Header("Ledge detection")]
    [SerializeField] private Transform ledgeCheck;
    [SerializeField] private float ledgeCheckDistance = 0.5f;

    // true si hay suelo delante del enemigo (si es false, está al borde)
    public bool groundAhead { get; private set; }

    protected override void Awake()
    {
        base.Awake();

        idleState = new Enemy_IdleState(this, stateMachine, "isIdle");
        moveState = new Enemy_MoveState(this, stateMachine, "isMoving");
    }

    private void Start()
    {
        stateMachine.Initialize(idleState);
    }

    protected override void HandleCollisionDetection()
    {
        base.HandleCollisionDetection();

        groundAhead = ledgeCheck != null && Physics2D.Raycast(ledgeCheck.position,
            Vector2.down, ledgeCheckDistance, whatIsGround);
    }

    protected override void OnDrawGizmos()
    {
        base.OnDrawGizmos();

        if (ledgeCheck != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawLine(ledgeCheck.position,
                ledgeCheck.position + new Vector3(0, -ledgeCheckDistance));
        }
    }
}