using System.Globalization;

namespace AstraVisual.Sample;

/// <summary>
/// Draws SVG paths that look hand drawn, the way the board draws its outlines: a rectangle, a circle and a line whose
/// points wander a little. The wander comes from a seed, so the same shape is drawn the same way each time.
/// </summary>
public static class Sketch
{
    /// <summary>A rectangle from its top left corner, as the d of a path, with each side bowing a little.</summary>
    public static string Rectangle(double x, double y, double width, double height, int seed, double wobble = 1.5)
    {
        var corners = new[] { (x, y), (x + width, y), (x + width, y + height), (x, y + height) };
        var points = corners.Select((corner, i) => (X: corner.Item1 + Noise(seed, i * 2) * wobble, Y: corner.Item2 + Noise(seed, i * 2 + 1) * wobble)).ToList();
        var path = $"M {N(points[0].X)} {N(points[0].Y)}";

        for (var i = 0; i < 4; i++)
        {
            var from = points[i];
            var to = points[(i + 1) % 4];
            var (controlX, controlY) = Bowed(from.X, from.Y, to.X, to.Y, Noise(seed, 10 + i) * wobble * 1.5);

            path += $" Q {N(controlX)} {N(controlY)} {N(to.X)} {N(to.Y)}";
        }

        return path + " Z";
    }

    /// <summary>A circle around its centre, as the d of a path, with its radius wandering a little.</summary>
    public static string Circle(double cx, double cy, double r, int seed, double wobble = 1.2)
    {
        var steps = 8;
        var points = Enumerable.Range(0, steps).Select(i =>
        {
            var angle = Math.PI * 2 * i / steps - Math.PI / 2;
            var radius = r + Noise(seed, i) * wobble;

            return (X: cx + Math.Cos(angle) * radius, Y: cy + Math.Sin(angle) * radius);
        }).ToList();
        var path = $"M {N(points[0].X)} {N(points[0].Y)}";

        for (var i = 1; i <= steps; i++)
        {
            var to = points[i % steps];
            var radius = r + Noise(seed, 20 + i) * wobble;

            path += $" A {N(radius)} {N(radius)} 0 0 1 {N(to.X)} {N(to.Y)}";
        }

        return path + " Z";
    }

    /// <summary>A line between two points, as the d of a path, bowing a little to one side.</summary>
    public static string Line(double x1, double y1, double x2, double y2, int seed, double wobble = 1.5)
    {
        var (controlX, controlY) = Bowed(x1, y1, x2, y2, Noise(seed, 0) * wobble * 2);

        return $"M {N(x1)} {N(y1)} Q {N(controlX)} {N(controlY)} {N(x2)} {N(y2)}";
    }

    // The control point of a side: its middle, pushed sideways by the bow.
    private static (double X, double Y) Bowed(double x1, double y1, double x2, double y2, double bow)
    {
        var length = Math.Max(Math.Sqrt((x2 - x1) * (x2 - x1) + (y2 - y1) * (y2 - y1)), 0.001);
        var normalX = -(y2 - y1) / length;
        var normalY = (x2 - x1) / length;

        return ((x1 + x2) / 2 + normalX * bow, (y1 + y2) / 2 + normalY * bow);
    }

    // A number between -1 and 1 that is always the same for a seed and a place in the shape.
    private static double Noise(int seed, int at)
    {
        var hash = unchecked((uint)(seed * 374761393 + at * 668265263));

        hash = unchecked((hash ^ (hash >> 13)) * 1274126177);
        hash ^= hash >> 16;

        return hash % 2001 / 1000.0 - 1;
    }

    private static string N(double value)
    {
        return value.ToString("0.#", CultureInfo.InvariantCulture);
    }
}
