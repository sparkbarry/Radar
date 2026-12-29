using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Colors;
using Dalamud.Interface.Utility.Raii;
using Radar.CustomObject;
using Radar.DeepDungeon;
using Radar.Drawing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

namespace Radar.Windows.Tabs;

internal sealed class DeepDungeonTab(Configuration config) : IConfigTab
{
    private readonly Dictionary<uint, string> layoutNames = [];
    private HashSet<DeepDungeonObject>? pendingImport;
    private string? importError;
    private int treeLevel;

    public string Title => "深层迷宫";

    public bool Draw()
    {
        ImGui.TextWrapped("记录并显示本机深层迷宫攻略过程中出现过的陷阱与宝藏位置。\n你也可以导出自己的记录并与他人共享情报。");
        var changed = ImGui.Checkbox("深层迷宫实体显示", ref config.DeepDungeon_EnableTrapView);
        changed |= ImGui.Checkbox("显示计数", ref config.DeepDungeon_ShowObjectCount);
        ImGui.Spacing();
        changed |= ImGui.SliderFloat(
            "最远显示距离", ref config.DeepDungeon_ObjectShowDistance, 15f, 500f, "%.1fm", ImGuiSliderFlags.Logarithmic);
        ImGui.Separator();

        if (ImGui.Button("导出当前记录点到剪贴板"))
            ImGui.SetClipboardText(DeepDungeonRecordCodec.Encode(config.DeepDungeonObjects));
        ImGui.SameLine();

        if (pendingImport == null)
        {
            DrawImportButton();
            return changed;
        }

        if (ImGui.Button("正在准备导入..."))
        {
            pendingImport = null;
            return changed;
        }

        DrawPreview(pendingImport);
        return changed | DrawConfirmation(pendingImport);
    }

    private void DrawImportButton()
    {
        if (ImGui.Button("从剪贴板导入已有的记录点"))
        {
            importError = null;
            try
            {
                var records = DeepDungeonRecordCodec.Decode(ImGui.GetClipboardText());
                pendingImport = records.Count > 0 ? records : null;
            }
            catch (Exception ex)
            {
                Service.Log.Warning(ex, "Could not import the deep dungeon records.");
                importError = ex.Message;
            }
        }

        if (importError != null)
        {
            using var color = ImRaii.PushColor(ImGuiCol.Text, ImGuiColors.DalamudRed);
            ImGui.TextUnformatted("导入发生错误，请检查导入的字符串和日志。");
            ImGui.TextUnformatted(importError);
        }
    }

    private void DrawPreview(HashSet<DeepDungeonObject> records)
    {
        var levelChanged = ImGui.SliderInt("树视图展开级别", ref treeLevel, 1, 4, treeLevel switch
        {
            1 => "全部折叠",
            2 => "展开到物体类型",
            3 => "展开到物体位置",
            4 => "全部展开",
            _ => "默认",
        });

        var layouts = records.GroupBy(r => GetLayoutName(r.Territory)).OrderBy(g => g.Key).ToArray();
        var territories = string.Join(", ", records.Select(r => r.Territory).Distinct().Order());
        ImGui.TextWrapped(
            $"将要导入 {layouts.Length} 个区域的 {records.Count} 条记录。({territories})\n"
            + $"包含 {CountSpots(DeepDungeonType.Trap)} 个陷阱位置，{CountSpots(DeepDungeonType.AccursedHoard)} 个宝藏位置。");

        using var child = ImRaii.Child("deepDungeonObjectTreeview", new Vector2(-1f, -ImGui.GetFrameHeightWithSpacing() * 2f), true);
        if (!child)
            return;

        foreach (var layout in layouts)
        {
            using var layoutNode = Node(1, layout.Key, layout.Key, ImGuiTreeNodeFlags.Framed);
            if (!layoutNode)
                continue;

            foreach (var type in layout.GroupBy(r => r.Type).OrderBy(g => g.Key))
            {
                var spots = type.GroupBy(r => r.Location.ToVector2()).OrderByDescending(g => g.Count()).ToArray();
                using var typeNode = Node(2, $"{type.Key} ({spots.Length})", type.Key.ToString(), ImGuiTreeNodeFlags.SpanAvailWidth);
                if (!typeNode)
                    continue;

                foreach (var spot in spots)
                {
                    using var spotNode = Node(3, $"{spot.Key} ({spot.Count()})", spot.Key.ToString(), ImGuiTreeNodeFlags.SpanAvailWidth);
                    if (!spotNode)
                        continue;

                    foreach (var record in spot.OrderBy(r => r.InstanceId))
                        ImGui.TextUnformatted($"{record.Territory} : {record.Base} : {record.InstanceId:X}");
                }
            }
        }

        return;

        int CountSpots(DeepDungeonType type) =>
            layouts.Sum(l => l.Where(r => r.Type == type).Select(r => r.Location.ToVector2()).Distinct().Count());

        ImRaii.TreeNodeDisposable Node(int level, string label, string id, ImGuiTreeNodeFlags flags)
        {
            if (levelChanged)
                ImGui.SetNextItemOpen(treeLevel > level);
            return ImRaii.TreeNode($"{label}###{id}", flags);
        }
    }

    private bool DrawConfirmation(HashSet<DeepDungeonObject> records)
    {
        using (ImRaii.PushColor(ImGuiCol.Text, ImGuiColors.DalamudYellow))
            ImGui.TextUnformatted("确认后数据将合并到本机记录且不可撤销，请确认数据来源可靠。要继续吗？");
        ImGui.Spacing();
        if (ImGui.Button("取消导入##importDecline"))
        {
            pendingImport = null;
            return false;
        }

        ImGui.SameLine();
        if (!ImGui.Button("确认导入##importAccept"))
            return false;

        var before = config.DeepDungeonObjects.Count;
        config.DeepDungeonObjects.UnionWith(records);
        pendingImport = null;
        Service.Log.Information($"Imported {config.DeepDungeonObjects.Count - before} deep dungeon records.");
        return true;
    }

    private string GetLayoutName(uint territory)
    {
        if (!layoutNames.TryGetValue(territory, out var name))
            layoutNames[territory] = name = DeepDungeonLayout.GetPath(territory) ?? "未记录区域（数据不可用）";
        return name;
    }
}
