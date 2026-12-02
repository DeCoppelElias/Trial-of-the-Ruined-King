using System;

namespace Domain.Models
{
    // A spear's flight over the arena as an attack asset holds it, in tiles.
    [Serializable]
    public class SpearFlight
    {
        // From tail to tip. Must match the model.
        public float Length;

        // From the arena's edge to the tip when the Impact starts.
        public float DistanceBeforeArena;

        // From the arena's edge to the tail when the Impact ends.
        public float DistanceAfterArena;

        public SpearFlight(float length, float distanceBeforeArena, float distanceAfterArena)
        {
            if (!(length > 0f) || float.IsInfinity(length))
                throw new ArgumentException("A spear's length must be a number above 0");
            if (!(distanceBeforeArena >= 0f) || float.IsInfinity(distanceBeforeArena))
                throw new ArgumentException("A spear's distance before the arena must be a number of at least 0");
            if (!(distanceAfterArena >= 0f) || float.IsInfinity(distanceAfterArena))
                throw new ArgumentException("A spear's distance after the arena must be a number of at least 0");

            Length = length;
            DistanceBeforeArena = distanceBeforeArena;
            DistanceAfterArena = distanceAfterArena;
        }

        public bool Matches(SpearFlight other)
        {
            return Length == other.Length && DistanceBeforeArena == other.DistanceBeforeArena &&
                   DistanceAfterArena == other.DistanceAfterArena;
        }
    }
}
