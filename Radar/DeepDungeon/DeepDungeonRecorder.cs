using Dalamud.Game.ClientState.Conditions;
using Dalamud.Game.ClientState.Objects.Types;
using Radar.CustomObject;
using Radar.Drawing;
using System;
using System.Collections.Generic;
using System.Numerics;

namespace Radar.DeepDungeon;

/// <summary>Adds the traps and hoards that show up in a deep dungeon to the saved records.</summary>
internal sealed class DeepDungeonRecorder : IDisposable
{
    private readonly Configuration config;

    // A silver coffer can stand on the spot of a trap object that isn't a real trap.
    private readonly HashSet<Vector2> silverCofferPositions = [];

    public DeepDungeonRecorder(Configuration config)
    {
        this.config = config;
        Service.ClientState.TerritoryChanged += OnTerritoryChanged;
    }

    public void Dispose() => Service.ClientState.TerritoryChanged -= OnTerritoryChanged;

    public void Record(IReadOnlyList<IGameObject> objects)
    {
        if (!Service.Condition[ConditionFlag.InDeepDungeon])
            return;

        foreach (var obj in objects)
        {
            if (IsSilverCoffer(obj))
                silverCofferPositions.Add(obj.Position.ToVector2());
            else if (IsAccursedHoard(obj))
                Add(obj, DeepDungeonType.AccursedHoard);
            else if (IsTrap(obj) && !silverCofferPositions.Contains(obj.Position.ToVector2()))
                Add(obj, DeepDungeonType.Trap);
        }
    }

    private static bool IsSilverCoffer(IGameObject obj) => obj.BaseId == 2007357;

    private static bool IsAccursedHoard(IGameObject obj) => obj.BaseId is 2007542 or 2007543;

    private static bool IsTrap(IGameObject obj) =>
        obj.BaseId is (>= 2007182 and <= 2007186) or 2009504
        || (obj.BaseId == 6388 && obj.Position != Vector3.Zero);

    private void Add(IGameObject obj, DeepDungeonType type)
    {
        var record = new DeepDungeonObject
        {
            Type = type,
            Base = obj.BaseId,
            InstanceId = unchecked((uint)obj.GameObjectId),
            Location = obj.Position,
            Territory = Service.ClientState.TerritoryType,
        };
        if (config.DeepDungeonObjects.Add(record))
            Service.Log.Information($"New {type} recorded! {record}");
    }

    private void OnTerritoryChanged(uint territory) => silverCofferPositions.Clear();
}
