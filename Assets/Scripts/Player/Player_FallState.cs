using UnityEngine;

public class Player_FallState : Player_InAirState
{
    private float coyoteTimer;
    
    public Player_FallState(Player _player, StateMachine _stateMachine, string _animBoolName) 
        : base(_player, _stateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();

        bool leftGround = stateMachine.previousState is Player_GroundedState;
        coyoteTimer = leftGround ? player.coyoteTime : 0f;
    }

    public override void Update()
    {
        base.Update();
        
        if (stateMachine.currentState != this)
        {
            return;
        }

        coyoteTimer -= Time.deltaTime;

        if (coyoteTimer > 0 && player.jumpBuffered)
        {
            stateMachine.ChangeState(player.jumpState);
            return;
        }

        if (player.groundDetected)
        {
            if (player.jumpBuffered)
            {
                stateMachine.ChangeState(player.jumpState);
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
}
