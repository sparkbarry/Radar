using System.Numerics;

namespace Radar.CustomObject;

// The full type name is written into saved configurations. Renaming or moving it loses the user's records.
public record DeepDungeonObject
{
    public Vector3 Location { get; init; }

    public uint Territory { get; init; }

    public uint Base { get; init; }

    public uint InstanceId { get; init; }

    public DeepDungeonType Type { get; init; }

    internal Vector2 Location2D => new(Location.X, Location.Z);
}
