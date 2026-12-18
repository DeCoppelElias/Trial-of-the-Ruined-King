using Domain.Models;
using Domain.Ports.Driving;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

// Plays the death: the fall, then once the domain's ramp has stopped game time, the hall
// darkens around the player and the killing attack. Those tiles are taken at the hit and keep their warning until the run is left, since the attack
// itself may end during the ramp.
public class DeathPresenter : InitializableBehaviour
{
    [SerializeField] private float _deathFallDuration = 0.5f;
    [FormerlySerializedAs("_greyDuration")]
    [Tooltip("Real seconds the hall takes to darken once game time has stopped.")]
    [SerializeField] private float _darkenDuration = 0.45f;

    private IGameStateService _gameStateService;
    private ITimeService _timeService;
    private IPlayerService _playerService;
    private IAttackService _attackService;
    private PlayerPresenter _playerPresenter;
    private SceneLightingPresenter _sceneLighting;
    private TileVisualizer _tileVisualizer;
    // The killing attack's tiles, which keep their warning, and those plus the player's
    // tile, which stay lit.
    private HashSet<GridPosition> _warned;
    private HashSet<GridPosition> _lit;

    public void Initialize(IGameState gameState, IGameStateService gameStateService, ITimeService timeService,
        IPlayerService playerService, IAttackService attackService, PlayerPresenter playerPresenter,
        SceneLightingPresenter sceneLighting, TileVisualizer tileVisualizer)
    {
        _tileVisualizer = tileVisualizer;
        _gameStateService = gameStateService;
        _timeService = timeService;
        _playerService = playerService;
        _attackService = attackService;
        _playerPresenter = playerPresenter;
        _sceneLighting = sceneLighting;

        gameState.OnStateChanged += HandleStateChanged;
        MarkInitialized();
    }

    private void HandleStateChanged(GameState from, GameState to)
    {
        if (to == GameState.Death)
        {
            _warned = KillingTiles();
            _lit = new HashSet<GridPosition>(_warned) { _playerService.GetPlayerGridPosition() };
            _tileVisualizer.EnableDangerIndicators(_warned);
            StartCoroutine(PlayDeath());
        }
        else if (from == GameState.GameOver || to == GameState.MainMenu)
        {
            StopAllCoroutines();
            if (_warned != null) _tileVisualizer.DisableDangerIndicators(_warned);
            if (_lit != null) _sceneLighting.RestoreHall();
            _warned = null;
            _lit = null;
        }
    }

    private IEnumerator PlayDeath()
    {
        _playerPresenter.PlayDeathAnimation(_deathFallDuration);

        while (_timeService.Speed > 0f) yield return null;

        float elapsed = 0f;
        while (elapsed < _darkenDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            _sceneLighting.SetHallDarkness(Mathf.Clamp01(elapsed / _darkenDuration), _lit);
            yield return null;
        }
        _sceneLighting.SetHallDarkness(1f, _lit);

        _gameStateService.FinishDeath();
    }

    // The tiles of every attack whose Impact is on the player at the hit. An attack only
    // warning over the player did not kill them.
    private HashSet<GridPosition> KillingTiles()
    {
        GridPosition player = _playerService.GetPlayerGridPosition();
        var tiles = new HashSet<GridPosition>();
        foreach (Attack attack in _attackService.GetActiveAttacks())
        {
            if (attack.IsPositionUnderAttack(player)) tiles.UnionWith(attack.WarnedTiles);
        }
        return tiles;
    }
}
