using Dalamud.Bindings.ImGui;
using System;
using System.Numerics;

namespace Radar.Drawing;

/// <summary>Shapes that ImGui's draw list doesn't have.</summary>
internal static class DrawListExtensions
{
    /// <summary>Draws a flat ring in the world. Draws nothing when its center is off screen.</summary>
    public static bool AddWorldRing(this ImDrawListPtr drawList, Vector3 center, float radius, uint color, out Vector2 screenCenter)
    {
        const int segments = 24;
        const float thickness = 2f;

        Service.GameGui.WorldToScreen(center, out screenCenter, out var inView);
        if (!inView)
            return false;

        for (var i = 0; i < segments; i++)
        {
            var (sin, cos) = MathF.SinCos(MathF.Tau * i / segments);
            Service.GameGui.WorldToScreen(center + new Vector3(radius * sin, 0f, radius * cos), out var point);
            drawList.PathLineTo(point);
        }

        drawList.PathStroke(color, ImDrawFlags.Closed, thickness);
        return true;
    }

    /// <summary>Draws text on a filled, bordered plate.</summary>
    public static void AddTextPlate(
        this ImDrawListPtr drawList, Vector2 position, string text, uint color, uint background, float rounding, bool center = true)
    {
        var padding = ImGui.GetStyle().ItemSpacing.X;
        var size = ImGui.CalcTextSize(text) + new Vector2(padding, 0f);
        if (center)
            position.X -= size.X / 2f;

        drawList.AddRectFilled(position, position + size, background, rounding);
        drawList.AddRect(position, position + size, color, rounding);
        drawList.AddText(position + new Vector2((padding / 2f) + 0.5f, -0.5f), color, text);
    }

    /// <summary>Draws an arrow head that points to a direction, with an outline if it has a thickness.</summary>
    public static void AddArrow(
        this ImDrawListPtr drawList, Vector2 position, float size, Vector2 direction, float thickness, uint color,
        uint outlineColor = 0, float outlineThickness = 0f)
    {
        var angle = direction.ToAngle();
        if (outlineThickness > 0f)
            Stroke(outlineThickness / 2f, thickness + outlineThickness, outlineColor);
        Stroke(0f, thickness, color);
        return;

        void Stroke(float extend, float width, uint strokeColor)
        {
            Span<Vector2> points =
            [
                position + new Vector2(-size - extend, (-0.4f * size) - extend).Rotate(angle),
                position + new Vector2(0f, 0.6f * size).Rotate(angle),
                position + new Vector2(size + extend, (-0.4f * size) - extend).Rotate(angle),
            ];
            drawList.AddPolyline(ref points[0], points.Length, strokeColor, ImDrawFlags.RoundCornersAll, width);
        }
    }
}
