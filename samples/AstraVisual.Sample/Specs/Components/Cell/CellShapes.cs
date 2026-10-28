using System.Globalization;

namespace AstraVisual.Sample;

/// <summary>
/// Builds the SVG paths a cell is drawn from, each slightly irregular by a fixed amount so it looks hand drawn
/// without jittering between renders.
/// </summary>
internal static class CellShapes
{
    private const double Kappa = 0.5523;
    private static readonly double[] Nudges = [0.03, -0.02, 0.04, -0.03, 0.02, -0.04, 0.03, 0.02, -0.03, 0.04];

    /// <summary>Writes a number for a path with at most one decimal.</summary>
    public static string N(double value)
    {
        return value.ToString("0.#", CultureInfo.InvariantCulture);
    }

    /// <summary>A closed blob: an ellipse whose four anchor points are nudged by amounts picked by <paramref name="seed"/>.</summary>
    public static string Blob(double cx, double cy, double rx, double ry, int seed)
    {
        var n = Enumerable.Range(0, 8).Select(i => Nudges[(seed * 3 + i) % Nudges.Length]).ToArray();
        var right = (X: cx + rx * (1 + n[0]), Y: cy + ry * n[1]);
        var bottom = (X: cx + rx * n[2], Y: cy + ry * (1 + n[3]));
        var left = (X: cx - rx * (1 + n[4]), Y: cy + ry * n[5]);
        var top = (X: cx + rx * n[6], Y: cy - ry * (1 + n[7]));
        var hx = Kappa * rx;
        var hy = Kappa * ry;

        return $"M {N(right.X)} {N(right.Y)} " +
            $"C {N(right.X)} {N(right.Y + hy)} {N(bottom.X + hx)} {N(bottom.Y)} {N(bottom.X)} {N(bottom.Y)} " +
            $"C {N(bottom.X - hx)} {N(bottom.Y)} {N(left.X)} {N(left.Y + hy)} {N(left.X)} {N(left.Y)} " +
            $"C {N(left.X)} {N(left.Y - hy)} {N(top.X - hx)} {N(top.Y)} {N(top.X)} {N(top.Y)} " +
            $"C {N(top.X + hx)} {N(top.Y)} {N(right.X)} {N(right.Y - hy)} {N(right.X)} {N(right.Y)} Z";
    }

    /// <summary>A rounded box whose sides bow out by <paramref name="bow"/> units.</summary>
    public static string Box(double x, double y, double w, double h, double r, double bow)
    {
        return $"M {N(x + r)} {N(y)} Q {N(x + w / 2)} {N(y - bow)} {N(x + w - r)} {N(y)} A {N(r)} {N(r)} 0 0 1 {N(x + w)} {N(y + r)} " +
            $"Q {N(x + w + bow)} {N(y + h / 2)} {N(x + w)} {N(y + h - r)} A {N(r)} {N(r)} 0 0 1 {N(x + w - r)} {N(y + h)} " +
            $"Q {N(x + w / 2)} {N(y + h + bow * 0.8)} {N(x + r)} {N(y + h)} A {N(r)} {N(r)} 0 0 1 {N(x)} {N(y + h - r)} " +
            $"Q {N(x - bow * 0.8)} {N(y + h / 2)} {N(x)} {N(y + r)} A {N(r)} {N(r)} 0 0 1 {N(x + r)} {N(y)} Z";
    }

    /// <summary>A peanut: two lobes with a waist between them, for a cell pinching in two.</summary>
    public static string Pinched(double cx, double cy, double rx, double ry)
    {
        var waist = ry * 0.5;

        return $"M {N(cx - rx)} {N(cy)} " +
            $"C {N(cx - rx)} {N(cy - ry * 0.65)} {N(cx - rx * 0.85)} {N(cy - ry)} {N(cx - rx * 0.5)} {N(cy - ry)} " +
            $"C {N(cx - rx * 0.22)} {N(cy - ry)} {N(cx - rx * 0.15)} {N(cy - waist)} {N(cx)} {N(cy - waist)} " +
            $"C {N(cx + rx * 0.15)} {N(cy - waist)} {N(cx + rx * 0.22)} {N(cy - ry)} {N(cx + rx * 0.5)} {N(cy - ry)} " +
            $"C {N(cx + rx * 0.85)} {N(cy - ry)} {N(cx + rx)} {N(cy - ry * 0.65)} {N(cx + rx)} {N(cy)} " +
            $"C {N(cx + rx)} {N(cy + ry * 0.65)} {N(cx + rx * 0.85)} {N(cy + ry)} {N(cx + rx * 0.5)} {N(cy + ry)} " +
            $"C {N(cx + rx * 0.22)} {N(cy + ry)} {N(cx + rx * 0.15)} {N(cy + waist)} {N(cx)} {N(cy + waist)} " +
            $"C {N(cx - rx * 0.15)} {N(cy + waist)} {N(cx - rx * 0.22)} {N(cy + ry)} {N(cx - rx * 0.5)} {N(cy + ry)} " +
            $"C {N(cx - rx * 0.85)} {N(cy + ry)} {N(cx - rx)} {N(cy + ry * 0.65)} {N(cx - rx)} {N(cy)} Z";
    }

