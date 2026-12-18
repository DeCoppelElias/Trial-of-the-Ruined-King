using NUnit.Framework;

namespace Shared.Tests
{
    [TestFixture]
    public class PortraitLayoutTests
    {
        private const float Tolerance = 0.0001f;

        [Test]
        public void ColumnWidthShare_ScreenOfTheReferenceShape_IsTheWholeWidth()
        {
            Assert.AreEqual(1f, PortraitLayout.ColumnWidthShare(1080, 2160), Tolerance);
        }

        [Test]
        public void ColumnWidthShare_TallerPhone_IsTheWholeWidth()
        {
            Assert.AreEqual(1f, PortraitLayout.ColumnWidthShare(1080, 2340), Tolerance);
        }

        [Test]
        public void ColumnWidthShare_LandscapeScreen_IsHalfTheHeightOverTheWidth()
        {
            Assert.AreEqual(540f / 1920f, PortraitLayout.ColumnWidthShare(1920, 1080), Tolerance);
        }

        [Test]
        public void ColumnWidthShare_PortraitTablet_IsNarrowerThanTheScreen()
        {
            Assert.AreEqual(1024f / 1536f, PortraitLayout.ColumnWidthShare(1536, 2048), Tolerance);
        }

        [Test]
        public void ColumnWidthShare_EmptyScreen_IsTheWholeWidth()
        {
            Assert.AreEqual(1f, PortraitLayout.ColumnWidthShare(0, 0), Tolerance);
        }

        [Test]
        public void CanvasMatch_PhoneScreen_MatchesWidth()
        {
            Assert.AreEqual(0f, PortraitLayout.CanvasMatch(1080, 2340), Tolerance);
        }

        [Test]
        public void CanvasMatch_ScreenWiderThanTheColumn_MatchesHeight()
        {
            Assert.AreEqual(1f, PortraitLayout.CanvasMatch(1920, 1080), Tolerance);
        }
    }
}
