using Domain.Models;
using Domain.Ports.Driving;
using UnityEngine;
using UnityEngine.Serialization;
using System.Collections;

public class DeathPresenter : InitializableBehaviour
{
    [Header("Slow Motion Settings")]
    [Tooltip("Real seconds for time to slow to a stop. Capped at the zoom-in, so time has stopped before the camera zooms out.")]
    [SerializeField] private float _slowDownDuration = 1.5f;

    [Header("Death Animation Settings")]   
    [SerializeField] private float _deathFallDuration = 0.5f;

    [Header("Camera Effects Settings")]
    [SerializeField] private float _zoomInDuration = 2f;
    [SerializeField] private float _zoomOutDuration = 0.5f;
    [SerializeField] private float _zoomAmount = 10f;
    [SerializeField] private float _rotationAmount = 5f;

    [Header("Death Sequence Settings")]
    [FormerlySerializedAs("_gameOverUIDelay")]
    [SerializeField] private float _deathSequenceDuration = 2.5f;

    private ITimeService _timeService;
    private IGameStateService _gameStateService;
    private CameraEffectsPresenter _cameraEffectsPresenter;
    private PlayerPresenter _playerPresenter;

    public void Initialize(IGameState gameState, IGameStateService gameStateService, CameraEffectsPresenter cameraEffectsPresenter, ITimeService timeService, PlayerPresenter playerPresenter)
    {
        _gameStateService = gameStateService;
        _cameraEffectsPresenter = cameraEffectsPresenter;
        _timeService = timeService;
        _playerPresenter = playerPresenter;

        gameState.OnStateChanged += HandleStateChanged;
        MarkInitialized();
    }

    private void HandleStateChanged(GameState from, GameState to)
    {
        if (to == GameState.Death) PlayDeath();
    }

    private void PlayDeath()
    {
        // The clock drops this hold when the run ends, so it is never released here.
        _timeService.SlowTo(0f, Mathf.Min(_slowDownDuration, _zoomInDuration));
        _cameraEffectsPresenter.ZoomAndRotateCamera(_zoomInDuration, _zoomOutDuration, _zoomAmount, _rotationAmount);
        _playerPresenter.PlayDeathAnimation(_deathFallDuration);

        StartCoroutine(FinishDeathAfterDelay());
    }

    private IEnumerator FinishDeathAfterDelay()
    {
        yield return new WaitForSecondsRealtime(_deathSequenceDuration);
        _gameStateService.FinishDeath();
    }
}