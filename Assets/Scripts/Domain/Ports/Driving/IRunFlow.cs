using Domain.Models;

namespace Domain.Ports.Driving
{
    public interface IRunFlow
    {
        void Start();
        void End();
        void AllowMovement();
        void Move(GridDirection direction);
    }
}
