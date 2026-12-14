using UnityEngine;

public class Player_DashState : PlayerState
{
    private float originalGravityScale;
    private float timer;
    private int dashDirection;
    
    public Player_DashState(Player _player, StateMachine _stateMachine, string _animBoolName) 
        : base(_player, _stateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();

        if (stateMachine.previousState is Player_InAirState)
        {
            player.ConsumeAirDash();

            dashDirection = player.moveInput.x != 0
                ? (int)Mathf.Sign(player.moveInput.x)
                : player.facingDir;

            timer = player.dashDuration;

            originalGravityScale = rb.gravityScale;
            rb.gravityScale = 0f;
        }
    }

    public override void Update()
    {
        base.Update();
        
        if (stateMachine.currentState != this)
        {
            return;
        }

        player.SetVelocity(dashDirection * player.dashSpeed, 0);

        timer -= Time.deltaTime;

        if (timer <= 0f)
        {
            if (player.groundDetected)
            {
                if (player.moveInput.x != 0)
                {
                    stateMachine.ChangeState(player.moveState);
                }
                else
                {
                    stateMachine.ChangeState(player.idleState);
                }
            }
            else
            {
                stateMachine.ChangeState(player.fallState);
            }
        }
    }

    public override void Exit()
    {
        base.Exit();
        
        rb.gravityScale = originalGravityScale;
        player.SetVelocity(0, 0);
        player.StartDashCooldown();
    }
}
