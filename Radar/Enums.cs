// The configuration saves these as numbers, so keep the values.
namespace Radar;

public enum MapMode
{
    Free,
    Snap,
    SnapRotate,
}

public enum DetailLevel
{
    IconOnly,
    Name,
    NameAndDistance,
}

/// <summary>The value is the segment count that ImGui draws the ring with; 0 picks a smooth circle.</summary>
public enum RingSegmentsType
{
    Quad = 4,
    Hexagon = 6,
    Circle = 0,
}
