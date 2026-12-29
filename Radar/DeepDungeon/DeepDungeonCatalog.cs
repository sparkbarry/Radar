using Dalamud.Game.ClientState.Objects.Types;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Numerics;

namespace Radar.DeepDungeon;

/// <summary>The display names and record types of deep dungeon objects, by base id.</summary>
internal static class DeepDungeonCatalog
{
    private const uint SilverCoffer = 2007357;

    private static readonly FrozenDictionary<uint, string> Names = new Dictionary<uint, string>
    {
        [2007358] = "宝箱（金）",
        [SilverCoffer] = "宝箱（银）",
        [2006020] = "宝箱（拟态怪）",
        [2007542] = "埋藏的宝藏",
        [2007188] = "转移石冢",
        [2007182] = "地雷",
        [2007183] = "诱饵陷阱",
        [2007184] = "弱化陷阱",
        [2007185] = "妨碍陷阱",
        [2007186] = "蛙变陷阱",
        [2009504] = "獭獭陷阱",
    }.ToFrozenDictionary();

    public static string? GetName(uint baseId) => Names.GetValueOrDefault(baseId);

    public static bool IsSilverCoffer(IGameObject obj) => obj.BaseId == SilverCoffer;

    /// <summary>Gets the type to record an object as, or null if it isn't worth recording.</summary>
    public static DeepDungeonType? GetRecordType(IGameObject obj) => obj.BaseId switch
    {
        2007542 or 2007543 => DeepDungeonType.AccursedHoard,
        (>= 2007182 and <= 2007186) or 2009504 => DeepDungeonType.Trap,
        6388 when obj.Position != Vector3.Zero => DeepDungeonType.Trap,
        _ => null,
    };
}
