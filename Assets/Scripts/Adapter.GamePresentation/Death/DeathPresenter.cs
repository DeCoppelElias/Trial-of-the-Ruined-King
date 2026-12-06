using Domain.Models;
using Domain.Ports.Driving;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Plays The Verdict: the fall, then once the domain's ramp has stopped game time,
// the arena darkens around the player and the killing attack. The verdict's tiles are
// taken at the hit and keep their warning until the run is left, since the attack
// itself may end during the ramp.
// See docs/ideas/game-over-flow.md.
public class DeathPresenter : InitializableBehaviour
{
    [SerializeField] private float _deathFallDuration = 0.5f;
    [Tooltip("Real seconds the arena takes to drain to grey once game time has stopped.")]
    [SerializeField] private float _greyDuration = 0.45f;

    private IGameStateService _gameStateService;
    private ITimeService _timeService;
    private IPlayerService _playerService;
    private IAttackService _attackService;
    private PlayerPresenter _playerPresenter;
    private ArenaPresenter _arenaPresenter;
    private TileVisualizer _tileVisualizer;
    // The killing attack's tiles, which keep their warning, and those plus the player's
    // tile, which stay lit.
    private HashSet<GridPosition> _warned;
    private HashSet<GridPosition> _lit;

    public void Initialize(IGameState gameState, IGameStateService gameStateService, ITimeService timeService,
        IPlayerService playerService, IAttackService attackService, PlayerPresenter playerPresenter,
        ArenaPresenter arenaPresenter, TileVisualizer tileVisualizer)
    {
        _tileVisualizer = tileVisualizer;
        _gameStateService = gameStateService;
        _timeService = timeService;
        _playerService = playerService;
        _attackService = attackService;
        _playerPresenter = playerPresenter;
        _arenaPresenter = arenaPresenter;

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
            _warned = null;
            _lit = null;
        }
    }

    private IEnumerator PlayDeath()
    {
        _playerPresenter.PlayDeathAnimation(_deathFallDuration);

        while (_timeService.Speed > 0f) yield return null;

        float elapsed = 0f;
        while (elapsed < _greyDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            _arenaPresenter.SetGrey(Mathf.Clamp01(elapsed / _greyDuration), _lit);
            yield return null;
        }
        _arenaPresenter.SetGrey(1f, _lit);

        _gameStateService.FinishDeath();
    }

    // The tiles of every attack whose warning covers the player at the hit.
    private HashSet<GridPosition> KillingTiles()
    {
        GridPosition player = _playerService.GetPlayerGridPosition();
        var tiles = new HashSet<GridPosition>();
        foreach (Attack attack in _attackService.GetActiveAttacks())
        {
            List<GridPosition> warned = attack.WarnedTiles.ToList();
            if (warned.Contains(player)) tiles.UnionWith(warned);
        }
        return tiles;
    }
}
