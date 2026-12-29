using Dalamud.Game.ClientState.Objects.Enums;
using Dalamud.Game.ClientState.Objects.Types;

namespace Radar.Objects;

/// <summary>
/// Pet and Chocobo are split out of BattleNpc; from Player on, each value is Dalamud's ObjectKind + 2.
/// The values index the per-kind arrays saved in the configuration, so keep the order.
/// </summary>
public enum RadarObjectKind
{
    None,
    Pet,
    Chocobo,
    Player,
    BattleNpc,
    EventNpc,
    Treasure,
    Aetheryte,
    GatheringPoint,
    EventObj,
    MountType,
    Companion,
    Retainer,
    Area,
    Housing,
    Cutscene,
    ReactionEventObject,
    Ornament,
    CardStand,
    FollowMount,
}

internal static class RadarObjectKindExtensions
{
    public static RadarObjectKind GetRadarKind(this IGameObject obj) => obj switch
    {
        { ObjectKind: ObjectKind.None } => RadarObjectKind.None,
        IBattleNpc { BattleNpcKind: BattleNpcSubKind.Pet } => RadarObjectKind.Pet,
        IBattleNpc { BattleNpcKind: BattleNpcSubKind.Buddy } => RadarObjectKind.Chocobo,
        _ => (RadarObjectKind)(obj.ObjectKind + 2),
    };
}
