using Domain.Models;
using Domain.Services;
using ILogger = Domain.Ports.Driven.ILogger;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

public class GameBootstrap : MonoBehaviour
{
    [Header("Gameplay")]
    [SerializeField] private DomainUpdater _domainUpdater;
    [SerializeField] private PlayerMovement _playerMovement;

    [Header("Visualizers and Presenters")]
    [SerializeField] private SceneLightingPresenter _sceneLightingPresenter;
    [SerializeField] private ArenaPresenter _arenaPresenter;
    [SerializeField] private TileVisualizer _tileVisualizer;
    [SerializeField] private AttackPresenter _attackPresenter;
    [SerializeField] private PlayerHitPresenter _playerHitPresenter;
    [SerializeField] private PlayerPresenter _playerPresenter;
    [SerializeField] private CoinsPresenter _coinsPresenter;
    [SerializeField] private DeathPresenter _deathPresenter;
    [UnityEngine.Serialization.FormerlySerializedAs("_cameraEffectsPresenter")]
    [SerializeField] private CameraManager _cameraManager;
    [SerializeField] private DebugAttackPresenter _debugAttackPresenter;
    [SerializeField] private RunIntroPresenter _runIntroPresenter;

    [Header("UI")]
    [SerializeField] private PortraitCanvas _portraitCanvas;
    [SerializeField] private UIManager _uiManager;
    [SerializeField] private MainMenuUI _mainMenuUI;
    [SerializeField] private GamePlayUI _gamePlayUI;
    [SerializeField] private GameOverUI _gameOverUI;
    [SerializeField] private PlayerStatsUI _scoreUI;
    [SerializeField] private PlayerStatsUI _highscoreUI;
    [SerializeField] private PlayerStatsUI _goldUI;

    [Header("Audio")]
    [SerializeField] private AudioPlayer _audioPlayer;

    [Header("Shakers")]
    [SerializeField] private ArenaShaker _arenaShaker;

    [Header("Run")]
    [SerializeField] private RunSettings _runSettings;

    [Header("Arena")]
    [SerializeField] private Vector3 _arenaPosition = new (-1, 0, -2);

    private readonly RandomSource _runRandom = new RandomSource(RandomSource.NewSeed());
    private readonly RandomSource _cosmeticRandom = new RandomSource(RandomSource.NewSeed());
    private ILogger _logger;
    private GameStateService _gameStateService;
    private RunSeeder _runSeeder;
    private RectangleArena _arena;
    private Player _player;
    private TimeService _timeService;
    private AttackService _attackService;
    private PlayerService _playerService;
    private PlayerStatsPersistence _playerPersistence;
    private CoinService _coinService;
    private AttackSpawner _attackSpawner;
    private RunFlow _runFlow;
    private ArenaSpace _arenaSpace;
    private IReadOnlyDictionary<AttackDefinitionAssetBase, AttackDefinition> _attackDefinitions;

    private void Awake()
    {
        _logger = new UnityLogger();
        if (!EveryFieldIsSet()) return;

        BuildServices();
        _playerPersistence.Load();

        WireGameplay();
        WirePresentation();
        WireUI();

        CheckEveryComponentIsInitialized();
        _uiManager.ShowMainMenu();
    }

    private bool EveryFieldIsSet()
    {
        bool allSet = true;
        foreach (FieldInfo field in GetType().GetFields(BindingFlags.Instance | BindingFlags.NonPublic))
        {
            if (!field.IsDefined(typeof(SerializeField), false)) continue;
            if (!typeof(Object).IsAssignableFrom(field.FieldType)) continue;
            if ((Object)field.GetValue(this) != null) continue;

            _logger.LogError($"GameBootstrap: {field.Name} is not set.");
            allSet = false;
        }
        return allSet;
    }

