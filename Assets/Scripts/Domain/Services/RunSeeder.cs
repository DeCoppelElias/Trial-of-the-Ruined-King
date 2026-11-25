using Domain.Models;
using Domain.Ports.Driven;

namespace Domain.Services
{
    public class RunSeeder
    {
        private readonly RandomSource _runRandom;
        private readonly ILogger _logger;
        private readonly int? _fixedSeed;

        public RunSeeder(RandomSource runRandom, ILogger logger, int? fixedSeed = null)
        {
            _runRandom = runRandom;
            _logger = logger;
            _fixedSeed = fixedSeed;
        }

        public void Reseed()
        {
            int seed = _fixedSeed ?? RandomSource.NewSeed();
            _runRandom.Reseed(seed);
            _logger.LogInfo($"Run seed: {seed}");
        }
    }
}
