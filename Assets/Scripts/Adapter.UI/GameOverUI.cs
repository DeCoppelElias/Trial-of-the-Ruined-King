using Domain.Ports.Driving;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// The tablet: it rises below the arena with the run's numbers already final, and
// sinks when the player leaves. See docs/ideas/game-over-flow.md.
public class GameOverUI : UIElementBase
{
    [SerializeField] private RectTransform _tablet;
    [SerializeField] private CanvasGroup _canvasGroup;
    [SerializeField] private Button _retryButton;
    [SerializeField] private Button _menuButton;
    [SerializeField] private TextMeshProUGUI _scoreText;
    [SerializeField] private TextMeshProUGUI _bestText;
    [SerializeField] private TextMeshProUGUI _goldText;
    [SerializeField] private GameObject _newBestFrame;

    [Header("Rise and Sink")]
    [SerializeField] private float _riseDistance = 60f;
    [SerializeField] private float _riseDuration = 0.3f;
    [SerializeField] private float _sinkDuration = 0.2f;

    private IGameStateService _gameStateService;
    private IPlayerService _playerService;
    private Vector2 _restPosition;

    public void Initialize(IGameStateService gameStateService, IPlayerService playerService)
    {
        _gameStateService = gameStateService;
        _playerService = playerService;
        _restPosition = _tablet.anchoredPosition;
        _retryButton.onClick.AddListener(_gameStateService.RetryRun);
        _menuButton.onClick.AddListener(_gameStateService.EndRun);
        SetShown(0f, interactable: false);
        MarkInitialized();
    }

    public override void Show()
    {
        bool newBest = _playerService.IsNewHighScore;
        _scoreText.text = _playerService.Score.ToString();
        _bestText.text = newBest ? "New best" : $"Best {_playerService.HighScore}";
        _goldText.text = $"+{_playerService.GoldThisRun} gold";
        _newBestFrame.SetActive(newBest);

        StopAllCoroutines();
        StartCoroutine(Slide(0f, 1f, _riseDuration, interactable: true));
    }

    public override void Hide()
    {
        StopAllCoroutines();
        if (isActiveAndEnabled && _canvasGroup.alpha > 0f)
            StartCoroutine(Slide(_canvasGroup.alpha, 0f, _sinkDuration, interactable: false));
        else
            SetShown(0f, interactable: false);
    }

    // Real time: game time is stopped on this screen.
    private IEnumerator Slide(float from, float to, float duration, bool interactable)
    {
        SetShown(from, interactable: false);
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            SetShown(Mathf.Lerp(from, to, 1f - Mathf.Pow(1f - t, 3f)), interactable: false);
            yield return null;
        }
        SetShown(to, interactable);
    }

    private void SetShown(float shown, bool interactable)
    {
        _canvasGroup.alpha = shown;
        _canvasGroup.interactable = interactable;
        _canvasGroup.blocksRaycasts = interactable;
        _tablet.anchoredPosition = _restPosition + Vector2.down * (_riseDistance * (1f - shown));
    }
}