    // RunSettings throws on a broken attack, sequence or player start, and the attack
    // presenter on an attack it cannot draw, so the game refuses to start rather than
    // play without it. See docs/adr/attacks.md.
    private void BuildServices()
    {
        _runSeeder = new RunSeeder(_runRandom, _logger, _runSettings.useFixedSeed ? _runSettings.fixedSeed : (int?)null);
        _arena = new RectangleArena(_runSettings.arenaWidth, _runSettings.arenaHeight);
        _player = new Player(_runSettings.playerHealth, _runSettings.playerStart, _logger, _runSettings.playerHitWidth);
        _timeService = new TimeService();
        _attackService = new AttackService();
        _playerService = new PlayerService(_player, _arena, _attackService, _logger);
        _playerPersistence = new PlayerStatsPersistence(_playerService, new PlayerPrefsStorage());
        _coinService = new CoinService(_logger, _arena, _playerService, _runRandom, _runSettings.BuildCoinSettings());
        _attackDefinitions = _runSettings.BuildAttackDefinitions(_arena, _player.HitWidth);
        SpawnSettings spawnSettings = _runSettings.BuildSpawnSettings(_attackDefinitions);
        _attackSpawner = new AttackSpawner(spawnSettings, _attackService, _arena, _runRandom);
        TimeHoldSettings holds = _runSettings.BuildTimeHoldSettings();
        _gameStateService = new GameStateService(_runSeeder, _timeService, _attackService, _attackSpawner,
            _playerService, _coinService, _playerPersistence, holds);
        _runFlow = new RunFlow(_gameStateService, _timeService, _attackService, _attackSpawner, _coinService, _playerService,
            _runSettings.BuildMoveSettings(), holds);
    }

    private void WireGameplay()
    {
        _domainUpdater.Initialize(_timeService);
        _playerMovement.Initialize(_runFlow, _gameStateService, _gameStateService);
    }

    private void WirePresentation()
    {
        _arenaSpace = new ArenaSpace(_arenaPosition);

        _audioPlayer.Initialize(_cosmeticRandom);
        _cameraManager.Initialize(_cosmeticRandom, _arena, _arenaSpace);
        foreach (var floating in FindObjectsByType<FloatingMovement>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            floating.Initialize(_cosmeticRandom);
        _sceneLightingPresenter.Initialize(_arenaSpace);

        _tileVisualizer.Initialize(_arena, _arenaSpace);
        _attackPresenter.Initialize(_attackService, _arenaSpace, _arenaPresenter, _attackDefinitions);
        _arenaPresenter.Initialize(_arena, _arenaSpace, _gameStateService, _playerPresenter);
        _playerHitPresenter.Initialize(_playerService);
        _arenaShaker.Initialize(_timeService, _cosmeticRandom);
        _playerPresenter.Initialize(_player, _arenaSpace, _timeService, _playerService);
        _runIntroPresenter.Initialize(_gameStateService, _gameStateService, _playerService, _arenaPresenter, _tileVisualizer, _playerPresenter);
        _deathPresenter.Initialize(_gameStateService, _gameStateService, _timeService, _playerService,
            _attackService, _playerPresenter, _sceneLightingPresenter, _tileVisualizer);
        _coinsPresenter.Initialize(_coinService, _arenaSpace, _arenaPresenter, _audioPlayer, _cosmeticRandom);
        _debugAttackPresenter.Initialize(_attackService, _arenaSpace);
    }

    private void WireUI()
    {
        _portraitCanvas.Initialize();
        _mainMenuUI.Initialize(_gameStateService);
        _gamePlayUI.Initialize();
        _gameOverUI.Initialize(_gameStateService, _playerService);
        _scoreUI.Initialize(_playerService);
        _highscoreUI.Initialize(_playerService);
        _goldUI.Initialize(_playerService);
        _uiManager.Initialize(_logger, new List<UIElementBase> { _mainMenuUI, _gamePlayUI, _scoreUI, _gameOverUI }, _gameStateService);
    }

    private void CheckEveryComponentIsInitialized()
    {
        foreach (var component in FindObjectsByType<InitializableBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (!component.IsInitialized)
                _logger.LogError($"{component.GetType().Name} on {component.name} was never initialized.");
        }
    }
}
