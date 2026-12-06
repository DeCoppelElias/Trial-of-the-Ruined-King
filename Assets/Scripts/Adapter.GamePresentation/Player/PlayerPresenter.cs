using Domain.Models;
using Domain.Ports.Driving;
using System.Collections;
using UnityEngine;

public class PlayerPresenter : InitializableBehaviour
{
    private GameObject _playerInstance;
    private Player _player;
    private ArenaSpace _arenaSpace;

    [SerializeField] private GameObject _playerPrefab;

    private ITimeService _timeService;
    private IPlayerService _playerService;

    private Coroutine _aliveRoutine;
    private Coroutine _fallRoutine;
    private Vector3 _originalScale;

    [Header("Player Movement Settings")]
    [SerializeField, Min(0.01f)] private float _dodgeDuration = 0.15f;
    [SerializeField] private float _overshootAmount = 0.1f;
    [SerializeField] private float _visualYOffset = 0.6f;
    [SerializeField] private float _bumpDistance = 0.15f;
    [SerializeField, Min(0.01f)] private float _bumpDuration = 0.09f;

    [Header("Player Spawn Settings")]
    [SerializeField] private float _fadeInDuration = 0.5f;

    public void Initialize(Player player, ArenaSpace arenaSpace, ITimeService timeService, IPlayerService playerService)
    {
        _player = player;
        _arenaSpace = arenaSpace;
        _timeService = timeService;
        _playerService = playerService;

        _playerService.OnPlayerMove += OnPlayerMove;
        _playerService.OnPlayerMoveBlocked += OnPlayerMoveBlocked;
        MarkInitialized();
    }

    // Sinks the body with the tile under it, then destroys it. The arena calls this as
    // its crumble starts, so both use one timing.
    public void SinkPlayer(ArenaPresenter arena)
    {
        if (_playerInstance == null) return;

        if (_aliveRoutine != null) StopCoroutine(_aliveRoutine);
        _aliveRoutine = null;
        if (_fallRoutine != null) StopCoroutine(_fallRoutine);
        _fallRoutine = null;

        GameObject body = _playerInstance;
        _playerInstance = null;
        // On a retry the domain has already put the player back on the start tile,
        // so the body's own place says which tile it falls with.
        GridPosition tile = _arenaSpace.WorldToGrid(body.transform.position);
        arena.StartCoroutine(arena.SinkAndDestroy(body, arena.FallDelayOf(tile)));
    }

    public void SpawnPlayer(GridPosition position)
    {
        // Normally the crumble has sunk the last body already. This makes sure no path leaves two.
        DestroyPlayer();

        Vector3 playerStartPosition = _arenaSpace.GridToWorld(position) + new Vector3(0, _visualYOffset, 0);

        _playerInstance = Instantiate(_playerPrefab);
        _playerInstance.transform.position = playerStartPosition;

        _originalScale = _playerInstance.transform.localScale;

        SetPlayerAlpha(0f);
        StartCoroutine(FadeInPlayer(_fadeInDuration));
    }

    private void DestroyPlayer()
    {
        if (_fallRoutine != null) StopCoroutine(_fallRoutine);
        _fallRoutine = null;

        if (_aliveRoutine != null)
            StopCoroutine(_aliveRoutine);
        _aliveRoutine = null;

        if (_playerInstance != null)
        {
            Destroy(_playerInstance);
            _playerInstance = null;
        }
    }

    // Slides from wherever the body is, so a move during a slide never jumps.
    // See docs/adr/movement.md.
    private void OnPlayerMove(GridPosition oldPosition, GridPosition newPosition)
    {
        if (_playerInstance is null) return;

        Vector3 from = _playerInstance.transform.position;
        Vector3 to = _arenaSpace.GridToWorld(newPosition) + new Vector3(0, _visualYOffset, 0);
        Vector3 moveDir = (_arenaSpace.GridToWorld(newPosition) - _arenaSpace.GridToWorld(oldPosition)).normalized;

        if (_aliveRoutine != null)
            StopCoroutine(_aliveRoutine);

        _aliveRoutine = StartCoroutine(AnimateMoveWithOvershoot(from, to, moveDir));
    }

    // A press into a wall nudges the body toward it and back. A running slide wins.
    private void OnPlayerMoveBlocked(GridDirection direction)
    {
        if (_playerInstance is null || _aliveRoutine != null) return;

        Vector3 toward = (_arenaSpace.GridToWorld(direction.ApplyTo(_player.GridPosition))
            - _arenaSpace.GridToWorld(_player.GridPosition)).normalized;
        _aliveRoutine = StartCoroutine(AnimateBump(_playerInstance.transform.position, toward));
    }

