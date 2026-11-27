using Domain.Models;
using Domain.Ports.Driving;
using Domain.Ports.Driven;
using ILogger = Domain.Ports.Driven.ILogger;
using Domain.Services;
using System.Collections.Generic;
using UnityEngine;

public class GameBootstrap : MonoBehaviour
{
    [SerializeField] private GameObject _playerPrefab;

    [Header("Gameplay")]
    [SerializeField] private PlayerAttacker _playerAttacker;
    [SerializeField] private CoinCreator _coinCreator;
    [SerializeField] private DomainUpdater _domainUpdater;

    [Header("Visualizers and Presenters")]
    [SerializeField] private ArenaPresenter _arenaPresenter;
    [SerializeField] private TileVisualizer _tileVisualizer;
    [SerializeField] private AttackPresenter _attackPresenter;
    [SerializeField] private PlayerHitPresenter _playerHitPresenter;
    [SerializeField] private PlayerPresenter _playerPresenter;
    [SerializeField] private CoinsPresenter _coinsPresenter;
    [SerializeField] private DeathPresenter _deathPresenter;
    [SerializeField] private CameraEffectsPresenter _cameraEffectsPresenter;

    [Header("UI")]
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

    [Header("Debug")]
    [SerializeField] private bool _initializeDebugComponents;
    [SerializeField] private DebugAttackPresenter _debugAttackPresenter;

    [SerializeField] private int _arenaWidth = 3;
    [SerializeField] private int _arenaHeight = 4;
    [SerializeField] private Vector3 _arenaPosition = new (-1, 0, -2);

    [Header("Randomness")]
    [Tooltip("Replay a run: copy its seed from the console, tick this and paste the seed below.")]
    [SerializeField] private bool _useFixedSeed;
    [SerializeField] private int _fixedSeed;

    private readonly RandomSource _runRandom = new RandomSource(RandomSource.NewSeed());
    private readonly RandomSource _cosmeticRandom = new RandomSource(RandomSource.NewSeed());
    private RectangleArena _arena;
    private ArenaSpace _arenaSpace;
    private TimeService _timeService;
    private AttackService _attackService;
    private PlayerService _playerService;
    private PlayerStatsPersistence _playerPersistence;
    private Player _player;
    private ILogger _logger;
    private GameStateService _gameStateService;
    private CoinService _coinService;
    private IStorage _storage;
    private RunSeeder _runSeeder;
    private RunFlow _runFlow;

