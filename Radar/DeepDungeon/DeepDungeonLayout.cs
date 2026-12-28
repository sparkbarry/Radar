using Lumina.Excel.Sheets;
using System.Collections.Generic;
using System.Linq;

namespace Radar.DeepDungeon;

/// <summary>
/// Floor sets that share a layout share the level path in their TerritoryType row (564 and 565, for example),
/// so records from one apply to the other.
/// </summary>
internal static class DeepDungeonLayout
{
    public static string? GetPath(uint territory) =>
        territory == 0
            ? null
            : Service.DataManager.GetExcelSheet<TerritoryType>().GetRowOrDefault(territory)?.Bg.ToString();

    public static HashSet<uint> GetTerritoriesLike(uint territory) =>
        GetPath(territory) is { Length: > 0 } path
            ? Service.DataManager.GetExcelSheet<TerritoryType>().Where(t => t.Bg.ToString() == path).Select(t => t.RowId).ToHashSet()
            : [];
}
