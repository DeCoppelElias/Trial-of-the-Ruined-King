using Domain.Ports.Driving;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class MainMenuUI : UIElementBase
{
    [SerializeField] private GameObject _container;
    [SerializeField] private Button _startButton;

    [Tooltip("Real seconds the menu waits after a run ends, so the arena can crumble first.")]
    [SerializeField] private float _showDelay = 0.6f;
    [SerializeField] private float _fadeDuration = 0.3f;

    private IGameStateService _gameStateService;
    private CanvasGroup _canvasGroup;
    private bool _shownBefore;
    // False while the menu fades in after a run, so no click or Submit starts a run early.
    private bool _ready = true;

    // Found on first use: the bootstrap can show the menu before this object's Awake runs.
    private CanvasGroup Group
    {
        get
        {
            if (_canvasGroup != null) return _canvasGroup;
            if (_container == null) _container = gameObject;
            _canvasGroup = _container.GetComponent<CanvasGroup>();
            if (_canvasGroup == null) _canvasGroup = _container.AddComponent<CanvasGroup>();
            return _canvasGroup;
        }
    }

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
        if (!_ready) return;
        _gameStateService.StartRun();
    }

    // The menu at startup shows at once. After a run it waits for the crumble, then fades in.
    public override void Show()
    {
        if (_container == null) _container = gameObject;
        _container.SetActive(true);
        StopAllCoroutines();

        if (_shownBefore && isActiveAndEnabled) StartCoroutine(FadeIn());
        else SetVisible(1f, true);
        _shownBefore = true;
    }

    public override void Hide()
    {
        StopAllCoroutines();
        SetVisible(1f, true);
        if (_container == null) _container = gameObject;
        _container.SetActive(false);
    }

    // Blocks clicks rather than turning the menu non-interactable, which would show the
    // full-screen Start button in its visible disabled colour.
    private void SetVisible(float alpha, bool clickable)
    {
        Group.alpha = alpha;
        Group.blocksRaycasts = clickable;
        _ready = clickable;
    }

    private IEnumerator FadeIn()
    {
        SetVisible(0f, false);
        yield return new WaitForSecondsRealtime(_showDelay);

        float elapsed = 0f;
        while (elapsed < _fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            Group.alpha = Mathf.Clamp01(elapsed / _fadeDuration);
            yield return null;
        }
        SetVisible(1f, true);
    }

    private void OnDestroy()
    {
        if (_startButton != null)
        {
            _startButton.onClick.RemoveListener(OnStartButtonClicked);
        }
    }
}
