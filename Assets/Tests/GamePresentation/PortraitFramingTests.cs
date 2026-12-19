using NUnit.Framework;
using UnityEngine;

namespace GamePresentation.Tests
{
    [TestFixture]
    public class PortraitFramingTests
    {
        private const float Tolerance = 0.005f;
        private const float FieldOfView = 60f;
        private static readonly Quaternion Pitch = Quaternion.Euler(60f, 0f, 0f);
        private static readonly Rect PhoneBand = new Rect(0f, 0.22f, 1f, 0.53f);

        private GameObject _cameraObject;
        private Camera _camera;

        [SetUp]
        public void SetUp()
        {
            _cameraObject = new GameObject("Framing Test Camera");
            _camera = _cameraObject.AddComponent<Camera>();
            _camera.fieldOfView = FieldOfView;
            _camera.transform.rotation = Pitch;
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_cameraObject);
        }

        // Where the ground's corners land on screen, seen from position.
        private Rect Seen(Rect ground, float aspect, Vector3 position)
        {
            _camera.aspect = aspect;
            _camera.transform.position = position;
            float minX = float.MaxValue, minY = float.MaxValue, maxX = float.MinValue, maxY = float.MinValue;
            foreach (Vector2 corner in new[] { ground.min, ground.max, new Vector2(ground.xMin, ground.yMax), new Vector2(ground.xMax, ground.yMin) })
            {
                Vector3 point = _camera.WorldToViewportPoint(new Vector3(corner.x, 0f, corner.y));
                Assert.Greater(point.z, 0f, "A corner is behind the camera");
                minX = Mathf.Min(minX, point.x);
                maxX = Mathf.Max(maxX, point.x);
                minY = Mathf.Min(minY, point.y);
                maxY = Mathf.Max(maxY, point.y);
            }
            return Rect.MinMaxRect(minX, minY, maxX, maxY);
        }

        private Rect FitAndSee(Rect ground, float aspect, Rect band)
        {
            Vector3 position = PortraitFraming.Fit(ground, 0f, Pitch, FieldOfView, aspect, band);
            return Seen(ground, aspect, position);
        }

        private static void AssertInside(Rect seen, Rect band)
        {
            Assert.GreaterOrEqual(seen.xMin, band.xMin - Tolerance);
            Assert.LessOrEqual(seen.xMax, band.xMax + Tolerance);
            Assert.GreaterOrEqual(seen.yMin, band.yMin - Tolerance);
            Assert.LessOrEqual(seen.yMax, band.yMax + Tolerance);
        }

        [Test]
        public void Fit_WideGroundOnAPhone_FillsTheBandsWidth()
        {
            var ground = new Rect(-5f, -1f, 10f, 2f);
            Rect seen = FitAndSee(ground, 1080f / 2340f, PhoneBand);

            AssertInside(seen, PhoneBand);
            Assert.AreEqual(PhoneBand.xMin, seen.xMin, Tolerance);
            Assert.AreEqual(PhoneBand.xMax, seen.xMax, Tolerance);
        }

        [Test]
        public void Fit_DeepGroundOnAPhone_FillsTheBandsHeight()
        {
            var ground = new Rect(-1f, -5f, 2f, 10f);
            Rect seen = FitAndSee(ground, 1080f / 2340f, PhoneBand);

            AssertInside(seen, PhoneBand);
            Assert.AreEqual(PhoneBand.yMin, seen.yMin, Tolerance);
            Assert.AreEqual(PhoneBand.yMax, seen.yMax, Tolerance);
        }

        [Test]
        public void Fit_AnyGround_SitsOnTheBandsBottomAndCentredAcross()
        {
            var ground = new Rect(-2.5f, -3f, 6f, 7f);
            Rect seen = FitAndSee(ground, 1080f / 2340f, PhoneBand);

            AssertInside(seen, PhoneBand);
            Assert.AreEqual(PhoneBand.yMin, seen.yMin, Tolerance);
            Assert.AreEqual(PhoneBand.center.x, seen.center.x, Tolerance);
        }

        [Test]
        public void Fit_LandscapeScreen_KeepsTheGroundInsideTheColumn()
        {
            float share = 540f / 1920f;
            var column = new Rect(0.5f - share / 2f, 0.22f, share, 0.53f);
            var ground = new Rect(-2.5f, -3f, 6f, 7f);
            Rect seen = FitAndSee(ground, 1920f / 1080f, column);

            AssertInside(seen, column);
            Assert.AreEqual(column.center.x, seen.center.x, Tolerance);
        }
    }
}
