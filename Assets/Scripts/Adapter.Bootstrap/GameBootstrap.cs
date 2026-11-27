using Domain.Models;
using Domain.Services;
using ILogger = Domain.Ports.Driven.ILogger;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

public class GameBootstrap : MonoBehaviour
{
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
    [SerializeField] private DebugAttackPresenter _debugAttackPresenter;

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

    [Header("Arena")]
    [SerializeField] private int _arenaWidth = 3;
    [SerializeField] private int _arenaHeight = 4;
    [SerializeField] private Vector3 _arenaPosition = new (-1, 0, -2);

    [Header("Randomness")]
    [Tooltip("Replay a run: copy its seed from the console, tick this and paste the seed below.")]
    [SerializeField] private bool _useFixedSeed;
    [SerializeField] private int _fixedSeed;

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
    private RunFlow _runFlow;
    private ArenaSpace _arenaSpace;

    private void Awake()
    {
        _logger = new UnityLogger();
        if (!EveryFieldIsSet()) return;

        BuildServices();
        _playerPersistence.HandleStartGame();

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

    private void BuildServices()
    {
        _gameStateService = new GameStateService();
        _runSeeder = new RunSeeder(_runRandom, _logger, _useFixedSeed ? _fixedSeed : (int?)null);
        _arena = new RectangleArena(_arenaWidth, _arenaHeight, _runRandom);
        _player = new Player(1, GetMiddleGridPosition(), _logger);
        _timeService = new TimeService();
        _attackService = new AttackService();
        _playerService = new PlayerService(_player, _arena, _attackService, _logger);
        _playerPersistence = new PlayerStatsPersistence(_playerService, new PlayerPrefsStorage());
        _coinService = new CoinService(_logger, _arena, _playerService, _runRandom);
        _runFlow = new RunFlow(_gameStateService, _runSeeder, _timeService, _attackService, _playerService, _coinService, _playerPersistence);
    }

    private void WireGameplay()
    {
        _domainUpdater.Initialize(_timeService);
        // CoinCreator first: both roll runRandom on OnTick, so this order keeps a seed replaying the same run.
        _coinCreator.Initialize(_coinService, _gameStateService, _timeService);
        _playerAttacker.Initialize(_attackService, _arena, _timeService, _gameStateService, _runRandom);
    }

    private void WirePresentation()
    {
        _arenaSpace = new ArenaSpace(_arenaPosition);

        _audioPlayer.Initialize(_cosmeticRandom);
        _cameraEffectsPresenter.Initialize(_cosmeticRandom);
        foreach (var floating in FindObjectsByType<FloatingMovement>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            floating.Initialize(_cosmeticRandom);

        _tileVisualizer.Initialize(_arena, _arenaSpace);
        _attackPresenter.Initialize(_attackService, _arenaSpace);
        _arenaPresenter.Initialize(_arena, _arenaSpace, _gameStateService);
        _playerHitPresenter.Initialize(_timeService, _playerService);
        _arenaShaker.Initialize(_timeService, _cosmeticRandom);
        _playerPresenter.Initialize(_player, _arenaSpace, _gameStateService, _timeService, _playerService);
        _playerPresenter.OnPlayerSpawned += OnPlayerSpawned;
        gameObject.AddComponent<RunIntroPresenter>()
            .Initialize(_gameStateService, _playerService, _runFlow, _arenaPresenter, _tileVisualizer, _playerPresenter);
        _deathPresenter.Initialize(_playerService, _cameraEffectsPresenter, _timeService, _playerPresenter);
        _coinsPresenter.Initialize(_coinService, _arenaSpace, _audioPlayer, _cosmeticRandom);
        _debugAttackPresenter.Initialize(_attackService, _arenaSpace);

        _deathPresenter.OnDeathSequenceFinished += ShowGameOver;
    }

    private void WireUI()
    {
        _mainMenuUI.Initialize(_runFlow);
        _gamePlayUI.Initialize();
        _gameOverUI.Initialize(_runFlow);
        _scoreUI.Initialize(_playerService.Score);
        _highscoreUI.Initialize(_playerService.HighScore);
        _goldUI.Initialize(_playerService.Gold);
        _uiManager.Initialize(_logger, new List<UIElementBase> { _mainMenuUI, _gamePlayUI, _scoreUI, _gameOverUI }, _gameStateService);

        _playerService.OnPlayerScoreChange += newScore => _scoreUI.HandleUpdate(newScore);
        _playerService.OnPlayerHighScoreChange += newHighscore => _highscoreUI.HandleUpdate(newHighscore);
        _playerService.OnPlayerGoldChange += newGold => _goldUI.HandleUpdate(newGold);
    }

    private void CheckEveryComponentIsInitialized()
    {
        foreach (var component in FindObjectsByType<InitializableBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (!component.IsInitialized)
                _logger.LogError($"{component.GetType().Name} on {component.name} was never initialized.");
        }
    }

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
}
