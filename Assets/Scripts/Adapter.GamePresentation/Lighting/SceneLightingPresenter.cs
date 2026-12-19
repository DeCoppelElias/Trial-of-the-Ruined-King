using Domain.Models;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Serialization;
using UnityEngine.UI;

// Owns every light in the scene, the ambient light, the fog, the grading volume and the
// side dims, and dims the sky and the King with the hall. The game asks it for a mood by
// meaning, and it applies the realm palette.
public class SceneLightingPresenter : InitializableBehaviour
{
    private static readonly int SkyExposureId = Shader.PropertyToID("_Exposure");

    [SerializeField] private RealmPalette _palette;
    [SerializeField] private Light _starLight;
    [SerializeField] private Light _planetLight;
    [SerializeField] private Volume _gradingVolume;
    [SerializeField] private Image _sideDimLeft;
    [SerializeField] private Image _sideDimRight;
    [Tooltip("The King's renderer. Its material is unlit, so the hall's darkness dims it directly.")]
    [SerializeField] private Renderer _kingRenderer;

    [Header("Darkened hall")]
    [Range(0f, 1f), Tooltip("Share of the star, planet, ambient and fog left when the hall is fully dark.")]
    [SerializeField] private float _darkShare = 0.12f;
    [Tooltip("Real seconds the hall takes to light up again.")]
    [SerializeField] private float _restoreDuration = 0.5f;

    [Header("Kept lights")]
    [Tooltip("Kept lights made at the start. More are made when a death keeps more tiles lit.")]
    [FormerlySerializedAs("_maxKeptLights")]
    [SerializeField] private int _startingKeptLights = 8;
    [SerializeField] private float _keptLightHeight = 3f;
    [SerializeField] private float _keptSpotAngle = 40f;
    [SerializeField] private float _keptLightRange = 6f;

    private ArenaSpace _arenaSpace;
    private readonly List<Light> _keptLights = new();
    private float _darkness;
    private Coroutine _restore;
    // Copies, so dimming them never touches the material assets.
    private Material _skybox;
    private Material _originalSkybox;
    private float _skyExposure;
    private Material _kingMaterial;
    private Color _kingColor;

    public void Initialize(ArenaSpace arenaSpace)
    {
        _arenaSpace = arenaSpace;
        _originalSkybox = RenderSettings.skybox;
        _skybox = new Material(_originalSkybox);
        RenderSettings.skybox = _skybox;
        _skyExposure = _skybox.GetFloat(SkyExposureId);
        _kingMaterial = _kingRenderer.material;
        _kingColor = _kingMaterial.color;
        for (int i = 0; i < _startingKeptLights; i++) _keptLights.Add(CreateKeptLight(i));
        ApplyPalette();
        MarkInitialized();
    }

    private void OnDestroy()
    {
        if (_originalSkybox != null) RenderSettings.skybox = _originalSkybox;
        if (_skybox != null) Destroy(_skybox);
        if (_kingMaterial != null) Destroy(_kingMaterial);
    }

    // 0 is the palette's own light, 1 the darkest hall, with a light kept on each tile in keep.
    public void SetHallDarkness(float amount, ICollection<GridPosition> keep)
    {
        if (_restore != null) StopCoroutine(_restore);
        _restore = null;
        PlaceKeptLights(keep);
        SetDarkness(amount);
    }

    // Fades the hall back to the palette's own light.
    public void RestoreHall()
    {
        if (_restore != null) StopCoroutine(_restore);
        _restore = StartCoroutine(Restore());
    }

    private void ApplyPalette()
    {
        _gradingVolume.sharedProfile = _palette.GradingProfile;
        _starLight.color = _palette.StarColor;
        _planetLight.color = _palette.PlanetColor;
        RenderSettings.ambientMode = AmbientMode.Trilight;
        _sideDimLeft.color = _palette.SideDimColor;
        _sideDimRight.color = _palette.SideDimColor;
        foreach (Light kept in _keptLights) kept.color = _palette.KeptLightColor;
        SetDarkness(0f);
    }

    private void SetDarkness(float amount)
    {
        _darkness = Mathf.Clamp01(amount);
        float lit = 1f - _darkness * (1f - _darkShare);
        _starLight.intensity = _palette.StarIntensity * lit;
        _planetLight.intensity = _palette.PlanetIntensity * lit;
        RenderSettings.ambientSkyColor = _palette.AmbientSky * lit;
        RenderSettings.ambientEquatorColor = _palette.AmbientEquator * lit;
        RenderSettings.ambientGroundColor = _palette.AmbientGround * lit;
        RenderSettings.fogColor = _palette.FogColor * lit;
        _skybox.SetFloat(SkyExposureId, _skyExposure * lit);
        _kingMaterial.color = new Color(_kingColor.r * lit, _kingColor.g * lit, _kingColor.b * lit, _kingColor.a);
        foreach (Light kept in _keptLights) kept.intensity = _palette.KeptLightIntensity * _darkness;
    }

    private IEnumerator Restore()
    {
        float from = _darkness;
        float elapsed = 0f;
        while (elapsed < _restoreDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            SetDarkness(Mathf.Lerp(from, 0f, Mathf.Clamp01(elapsed / _restoreDuration)));
            yield return null;
        }
        SetDarkness(0f);
        foreach (Light kept in _keptLights) kept.enabled = false;
        _restore = null;
    }

    private void PlaceKeptLights(ICollection<GridPosition> keep)
    {
        int i = 0;
        foreach (GridPosition position in keep)
        {
            if (i == _keptLights.Count) _keptLights.Add(CreateKeptLight(i));
            Light kept = _keptLights[i++];
            kept.transform.position = _arenaSpace.GridToWorld(position) + Vector3.up * _keptLightHeight;
            kept.enabled = true;
        }
        for (; i < _keptLights.Count; i++) _keptLights[i].enabled = false;
    }

    private Light CreateKeptLight(int index)
    {
        var lightObject = new GameObject($"Kept Light {index}");
        lightObject.transform.SetParent(transform, false);
        lightObject.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
        Light kept = lightObject.AddComponent<Light>();
        kept.type = LightType.Spot;
        kept.spotAngle = _keptSpotAngle;
        kept.range = _keptLightRange;
        kept.shadows = LightShadows.None;
        kept.color = _palette.KeptLightColor;
        kept.enabled = false;
        return kept;
    }
}
