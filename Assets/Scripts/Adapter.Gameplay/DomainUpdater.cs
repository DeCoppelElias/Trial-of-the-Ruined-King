using Domain.Ports.Driving;
using UnityEngine;

// Copies the clock's speed into Time.timeScale so Unity's scaled time follows game time,
// and runs first so other scripts see this frame's state.
[DefaultExecutionOrder(-100)]
public class DomainUpdater : InitializableBehaviour
{
    private ITimeService _timeService;

    public void Initialize(ITimeService timeService)
    {
        _timeService = timeService;
        MarkInitialized();
    }

    private void Update()
    {
        _timeService.Advance(Time.unscaledDeltaTime);
        Time.timeScale = _timeService.Speed;
    }

    // Time.timeScale outlives the scene, so a run left at speed 0 would freeze whatever loads next.
    private void OnDestroy()
    {
        Time.timeScale = 1f;
    }
}
