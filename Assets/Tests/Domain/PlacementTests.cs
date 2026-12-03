using Domain.Models;
using NUnit.Framework;

namespace Domain.Tests
{
    [TestFixture]
    public class PlacementTests
    {
        private readonly RectangleArena _arena = new RectangleArena(3, 4);

        [TestCase(SpearDirection.LeftToRight, 3, true)]
        [TestCase(SpearDirection.RightToLeft, 4, false)]
        [TestCase(SpearDirection.BottomToTop, 2, true)]
        [TestCase(SpearDirection.TopToBottom, 3, false)]
        [TestCase(SpearDirection.LeftToRight, -1, false)]
        [TestCase((SpearDirection)7, 0, false)]
        public void Spear_FitsIn_WhenItsLineIsOnTheArena(SpearDirection direction, int line, bool fits)
        {
            Assert.AreEqual(fits, new SpearPlacement(direction, line).FitsIn(_arena));
        }

        [TestCase(SpearDirection.LeftToRight, true)]
        [TestCase(SpearDirection.RightToLeft, true)]
        [TestCase(SpearDirection.BottomToTop, false)]
        [TestCase(SpearDirection.TopToBottom, false)]
        public void Spear_AlongRow_ForLeftAndRight(SpearDirection direction, bool alongRow)
        {
            Assert.AreEqual(alongRow, new SpearPlacement(direction, 0).AlongRow);
        }

        [TestCase(2, 3, true)]
        [TestCase(3, 0, false)]
        [TestCase(0, -1, false)]
        public void Hammer_FitsIn_WhenItsMiddleIsOnTheArena(int x, int y, bool fits)
        {
            var placement = new HammerPlacement(new GridPosition(x, y), HorizontalDirection.LeftToRight);

            Assert.AreEqual(fits, placement.FitsIn(_arena));
        }

        [Test]
        public void Copy_StaysAsItWas_WhenTheOriginalChanges()
        {
            var spear = new SpearPlacement(SpearDirection.LeftToRight, 1);
            var hammer = new HammerPlacement(new GridPosition(0, 0), HorizontalDirection.LeftToRight);
            var spearCopy = (SpearPlacement)spear.Copy();
            var hammerCopy = (HammerPlacement)hammer.Copy();

            spear.Line = 3;
            hammer.Middle = new GridPosition(2, 2);

            Assert.AreEqual(1, spearCopy.Line);
            Assert.AreEqual(new GridPosition(0, 0), hammerCopy.Middle);
        }
    }
}
