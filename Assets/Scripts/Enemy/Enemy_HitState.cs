using UnityEngine;

public class Enemy_HitState : EnemyState
{
    private float timer;

    public Enemy_HitState(Enemy enemy, StateMachine stateMachine, string animBoolName)
        : base(enemy, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();

        timer = enemy.hitDuration;

        // Se asigna la velocidad directo al Rigidbody y no con SetVelocity:
        // SetVelocity hace flip hacia donde va, y el enemigo se daría vuelta
        // de espaldas al jugador al ser empujado.
        rb.linearVelocity = new Vector2(
            enemy.knockbackDir * enemy.knockbackPower.x,
            enemy.knockbackPower.y);
    }

    public override void Update()
    {
        base.Update();

        timer -= Time.deltaTime;

        if (timer <= 0)
        {
            stateMachine.ChangeState(enemy.idleState);
        }
    }
}