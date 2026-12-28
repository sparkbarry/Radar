namespace Radar;

/// <summary>
/// Pet and Chocobo are split out of BattleNpc; from Player on, each value is Dalamud's ObjectKind + 2.
/// The values index the per-kind arrays saved in the configuration, so keep the order.
/// </summary>
public enum MyObjectKind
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

public enum MapMode
{
    Free,
    Snap,
    SnapRotate,
}

/// <summary>The names are shown in the settings as they are.</summary>
public enum DetailLevel
{
    仅图标,
    仅物体名,
    物体名距离,
}

/// <summary>The value is the segment count that ImGui draws the ring with; 0 picks a smooth circle.</summary>
public enum RingSegmentsType
{
    Quad = 4,
    Hexagon = 6,
    Circle = 0,
}

/// <summary>Saved in the configuration and in exported records, so keep the order.</summary>
public enum DeepDungeonType
{
    Trap,
    AccursedHoard,
    Wall,
    Room,
    Mob,
    CairnOfReturn,
    CairnOfPassage,
}
