using Dalamud.Bindings.ImGui;
using Radar.Objects;
using System;
using System.Collections.Generic;
using System.Numerics;

namespace Radar.Drawing;

/// <summary>The dots and labels that the game map overlay and the external map share.</summary>
internal sealed class MapMarkers(Configuration config)
{
    public void DrawObjects(
        ImDrawListPtr drawList, IReadOnlyList<TrackedObject> objects, Vector3 playerPosition, Func<Vector3, Vector2> toScreen)
    {
        foreach (var obj in objects)
        {
            var label = obj.GetLabel(config.Overlay2D_DetailLevel, playerPosition, "\u3000");
            DrawDot(drawList, toScreen(obj.Position), label, obj.Foreground, obj.Background);
        }
    }

    public void DrawPlayer(ImDrawListPtr drawList, Vector2 position, bool showLabel) =>
        DrawDot(drawList, position, showLabel ? "ME" : null, Colors.Cyan, Colors.Black);

    private void DrawDot(ImDrawListPtr drawList, Vector2 position, string? label, uint color, uint outlineColor)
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
