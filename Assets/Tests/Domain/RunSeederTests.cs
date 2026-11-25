using Domain.Models;
using Domain.Services;
using NUnit.Framework;

namespace Domain.Tests
{
    [TestFixture]
    public class RunSeederTests
    {
        private RandomSource _runRandom;
        private RecordingLogger _logger;

        [SetUp]
        public void SetUp()
        {
            _runRandom = new RandomSource(1);
            _logger = new RecordingLogger();
        }

        [Test]
        public void StartingARun_ReseedsWithTheFixedSeed()
        {
            var seeder = new RunSeeder(_runRandom, _logger, 42);
            _runRandom.Range(0, 100);

            seeder.Reseed();

            Assert.AreEqual(42, _runRandom.Seed);
            Assert.AreEqual(new RandomSource(42).Range(0, 100), _runRandom.Range(0, 100));
        }

        [Test]
        public void EachRun_RestartsTheSequence()
        {
            var seeder = new RunSeeder(_runRandom, _logger, 42);

            seeder.Reseed();
            int firstRun = _runRandom.Range(0, 1000);
            seeder.Reseed();

            Assert.AreEqual(firstRun, _runRandom.Range(0, 1000));
        }

        [Test]
        public void StartingARun_LogsTheSeed()
        {
            var seeder = new RunSeeder(_runRandom, _logger, 42);

            seeder.Reseed();

            Assert.That(_logger.Infos, Has.Some.Contains("42"));
        }

        [Test]
        public void WithoutAFixedSeed_EachRunGetsANewSeed()
        {
            var seeder = new RunSeeder(_runRandom, _logger);

            seeder.Reseed();
            int first = _runRandom.Seed;
            seeder.Reseed();

            Assert.AreNotEqual(first, _runRandom.Seed);
        }
    }
}
