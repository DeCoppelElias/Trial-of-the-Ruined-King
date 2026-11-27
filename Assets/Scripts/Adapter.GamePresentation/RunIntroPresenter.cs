using Domain.Models;
using Domain.Ports.Driving;
using System.Collections;
using UnityEngine;

public class RunIntroPresenter : InitializableBehaviour
{
    private IPlayerService _playerService;
    private IRunFlow _runFlow;
    private ArenaPresenter _arenaPresenter;
    private TileVisualizer _tileVisualizer;
    private PlayerPresenter _playerPresenter;

    public void Initialize(IGameStateService gameStateService, IPlayerService playerService, IRunFlow runFlow,
        ArenaPresenter arenaPresenter, TileVisualizer tileVisualizer, PlayerPresenter playerPresenter)
    {
        _playerService = playerService;
        _runFlow = runFlow;
        _arenaPresenter = arenaPresenter;
        _tileVisualizer = tileVisualizer;
        _playerPresenter = playerPresenter;

        gameStateService.OnStateChanged += HandleStateChanged;
        MarkInitialized();
    }

    private void HandleStateChanged(GameState previous, GameState next)
    {
        StopAllCoroutines();
        if (next == GameState.Gameplay) StartCoroutine(PlayIntro());
    }

    private IEnumerator PlayIntro()
    {
        yield return _arenaPresenter.BuildArena();
        _tileVisualizer.IndexTiles();
        _playerPresenter.SpawnPlayer(_playerService.GetPlayerGridPosition());
        _runFlow.AllowMovement();
    }
}
