using Domain.Models;
using System;

namespace Domain.Ports.Driving
{
    public interface ICoinService
    {
        int CoinCount { get; }

        event Action<Coin> OnCoinCreated;
        // Fires just before OnCoinRemoved, for a coin the player picked up. A coin
        // cleared with the run is removed without it.
        event Action<Coin> OnCoinCollected;
        event Action<Coin> OnCoinRemoved;
    }
}
