using Domain.Models;
using Domain.Ports.Driving;
using UnityEngine;
using UnityEngine.InputSystem;

// Turns each newly pressed direction into one move. Releasing never moves the player,
// and the domain owns the cooldown and the buffer. See docs/adr/movement.md.
public class PlayerMovement : InitializableBehaviour
{
    // How far the stick must lean to move, and how close to the centre it must come back
    // before it can move again in the same direction. The gap keeps a stick resting near
    // the edge from repeating.
    private const float StickPress = 0.5f;
    private const float StickRelease = 0.25f;

    private IRunFlow _runFlow;
    private GridDirection? _stickDirection;

    public void Initialize(IRunFlow runFlow)
    {
        _runFlow = runFlow;
        MarkInitialized();
    }

    // PlayerInput sends these by message when a key or d-pad button is pressed. It never
    // sends a button's release.
    public void OnMoveUp(InputValue value) => _runFlow.Move(GridDirection.Up);
    public void OnMoveDown(InputValue value) => _runFlow.Move(GridDirection.Down);
    public void OnMoveLeft(InputValue value) => _runFlow.Move(GridDirection.Left);
    public void OnMoveRight(InputValue value) => _runFlow.Move(GridDirection.Right);

    // The stick moves once along its larger axis when it leans past StickPress, so a
    // diagonal push is one move, never two. A flick to another direction moves at once,
    // even when no sample near the centre arrives between the two.
    public void OnMoveStick(InputValue value)
    {
        Vector2 stick = value.Get<Vector2>();
        float lean = stick.magnitude;

        if (lean < StickRelease)
        {
            _stickDirection = null;
            return;
        }
        if (lean < StickPress) return;

        GridDirection direction = Mathf.Abs(stick.x) > Mathf.Abs(stick.y)
            ? (stick.x > 0f ? GridDirection.Right : GridDirection.Left)
            : (stick.y > 0f ? GridDirection.Up : GridDirection.Down);
        if (_stickDirection.HasValue && _stickDirection.Value.Equals(direction)) return;

        _stickDirection = direction;
        _runFlow.Move(direction);
    }
}
