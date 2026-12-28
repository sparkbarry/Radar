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
    private uint territory;
    private HashSet<uint> matchingTerritories = [];

    public void Draw(IPlayerCharacter player, IReadOnlyList<TrackedObject> objects)
    {
        if (!config.DeepDungeon_EnableTrapView || !Service.Condition[ConditionFlag.InDeepDungeon])
            return;

        if (territory != Service.ClientState.TerritoryType)
        {
            territory = Service.ClientState.TerritoryType;
            matchingTerritories = DeepDungeonLayout.GetTerritoriesLike(territory);
        }

        var spots = config.DeepDungeonObjects
                          .Where(r => matchingTerritories.Contains(r.Territory)
                                      && r.Location.Distance2D(player.Position) < config.DeepDungeon_ObjectShowDistance)
                          .GroupBy(r => (r.Location2D, r.Type));

        var drawList = ImGui.GetBackgroundDrawList(ImGuiHelpers.MainViewport);
        foreach (var spot in spots)
        {
            var location = spot.First().Location;
            switch (spot.Key.Type)
            {
                case DeepDungeonType.Trap:
                    DrawSpot(drawList, location, Colors.Red, spot.Count(), Vector2.Zero);
                    break;
                case DeepDungeonType.AccursedHoard:
                    DrawSpot(drawList, location + new Vector3(0f, 0.1f, 0f), Colors.Yellow, spot.Count(), new Vector2(0f, -ImGui.GetTextLineHeight()));
                    break;
            }
        }
    }

    private void DrawSpot(ImDrawListPtr drawList, Vector3 location, uint color, int count, Vector2 labelOffset)
    {
        if (drawList.AddWorldRing(location, 0.5f, color, out var center) && config.DeepDungeon_ShowObjectCount)
            drawList.AddTextPlate(center + labelOffset, count.ToString(), color, Colors.Backdrop, config.Overlay3D_NamePlateRound);
    }
}
