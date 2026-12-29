using Dalamud.Bindings.ImGui;
using Dalamud.Game.ClientState.Conditions;
using Dalamud.Game.ClientState.Objects.SubKinds;
using Dalamud.Interface.Utility;
using Radar.DeepDungeon;
using Radar.Drawing;
using Radar.Objects;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

namespace Radar.Overlays;

/// <summary>Rings on the ground where traps and hoards were recorded before.</summary>
internal sealed class DeepDungeonOverlay(Configuration config) : IOverlay
{
    // Records are only ever added, so the territory and the record count tell whether the spots are still up to date.
    private (uint Territory, int RecordCount) source;
    private Spot[] spots = [];

    private readonly record struct Spot(Vector3 Location, DeepDungeonType Type, int Count);

    public void Draw(IPlayerCharacter player, IReadOnlyList<TrackedObject> objects)
    {
        if (!config.DeepDungeon_EnableTrapView || !Service.Condition[ConditionFlag.InDeepDungeon])
            return;

        var current = (Service.ClientState.TerritoryType, config.DeepDungeonObjects.Count);
        if (source != current)
        {
            source = current;
            spots = GetSpots(source.Territory);
        }

        var drawList = ImGui.GetBackgroundDrawList(ImGuiHelpers.MainViewport);
        foreach (var spot in spots)
        {
            if (spot.Location.Distance2D(player.Position) >= config.DeepDungeon_ObjectShowDistance)
                continue;

            switch (spot.Type)
            {
                case DeepDungeonType.Trap:
                    DrawSpot(drawList, spot.Location, Colors.Red, spot.Count, Vector2.Zero);
                    break;
                case DeepDungeonType.AccursedHoard:
                    DrawSpot(drawList, spot.Location + new Vector3(0f, 0.1f, 0f), Colors.Yellow, spot.Count, new Vector2(0f, -ImGui.GetTextLineHeight()));
                    break;
            }
        }
    }

    private Spot[] GetSpots(uint territory)
    {
        var territories = DeepDungeonLayout.GetTerritoriesLike(territory);
        return config.DeepDungeonObjects
                     .Where(r => territories.Contains(r.Territory))
                     .GroupBy(r => (r.Location.ToVector2(), r.Type))
                     .Select(g => new Spot(g.First().Location, g.Key.Type, g.Count()))
                     .ToArray();
    }

    private void DrawSpot(ImDrawListPtr drawList, Vector3 location, uint color, int count, Vector2 labelOffset)
    {
        if (drawList.AddWorldRing(location, 0.5f, color, out var center) && config.DeepDungeon_ShowObjectCount)
            drawList.AddTextPlate(center + labelOffset, count.ToString(), color, Colors.Backdrop, config.Overlay3D_NamePlateRound);
    }
}