    private void Awake()
    {
        // Domain => can directly use other domain services
        // Adapters => Listen to events from domain
        // Adapters => Can directly use domain

        _logger = new UnityLogger();

        _gameStateService = new GameStateService();

        _runSeeder = new RunSeeder(_runRandom, _logger, _useFixedSeed ? _fixedSeed : (int?)null);

        _arena = new RectangleArena(_arenaWidth, _arenaHeight, _runRandom);
        _arenaSpace = new ArenaSpace(_arenaPosition);
        _player = new Player(1, GetMiddleGridPosition(), _logger);
        _timeService = new TimeService();
        _attackService = new AttackService();
        _storage = new PlayerPrefsStorage();
        InitializePlayerComponents();
        InitializeCoinComponents();

        _audioPlayer.Initialize(_cosmeticRandom);
        _cameraEffectsPresenter.Initialize(_cosmeticRandom);
        foreach (var floating in FindObjectsByType<FloatingMovement>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            floating.Initialize(_cosmeticRandom);

        _domainUpdater.Initialize(_timeService);
        _tileVisualizer.Initialize(_arena, _arenaSpace);
        _attackPresenter.Initialize(_attackService, _arenaSpace);
        _arenaPresenter.Initialize(_arena, _arenaSpace, _gameStateService);
        _playerHitPresenter.Initialize(_timeService, _playerService);
        _arenaShaker.Initialize(_timeService, _cosmeticRandom);
        _playerAttacker.Initialize(_attackService, _arena, _timeService, _gameStateService, _runRandom);
        _playerPresenter.Initialize(_player, _arenaSpace, _playerPrefab, _gameStateService, _timeService, _playerService);
        _playerPresenter.OnPlayerSpawned += OnPlayerSpawned;
        gameObject.AddComponent<RunIntroPresenter>()
            .Initialize(_gameStateService, _playerService, _arenaPresenter, _tileVisualizer, _playerPresenter);
        _deathPresenter.Initialize(_playerService, _cameraEffectsPresenter, _timeService, _playerPresenter);
        _deathPresenter.OnDeathSequenceFinished += ShowGameOver;

        InitializeUIComponents();
        InitializeDebugComponents();

        CheckEveryComponentIsInitialized();
        _uiManager.ShowMainMenu();
    }

    private void CheckEveryComponentIsInitialized()
    {
        foreach (var component in FindObjectsByType<InitializableBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (!component.IsInitialized)
                _logger.LogError($"{component.GetType().Name} on {component.name} was never initialized.");
        }
    }

    // Bridges between adapters. Presentation may not reference UI, so the composition
    // root connects them until the game over state entry gives this a home in the domain.

    private void ShowGameOver()
    {
        _uiManager.ShowGameOver(_playerService.Gold, _playerService.Score, _playerService.Score == _playerService.HighScore);
    }

    private void OnPlayerSpawned(GameObject obj)
    {
        var movementComponent = obj.GetComponent<PlayerMovement>();
        if (movementComponent == null) movementComponent = obj.AddComponent<PlayerMovement>();

        movementComponent.Initialize(_runFlow);
    }

    private GridPosition GetMiddleGridPosition()
    {
        int middleX = (_arena.Width - 1) / 2;
        int middleY = (_arena.Height - 1) / 2;
        return new GridPosition(middleX, middleY);
    }

    private void InitializeUIComponents()
    {
        List<UIElementBase> uiElements = new List<UIElementBase>
        {
            _mainMenuUI,
            _gamePlayUI,
            _scoreUI,
            _gameOverUI
        };

        _mainMenuUI.Initialize(_runFlow);
        _gamePlayUI.Initialize();
        _scoreUI.Initialize(_playerService.Score);
        _highscoreUI.Initialize(_playerService.HighScore);
        _goldUI.Initialize(_playerService.Gold);
        _gameOverUI.Initialize(_runFlow);
        _uiManager.Initialize(_logger, uiElements, _gameStateService);

        _playerService.OnPlayerScoreChange += newScore => _scoreUI.HandleUpdate(newScore);
        _playerService.OnPlayerHighScoreChange += newHighscore => _highscoreUI.HandleUpdate(newHighscore);
        _playerService.OnPlayerGoldChange += newGold => _goldUI.HandleUpdate(newGold);
    }

    private void InitializeCoinComponents()
    {
        _coinService = new CoinService(_logger, _arena, _playerService, _runRandom);

        _coinCreator.Initialize(_coinService, _gameStateService);
        _coinsPresenter.Initialize(_arenaSpace, _audioPlayer, _cosmeticRandom);

        _coinService.OnCoinCreated += _coinsPresenter.HandleCoinCreated;
        _coinService.OnCoinRemoved += _coinsPresenter.HandleCoinRemoved;
        _timeService.OnTick += _coinCreator.HandleTick;

        _runFlow = new RunFlow(_gameStateService, _runSeeder, _timeService, _attackService, _playerService, _coinService, _playerPersistence);
    }

    private void InitializeDebugComponents()
    {
        if (!_initializeDebugComponents) return;

        _debugAttackPresenter.Initialize(_attackService, _arenaSpace);
    }

    private void Start()
    {
        _playerPersistence.HandleStartGame();
    }

    private void InitializePlayerComponents()
    {
        _playerService = new PlayerService(_player, _arena, _attackService, _logger);
        _playerPersistence = new PlayerStatsPersistence(_playerService, new PlayerPrefsStorage());
    }
}
