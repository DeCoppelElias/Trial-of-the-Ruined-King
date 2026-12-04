using Domain.Models;
using Domain.Ports.Driving;
using UnityEngine.InputSystem;

// Turns each newly pressed direction into one move. Releasing a key never moves the player,
// and the domain owns the cooldown and the buffer. See docs/adr/movement.md.
public class PlayerMovement : InitializableBehaviour
{
    private IRunFlow _runFlow;

    public void Initialize(IRunFlow runFlow)
    {
        _runFlow = runFlow;
        MarkInitialized();
    }

    // PlayerInput sends these by message when each button action is pressed or released.
    public void OnMoveUp(InputValue value) => Press(value, GridDirection.Up);
    public void OnMoveDown(InputValue value) => Press(value, GridDirection.Down);
    public void OnMoveLeft(InputValue value) => Press(value, GridDirection.Left);
    public void OnMoveRight(InputValue value) => Press(value, GridDirection.Right);

    private void Press(InputValue value, GridDirection direction)
    {
        if (value.isPressed) _runFlow.Move(direction);
    }
}
