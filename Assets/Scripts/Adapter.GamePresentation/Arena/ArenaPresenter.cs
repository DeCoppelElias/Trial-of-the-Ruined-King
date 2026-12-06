using Domain.Models;
using Domain.Ports.Driving;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ArenaPresenter : InitializableBehaviour
{
    [SerializeField] private Transform _arenaParent;
    [SerializeField] private GameObject _lightTilePrefab;
    [SerializeField] private GameObject _darkTilePrefab;

    [Header("Sequential Arena Animation Settings")]
    [SerializeField] private float _spawnDelay = 0.2f;
    [SerializeField] private float _riseDuration = 0.3f;
    [SerializeField] private float _fadeDuration = 0.3f;

    private IArena _arena;
    private ArenaSpace _arenaSpace;
    private Dictionary<GridPosition, GameObject> _tileInstances;
    private readonly List<Material> _tileMaterials = new();
    // Each renderer's colour before the first grey-out, so any amount can be set from it.
    private readonly Dictionary<Renderer, Color> _ungreyed = new();

    public void Initialize(IArena arena, ArenaSpace arenaSpace, IGameState gameState)
    {
        _arenaSpace = arenaSpace;
        _tileInstances = new Dictionary<GridPosition, GameObject>();
        _arena = arena;

        gameState.OnStateChanged += OnStateChange;
        MarkInitialized();
    }

    private void OnDestroy()
    {
        ClearAllTiles();
    }

    private void ClearAllTiles()
    {
        foreach (var tileInstance in _tileInstances.Values)
        {
            if (tileInstance != null)
            {
                Destroy(tileInstance);
            }
        }

        _tileInstances.Clear();

        foreach (Material material in _tileMaterials)
        {
            if (material != null)
            {
                Destroy(material);
            }
        }

        _tileMaterials.Clear();
        _ungreyed.Clear();
    }

    [Header("Death Grey-out")]
    [Range(0f, 1f), Tooltip("How bright a fully greyed tile is, compared with its own grey value.")]
    [SerializeField] private float _greyBrightness = 0.35f;

    // 0 leaves every tile as it is, 1 makes it a dark grey. Tiles in keep are left alone.
    public void SetGrey(float amount, ICollection<GridPosition> keep)
    {
        foreach (KeyValuePair<GridPosition, GameObject> pair in _tileInstances)
        {
            if (pair.Value == null || keep.Contains(pair.Key)) continue;

            foreach (Renderer renderer in pair.Value.GetComponentsInChildren<Renderer>())
            {
                Material material = renderer.material;
                if (!_ungreyed.TryGetValue(renderer, out Color color))
                {
                    color = material.color;
                    _ungreyed[renderer] = color;
                    if (!_tileMaterials.Contains(material)) _tileMaterials.Add(material);
                }

                float grey = color.grayscale * _greyBrightness;
                material.color = Color.Lerp(color, new Color(grey, grey, grey, color.a), amount);
            }
        }
    }

    private void OnStateChange(GameState oldState, GameState newState)
    {
        if (newState == GameState.MainMenu) ClearAllTiles();
    }

    public IEnumerator BuildArena()
    {
        if (_lightTilePrefab == null || _darkTilePrefab == null) yield break;

        ClearAllTiles();

        var tiles = _arena.GetAllTiles()
            .Where(t => t.tileType != TileType.None)
            .Select(t => t.position)
            .ToList();

        int minY = tiles.Min(p => p.GridY);
        var lowestYTiles = tiles.Where(p => p.GridY == minY).ToList();
        var orderedByX = lowestYTiles.OrderBy(p => p.GridX).ToList();
        var centerTile = orderedByX[orderedByX.Count / 2];

        yield return BuildTilesCoroutine(centerTile, tiles, _spawnDelay, _riseDuration, _fadeDuration);
    }

    private IEnumerator BuildTilesCoroutine(GridPosition centerTile, List<GridPosition> tiles, float spawnDelay, float riseDuration, float fadeDuration)
    {
        var tilesByDistance = tiles
            .GroupBy(p => Math.Abs(p.GridY - centerTile.GridY) + Math.Abs(p.GridX - centerTile.GridX))
            .OrderBy(g => g.Key);

        foreach (var group in tilesByDistance)
        {
            foreach (var position in group)
            {
                Vector3 worldPosition = _arenaSpace.GridToWorld(position);

                int i = position.GridX + position.GridY;
                GameObject prefabToUse = (i % 2 == 0) ? _lightTilePrefab : _darkTilePrefab;
                GameObject tileInstance = Instantiate(prefabToUse, worldPosition + new Vector3(0, -0.5f, 0), Quaternion.identity, _arenaParent);
                tileInstance.name = $"Tile_{position.GridX}_{position.GridY}";

                _tileInstances[position] = tileInstance;

                StartCoroutine(AnimateTileSpawnMovement(tileInstance, worldPosition, riseDuration));
                StartCoroutine(AnimateTileSpawnColor(tileInstance, 1f, fadeDuration));
            }

            yield return new WaitForSeconds(spawnDelay);
        }

    }

    private IEnumerator AnimateTileSpawnColor(GameObject tile, float targetAlpha, float fadeDuration)
    {
        float elapsed = 0f;

        var renderer = tile.GetComponentInChildren<Renderer>();
        if (renderer == null) yield break;

        Material material = renderer.material;
        _tileMaterials.Add(material);
        if (!material.HasProperty("_Color")) yield break;

        Color color = material.color;
        float startAlpha = color.a;

        while (elapsed < fadeDuration)
        {
            if (material == null) yield break;
            float t = elapsed / fadeDuration;
            color.a = Mathf.Lerp(startAlpha, targetAlpha, t);
            material.color = color;
            elapsed += Time.deltaTime;
            yield return null;
        }

        if (material == null) yield break;
        color.a = targetAlpha;
        material.color = color;
    }

    private IEnumerator AnimateTileSpawnMovement(GameObject tile, Vector3 targetPosition, float movementDuration)
    {
        float elapsed = 0f;
        Vector3 startPosition = tile.transform.position;

        while (elapsed < movementDuration)
        {
            float t = elapsed / movementDuration;
            tile.transform.position = Vector3.Lerp(startPosition, targetPosition, t);
            elapsed += Time.deltaTime;
            yield return null;
        }

        tile.transform.position = targetPosition;
    }
}
