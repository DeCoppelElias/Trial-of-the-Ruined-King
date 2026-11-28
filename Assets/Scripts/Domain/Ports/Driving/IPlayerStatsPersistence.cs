namespace Domain.Ports.Driving
{
    public interface IPlayerStatsPersistence
    {
        void Save();
        void Load();
    }
}
