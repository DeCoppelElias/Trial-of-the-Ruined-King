namespace Domain.Ports.Driving
{
    public interface IGameStateService
    {
        void StartRun();
        void FinishIntro();
        void FinishDeath();
        void EndRun();
    }
}
