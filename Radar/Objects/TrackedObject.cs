using Dalamud.Game.ClientState.Objects.Types;
using Radar.DeepDungeon;
using Radar.Drawing;
using System.Numerics;

namespace Radar.Objects;

/// <summary>An object that passed the filters this frame. Only valid until the end of the frame.</summary>
/// <param name="Name">The display name, after <see cref="DeepDungeonCatalog.GetName"/>.</param>
/// <param name="HintTitle">Set for hunt mobs and custom objects, which also get a hint window.</param>
internal sealed record TrackedObject(IGameObject Object, string Name, uint Foreground, uint Background, string? HintTitle)
{
    public Vector3 Position => Object.Position;

    public bool IsSpecial => HintTitle != null;

    public string? GetLabel(DetailLevel level, Vector3 playerPosition, string separator)
    {
        if (level == DetailLevel.IconOnly)
            return null;

        var name = string.IsNullOrEmpty(Name) ? $"{Object.ObjectKind} {Object.BaseId}" : Name;
        return level == DetailLevel.Name
                   ? name
                   : $"{name}{separator}{Position.Distance2D(playerPosition):F2}m";
    }
}
