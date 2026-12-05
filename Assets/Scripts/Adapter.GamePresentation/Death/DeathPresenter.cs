using Domain.Models;
using Domain.Ports.Driving;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Plays The Verdict: the fall, then once the domain's ramp has stopped game time,
// the arena drains to grey around the player and the killing attack.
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

    public void Initialize(IGameState gameState, IGameStateService gameStateService, ITimeService timeService,
        IPlayerService playerService, IAttackService attackService, PlayerPresenter playerPresenter,
        ArenaPresenter arenaPresenter)
    {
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
        if (to == GameState.Death) StartCoroutine(PlayDeath());
        else if (from == GameState.GameOver || to == GameState.MainMenu) StopAllCoroutines();
    }

    private IEnumerator PlayDeath()
    {
        _playerPresenter.PlayDeathAnimation(_deathFallDuration);

        while (_timeService.Speed > 0f) yield return null;

        HashSet<GridPosition> keep = KeptTiles();
        float elapsed = 0f;
        while (elapsed < _greyDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            _arenaPresenter.SetGrey(Mathf.Clamp01(elapsed / _greyDuration), keep);
            yield return null;
        }
        _arenaPresenter.SetGrey(1f, keep);

        _gameStateService.FinishDeath();
    }

    // The player's tile and the tiles of every attack that covers it keep their colour.
    private HashSet<GridPosition> KeptTiles()
    {
        GridPosition player = _playerService.GetPlayerGridPosition();
        var keep = new HashSet<GridPosition> { player };
        foreach (Attack attack in _attackService.GetActiveAttacks())
        {
            List<GridPosition> tiles = attack.WarnedTiles.ToList();
            if (tiles.Contains(player)) keep.UnionWith(tiles);
        }
        return keep;
    }
}
