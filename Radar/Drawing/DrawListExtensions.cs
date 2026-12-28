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

    /// <summary>Draws a dot with an optional label under it, as used on both maps.</summary>
    public static void AddMapDot(
        this ImDrawListPtr drawList, Configuration config, Vector2 position, string? label, uint color, uint outlineColor)
    {
        if (!string.IsNullOrWhiteSpace(label))
        {
            var textPosition = position - new Vector2(ImGui.CalcTextSize(label).X / 2f, 0f);
            if (config.Overlay2D_TextStroke)
            {
                ReadOnlySpan<Vector2> corners = [new(-1f, -1f), new(-1f, 1f), new(1f, -1f), new(1f, 1f)];
                foreach (var corner in corners)
                    drawList.AddText(textPosition + corner, outlineColor, label);
            }

            drawList.AddText(textPosition, color, label);
        }

        drawList.AddCircleFilled(position, config.Overlay2D_DotSize, color);
        if (config.Overlay2D_DotStroke != 0f)
            drawList.AddCircle(position, config.Overlay2D_DotSize, outlineColor, 0, config.Overlay2D_DotStroke);
    }
}
