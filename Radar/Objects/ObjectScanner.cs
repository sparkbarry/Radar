using Dalamud.Bindings.ImGui;
using Dalamud.Game.ClientState.Objects.Enums;
using Dalamud.Game.ClientState.Objects.SubKinds;
using Dalamud.Game.ClientState.Objects.Types;
using Radar.Drawing;
using System.Collections.Generic;
using System.Linq;

namespace Radar.Objects;

/// <summary>Reads the object table once per frame and decides what is shown, and in which colors.</summary>
internal sealed class ObjectScanner(Configuration config)
{
    private readonly HuntCatalog hunts = new(config);
    private readonly List<IGameObject> all = [];
    private readonly List<TrackedObject> visible = [];

    /// <summary>Gets the local player, or null when nothing should be drawn (not logged in, or in PvP).</summary>
    public IPlayerCharacter? Player { get; private set; }

    /// <summary>Gets every object but the player.</summary>
    public IReadOnlyList<IGameObject> All => all;

    /// <summary>Gets the objects that passed the filters.</summary>
    public IReadOnlyList<TrackedObject> Visible => visible;

    public void Scan()
    {
        all.Clear();
        visible.Clear();
        Player = Service.ClientState.IsPvP ? null : Service.ObjectTable.LocalPlayer;
        if (Player == null)
            return;

        all.AddRange(Service.ObjectTable.Where(o => !o.Equals(Player)));
        visible.AddRange(all.Select(Classify).OfType<TrackedObject>());
    }

    private TrackedObject? Classify(IGameObject obj)
    {
        var name = config.NpcBaseMapping.GetValueOrDefault(obj.BaseId) ?? obj.Name.TextValue;

        if (config.OverlayHint_CustomObjectView
            && config.customHighlightObjects.TryGetValue(name, out var custom)
            && custom.Enabled)
        {
            var title = $"{GetKind(obj).ToString().ToUpperInvariant()} {(obj.BaseId != 0 ? obj.BaseId.ToString() : string.Empty)}\n"
                        + $"Lv.{(obj as ICharacter)?.Level} {name}";
            return new TrackedObject(obj, name, ImGui.ColorConvertFloat4ToU32(custom.Color), Colors.Shadow, title);
        }

        if (config.OverlayHint_MobHuntView && obj is IBattleNpc npc && hunts.Match(npc) is { } hunt)
            return new TrackedObject(obj, name, hunt.Color, Colors.Shadow, $"{hunt.Title}\nLv.{npc.Level} {name}");

        var kind = (int)GetKind(obj);
        if (!config.Overlay_ShowKinds[kind])
            return null;
        if (config.Overlay_OnlyShowTargetable && (!obj.IsTargetable || obj.ObjectKind == ObjectKind.Mount))
            return null;

        return new TrackedObject(
            obj,
            name,
            ImGui.ColorConvertFloat4ToU32(config.KindColors[kind]),
            ImGui.ColorConvertFloat4ToU32(config.KindColorsBg[kind]),
            null);
    }

    private static MyObjectKind GetKind(IGameObject obj) => obj switch
    {
        { ObjectKind: ObjectKind.None } => MyObjectKind.None,
        IBattleNpc { BattleNpcKind: BattleNpcSubKind.Pet } => MyObjectKind.Pet,
        IBattleNpc { BattleNpcKind: BattleNpcSubKind.Buddy } => MyObjectKind.Chocobo,
        _ => (MyObjectKind)(obj.ObjectKind + 2),
    };
}
