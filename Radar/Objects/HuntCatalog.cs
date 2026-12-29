using Dalamud.Game.ClientState.Objects.Types;
using Lumina.Excel.Sheets;
using Radar.Drawing;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;

namespace Radar.Objects;

internal sealed record HuntCategory(string Title, uint Color);

/// <summary>Tells whether a mob is a hunt mark, a Eureka elemental or a notable FATE boss.</summary>
internal sealed class HuntCatalog(Configuration config)
{
    private static readonly HuntCategory SRank = new("S RANK NOTORIOUS MONSTER", Colors.Red);
    private static readonly HuntCategory ARank = new("A RANK NOTORIOUS MONSTER", Colors.Yellow);
    private static readonly HuntCategory BRank = new("B RANK NOTORIOUS MONSTER", Colors.Green);
    private static readonly HuntCategory Eureka = new("EUREKA ELEMENTAL", Colors.Cyan);
    private static readonly HuntCategory Fate = new("F.A.T.E NOTORIOUS MONSTER", Colors.Magenta);

    private static readonly FrozenSet<uint> EurekaNameIds = [7184, 7567, 7764, 8131];
    private static readonly FrozenSet<uint> FateBaseIds = [882, 733, 7422, 7415, 10573, 10157, 13677, 13515, 16863, 17387];

    private readonly FrozenDictionary<uint, byte> rankByBaseId =
        Service.DataManager.GetExcelSheet<NotoriousMonster>()
               .Where(m => m.BNpcBase.RowId != 0)
               .GroupBy(m => m.BNpcBase.RowId)
               .ToFrozenDictionary(g => g.Key, g => g.Max(m => m.Rank));

    public HuntCategory? Match(IBattleNpc npc) => rankByBaseId.GetValueOrDefault(npc.BaseId) switch
    {
        3 when config.OverlayHint_ShowRankS => SRank,
        2 when config.OverlayHint_ShowRankA => ARank,
        1 when config.OverlayHint_ShowRankB => BRank,
        _ when EurekaNameIds.Contains(npc.NameId) => Eureka,
        _ when FateBaseIds.Contains(npc.BaseId) => Fate,
        _ => null,
    };
}
