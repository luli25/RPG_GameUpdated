public class Enemy_MoveState : EnemyState
{
    public Enemy_MoveState(Enemy enemy, StateMachine stateMachine, string animBoolName)
        : base(enemy, stateMachine, animBoolName)
    {
    }

    public override void Update()
    {
        base.Update();

        enemy.SetVelocity(enemy.facingDir * enemy.moveSpeed, rb.linearVelocity.y);

        if (enemy.wallDetected || !enemy.groundAhead)
        {
            enemy.Flip();
            stateMachine.ChangeState(enemy.idleState);
        }
    }
}