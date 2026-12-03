using Domain.Models;
using NUnit.Framework;
using System;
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

        private SpearPattern Row(SpearDirection direction = SpearDirection.LeftToRight,
            float hitWidth = TestSettings.HitWidth)
        {
            return new SpearPattern(new SpearPlacement(direction, 0), TestSettings.Flight, hitWidth, _arena);
        }

        private static GridPosition[] Tiles(params int[] xs)
        {
            return xs.Select(x => new GridPosition(x, 0)).ToArray();
        }

        [Test]
        public void Spear_TipFliesFromBeforeTheArenaToAfterIt()
        {
            SpearPattern pattern = Row();

            Assert.AreEqual(-1.5f, pattern.TipAt(0f), 1e-4f, "edge at -0.5, one tile before it");
            Assert.AreEqual(2.5f, pattern.TipAt(0.5f), 1e-4f);
            Assert.AreEqual(6.5f, pattern.TipAt(1f), 1e-4f, "edge at 4.5, one tile after it, one tile long");
        }

        [Test]
        public void Spear_OutsideTheArena_HurtsNothing()
        {
            CollectionAssert.IsEmpty(Row().GetDangerTiles(0, 0f));
            CollectionAssert.IsEmpty(Row().GetDangerTiles(0, 0.15f));
            CollectionAssert.IsEmpty(Row().GetDangerTiles(0, 0.85f));
            CollectionAssert.IsEmpty(Row().GetDangerTiles(0, 1f));
        }

        [Test]
        public void Spear_HurtsATile_FromTheTipEnteringItsHitWidthUntilTheTailLeaves()
        {
            CollectionAssert.AreEqual(Tiles(0), Row().GetDangerTiles(0, 0.16f), "tip at -0.22");
            CollectionAssert.AreEqual(Tiles(0, 1), Row().GetDangerTiles(0, 0.3f), "tip at 0.9, tail at -0.1");
            CollectionAssert.AreEqual(Tiles(1), Row().GetDangerTiles(0, 0.4f), "tip at 1.7, tail at 0.7");
            CollectionAssert.AreEqual(Tiles(3, 4), Row().GetDangerTiles(0, 0.66f), "tip at 3.78, tail at 2.78");
            CollectionAssert.AreEqual(Tiles(4), Row().GetDangerTiles(0, 0.83f), "tail at 4.14");
        }

        [Test]
        public void Spear_HitWidthOfZero_HurtsWhileItIsOverTheCentre()
        {
            SpearPattern pattern = Row(hitWidth: 0f);

            CollectionAssert.IsEmpty(pattern.GetDangerTiles(0, 0.18f), "tip at -0.06");
            CollectionAssert.AreEqual(Tiles(0), pattern.GetDangerTiles(0, 0.19f), "tip at 0.02");
            CollectionAssert.AreEqual(Tiles(1), pattern.GetDangerTiles(0, 0.32f), "tip at 1.06, tail at 0.06");
        }

        [Test]
        public void Spear_HitWidthOfOne_HurtsWhileItIsAnywhereOnTheTile()
        {
            SpearPattern pattern = Row(hitWidth: 1f);

            CollectionAssert.IsEmpty(pattern.GetDangerTiles(0, 0.12f), "tip at -0.54");
            CollectionAssert.AreEqual(Tiles(0), pattern.GetDangerTiles(0, 0.13f), "tip at -0.46");
            CollectionAssert.AreEqual(Tiles(0, 1), pattern.GetDangerTiles(0, 0.36f), "tip at 1.38, tail at 0.38");
        }

        [Test]
        public void Spear_RightToLeft_StartsOnTheLastTile()
        {
            SpearPattern pattern = Row(SpearDirection.RightToLeft);

            CollectionAssert.AreEqual(Tiles(4), pattern.GetDangerTiles(0, 0.2f));
            CollectionAssert.AreEqual(Tiles(0), pattern.GetDangerTiles(0, 0.8f));
            Assert.AreEqual(new GridPosition(4, 0), pattern.FirstTile);
            Assert.AreEqual((-1, 0), (pattern.DirectionX, pattern.DirectionY));
        }

        [TestCase(SpearDirection.BottomToTop, 0, 1)]
        [TestCase(SpearDirection.TopToBottom, 4, -1)]
        public void Spear_Vertical_FliesAlongItsColumn(SpearDirection direction, int firstY, int stepY)
        {
            var pattern = new SpearPattern(new SpearPlacement(direction, 2), TestSettings.Flight, TestSettings.HitWidth, _arena);

            CollectionAssert.AreEqual(new[] { new GridPosition(2, firstY) }, pattern.GetDangerTiles(0, 0.2f));
            CollectionAssert.AreEqual(new[] { new GridPosition(2, 4 - firstY) }, pattern.GetDangerTiles(0, 0.8f));
            Assert.AreEqual(new GridPosition(2, firstY), pattern.FirstTile);
            Assert.AreEqual((0, stepY), (pattern.DirectionX, pattern.DirectionY));
        }

        [Test]
        public void Spear_AMissingFirstTile_LeavesTheFlightAsItIs()
        {
            var arena = new ArenaWithMissingTiles(5, 5, new GridPosition(0, 0));
            var pattern = new SpearPattern(new SpearPlacement(SpearDirection.LeftToRight, 0), TestSettings.Flight, TestSettings.HitWidth, arena);

            Assert.AreEqual(-1.5f, pattern.TipAt(0f), 1e-4f);
            CollectionAssert.AreEqual(Tiles(1), pattern.GetDangerTiles(0, 0.4f));
        }

        [Test]
        public void Spear_IsClearOfTheArena_OnceItsTailPassesTheEdge()
        {
            Assert.AreEqual(0.875f, Row().ClearOfArenaProgress, 1e-4f, "tip at 5.5, tail at 4.5");
        }

        [Test]
        public void Spear_ImpactTilesAndArea_AreTheWholeRow()
        {
            CollectionAssert.AreEquivalent(Tiles(0, 1, 2, 3, 4), Row().GetImpactTiles(0).ToList());
            CollectionAssert.AreEquivalent(Tiles(0, 1, 2, 3, 4), Row().GetAffectedArea().ToList());
        }

        [TestCase(0f, 1f, 1f)]
        [TestCase(-1f, 1f, 1f)]
        [TestCase(float.NaN, 1f, 1f)]
        [TestCase(float.PositiveInfinity, 1f, 1f)]
        [TestCase(1f, -0.1f, 1f)]
        [TestCase(1f, float.PositiveInfinity, 1f)]
        [TestCase(1f, 1f, -0.1f)]
        [TestCase(1f, 1f, float.NaN)]
        public void SpearFlight_ABrokenOne_Throws(float length, float before, float after)
        {
            Assert.Throws<ArgumentException>(() => new SpearFlight(length, before, after));
        }

        [Test]
        public void SpearFlight_WithNoDistances_IsAllowed()
        {
            Assert.DoesNotThrow(() => new SpearFlight(1f, 0f, 0f));
        }
    }
}
