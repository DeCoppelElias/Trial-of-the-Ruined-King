using Domain.Models;
using NUnit.Framework;
using System.Linq;

namespace Domain.Tests
{
    [TestFixture]
    public class AttackPatternTests
    {
        private IArena _arena;

        [SetUp]
        public void SetUp()
        {
            _arena = new RectangleArena(5, 5);
        }

        [Test]
        public void InstantPattern_HurtsAllItsTiles_ThroughoutTheImpact()
        {
            var pattern = new InstantAreaPattern(new GridPosition(2, 2), _arena);

            CollectionAssert.AreEqual(new[] { new GridPosition(2, 2) }, pattern.GetDangerTiles(0, 0f).ToList());
            CollectionAssert.AreEqual(new[] { new GridPosition(2, 2) }, pattern.GetDangerTiles(0, 1f).ToList());
        }

        [Test]
        public void InstantPattern_ImpactTilesAndArea_AreItsTiles()
        {
            var pattern = new InstantAreaPattern(new GridPosition(2, 2), _arena);

            CollectionAssert.AreEqual(new[] { new GridPosition(2, 2) }, pattern.GetImpactTiles(0).ToList());
            CollectionAssert.AreEqual(new[] { new GridPosition(2, 2) }, pattern.GetAffectedArea().ToList());
        }

        [Test]
        public void ProgressivePattern_StartsOnTheFirstTile()
        {
            var pattern = new LinearProgressivePattern(0, HorizontalDirection.LeftToRight, _arena);

            CollectionAssert.AreEqual(new[] { new GridPosition(0, 0) }, pattern.GetDangerTiles(0, 0f).ToList());
        }

        [Test]
        public void ProgressivePattern_EndsOnTheLastTile()
        {
            var pattern = new LinearProgressivePattern(0, HorizontalDirection.LeftToRight, _arena);

            CollectionAssert.AreEqual(new[] { new GridPosition(4, 0) }, pattern.GetDangerTiles(0, 1f).ToList());
        }

        [Test]
        public void ProgressivePattern_ProgressesThroughTiles()
        {
            var pattern = new LinearProgressivePattern(0, HorizontalDirection.LeftToRight, _arena);

            Assert.AreEqual(new GridPosition(1, 0), pattern.GetDangerTiles(0, 0.25f).First());
            Assert.AreEqual(new GridPosition(2, 0), pattern.GetDangerTiles(0, 0.5f).First());
            Assert.AreEqual(new GridPosition(3, 0), pattern.GetDangerTiles(0, 0.75f).First());
            Assert.AreEqual(new GridPosition(4, 0), pattern.GetDangerTiles(0, 1f).First());
        }

        [Test]
        public void ProgressivePattern_RightToLeft_ReversesDirection()
        {
            var pattern = new LinearProgressivePattern(0, HorizontalDirection.RightToLeft, _arena);

            Assert.AreEqual(new GridPosition(4, 0), pattern.GetDangerTiles(0, 0f).First());
            Assert.AreEqual(new GridPosition(0, 0), pattern.GetDangerTiles(0, 1f).First());
        }

        [Test]
        public void ProgressivePattern_Vertical_BottomToTop()
        {
            var pattern = new LinearProgressivePattern(0, VerticalDirection.BottomToTop, _arena);

            Assert.AreEqual(new GridPosition(0, 0), pattern.GetDangerTiles(0, 0f).First());
            Assert.AreEqual(new GridPosition(0, 4), pattern.GetDangerTiles(0, 1f).First());
        }

        [Test]
        public void ProgressivePattern_Vertical_TopToBottom()
        {
            var pattern = new LinearProgressivePattern(0, VerticalDirection.TopToBottom, _arena);

            Assert.AreEqual(new GridPosition(0, 4), pattern.GetDangerTiles(0, 0f).First());
            Assert.AreEqual(new GridPosition(0, 0), pattern.GetDangerTiles(0, 1f).First());
        }

        [Test]
        public void ProgressivePattern_ImpactTilesAndArea_AreTheWholeRow()
        {
            var pattern = new LinearProgressivePattern(0, HorizontalDirection.LeftToRight, _arena);
            var row = Enumerable.Range(0, 5).Select(x => new GridPosition(x, 0)).ToList();

            CollectionAssert.AreEquivalent(row, pattern.GetImpactTiles(0).ToList());
            CollectionAssert.AreEquivalent(row, pattern.GetAffectedArea().ToList());
        }
    }
}
