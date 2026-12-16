using UnityEngine;

public class Player_AttackState : PlayerState
{
    private const float maxDuration = 1f;
    private float timer;

    public Player_AttackState(Player player, StateMachine stateMachine, string animBoolName)
        : base(player, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();

        timer = maxDuration;
        player.SetVelocity(0, rb.linearVelocity.y);
    }

    public override void Update()
    {
        base.Update();

        timer -= Time.deltaTime;

        if (timer <= 0)
        { 
            FinishAttack();
        }
    }

    public override void AnimationTrigger()
    {
        base.AnimationTrigger();
        FinishAttack();
    }

    private void FinishAttack()
    {
        if (!player.groundDetected)
        {
            stateMachine.ChangeState(player.fallState);
        }
        else if (player.moveInput.x != 0)
        {
            stateMachine.ChangeState(player.moveState);
        }
        else
        {
            stateMachine.ChangeState(player.idleState);
        }
            
    }
}