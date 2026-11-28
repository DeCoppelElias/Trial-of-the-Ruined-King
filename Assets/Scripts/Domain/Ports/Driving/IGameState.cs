using Domain.Models;
using System;

namespace Domain.Ports.Driving
{
    public interface IGameState
    {
        GameState CurrentState { get; }
        event Action<GameState, GameState> OnStateChanged;
    }
}
