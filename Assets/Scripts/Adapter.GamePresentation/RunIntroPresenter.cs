using Domain.Models;
using Domain.Ports.Driving;
using System.Collections;
using UnityEngine;

public class RunIntroPresenter : InitializableBehaviour
{
    private IGameStateService _gameStateService;
    private IPlayerService _playerService;
    private ArenaPresenter _arenaPresenter;
    private TileVisualizer _tileVisualizer;
    private PlayerPresenter _playerPresenter;

    public void Initialize(IGameState gameState, IGameStateService gameStateService, IPlayerService playerService,
        ArenaPresenter arenaPresenter, TileVisualizer tileVisualizer, PlayerPresenter playerPresenter)
    {
        _gameStateService = gameStateService;
        _playerService = playerService;
        _arenaPresenter = arenaPresenter;
        _tileVisualizer = tileVisualizer;
        _playerPresenter = playerPresenter;

        gameState.OnStateChanged += HandleStateChanged;
        MarkInitialized();
    }

    private void HandleStateChanged(GameState previous, GameState next)
    {
        if (next == GameState.Intro) StartCoroutine(PlayIntro(previous == GameState.GameOver));
        else if (next == GameState.MainMenu) StopAllCoroutines();
    }

    // A retry crumbles the last run's arena first, as leaving for the menu does.
    private IEnumerator PlayIntro(bool afterARun)
    {
        if (afterARun) yield return _arenaPresenter.Crumble();
        yield return _arenaPresenter.BuildArena();
        _tileVisualizer.IndexTiles();
        _playerPresenter.SpawnPlayer(_playerService.GetPlayerGridPosition());
        _gameStateService.FinishIntro();
    }
}
