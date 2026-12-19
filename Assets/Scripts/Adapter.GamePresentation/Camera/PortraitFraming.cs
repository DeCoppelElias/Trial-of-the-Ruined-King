using UnityEngine;

// Where a perspective camera of fixed rotation and field of view stands so a rectangle on
// the ground is as large as fits in a band of the screen, its near edge on the band's bottom.
// The rotation must have no roll and no yaw, and the band must be centred left to right, so
// the ground stays centred left to right.
public static class PortraitFraming
{
    private const int Steps = 60;

    // ground is in world x and z, at world height groundHeight. band is in viewport units.
    public static Vector3 Fit(Rect ground, float groundHeight, Quaternion rotation, float verticalFov,
        float aspect, Rect band)
    {
        var view = new View(rotation, verticalFov, aspect);
        Vector3 centre = new Vector3(ground.center.x, groundHeight, ground.center.y);
        float size = Mathf.Max(ground.width, ground.height, 0.01f);

        float near = size * 0.01f, far = size * 1000f;
        for (int i = 0; i < Steps; i++)
        {
            float distance = (near + far) * 0.5f;
            if (Fits(view, ground, groundHeight, Place(view, ground, groundHeight, centre, distance, band), band)) far = distance;
            else near = distance;
        }
        return Place(view, ground, groundHeight, centre, far, band);
    }

    // The position at distance from the centre whose view puts the ground's bottom on the band's.
    private static Vector3 Place(View view, Rect ground, float groundHeight, Vector3 centre, float distance, Rect band)
    {
        float low = -distance * 4f, high = distance * 4f;
        for (int i = 0; i < Steps; i++)
        {
            float shift = (low + high) * 0.5f;
            Rect seen = view.Project(ground, groundHeight, centre - view.Forward * distance + view.Up * shift);
            // Raising the camera lowers the ground on screen.
            if (seen.yMin > band.yMin) low = shift;
            else high = shift;
        }
        return centre - view.Forward * distance + view.Up * ((low + high) * 0.5f);
    }

    private static bool Fits(View view, Rect ground, float groundHeight, Vector3 position, Rect band)
    {
        Rect seen = view.Project(ground, groundHeight, position);
        return seen.width <= band.width && seen.yMax <= band.yMax && !float.IsInfinity(seen.width);
    }

    private readonly struct View
    {
        public readonly Vector3 Forward;
        public readonly Vector3 Up;
        private readonly Vector3 _right;
        private readonly float _tanHalfHeight;
        private readonly float _tanHalfWidth;

        public View(Quaternion rotation, float verticalFov, float aspect)
        {
            Forward = rotation * Vector3.forward;
            Up = rotation * Vector3.up;
            _right = rotation * Vector3.right;
            _tanHalfHeight = Mathf.Tan(verticalFov * 0.5f * Mathf.Deg2Rad);
            _tanHalfWidth = _tanHalfHeight * aspect;
        }

        // The ground's corners in viewport units, or an infinite rect when one is behind the camera.
        public Rect Project(Rect ground, float groundHeight, Vector3 position)
        {
            float minX = float.MaxValue, minY = float.MaxValue, maxX = float.MinValue, maxY = float.MinValue;
            foreach (Vector2 corner in new[] { ground.min, ground.max, new Vector2(ground.xMin, ground.yMax), new Vector2(ground.xMax, ground.yMin) })
            {
                Vector3 offset = new Vector3(corner.x, groundHeight, corner.y) - position;
                float depth = Vector3.Dot(offset, Forward);
                if (depth <= 0f) return Rect.MinMaxRect(float.NegativeInfinity, float.NegativeInfinity, float.PositiveInfinity, float.PositiveInfinity);
                float x = 0.5f + Vector3.Dot(offset, _right) / depth / (2f * _tanHalfWidth);
                float y = 0.5f + Vector3.Dot(offset, Up) / depth / (2f * _tanHalfHeight);
                minX = Mathf.Min(minX, x);
                maxX = Mathf.Max(maxX, x);
                minY = Mathf.Min(minY, y);
                maxY = Mathf.Max(maxY, y);
            }
            return Rect.MinMaxRect(minX, minY, maxX, maxY);
        }
    }
}
