using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Components;
using System;
using System.Numerics;
using System.Runtime.CompilerServices;

namespace Radar.Windows.Tabs;

internal static class ConfigWidgets
{
    /// <summary>A slider over an int enum whose values are 0, 1, 2 and so on, labeled with their names.</summary>
    public static bool EnumSlider<T>(string label, ref T value)
        where T : unmanaged, Enum
    {
        var names = Enum.GetNames<T>();
        return ImGui.SliderInt(
            label, ref Unsafe.As<T, int>(ref value), 0, names.Length - 1, value.ToString(), ImGuiSliderFlags.AlwaysClamp);
    }

    public static bool ColorPicker(int id, ref Vector4 color, ImGuiColorEditFlags flags = ImGuiColorEditFlags.None)
    {
        var picked = ImGuiComponents.ColorPickerWithPalette(id, string.Empty, color, flags);
        if (picked == color)
            return false;

        color = picked;
        return true;
    }
}
