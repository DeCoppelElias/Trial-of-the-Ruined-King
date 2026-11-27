using UnityEngine;

public abstract class InitializableBehaviour : MonoBehaviour
{
    public bool IsInitialized { get; private set; }

    protected void MarkInitialized()
    {
        IsInitialized = true;
    }
}
