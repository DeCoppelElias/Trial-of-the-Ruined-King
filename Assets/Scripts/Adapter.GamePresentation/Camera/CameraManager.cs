using Domain.Models;
using Domain.Ports.Driving;
using System.Linq;
using UnityEngine;

// Owns the main camera. Its rest pose frames the arena and its telegraph border in the
// portrait column, above the thumb zone, leaving room above for the King and the UI, and is
// fitted again whenever the screen changes size. Shake and the death zoom are offsets laid on
// the rest pose each frame, so a refit during one holds.
public class CameraManager : InitializableBehaviour
{
    [SerializeField] private Camera _camera;

    [Header("Framing")]
    [Tooltip("World units around the arena where weapons appear and telegraph, kept in view.")]
    [SerializeField] private float _telegraphBorder = 1.5f;
    [Range(0f, 0.5f), Tooltip("Share of the screen's height kept free at the bottom for the thumb.")]
    [SerializeField] private float _thumbZoneShare = 0.22f;
    [Range(0f, 0.6f), Tooltip("Least share of the screen's height kept above the arena for the King and the UI.")]
    [SerializeField] private float _topShare = 0.25f;

    private RandomSource _cosmeticRandom;

    private Rect _ground;
    private float _groundHeight;
    private int _fittedWidth;
    private int _fittedHeight;
    private Vector3 _restPosition;
    private Quaternion _restRotation;
    private float _restFieldOfView;

    private float _shakeDuration;
    private float _shakeMagnitude;
    private float _shakeElapsed;

    private float _zoomInDuration;
    private float _zoomOutDuration;
    private float _zoomAmount;
    private float _rotationAmount;
    private float _zoomElapsed;
    private bool _isZooming;
    private bool _isZoomingIn;

    public void Initialize(RandomSource cosmeticRandom, IArena arena, ArenaSpace arenaSpace)
    {
        _cosmeticRandom = cosmeticRandom;
        _restRotation = _camera.transform.rotation;
        _restFieldOfView = _camera.fieldOfView;

        var floor = arena.GetAllTiles()
            .Where(t => t.tileType != TileType.None)
            .Select(t => arenaSpace.GridToWorld(t.position))
            .ToList();
        float half = 0.5f + _telegraphBorder;
        _ground = Rect.MinMaxRect(
            floor.Min(p => p.x) - half, floor.Min(p => p.z) - half,
            floor.Max(p => p.x) + half, floor.Max(p => p.z) + half);
        _groundHeight = arenaSpace.Origin.y;
        if (_thumbZoneShare + _topShare >= 1f)
            Debug.LogError($"{name}: the thumb zone and top shares leave no room for the arena.", this);
        MarkInitialized();
    }

    public void ShakeCamera(float duration, float magnitude)
    {
        _shakeDuration = duration;
        _shakeMagnitude = magnitude;
        _shakeElapsed = 0f;
    }

    public void ZoomAndRotateCamera(float zoomInDuration = 2f, float zoomOutDuration = 0.5f, float zoomAmount = 10f, float rotationAmount = 5f)
    {
        _zoomInDuration = zoomInDuration;
        _zoomOutDuration = zoomOutDuration;
        _zoomAmount = zoomAmount;
        _rotationAmount = rotationAmount;
        _zoomElapsed = 0f;
        _isZooming = true;
        _isZoomingIn = true;
    }

    // Real time: the camera is the player's view, so a shake plays through hit stop
    // and the death zoom plays at full speed while the world slows.
    private void LateUpdate()
    {
        if (!IsInitialized) return;
        // A minimized window can report a zero size, which has no frame to fit.
        bool hasScreen = Screen.width > 0 && Screen.height > 0;
        if (hasScreen && (Screen.width != _fittedWidth || Screen.height != _fittedHeight)) Refit();

        Vector3 shake = Vector3.zero;
        if (_shakeElapsed < _shakeDuration)
        {
            _shakeElapsed += Time.unscaledDeltaTime;
            if (_shakeElapsed < _shakeDuration)
                shake = new Vector3(_cosmeticRandom.Range(-1f, 1f), _cosmeticRandom.Range(-1f, 1f), 0f) * _shakeMagnitude;
        }

        float zoom = AdvanceZoom();
        _camera.transform.SetPositionAndRotation(_restPosition + shake,
            _restRotation * Quaternion.Euler(0f, 0f, _rotationAmount * zoom));
        _camera.fieldOfView = _restFieldOfView - _zoomAmount * zoom;
    }

    private void Refit()
    {
        _fittedWidth = Screen.width;
        _fittedHeight = Screen.height;

        float share = PortraitLayout.ColumnWidthShare(Screen.width, Screen.height);
        var band = new Rect(0.5f - share / 2f, _thumbZoneShare, share, 1f - _thumbZoneShare - _topShare);
        _restPosition = PortraitFraming.Fit(_ground, _groundHeight, _restRotation,
            _restFieldOfView, (float)Screen.width / Screen.height, band);
    }

    // How far into the zoom the camera is, from 0 at rest to 1 fully zoomed.
    private float AdvanceZoom()
    {
        if (!_isZooming) return 0f;
        _zoomElapsed += Time.unscaledDeltaTime;

        if (_isZoomingIn)
        {
            float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(_zoomElapsed / _zoomInDuration));
            if (_zoomElapsed >= _zoomInDuration)
            {
                _isZoomingIn = false;
                _zoomElapsed = 0f;
            }
            return t;
        }

        float back = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(_zoomElapsed / _zoomOutDuration));
        if (_zoomElapsed >= _zoomOutDuration) _isZooming = false;
        return 1f - back;
    }
}
