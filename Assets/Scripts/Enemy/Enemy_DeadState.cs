using UnityEngine;

public class Enemy_DeadState : EnemyState
{
    private float timer;

    public Enemy_DeadState(Enemy enemy, StateMachine stateMachine, string animBoolName)
        : base(enemy, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();

        timer = enemy.deathDuration;

        // El cuerpo se queda quieto y ya no puede ser golpeado ni chocar con nada.
        rb.linearVelocity = Vector2.zero;
        rb.bodyType = RigidbodyType2D.Static;

        foreach (Collider2D col in enemy.GetComponentsInChildren<Collider2D>())
            col.enabled = false;
    }

    public override void Update()
    {
        base.Update();

        timer -= Time.deltaTime;

        if (timer <= 0)
            Remove();
    }

    // Lo llama el Animation Event del último frame del clip de muerte.
    public override void AnimationTrigger()
    {
        base.AnimationTrigger();
        Remove();
    }

    private void Remove()
    {
        Object.Destroy(enemy.gameObject, 2f);
    }
}
