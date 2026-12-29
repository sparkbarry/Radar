using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Components;
using System;
using System.Numerics;
using System.Runtime.CompilerServices;

namespace Radar.Windows.Tabs;

internal static class ConfigWidgets
{
    /// <summary>A slider over an int enum whose values are 0, 1, 2 and so on, each with its own text.</summary>
    public static bool EnumSlider<T>(string label, ref T value, params ReadOnlySpan<string> names)
        where T : unmanaged, Enum
    {
        ref var index = ref Unsafe.As<T, int>(ref value);
        var last = names.Length - 1;
        return ImGui.SliderInt(label, ref index, 0, last, names[Math.Clamp(index, 0, last)], ImGuiSliderFlags.AlwaysClamp);
    }

    public static bool DetailLevelSlider(string label, ref DetailLevel value) =>
        EnumSlider(label, ref value, "仅图标", "仅物体名", "物体名距离");

    public static bool ColorPicker(int id, ref Vector4 color, ImGuiColorEditFlags flags = ImGuiColorEditFlags.None)
    {
        var picked = ImGuiComponents.ColorPickerWithPalette(id, string.Empty, color, flags);
        if (picked == color)
            return false;

        color = picked;
        return true;
    }
}