    private IEnumerator AnimateBump(Vector3 rest, Vector3 toward)
    {
        float elapsed = 0f;
        while (elapsed < _bumpDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / _bumpDuration);
            _playerInstance.transform.position = rest + toward * (_bumpDistance * Mathf.Sin(t * Mathf.PI));
            yield return null;
        }

        _playerInstance.transform.position = rest;
        _aliveRoutine = null;
    }

    public void PlayDeathAnimation(float deathFallDuration)
    {
        if (_playerInstance == null) return;

        if (_aliveRoutine != null)
            StopCoroutine(_aliveRoutine);
        _aliveRoutine = null;
        if (_fallRoutine != null) StopCoroutine(_fallRoutine);

        _fallRoutine = StartCoroutine(AnimateDeathFall(_playerInstance.transform, deathFallDuration));
    }

    private IEnumerator AnimateMoveWithOvershoot(Vector3 startPosition, Vector3 targetPosition, Vector3 direction)
    {
        Vector3 overshootPosition = targetPosition + direction * _overshootAmount;

        float elapsed = 0f;
        float dodgePhase = _dodgeDuration * 0.65f;
        while (elapsed < dodgePhase)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / dodgePhase);
            t = 1f - (1f - t) * (1f - t);

            Vector3 currentPosition = Vector3.Lerp(startPosition, overshootPosition, t);
            _playerInstance.transform.position = currentPosition;

            AnimateAliveVisual(direction, t);

            yield return null;
        }

        elapsed = 0f;
        float snapBackPhase = _dodgeDuration * 0.35f;
        while (elapsed < snapBackPhase)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / snapBackPhase);
            t = t * t;

            Vector3 currentPosition = Vector3.Lerp(overshootPosition, targetPosition, t);
            _playerInstance.transform.position = currentPosition;

            AnimateAliveVisual(direction, t);

            yield return null;
        }

        _playerInstance.transform.position = targetPosition;
        _playerInstance.transform.localScale = _originalScale;
        _aliveRoutine = null;
    }

    private void AnimateAliveVisual(Vector3 moveDirection, float t)
    {
        Quaternion startRot = _playerInstance.transform.rotation;
        Quaternion targetRot = moveDirection != Vector3.zero ? Quaternion.LookRotation(moveDirection) : startRot;
        _playerInstance.transform.rotation = Quaternion.Slerp(startRot, targetRot, t);

        float stretchAmount = 0.15f;
        float pulse = Mathf.Sin(t * Mathf.PI);

        Vector3 stretchScale = new Vector3(
            1f + moveDirection.x * stretchAmount * pulse,
            1f - stretchAmount * pulse,
            1f + moveDirection.z * stretchAmount * pulse
        );

        _playerInstance.transform.localScale = new Vector3(
            stretchScale.x * _originalScale.x,
            stretchScale.y * _originalScale.y,
            stretchScale.z * _originalScale.z
        );
    }

    // Turns only the body it started on, so it can never tip the next run's player.
    private IEnumerator AnimateDeathFall(Transform body, float deathFallDuration)
    {
        Quaternion startRotation = body.rotation;
        Quaternion targetRotation = startRotation * Quaternion.Euler(-90f, 0f, 0f);
        float elapsed = 0f;

        // Real time: the fall plays at full speed while game time ramps to a stop.
        while (elapsed < deathFallDuration && body != null)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / deathFallDuration);
            body.rotation = Quaternion.Slerp(startRotation, targetRotation, 1f - Mathf.Pow(1f - t, 3f));
            yield return null;
        }

        if (body != null) body.rotation = targetRotation;
        _fallRoutine = null;
    }

    private IEnumerator FadeInPlayer(float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Clamp01(elapsed / duration);
            SetPlayerAlpha(alpha);
            yield return null;
        }
        SetPlayerAlpha(1f);
    }

    private void SetPlayerAlpha(float alpha)
    {
        if (_playerInstance == null) return;

        var renderers = _playerInstance.GetComponentsInChildren<Renderer>();
        foreach (var renderer in renderers)
        {
            foreach (var mat in renderer.materials)
            {
                if (mat.HasProperty("_Color"))
                {
                    Color color = mat.color;
                    color.a = alpha;
                    mat.color = color;
                    if (mat.HasProperty("_Mode"))
                        mat.SetFloat("_Mode", 2f); // 2 = Transparent in Unity Standard Shader
                    mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
                    mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                    mat.SetInt("_ZWrite", 0);
                    mat.DisableKeyword("_ALPHATEST_ON");
                    mat.EnableKeyword("_ALPHABLEND_ON");
                    mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
                    mat.renderQueue = 3000;
                }
            }
        }
    }
}