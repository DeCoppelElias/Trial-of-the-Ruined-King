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

    [Header("Crumble Settings")]
    [Tooltip("Real seconds from the first tile falling to the last.")]
    [SerializeField] private float _crumbleSpread = 0.5f;
    [SerializeField] private float _tileFallDuration = 0.3f;
    [SerializeField] private float _tileFallDepth = 1.5f;
    [Tooltip("Real seconds of darkness after the last tile falls.")]
    [SerializeField] private float _darkBeat = 0.2f;

    private IArena _arena;
    private ArenaSpace _arenaSpace;
    private PlayerPresenter _playerPresenter;
    private Coroutine _crumble;
    private GridPosition? _buildStart;
    private int _farthestFromStart;
    private Dictionary<GridPosition, GameObject> _tileInstances;
    private readonly List<Material> _tileMaterials = new();
    // Each renderer's colour before the first grey-out, so any amount can be set from it.
    private readonly Dictionary<Renderer, Color> _ungreyed = new();

    public void Initialize(IArena arena, ArenaSpace arenaSpace, IGameState gameState, PlayerPresenter playerPresenter)
    {
        _playerPresenter = playerPresenter;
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
        if (newState == GameState.MainMenu) _crumble = StartCoroutine(Crumble());
    }

    // Every run ends this way, by retry or by the menu. The player sinks with their
    // tile, and the arena falls in the reverse of its build order. Real time throughout,
    // since leaving the run has just set game time back to full speed.
    public IEnumerator Crumble()
    {
        _playerPresenter.SinkPlayer(this);

        foreach (KeyValuePair<GridPosition, GameObject> pair in _tileInstances)
        {
            if (pair.Value == null) continue;
            // Out of the arena's parent, so indexing a new build never finds a falling tile.
            pair.Value.transform.SetParent(null, true);
            StartCoroutine(SinkAndDestroy(pair.Value, FallDelayOf(pair.Key)));
        }

        float falling = _crumbleSpread + _tileFallDuration;
        // The falling tiles keep their materials until they are gone, even when a new
        // build starts meanwhile.
        StartCoroutine(DestroyAfter(new List<Material>(_tileMaterials), falling));
        _tileMaterials.Clear();
        _ungreyed.Clear();
        _tileInstances.Clear();

        yield return new WaitForSecondsRealtime(falling + _darkBeat);
    }

    // How long after the crumble starts the tile at position falls: the farther from
    // the build's first tile, the sooner, so the first tile built falls last.
    public float FallDelayOf(GridPosition position)
    {
        if (_buildStart == null) MeasureBuild();
        if (_farthestFromStart == 0) return 0f;
        float delay = _crumbleSpread * (_farthestFromStart - DistanceFromBuildStart(position)) / _farthestFromStart;
        return Mathf.Max(0f, delay);
    }

    public IEnumerator SinkAndDestroy(GameObject target, float delay)
    {
        if (target == null) yield break;
        yield return Sink(target.transform, delay);
        if (target != null) Destroy(target);
    }

    // Drops the target with the tiles' fall, after the delay. It stays where it lands.
    public IEnumerator Sink(Transform target, float delay)
    {
        if (delay > 0f) yield return new WaitForSecondsRealtime(delay);
        if (target == null) yield break;

        Vector3 start = target.position;
        Vector3 end = start + Vector3.down * _tileFallDepth;
        float elapsed = 0f;
        while (elapsed < _tileFallDuration && target != null)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / _tileFallDuration);
            target.position = Vector3.Lerp(start, end, t * t);
            yield return null;
        }
    }

    private IEnumerator DestroyAfter(List<Material> materials, float delay)
    {
        yield return new WaitForSecondsRealtime(delay + 0.1f);
        foreach (Material material in materials)
        {
            if (material != null) Destroy(material);
        }
    }

    private int DistanceFromBuildStart(GridPosition position)
    {
        GridPosition start = _buildStart ?? BuildStartTile();
        return Math.Abs(position.GridY - start.GridY) + Math.Abs(position.GridX - start.GridX);
    }

    // The arena never changes shape, so its build start and farthest tile are found once.
    private void MeasureBuild()
    {
        _buildStart = BuildStartTile();
        _farthestFromStart = FloorTiles().Select(DistanceFromBuildStart).DefaultIfEmpty(0).Max();
    }

    // The bottom row's middle tile, where the build begins.
    private GridPosition BuildStartTile()
    {
        var tiles = FloorTiles().ToList();
        if (tiles.Count == 0) throw new InvalidOperationException("The arena has no tiles to build");
        int minY = tiles.Min(p => p.GridY);
        var lowest = tiles.Where(p => p.GridY == minY).OrderBy(p => p.GridX).ToList();
        return lowest[lowest.Count / 2];
    }

    private IEnumerable<GridPosition> FloorTiles() =>
        _arena.GetAllTiles().Where(t => t.tileType != TileType.None).Select(t => t.position);

    public IEnumerator BuildArena()
    {
        if (_lightTilePrefab == null || _darkTilePrefab == null) yield break;

        // A crumble from the menu may still be waiting out its dark beat.
        if (_crumble != null) StopCoroutine(_crumble);
        _crumble = null;
        ClearAllTiles();

        var tiles = _arena.GetAllTiles()
            .Where(t => t.tileType != TileType.None)
            .Select(t => t.position)
            .ToList();

        yield return BuildTilesCoroutine(BuildStartTile(), tiles, _spawnDelay, _riseDuration, _fadeDuration);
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

        // A quit during the build crumbles the tile while it still rises.
        while (elapsed < movementDuration && tile != null && _tileInstances.ContainsValue(tile))
        {
            float t = elapsed / movementDuration;
            tile.transform.position = Vector3.Lerp(startPosition, targetPosition, t);
            elapsed += Time.deltaTime;
            yield return null;
        }

        if (tile != null && _tileInstances.ContainsValue(tile)) tile.transform.position = targetPosition;
    }
}
