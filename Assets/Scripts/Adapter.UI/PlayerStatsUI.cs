using Domain.Ports.Driving;
using System.Collections;
using TMPro;
using UnityEngine;

public enum PlayerStat
{
    Score,
    HighScore,
    Gold
}

public class PlayerStatsUI : UIElementBase
{
    private TMP_Text _text;
    private int _currentValue;

    [SerializeField] private PlayerStat _stat;

    [Header("Animation Settings")]
    [SerializeField] private bool _enableAnimation = true;
    [SerializeField] private float _punchScaleAmount = 1.3f;
    [SerializeField] private float _punchDuration = 0.3f;
    [SerializeField] private AnimationCurve _punchCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    private Coroutine _currentAnimation;

    public override void Hide()
    {
        this.gameObject.SetActive(false);
    }

    public override void Show()
    {
        this.gameObject.SetActive(true);
    }

    public void Initialize(IPlayerService playerService)
    {
        _text = GetComponentInChildren<TMP_Text>();

        int initial;
        switch (_stat)
        {
            case PlayerStat.HighScore:
                initial = playerService.HighScore;
                playerService.OnPlayerHighScoreChange += HandleUpdate;
                break;
            case PlayerStat.Gold:
                initial = playerService.Gold;
                playerService.OnPlayerGoldChange += HandleUpdate;
                break;
            case PlayerStat.Score:
                initial = playerService.Score;
                playerService.OnPlayerScoreChange += HandleUpdate;
                break;
            default:
                throw new System.ArgumentOutOfRangeException(nameof(_stat), _stat, null);
        }

        _currentValue = initial;
        _text.text = initial.ToString();
        MarkInitialized();
    }

    private void HandleUpdate(int newValue)
    {
        if (newValue > _currentValue && _enableAnimation)
        {
            if (_currentAnimation != null)
            {
                StopCoroutine(_currentAnimation);
            }
            _currentAnimation = StartCoroutine(AnimateValueIncrease(newValue));
        }
        else
        {
            _currentValue = newValue;
            _text.text = newValue.ToString();
        }
    }

    private IEnumerator AnimateValueIncrease(int newValue)
    {
        _text.text = newValue.ToString();
        _currentValue = newValue;

        Transform textTransform = _text.transform;
        Vector3 originalScale = Vector3.one;

        float elapsed = 0f;

        // Scale up
        while (elapsed < _punchDuration / 2f)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / (_punchDuration / 2f));
            float curveValue = _punchCurve.Evaluate(t);
            float scale = Mathf.Lerp(1f, _punchScaleAmount, curveValue);
            textTransform.localScale = originalScale * scale;
            yield return null;
        }

        elapsed = 0f;

        // Scale down
        while (elapsed < _punchDuration / 2f)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / (_punchDuration / 2f));
            float curveValue = _punchCurve.Evaluate(t);
            float scale = Mathf.Lerp(_punchScaleAmount, 1f, curveValue);
            textTransform.localScale = originalScale * scale;
            yield return null;
        }

        textTransform.localScale = originalScale;
        _currentAnimation = null;
    }
}
