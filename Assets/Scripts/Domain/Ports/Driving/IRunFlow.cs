using Domain.Models;

namespace Domain.Ports.Driving
{
    public interface IRunFlow
    {
        void Move(GridDirection direction);
    }
}
