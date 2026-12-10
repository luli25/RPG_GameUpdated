using UnityEngine;

public class Enemy_IdleState : EnemyState
{
    private float timer;

    public Enemy_IdleState(Enemy enemy, StateMachine stateMachine, string animBoolName)
        : base(enemy, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();

        enemy.SetVelocity(0, rb.linearVelocity.y);
        timer = enemy.idleTime;
    }

    public override void Update()
    {
        base.Update();

        timer -= Time.deltaTime;

        if (timer <= 0)
        {
            stateMachine.ChangeState(enemy.moveState);
        }
    }
}