using Dalamud.Bindings.ImGui;
using Dalamud.Game.ClientState.Objects.SubKinds;
using Dalamud.Interface.Utility;
using FFXIVClientStructs.FFXIV.Client.UI;
using Lumina.Excel.Sheets;
using Radar.Drawing;
using Radar.Objects;
using System;
using System.Collections.Generic;
using System.Numerics;

namespace Radar.Overlays;

/// <summary>Dots over the game's own map window (AreaMap).</summary>
internal sealed class MapOverlay(Configuration config, MapMarkers markers, LargeFont largeFont) : IOverlay
{
    /// <param name="Origin">Where the player's pin is.</param>
    /// <param name="Scale">Pixels per yalm.</param>
    private readonly record struct MapView(Vector2 Origin, Vector2 Min, Vector2 Max, float Scale);

    public void Draw(IPlayerCharacter player, IReadOnlyList<TrackedObject> objects)
    {
        if (!config.Overlay2D_Enabled || GetMapView() is not { } view)
            return;

        using var font = largeFont.Push(config.Overlay2D_UseLargeFont);
        var drawList = ImGui.GetBackgroundDrawList(ImGuiHelpers.MainViewport);
        drawList.PushClipRect(view.Min, view.Max);

        markers.DrawObjects(
            drawList, objects, player.Position, world => view.Origin + ((world - player.Position).ToVector2() * view.Scale));
        if (config.Overlay2D_ShowCenter)
            markers.DrawPlayer(drawList, view.Origin, showLabel: true);

        if (config.Overlay2D_ShowAssist)
        {
            drawList.AddCircle(view.Origin, view.Scale * 25f, Colors.Cyan, 0, 1f);
            drawList.AddCircle(view.Origin, view.Scale * 125f, Colors.Gray, 0, 1f);
            foreach (var side in (ReadOnlySpan<float>)[-MathF.PI / 4f, MathF.PI / 4f])
            {
                var ray = new Vector2(0f, view.Scale * 25f).Rotate(player.Rotation + side);
                drawList.AddLine(view.Origin, view.Origin + ray, Colors.Cyan, 1f);
            }
        }

        drawList.PopClipRect();
    }

    private static unsafe MapView? GetMapView()
    {
        var addon = Service.GameGui.GetAddonByName<AddonAreaMap>("AreaMap");
        if (addon == null || !addon->IsVisible || addon->ComponentMap == null)
            return null;

        // The pin is hidden while the window shows a map that the player isn't on.
        var map = addon->ComponentMap->OwnerNode;
        var pin = addon->AreaMap.PlayerPin;
        if (map == null || pin == null || !pin->IsVisible())
            return null;

        var territory = Service.DataManager.GetExcelSheet<TerritoryType>().GetRowOrDefault(Service.ClientState.TerritoryType);
        if (territory?.Map.ValueNullable is not { } mapRow)
            return null;

        var min = ImGuiHelpers.MainViewport.Pos + new Vector2(addon->X, addon->Y) + (new Vector2(map->X, map->Y) * addon->Scale);
        var pinOffset = new Vector2(pin->X + pin->OriginX, pin->Y + pin->OriginY);
        return new MapView(
            min + (pinOffset * addon->Scale),
            min,
            min + (new Vector2(map->Width, map->Height) * addon->Scale),
            addon->AreaMap.MarkerPositionScaling * mapRow.SizeFactor / 100f * addon->Scale);
    }
}
