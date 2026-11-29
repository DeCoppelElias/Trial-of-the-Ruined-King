using Domain.Models;
using NUnit.Framework;
using System.Collections.Generic;

namespace Domain.Tests
{
    [TestFixture]
    public class GridPositionTests
    {
        [Test]
        public void SameCoordinates_AreEqual()
        {
            Assert.IsTrue(new GridPosition(2, 3) == new GridPosition(2, 3));
            Assert.IsFalse(new GridPosition(2, 3) != new GridPosition(2, 3));
        }

        [Test]
        public void DifferentCoordinates_AreNotEqual()
        {
            Assert.IsTrue(new GridPosition(2, 3) != new GridPosition(3, 2));
        }

        [Test]
        public void ChangingACopy_LeavesTheOriginal()
        {
            var original = new GridPosition(1, 1);
            var copy = original;

            copy.GridX = 5;

            Assert.AreEqual(1, original.GridX);
        }

        [Test]
        public void Default_IsTheOrigin()
        {
            Assert.AreEqual(new GridPosition(0, 0), default(GridPosition));
        }

        [Test]
        public void EqualPositions_FindTheSameSetEntry()
        {
            var set = new HashSet<GridPosition> { new GridPosition(1, 2) };

            Assert.IsTrue(set.Contains(new GridPosition(1, 2)));
        }
    }
}
