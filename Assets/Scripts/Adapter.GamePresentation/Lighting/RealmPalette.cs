using UnityEngine;
using UnityEngine.Rendering;

// Every colour and light value of one realm's look, applied as a whole.
[CreateAssetMenu(fileName = "Realm Palette", menuName = "Trial/Realm Palette")]
public class RealmPalette : ScriptableObject
{
    [Header("Star, the key light from above")]
    public Color StarColor = new Color(0.886f, 0.918f, 1f);
    public float StarIntensity = 1.1f;

    [Header("Planet, the light from below")]
    public Color PlanetColor = new Color(0.373f, 0.706f, 0.847f);
    public float PlanetIntensity = 0.35f;

    [Header("Nebula, the ambient light")]
    public Color AmbientSky = new Color(0.22f, 0.16f, 0.40f);
    public Color AmbientEquator = new Color(0.10f, 0.33f, 0.36f);
    public Color AmbientGround = new Color(0.04f, 0.10f, 0.15f);
    public Color FogColor = new Color(0.106f, 0.078f, 0.275f);

    [Header("Kept light on the tiles a death leaves lit")]
    public Color KeptLightColor = new Color(0.886f, 0.918f, 1f);
    public float KeptLightIntensity = 6f;

    [Header("Screen")]
    [Tooltip("Tonemapping, colour grading and vignette. Bloom is set per pipeline asset.")]
    public VolumeProfile GradingProfile;
    [Tooltip("The tint over the sides of a screen wider than the portrait column.")]
    public Color SideDimColor = new Color(0.04f, 0.05f, 0.16f, 0.62f);
}
