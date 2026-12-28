using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using Dalamud.Interface.Components;
using Dalamud.Interface.Utility.Raii;
using Radar.CustomObject;
using System.Linq;
using System.Numerics;

namespace Radar.Windows.Tabs;

internal sealed class SpecialObjectTab(Configuration config) : IConfigTab
{
    private string newName = string.Empty;
    private bool newEnabled = true;
    private Vector4 newColor = Vector4.One;

    public string Title => "特殊物体";

    public bool Draw()
    {
        ImGui.TextWrapped("用单独的提示窗口显示狩猎怪和自定义名称的物体。\n需要显示的物体名可以在下方自行添加。");
        var changed = ImGui.Checkbox("显示狩猎怪", ref config.OverlayHint_MobHuntView);
        if (config.OverlayHint_MobHuntView)
        {
            ImGui.SameLine();
            changed |= ImGui.Checkbox("显示S怪", ref config.OverlayHintShowRankS);
            ImGui.SameLine();
            changed |= ImGui.Checkbox("显示A怪", ref config.OverlayHintShowRankA);
            ImGui.SameLine();
            changed |= ImGui.Checkbox("显示B怪", ref config.OverlayHintShowRankB);
        }

        ImGui.Separator();
        changed |= ImGui.Checkbox("显示自定义物体", ref config.OverlayHint_CustomObjectView);
        ImGui.Separator();
        changed |= ImGui.Checkbox("大字体##hints", ref config.OverlayHint_LargeFont);
        changed |= ImGui.Checkbox("显示目标线(3D)##specialObjects", ref config.OverlayHint_ShowSpecialObjectLine);
        changed |= ImGui.Checkbox("鼠标悬停在窗口时按Alt打开地图链接", ref config.OverlayHint_OpenMapLinkOnAlt);
        changed |= ImGui.DragFloat2("提示窗口位置", ref config.WindowPos, 1f, 0f, 10000f);
        changed |= ImGui.SliderFloat("提示窗口边框宽度", ref config.OverlayHint_BorderSize, 0f, 5f);
        changed |= ImGui.SliderFloat("窗口背景透明度##overlayHint", ref config.OverlayHint_BgAlpha, 0f, 1f);
        return changed | DrawCustomObjects();
    }

    private bool DrawCustomObjects()
    {
        using var table = ImRaii.Table("CustomObjectTable", 4, ImGuiTableFlags.SizingStretchProp | ImGuiTableFlags.PadOuterX);
        if (!table)
            return false;

        ImGui.TableSetupColumn("自定义物体名");
        ImGui.TableSetupColumn("启用");
        ImGui.TableSetupColumn("颜色");
        ImGui.TableSetupColumn("添加/删除");
        ImGui.TableHeadersRow();

        var changed = false;
        foreach (var (name, value) in config.customHighlightObjects.ToArray())
            changed |= DrawCustomObject(name, value);
        return changed | DrawNewObject();
    }

    private bool DrawCustomObject(string name, CustomObjectValue value)
    {
        using var id = ImRaii.PushId(name);
        var objects = config.customHighlightObjects;

        ImGui.TableNextColumn();
        var editedName = name;
        ImGui.InputText("##name", ref editedName, 64);
        var renamed = ImGui.IsItemDeactivatedAfterEdit() && !string.IsNullOrWhiteSpace(editedName) && !objects.ContainsKey(editedName);

        ImGui.TableNextColumn();
        var enabled = value.Enabled;
        var changed = ImGui.Checkbox("##enabled", ref enabled);

        ImGui.TableNextColumn();
        var color = value.Color;
        changed |= ConfigWidgets.ColorPicker(0, ref color);

        ImGui.TableNextColumn();
        var deleted = ImGuiComponents.IconButton("delete", FontAwesomeIcon.Trash);

        if (deleted || renamed)
            objects.Remove(name);
        if (!deleted && (changed || renamed))
            objects[renamed ? editedName : name] = new CustomObjectValue { Enabled = enabled, Color = color };
        return changed || renamed || deleted;
    }

    private bool DrawNewObject()
    {
        ImGui.TableNextColumn();
        ImGui.SetNextItemWidth(-1f);
        var submitted = ImGui.InputTextWithHint(
            "##newName", "要添加的物体名，留空添加当前目标名", ref newName, 64, ImGuiInputTextFlags.EnterReturnsTrue);
        ImGui.TableNextColumn();
        ImGui.Checkbox("##newObjEnabled", ref newEnabled);
        ImGui.TableNextColumn();
        ConfigWidgets.ColorPicker(99999, ref newColor);
        ImGui.TableNextColumn();
        submitted |= ImGuiComponents.IconButton("newCustomObjectEntry", FontAwesomeIcon.Plus);
        if (!submitted)
            return false;

        if (string.IsNullOrWhiteSpace(newName))
        {
            newName = Service.TargetManager.Target?.Name.TextValue ?? string.Empty;
            return false;
        }

        config.customHighlightObjects[newName] = new CustomObjectValue { Color = newColor, Enabled = newEnabled };
        newName = string.Empty;
        return true;
    }
}
