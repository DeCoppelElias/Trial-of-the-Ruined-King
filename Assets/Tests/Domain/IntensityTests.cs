using Domain.Models;
using NUnit.Framework;
using System;
using System.Linq;

namespace Domain.Tests
{
    [TestFixture]
    public class IntensityTests
    {
        private static Intensity[] Roll(IntensityCycle cycle, float timeInCycle, int count = 2000)
        {
            var random = new RandomSource(7);
            return Enumerable.Range(0, count).Select(_ => cycle.At(timeInCycle, random)).ToArray();
        }

        [Test]
        public void TheFirstHalf_IsOnlyLightOrMedium_AndStartsLight()
        {
            var cycle = new IntensityCycle(20f, 1f);

            CollectionAssert.AreEqual(Enumerable.Repeat(Intensity.Light, 2000), Roll(cycle, 0f));
            CollectionAssert.DoesNotContain(Roll(cycle, 9.9f), Intensity.Heavy);
        }

        [Test]
        public void TheSecondHalf_IsOnlyMediumOrHeavy_AndStartsMedium()
        {
            var cycle = new IntensityCycle(20f, 1f);

            CollectionAssert.AreEqual(Enumerable.Repeat(Intensity.Medium, 2000), Roll(cycle, 10f));
            CollectionAssert.DoesNotContain(Roll(cycle, 19.9f), Intensity.Light);
        }

        [Test]
        public void TheHeavierChance_RisesToTheTopChance_ByTheEndOfAHalf()
        {
            var cycle = new IntensityCycle(20f, 0.6f);

            float medium = Roll(cycle, 9.99f).Count(intensity => intensity == Intensity.Medium) / 2000f;
            float heavy = Roll(cycle, 19.99f).Count(intensity => intensity == Intensity.Heavy) / 2000f;

            Assert.AreEqual(0.6f, medium, 0.05f);
            Assert.AreEqual(0.6f, heavy, 0.05f);
        }

        [Test]
        public void TheHeavierChance_RisesEvenly_WithinAHalf()
        {
            var cycle = new IntensityCycle(20f, 0.6f);

            float medium = Roll(cycle, 5f).Count(intensity => intensity == Intensity.Medium) / 2000f;
            float heavy = Roll(cycle, 15f).Count(intensity => intensity == Intensity.Heavy) / 2000f;

            Assert.AreEqual(0.3f, medium, 0.05f, "half the top chance halfway through the first half");
            Assert.AreEqual(0.3f, heavy, 0.05f, "half the top chance halfway through the second half");
        }

        [Test]
        public void AtTheEndOfTheCycle_TheWaveIsTheHeavyIntensityPeak()
        {
            var cycle = new IntensityCycle(20f, 0f);

            Assert.IsTrue(cycle.IsPeak(20f));
            Assert.IsFalse(cycle.IsPeak(19.99f));
            CollectionAssert.AreEqual(Enumerable.Repeat(Intensity.Heavy, 2000), Roll(cycle, 25f));
        }

        [Test]
        public void ACycleOfNoLength_MakesEveryWaveAPeak()
        {
            Assert.IsTrue(new IntensityCycle(0f, 0.6f).IsPeak(0f));
        }

        [Test]
        public void IntensityCycle_WithABrokenValue_Throws()
        {
            Assert.Throws<ArgumentException>(() => new IntensityCycle(-1f, 0.6f));
            Assert.Throws<ArgumentException>(() => new IntensityCycle(float.NaN, 0.6f));
            Assert.Throws<ArgumentException>(() => new IntensityCycle(25f, 1.5f));
        }

        [Test]
        public void TheBurstTop_GrowsWithDifficulty()
        {
            var bursts = new BurstSettings(2, 4, 0.1f, 0.5f, 0.375f);

            Assert.AreEqual(2, bursts.TopAt(0f));
            Assert.AreEqual(3, bursts.TopAt(0.5f));
            Assert.AreEqual(4, bursts.TopAt(1f));
        }

        [Test]
        public void ALightBurst_IsOneAttack_AndAHeavyOneTheTop()
        {
            var bursts = new BurstSettings(2, 4, 0.1f, 0.5f, 0.375f);
            var random = new RandomSource(1);

            Assert.AreEqual(1, bursts.SizeFor(Intensity.Light, 1f, random));
            Assert.AreEqual(2, bursts.SizeFor(Intensity.Heavy, 0f, random));
            Assert.AreEqual(4, bursts.SizeFor(Intensity.Heavy, 1f, random));
        }

        [Test]
        public void AMediumBurst_TakesTheMiddle_OrRollsBetweenTheTwoMiddleSizes()
        {
            var bursts = new BurstSettings(2, 4, 0.1f, 0.5f, 0.375f);
            var random = new RandomSource(1);

            Assert.AreEqual(2, bursts.SizeFor(Intensity.Medium, 0.5f, random), "the middle of 1 to 3");
            var atTop = Enumerable.Range(0, 200).Select(_ => bursts.SizeFor(Intensity.Medium, 1f, random)).Distinct().OrderBy(size => size);
            CollectionAssert.AreEqual(new[] { 2, 3 }, atTop, "the middle of 1 to 4");
        }

        [Test]
        public void AHeavyBurst_TakesItsOffsetsFromTheShortEnd()
        {
            var bursts = new BurstSettings(2, 4, 0.1f, 0.5f, 0.375f);
            var random = new RandomSource(1);

            for (int i = 0; i < 200; i++)
            {
                float heavy = bursts.OffsetFor(Intensity.Heavy, random);
                Assert.That(heavy, Is.InRange(0.1f, 0.25f));
                float medium = bursts.OffsetFor(Intensity.Medium, random);
                Assert.That(medium, Is.InRange(0.1f, 0.5f));
            }
        }

        [Test]
        public void BurstSettings_WithABrokenValue_Throws()
        {
            Assert.Throws<ArgumentException>(() => new BurstSettings(0, 4, 0.1f, 0.5f, 0.375f));
            Assert.Throws<ArgumentException>(() => new BurstSettings(2, 0, 0.1f, 0.5f, 0.375f));
            Assert.Throws<ArgumentException>(() => new BurstSettings(2, 4, 0.5f, 0.1f, 0.375f));
            Assert.Throws<ArgumentException>(() => new BurstSettings(2, 4, -0.1f, 0.5f, 0.375f));
            Assert.Throws<ArgumentException>(() => new BurstSettings(2, 4, 0.1f, 0.5f, 1.5f));
        }
    }
}
