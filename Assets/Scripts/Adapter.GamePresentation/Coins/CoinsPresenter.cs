using Domain.Models;
using Domain.Ports.Driving;
using System.Collections;
using UnityEngine;

public class CoinsPresenter : InitializableBehaviour
{
    [SerializeField] private GameObject _coinPrefab;
    [SerializeField] private AudioEvent _coinCollectSound;
    [SerializeField] private Transform _coinContainer;
    [SerializeField] private float _fadeInDuration = 1f;

    private GameObject _coinInstance;
    private ArenaSpace _arenaSpace;
    private Coin _collected;
    private ArenaPresenter _arenaPresenter;
    private AudioPlayer _audioPlayer;
    private RandomSource _cosmeticRandom;
    
    public void Initialize(ICoinService coinService, ArenaSpace arenaSpace, ArenaPresenter arenaPresenter,
        AudioPlayer audioPlayer, RandomSource cosmeticRandom)
    {
        _arenaPresenter = arenaPresenter;
        _arenaSpace = arenaSpace;
        _audioPlayer = audioPlayer;
        _cosmeticRandom = cosmeticRandom;

        coinService.OnCoinCreated += HandleCoinCreated;
        coinService.OnCoinCollected += coin => _collected = coin;
        coinService.OnCoinRemoved += HandleCoinRemoved;

        MarkInitialized();
    }

    private void HandleCoinCreated(Coin coin)
    {
        var worldPosition = _arenaSpace.GridToWorld(coin.Position);
        var rotation = Quaternion.Euler(0, _cosmeticRandom.Range(0f, 360f), 0);
        _coinInstance = Instantiate(_coinPrefab, worldPosition + new Vector3(0, 0.2f, 0), rotation, _coinContainer);
        _coinInstance.transform.localScale = new Vector3(
            _cosmeticRandom.Range(0.8f, 1.2f),
            _cosmeticRandom.Range(0.8f, 1.2f),
            _cosmeticRandom.Range(0.8f, 1.2f));

        StartCoroutine(FadeInCoin(_coinInstance));
    }

    // A coin cleared with the run sinks silently with the arena.
    private void HandleCoinRemoved(Coin coin)
    {
        bool collected = coin == _collected;
        _collected = null;
        if (_coinInstance == null) return;

        GameObject removed = _coinInstance;
        _coinInstance = null;
        if (collected)
        {
            _audioPlayer.Play(_coinCollectSound);
            Destroy(removed);
        }
        else
        {
            _arenaPresenter.StartCoroutine(_arenaPresenter.SinkAndDestroy(removed, _arenaPresenter.FallDelayOf(coin.Position)));
        }
    }

    private IEnumerator FadeInCoin(GameObject coinObject)
    {
        Renderer[] renderers = coinObject.GetComponentsInChildren<Renderer>();
        if (renderers.Length == 0)
            yield break;

        Material[] materials = new Material[renderers.Length];
        Color[] originalColors = new Color[renderers.Length];

        for (int i = 0; i < renderers.Length; i++)
        {
            materials[i] = renderers[i].material;
            originalColors[i] = materials[i].color;
            Color color = originalColors[i];
            color.a = 0f;
            materials[i].color = color;
        }

        float elapsedTime = 0f;

        while (elapsedTime < _fadeInDuration)
        {
            elapsedTime += Time.deltaTime;
            float alpha = Mathf.Clamp01(elapsedTime / _fadeInDuration);

            for (int i = 0; i < materials.Length; i++)
            {
                Color color = originalColors[i];
                color.a = alpha;
                materials[i].color = color;
            }

            yield return null;
        }

        for (int i = 0; i < materials.Length; i++)
        {
            Color color = originalColors[i];
            color.a = 1f;
            materials[i].color = color;
        }
    }
}