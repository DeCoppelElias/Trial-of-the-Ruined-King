using Domain.Ports.Driving;
using UnityEngine;
using UnityEngine.UI;

public class MainMenuUI : UIElementBase
{
    [SerializeField] private GameObject _container;
    [SerializeField] private Button _startButton;

    private IGameStateService _gameStateService;

    private void Awake()
    {
        if (_container == null)
        {
            _container = gameObject;
        }
    }

    public void Initialize(IGameStateService gameStateService)
    {
        _gameStateService = gameStateService;

        if (_startButton != null)
        {
            _startButton.onClick.AddListener(OnStartButtonClicked);
        }
        MarkInitialized();
    }

    private void OnStartButtonClicked()
    {
        _gameStateService.StartRun();
    }

    public override void Show()
    {
        _container.SetActive(true);
    }

    public override void Hide()
    {
        _container.SetActive(false);
    }

    private void OnDestroy()
    {
        if (_startButton != null)
        {
            _startButton.onClick.RemoveListener(OnStartButtonClicked);
        }
    }
}