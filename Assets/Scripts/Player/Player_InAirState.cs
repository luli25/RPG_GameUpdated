public class Player_InAirState : PlayerState
{
    public Player_InAirState(Player player, StateMachine stateMachine, string animBoolName)
        : base(player, stateMachine, animBoolName)
    {
    }

    public override void Update()
    {
        base.Update();
        
        if (stateMachine.currentState != this)
        {
            return;
        }

        if (input.Player.Dash.WasPressedThisFrame() && player.CanDash() && player.airDashAvailable)
        {
            stateMachine.ChangeState(player.dashState);
            return;
        }

        if (player.moveInput.x != 0)
        {
            player.SetVelocity(player.moveInput.x * (player.moveSpeed * player.inAirMoveSpeed), rb.linearVelocity.y);
        }
    }
}