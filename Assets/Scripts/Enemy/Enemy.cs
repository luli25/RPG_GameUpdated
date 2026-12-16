using UnityEngine;

public class Enemy : Entity, IDamageable
{
    public Enemy_IdleState idleState { get; private set; }
    public Enemy_MoveState moveState { get; private set; }
    public Enemy_HitState hitState { get; private set; }
    //public Enemy_BattleState battleState { get; private set; }
    //public Enemy_AttackState attackState { get; private set; }
    public Enemy_DeadState deadState { get; private set; }

    [Header("Health")]
    [SerializeField] private float maxHealth = 3f;
    private float currentHealth;
    public bool isDead { get; private set; }

    [Header("Movement details")]
    public float moveSpeed = 1.5f;
    public float idleTime = 1.5f;
    public float battleMoveSpeed = 3f;

    [Header("Hit details")]
    public float hitDuration = 0.3f;
    public Vector2 knockbackPower = new Vector2(4f, 3f);
    public int knockbackDir { get; private set; }

    [Header("Death details")]
    public float deathDuration = 1f;

    [Header("Ledge detection")]
    [SerializeField] private Transform ledgeCheck;
    [SerializeField] private float ledgeCheckDistance = 0.5f;
    public bool groundAhead { get; private set; }

    [Header("Player detection")]
    [SerializeField] private Transform playerCheck;
    [SerializeField] private float playerCheckDistance = 6f;
    [SerializeField] private LayerMask whatIsPlayer;
    public bool playerDetected { get; private set; }
    public Transform playerTransform { get; private set; }

    [Header("Attack details")]
    [SerializeField] private Transform attackPoint;
    [SerializeField] private float attackRadius = 0.6f;
    [SerializeField] private float attackDamage = 1f;
    public float attackDistance = 1.2f;
    public float attackCooldown = 1.2f;
    public float battleDuration = 4f;
    private float lastAttackTime = -999f;

    protected override void Awake()
    {
        base.Awake();

        currentHealth = maxHealth;

        idleState = new Enemy_IdleState(this, stateMachine, "isIdle");
        moveState = new Enemy_MoveState(this, stateMachine, "isMoving");
        hitState = new Enemy_HitState(this, stateMachine, "isHit");
        //battleState = new Enemy_BattleState(this, stateMachine, "isMoving");
        //attackState = new Enemy_AttackState(this, stateMachine, "isAttacking");
        deadState = new Enemy_DeadState(this, stateMachine, "isDead");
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
        
        Vector2 origin = playerCheck != null ? playerCheck.position : transform.position;
        RaycastHit2D hit = Physics2D.Raycast(origin, Vector2.right * facingDir,
            playerCheckDistance, whatIsPlayer | whatIsGround);

        playerDetected = hit.collider != null
            && ((1 << hit.collider.gameObject.layer) & whatIsPlayer.value) != 0;

        if (playerDetected)
            playerTransform = hit.transform;
    }

    public void TakeDamage(float damage, Transform damageDealer)
    {
        if (isDead)
            return;

        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            isDead = true;
            stateMachine.ChangeState(deadState);
            return;
        }
        
        playerTransform = damageDealer;

        knockbackDir = transform.position.x >= damageDealer.position.x ? 1 : -1;
        stateMachine.ChangeState(hitState);
    }

    public override void DamageTargets()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(attackPoint.position, attackRadius, whatIsPlayer);

        foreach (Collider2D hit in hits)
        {
            IDamageable target = hit.GetComponentInParent<IDamageable>();

            if (target != null)
                target.TakeDamage(attackDamage, transform);
        }
    }

    public float DistanceToPlayer()
    {
        if (playerTransform == null)
            return float.MaxValue;

        return Mathf.Abs(playerTransform.position.x - transform.position.x);
    }

    public int DirectionToPlayer()
    {
        if (playerTransform == null)
            return facingDir;

        return playerTransform.position.x >= transform.position.x ? 1 : -1;
    }

    public void FaceDirection(int dir)
    {
        if (dir != facingDir)
            Flip();
    }

    public bool CanAttack() => Time.time >= lastAttackTime + attackCooldown;
    public void RegisterAttack() => lastAttackTime = Time.time;

    protected override void OnDrawGizmos()
    {
        base.OnDrawGizmos();

        if (ledgeCheck != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawLine(ledgeCheck.position,
                ledgeCheck.position + new Vector3(0, -ledgeCheckDistance));
        }

        Gizmos.color = Color.magenta;
        Vector3 origin = playerCheck != null ? playerCheck.position : transform.position;
        Gizmos.DrawLine(origin, origin + Vector3.right * facingDir * playerCheckDistance);

        if (attackPoint != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(attackPoint.position, attackRadius);
        }
    }
}