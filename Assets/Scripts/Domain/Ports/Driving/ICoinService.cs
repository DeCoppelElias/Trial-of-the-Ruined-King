using Domain.Models;
using System;

namespace Domain.Ports.Driving
{
    public interface ICoinService
    {
        int CoinCount { get; }

        event Action<Coin> OnCoinCreated;
        event Action<Coin> OnCoinRemoved;
    }
}
