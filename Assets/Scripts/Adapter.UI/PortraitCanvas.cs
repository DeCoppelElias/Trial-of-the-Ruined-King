using UnityEngine;
using UnityEngine.UI;

// Keeps the canvas scaled to the portrait column, so the column is always the reference
// width in canvas units and the UI keeps its phone layout on any screen.
public class PortraitCanvas : InitializableBehaviour
{
    [SerializeField] private CanvasScaler _scaler;

    public void Initialize()
    {
        Match();
        MarkInitialized();
    }

    private void LateUpdate()
    {
        Match();
    }

    private void Match()
    {
        _scaler.matchWidthOrHeight = PortraitLayout.CanvasMatch(Screen.width, Screen.height);
    }
}
