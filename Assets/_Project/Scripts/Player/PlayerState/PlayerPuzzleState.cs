using UnityEngine;

public class PlayerPuzzleState : PlayerState
{
    public PlayerPuzzleState(Player player, StateMachine stateMachine) : base(player, stateMachine)
    {
    }

    public override void Enter()
    {
        base.Enter();
        player.movement.Stop();
        player.movement.SetMoveInput(Vector2.zero);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public override void Update()
    {
        base.Update();
    }

    public override void Exit()
    {
        base.Exit();
    }
}
