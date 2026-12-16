public class Player_GroundedState : PlayerState
{
    public Player_GroundedState(Player player, StateMachine stateMachine, string animBoolName)
        : base(player, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();

        // Tocar el suelo recarga el dash aéreo.
        player.ResetAirDash();
    }

    public override void Update()
    {
        base.Update();
        
        if (stateMachine.currentState != this)
        {
            return;
        }

        if (!player.groundDetected)
        {
            stateMachine.ChangeState(player.fallState);
            return;
        }

        if (input.Player.Dash.WasPressedThisFrame() && player.CanDash())
        {
            stateMachine.ChangeState(player.dashState);
            return;
        }

        if (input.Player.Jump.WasPressedThisFrame())
        {
            stateMachine.ChangeState(player.jumpState);
            return;
        }
        
        if (input.Player.Attack.WasPressedThisFrame())
        {
            stateMachine.ChangeState(player.attackState);
            return;
        }
    }
}