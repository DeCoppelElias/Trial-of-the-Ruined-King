using UnityEngine;

// The portrait column every screen is laid out in: as wide as a screen of the reference
// shape, centred, and the whole screen on anything narrower.
public static class PortraitLayout
{
    // Width over height of the screen the game is designed for, 1080 by 2160.
    public const float ReferenceAspect = 0.5f;

    // The share of the screen's width the column covers.
    public static float ColumnWidthShare(float screenWidth, float screenHeight)
    {
        if (screenWidth <= 0f || screenHeight <= 0f) return 1f;
        return Mathf.Min(1f, screenHeight * ReferenceAspect / screenWidth);
    }
}
