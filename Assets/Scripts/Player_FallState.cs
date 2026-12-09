using UnityEngine;

public class Player_FallState : Player_InAirState
{
    public Player_FallState(Player _player, StateMachine _stateMachine, string _animBoolName) 
        : base(_player, _stateMachine, _animBoolName)
    {
    }

    public override void Update()
    {
        base.Update();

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
    }
}
