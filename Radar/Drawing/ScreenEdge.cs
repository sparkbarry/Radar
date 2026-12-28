using System;
using System.Numerics;

namespace Radar.Drawing;

internal static class ScreenEdge
{
    /// <summary>Moves a point outside a centered box to the box's border, on the line to its center.</summary>
    /// <returns>Whether the point was outside.</returns>
    public static bool Clamp(Vector2 point, Vector2 center, Vector2 halfSize, out Vector2 clamped)
    {
        halfSize = Vector2.Max(halfSize, Vector2.One);
        var offset = point - center;
        var overshoot = Vector2.Abs(offset) / halfSize;
        var factor = MathF.Max(overshoot.X, overshoot.Y);
        clamped = factor > 1f ? center + (offset / factor) : point;
        return factor > 1f;
    }
}
