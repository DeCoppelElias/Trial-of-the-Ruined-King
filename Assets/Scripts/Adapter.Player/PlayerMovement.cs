using Domain.Models;
using Domain.Ports.Driving;
using UnityEngine;
using UnityEngine.InputSystem;

// Turns each newly pressed direction into one move. Releasing never moves the player,
// and the domain owns the cooldown and the buffer. See docs/adr/movement.md.
// On the game over screen a direction retries and Back leaves.
public class PlayerMovement : InitializableBehaviour
{
    // How far the stick must lean to move, and how close to the centre it must come back
    // before it can move again in the same direction. The gap keeps a stick resting near
    // the edge from repeating.
    private const float StickPress = 0.5f;
    private const float StickRelease = 0.25f;

    [Tooltip("Real seconds after the game over screen appears before a direction retries, so presses made while dodging never skip it.")]
    [SerializeField] private float _retryDelay = 0.4f;
    private float _gameOverSince;

    private IRunFlow _runFlow;
    private IGameState _gameState;
    private IGameStateService _gameStateService;
    private GridDirection? _stickDirection;

    public void Initialize(IRunFlow runFlow, IGameState gameState, IGameStateService gameStateService)
    {
        _runFlow = runFlow;
        _gameState = gameState;
        _gameStateService = gameStateService;
        _gameState.OnStateChanged += (from, to) =>
        {
            if (to == GameState.GameOver) _gameOverSince = Time.unscaledTime;
        };
        MarkInitialized();
    }

    // PlayerInput sends these by message when a key or d-pad button is pressed. It never
    // sends a button's release, so a key held since the death never retries.
    public void OnMoveUp(InputValue value) => Press(GridDirection.Up);
    public void OnMoveDown(InputValue value) => Press(GridDirection.Down);
    public void OnMoveLeft(InputValue value) => Press(GridDirection.Left);
    public void OnMoveRight(InputValue value) => Press(GridDirection.Right);

    // Back leaves the game over screen for the menu. A direction never does.
    public void OnBack(InputValue value)
    {
        if (_gameState.CurrentState == GameState.GameOver) _gameStateService.EndRun();
    }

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
        Press(direction);
    }

    // On the game over screen a direction retries once the screen has had time to
    // show. Everywhere else it is a move, which the run drops outside Playing.
    private void Press(GridDirection direction)
    {
        if (_gameState.CurrentState != GameState.GameOver) _runFlow.Move(direction);
        else if (Time.unscaledTime - _gameOverSince >= _retryDelay) _gameStateService.RetryRun();
    }
}