    /// <summary>A wavy line from one point to another with <paramref name="waves"/> bends of <paramref name="amplitude"/> units.</summary>
    public static string Wave(double x1, double y1, double x2, double y2, double amplitude, int waves)
    {
        var dx = x2 - x1;
        var dy = y2 - y1;
        var length = Math.Max(Math.Sqrt(dx * dx + dy * dy), 0.001);
        var nx = -dy / length;
        var ny = dx / length;
        var halves = waves * 2;
        var path = $"M {N(x1)} {N(y1)}";

        for (var i = 0; i < halves; i++)
        {
            var sign = i % 2 == 0 ? 1 : -1;
            var mx = x1 + dx * (i + 0.5) / halves + nx * amplitude * sign;
            var my = y1 + dy * (i + 0.5) / halves + ny * amplitude * sign;
            var ex = x1 + dx * (i + 1) / halves;
            var ey = y1 + dy * (i + 1) / halves;

            path += $" Q {N(mx)} {N(my)} {N(ex)} {N(ey)}";
        }

        return path;
    }

    /// <summary>A curved slab, one layer of a golgi stack, bowed upward by <paramref name="bow"/>.</summary>
    public static string Slab(double cx, double y, double halfWidth, double bow)
    {
        return $"M {N(cx - halfWidth)} {N(y)} Q {N(cx)} {N(y - bow)} {N(cx + halfWidth)} {N(y)} L {N(cx + halfWidth)} {N(y + 4)} Q {N(cx)} {N(y + 4 - bow)} {N(cx - halfWidth)} {N(y + 4)} Z";
    }

    /// <summary>An X shaped chromosome of about <paramref name="size"/> units across.</summary>
    public static string Cross(double cx, double cy, double size)
    {
        return $"M {N(cx - size)} {N(cy - size * 1.3)} L {N(cx + size)} {N(cy + size * 1.3)} M {N(cx + size)} {N(cy - size * 1.3)} L {N(cx - size)} {N(cy + size * 1.3)}";
    }

    /// <summary>Half a chromosome, a V with its point towards the pole it is pulled to: left when <paramref name="direction"/> is negative.</summary>
    public static string Vee(double cx, double cy, double size, int direction)
    {
        var back = cx - direction * size;
        var tip = cx + direction * size;

        return $"M {N(back)} {N(cy - size * 1.2)} L {N(tip)} {N(cy)} L {N(back)} {N(cy + size * 1.2)}";
    }

    /// <summary>A tangle of chromatin inside a circle of radius <paramref name="r"/>.</summary>
    public static string Tangle(double cx, double cy, double r)
    {
        return $"M {N(cx - 0.6 * r)} {N(cy - 0.3 * r)} C {N(cx - 0.2 * r)} {N(cy - 0.9 * r)} {N(cx + 0.3 * r)} {N(cy + 0.2 * r)} {N(cx + 0.6 * r)} {N(cy - 0.4 * r)} " +
            $"C {N(cx + 0.9 * r)} {N(cy + 0.1 * r)} {N(cx - 0.1 * r)} {N(cy + 0.7 * r)} {N(cx - 0.4 * r)} {N(cy + 0.5 * r)} " +
            $"C {N(cx - 0.8 * r)} {N(cy + 0.2 * r)} {N(cx + 0.2 * r)} {N(cy - 0.2 * r)} {N(cx + 0.5 * r)} {N(cy + 0.5 * r)}";
    }

    /// <summary>A few short lines stacked one above another, the discs inside a chloroplast.</summary>
    public static string Discs(double halfWidth)
    {
        return $"M {N(-halfWidth)} -4 H {N(halfWidth)} M {N(-halfWidth)} 0 H {N(halfWidth)} M {N(-halfWidth)} 4 H {N(halfWidth)}";
    }

    /// <summary>The folds inside a mitochondrion of half width <paramref name="hw"/> and half height <paramref name="hh"/>.</summary>
    public static string Folds(double hw, double hh)
    {
        var path = "";

        for (var i = -1; i <= 1; i++)
        {
            var x = hw * 0.45 * i;
            var reach = hh * (i == 0 ? 0.75 : 0.6);

            path += $"M {N(x)} {N(-reach)} Q {N(x + 3)} {N(-reach / 2)} {N(x)} 0 Q {N(x - 3)} {N(reach / 2)} {N(x)} {N(reach)} ";
        }

        return path.Trim();
    }
}
