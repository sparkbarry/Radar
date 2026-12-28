using System.Numerics;

namespace Radar.CustomObject;

// The full type name is written into saved configurations. Renaming or moving it loses the user's settings.
public record CustomObjectValue
{
    public bool Enabled { get; set; }

    public Vector4 Color { get; set; }
}
