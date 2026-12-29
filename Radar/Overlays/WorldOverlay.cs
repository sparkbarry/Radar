using Dalamud.Bindings.ImGui;
using Dalamud.Game.ClientState.Objects.SubKinds;
using Dalamud.Interface.Utility;
using Dalamud.Utility.Numerics;
using Radar.Drawing;
using Radar.Objects;
using System;
using System.Collections.Generic;
using System.Numerics;

namespace Radar.Overlays;

/// <summary>Name plates, lines and edge arrows over the 3D world.</summary>
internal sealed class WorldOverlay(Configuration config, LargeFont largeFont) : IOverlay
{
    public void Draw(IPlayerCharacter player, IReadOnlyList<TrackedObject> objects)
    {
        if (!config.Overlay3D_Enabled)
            return;

        using var font = largeFont.Push(config.Overlay3D_UseLargeFont);
        var drawList = ImGui.GetBackgroundDrawList(ImGuiHelpers.MainViewport);
        Service.GameGui.WorldToScreen(player.Position, out var playerScreen);
        foreach (var obj in objects)
            DrawObject(drawList, player, playerScreen, obj);
    }

    private void DrawObject(ImDrawListPtr drawList, IPlayerCharacter player, Vector2 playerScreen, TrackedObject obj)
    {
        var viewport = ImGuiHelpers.MainViewport;
        var center = viewport.GetCenter();
        var inFront = Service.GameGui.WorldToScreen(obj.Position, out var target);
        var margin = (viewport.Size / 2f) + new Vector2(200f, 100f);
        var nearScreen = !ScreenEdge.Clamp(target, center, margin, out _);
        if (nearScreen && !inFront)
        {
            // Behind the camera but projected onto the screen: push it out, away from the player.
            var direction = (target - playerScreen) / viewport.Size;
            if (direction != Vector2.Zero)
                target = playerScreen + (Vector2.Normalize(direction) * viewport.Size);
        }

        if (ShouldDrawLine(player, obj))
            drawList.AddLine(playerScreen, target, obj.Foreground);

        var arrowBounds = (viewport.Size / 2f) - config.Overlay3D_EdgeMargin;
        if (config.Overlay3D_ShowOffscreen && ScreenEdge.Clamp(target, center, arrowBounds, out var edge))
        {
            var thickness = MathF.Min(config.Overlay3D_RingSize * 2f, config.Overlay3D_ArrowThickness);
            drawList.AddArrow(
                edge, config.Overlay3D_ArrowSize, target - center, thickness, obj.Foreground,
                obj.Background, config.Overlay3D_IconStrokeThickness);
        }
        else if (config.Overlay3D_DetailLevel == DetailLevel.IconOnly)
        {
            var segments = (int)config.Overlay3D_RingType;
            drawList.AddCircleFilled(target, config.Overlay3D_RingSize, obj.Foreground, segments);
            drawList.AddCircle(target, config.Overlay3D_RingSize, obj.Background, segments, config.Overlay3D_IconStrokeThickness / 2f);
        }
        else if (nearScreen && inFront)
        {
            var label = obj.GetLabel(config.Overlay3D_DetailLevel, player.Position, "\t");
            if (!string.IsNullOrWhiteSpace(label))
            {
                var background = ImGui.ColorConvertU32ToFloat4(obj.Background).WithW(config.Overlay3D_NamePlateBgAlpha);
                drawList.AddTextPlate(
                    target, label, obj.Foreground, ImGui.GetColorU32(background),
                    config.Overlay3D_NamePlateRound, config.Overlay3D_CenterAlign);
            }

            drawList.AddCircleFilled(target, 4f, obj.Foreground, 4);
        }
    }

    private bool ShouldDrawLine(IPlayerCharacter player, TrackedObject obj) =>
        config.Overlay3D_DrawObjectLineAll
        || (config.OverlayHint_ShowSpecialObjectLine && obj.IsSpecial)
        || (config.Overlay3D_DrawObjectLineCurrentTarget && obj.Object.Address == Service.TargetManager.Target?.Address)
        || (config.Overlay3D_DrawObjectLineTargetingYou && obj.Object.TargetObjectId == player.GameObjectId);
}
