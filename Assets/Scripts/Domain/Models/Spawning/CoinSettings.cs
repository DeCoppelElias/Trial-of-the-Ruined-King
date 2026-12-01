using System;

namespace Domain.Models
{
    public sealed class CoinSettings
    {
        // Game time with no coin on the arena before the next one is placed.
        public float Cooldown { get; }
        public float MinDistanceFromPlayer { get; }
        public int GoldValue { get; }

        public CoinSettings(float cooldown, float minDistanceFromPlayer, int goldValue)
        {
            if (!(cooldown > 0f)) throw new ArgumentException("The coin cooldown must be above 0");
            if (!(minDistanceFromPlayer >= 0f)) throw new ArgumentException("The coin distance cannot be negative");
            if (goldValue < 0) throw new ArgumentException("A coin cannot be worth less than 0 gold");

            Cooldown = cooldown;
            MinDistanceFromPlayer = minDistanceFromPlayer;
            GoldValue = goldValue;
        }
    }
}
