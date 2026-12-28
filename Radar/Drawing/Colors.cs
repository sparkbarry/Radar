namespace Radar.Drawing;

/// <summary>ImGui draw list colors, as 0xAABBGGRR.</summary>
internal static class Colors
{
    public const uint White = 0xFFFFFFFF;
    public const uint Black = 0xFF000000;
    public const uint Gray = 0xFF808080;
    public const uint Red = 0xFF0000FF;
    public const uint Yellow = 0xFF00FFFF;
    public const uint Green = 0xFF00FF00;
    public const uint Cyan = 0xFFFFFF00;
    public const uint Magenta = 0xFFFF00FF;

    /// <summary>Black at 75%, the default outline.</summary>
    public const uint Shadow = 0xBF000000;

    /// <summary>Black at 50%, behind text.</summary>
    public const uint Backdrop = 0x80000000;
}
