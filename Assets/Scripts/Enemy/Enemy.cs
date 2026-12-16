using UnityEngine;

public class Enemy : Entity, IDamageable
{
    public Enemy_IdleState idleState { get; private set; }
    public Enemy_MoveState moveState { get; private set; }
    public Enemy_HitState hitState { get; private set; }

    [Header("Movement details")]
    public float moveSpeed = 1.5f;
    public float idleTime = 1.5f;

    [Header("Ledge detection")]
    [SerializeField] private Transform ledgeCheck;
    [SerializeField] private float ledgeCheckDistance = 0.5f;
    
    [Header("Health")]
    [SerializeField] private float maxHealth = 3f;
    private float currentHealth;
    
    [Header("Hit details")]
    public float hitDuration = 0.3f;
    public Vector2 knockbackPower = new Vector2(4f, 3f);
    public int knockbackDir { get; private set; }
    
    public bool groundAhead { get; private set; }

    protected override void Awake()
    {
        base.Awake();
        currentHealth = maxHealth;

        idleState = new Enemy_IdleState(this, stateMachine, "isIdle");
        moveState = new Enemy_MoveState(this, stateMachine, "isMoving");
        hitState = new Enemy_HitState(this, stateMachine, "isHit");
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
    
    public void TakeDamage(float damage, Transform damageDealer)
    {
        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            Die();
            return;
        }
        
        knockbackDir = transform.position.x >= damageDealer.position.x ? 1 : -1;
        stateMachine.ChangeState(hitState);
    }

    private void Die()
    {
        Destroy(gameObject); // add death animation later
    }
}