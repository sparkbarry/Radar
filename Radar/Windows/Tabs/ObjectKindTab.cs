using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility.Raii;
using System;

namespace Radar.Windows.Tabs;

internal sealed class ObjectKindTab(Configuration config) : IConfigTab
{
    private static readonly MyObjectKind[] Kinds = Enum.GetValues<MyObjectKind>();

    public string Title => "类别";

    public bool Draw()
    {
        ImGui.TextWrapped("按物体类别过滤显示。");

        var changed = PresetButton("全选", _ => true);
        ImGui.SameLine();
        changed |= PresetButton("全不选", _ => false);
        ImGui.SameLine();
        changed |= PresetButton("反选", kind => !config.Overlay_ShowKinds[(int)kind]);
        ImGui.SameLine();
        changed |= PresetButton("玩家", kind => kind == MyObjectKind.Player);
        ImGui.SameLine();
        changed |= PresetButton("NPC", kind => kind is MyObjectKind.BattleNpc or MyObjectKind.EventNpc or MyObjectKind.Treasure
                                                   or MyObjectKind.Aetheryte or MyObjectKind.EventObj);
        ImGui.SameLine();
        changed |= ImGui.Checkbox("只显示可选中物体", ref config.Overlay_OnlyShowTargetable);

        using var table = ImRaii.Table(
            "ObjectKindTable", 3, ImGuiTableFlags.SizingStretchProp | ImGuiTableFlags.PadOuterX | ImGuiTableFlags.ScrollY);
        if (!table)
            return changed;

        ImGui.TableSetupColumn("物体类别");
        ImGui.TableSetupColumn("前景色");
        ImGui.TableSetupColumn("背景色");
        ImGui.TableHeadersRow();

        const ImGuiColorEditFlags alpha = ImGuiColorEditFlags.AlphaBar | ImGuiColorEditFlags.AlphaPreview;
        foreach (var kind in Kinds)
        {
            if (kind == MyObjectKind.None)
                continue;

            var index = (int)kind;
            ImGui.TableNextColumn();
            changed |= ImGui.Checkbox($"{kind}##ObjectKindCheckbox", ref config.Overlay_ShowKinds[index]);
            ImGui.TableNextColumn();
            changed |= ConfigWidgets.ColorPicker(index, ref config.KindColors[index], alpha);
            ImGui.TableNextColumn();
            changed |= ConfigWidgets.ColorPicker(int.MaxValue - index, ref config.KindColorsBg[index], alpha);
        }

        return changed;
    }

    private bool PresetButton(string label, Func<MyObjectKind, bool> isShown)
    {
        if (!ImGui.Button(label))
            return false;

        foreach (var kind in Kinds)
            config.Overlay_ShowKinds[(int)kind] = isShown(kind);
        return true;
    }
}
