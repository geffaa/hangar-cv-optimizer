using HangarDashboard.Models;

namespace HangarDashboard.Services;

/// <summary>
/// Drawing helper only: finds where to put the line between two aircraft that
/// are too close. Whether they are too close, and the distance shown, always
/// comes from the backend.
/// </summary>
public static class FloorGeometry
{
    public static (Point A, Point B) ClosestPoints(AircraftFootprint first, AircraftFootprint second)
    {
        var a = Corners(first);
        var b = Corners(second);
        var best = (A: a[0], B: b[0]);
        var bestDistance = double.MaxValue;

        void Consider(Point p, Point q)
        {
            var d = Math.Pow(p.X - q.X, 2) + Math.Pow(p.Y - q.Y, 2);
            if (d < bestDistance) (bestDistance, best) = (d, (p, q));
        }

        for (var i = 0; i < 4; i++)
        for (var j = 0; j < 4; j++)
        {
            Consider(a[i], OnSegment(a[i], b[j], b[(j + 1) % 4]));
            Consider(OnSegment(b[i], a[j], a[(j + 1) % 4]), b[i]);
        }
        return best;
    }

    private static Point[] Corners(AircraftFootprint f)
    {
        var (sin, cos) = Math.SinCos(f.RotationDeg * Math.PI / 180);
        Point Corner(double x, double y) =>
            new(f.Center.X + x * cos - y * sin, f.Center.Y + x * sin + y * cos);
        var (l, w) = (f.LengthM / 2, f.WingspanM / 2);
        return [Corner(-l, -w), Corner(l, -w), Corner(l, w), Corner(-l, w)];
    }

    private static Point OnSegment(Point p, Point s, Point e)
    {
        var (dx, dy) = (e.X - s.X, e.Y - s.Y);
        var t = Math.Clamp(((p.X - s.X) * dx + (p.Y - s.Y) * dy) / (dx * dx + dy * dy), 0, 1);
        return new(s.X + t * dx, s.Y + t * dy);
    }
}
