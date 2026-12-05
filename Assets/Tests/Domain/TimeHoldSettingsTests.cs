using Domain.Models;
using NUnit.Framework;
using System;

namespace Domain.Tests
{
    [TestFixture]
    public class TimeHoldSettingsTests
    {
        [Test]
        public void KeepsItsLengths()
        {
            var holds = new TimeHoldSettings(0.2f, 0.3f);

            Assert.AreEqual(0.2f, holds.HitStop);
            Assert.AreEqual(0.3f, holds.DeathRamp);
        }

        [Test]
        public void ANegativeLength_IsRefused()
        {
            Assert.Throws<ArgumentException>(() => new TimeHoldSettings(-0.1f, 0.3f));
            Assert.Throws<ArgumentException>(() => new TimeHoldSettings(0.2f, -0.1f));
            Assert.Throws<ArgumentException>(() => new TimeHoldSettings(float.NaN, 0.3f));
        }
    }
}
