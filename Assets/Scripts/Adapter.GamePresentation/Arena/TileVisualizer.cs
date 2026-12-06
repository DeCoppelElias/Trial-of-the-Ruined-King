using Domain.Models;
using System.Collections.Generic;
using UnityEngine;

public class TileVisualizer : InitializableBehaviour
{
    [SerializeField] private Transform _tileParent;

    private Dictionary<GridPosition, Tile> _tiles;
    // Counted per tile because attacks overlap, and a tile stays dangerous until the last clears.
    private Dictionary<GridPosition, int> _dangerReferenceCounts;
    private IArena _arena;
    private ArenaSpace _arenaSpace;

    public void Initialize(IArena arena, ArenaSpace arenaSpace)
    {
        _arena = arena;
        _arenaSpace = arenaSpace;
        _tiles = new Dictionary<GridPosition, Tile>();
        _dangerReferenceCounts = new Dictionary<GridPosition, int>();

        MarkInitialized();
    }

    // Each build makes new tiles, so the last run's entries go first.
    public void IndexTiles()
    {
        _tiles.Clear();
        _dangerReferenceCounts.Clear();
        Tile[] tiles = _tileParent.GetComponentsInChildren<Tile>();
        foreach (Tile tile in tiles)
        {
            Vector3 tileWorldPosition = tile.transform.position;
            GridPosition gridPosition = _arenaSpace.WorldToGrid(tileWorldPosition);

            if (_arena.IsInBounds(gridPosition))
            {
                if (_tiles.ContainsKey(gridPosition))
                {
                    Debug.LogWarning($"TileVisualizer: Multiple tiles found at grid position {gridPosition}. Using the latest one.");
                }
                _tiles[gridPosition] = tile;
                _dangerReferenceCounts[gridPosition] = 0;
            }
            else
            {
                Debug.LogWarning($"TileVisualizer: Tile at world position {tileWorldPosition} maps to out-of-bounds grid position {gridPosition}");
            }
        }

        Debug.Log($"TileVisualizer initialized with {_tiles.Count} tiles.");
    }

    public void EnableDangerIndicator(GridPosition position)
    {
        if (!_tiles.TryGetValue(position, out Tile tile)) return;

        if (!_dangerReferenceCounts.ContainsKey(position))
        {
            _dangerReferenceCounts[position] = 0;
        }
        _dangerReferenceCounts[position]++;

        tile.ShowDangerIndicator();
    }

    public void DisableDangerIndicator(GridPosition position)
    {
        if (!_tiles.TryGetValue(position, out Tile tile)) return;

        if (!_dangerReferenceCounts.ContainsKey(position))
        {
            Debug.LogWarning($"TileVisualizer: Attempted to disable danger indicator at {position} but no reference count exists.");
            return;
        }

        _dangerReferenceCounts[position]--;

        if (_dangerReferenceCounts[position] < 0)
        {
            Debug.LogWarning($"TileVisualizer: Danger reference count at {position} went negative. Resetting to 0.");
            _dangerReferenceCounts[position] = 0;
        }

        if (_dangerReferenceCounts[position] == 0)
        {
            tile.HideDangerIndicator();
        }
    }

    public void EnableDangerIndicators(IEnumerable<GridPosition> positions)
    {
        foreach (GridPosition position in positions)
        {
            EnableDangerIndicator(position);
        }
    }

    public void DisableDangerIndicators(IEnumerable<GridPosition> positions)
    {
        foreach (GridPosition position in positions)
        {
            DisableDangerIndicator(position);
        }
    }

    public void DisableAllDangerIndicators()
    {
        foreach (Tile tile in _tiles.Values)
        {
            tile.HideDangerIndicator();
        }
        _dangerReferenceCounts.Clear();
    }

    public Tile GetTile(GridPosition position)
    {
        _tiles.TryGetValue(position, out Tile tile);
        return tile;
    }

    public bool IsDangerIndicatorActive(GridPosition position)
    {
        if (_tiles.TryGetValue(position, out Tile tile))
        {
            return tile.IsDangerIndicatorActive();
        }
        return false;
    }

    public int GetDangerReferenceCount(GridPosition position)
    {
        return _dangerReferenceCounts.TryGetValue(position, out int count) ? count : 0;
    }
}
