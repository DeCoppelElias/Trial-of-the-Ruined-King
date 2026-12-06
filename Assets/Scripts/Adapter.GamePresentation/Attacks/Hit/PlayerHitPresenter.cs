using Domain.Ports.Driving;
using UnityEngine;

public class PlayerHitPresenter : InitializableBehaviour
{
    private IPlayerService _playerService;

    [Header("Hit Audio Settings")]
    [SerializeField] private AudioPlayer _audioPlayer;
    [SerializeField] private AudioEvent _hitAudio;

    [Header("Hit Camera Shake Settings")]
    [SerializeField] private CameraEffectsPresenter _cameraShaker;
    [SerializeField] private float _cameraShakeDuration;
    [SerializeField] private float _cameraShakeMagnitude;

    public void Initialize(IPlayerService playerService)
    {
        _playerService = playerService;

        _playerService.OnPlayerAttackHit += HandlePlayerAttackHit;
        MarkInitialized();
    }

    private void HandlePlayerAttackHit()
    {
        _audioPlayer.Play(_hitAudio);
        _cameraShaker.ShakeCamera(_cameraShakeDuration, _cameraShakeMagnitude);
    }
}
