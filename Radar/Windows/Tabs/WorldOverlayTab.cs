using Dalamud.Bindings.ImGui;

namespace Radar.Windows.Tabs;

internal sealed class WorldOverlayTab(Configuration config) : IConfigTab
{
    public string Title => "3D覆盖";

    public bool Draw()
    {
        ImGui.TextWrapped("在游戏世界空间显示物体信息叠加层。");
        var changed = ImGui.Checkbox("启用3D覆盖", ref config.Overlay3D_Enabled);
        changed |= ImGui.Checkbox("显示屏幕外物体", ref config.Overlay3D_ShowOffscreen);
        changed |= ImGui.Checkbox("显示当前目标线", ref config.Overlay3D_DrawObjectLineCurrentTarget);
        changed |= ImGui.Checkbox("显示以你为目标的目标线", ref config.Overlay3D_DrawObjectLineTargetingYou);
        changed |= ImGui.Checkbox("显示所有物体目标线", ref config.Overlay3D_DrawObjectLineAll);
        changed |= ConfigWidgets.DetailLevelSlider("信息显示级别##3d", ref config.Overlay3D_DetailLevel);
        ImGui.Separator();
        ImGui.TextUnformatted("名牌设置");
        changed |= ImGui.Checkbox("大字体##3D", ref config.Overlay3D_UseLargeFont);
        changed |= ImGui.Checkbox("名牌居中显示##3D", ref config.Overlay3D_CenterAlign);
        changed |= ImGui.SliderFloat("名牌圆角", ref config.Overlay3D_NamePlateRound, 0f, 10f);
        changed |= ImGui.SliderFloat("名牌背景透明度##3D", ref config.Overlay3D_NamePlateBgAlpha, 0f, 1f);
        ImGui.Separator();
        ImGui.TextUnformatted("标识设置");
        changed |= RingTypeButton("方形", RingSegmentsType.Quad);
        ImGui.SameLine();
        changed |= RingTypeButton("六边形", RingSegmentsType.Hexagon);
        ImGui.SameLine();
        changed |= RingTypeButton("圆形", RingSegmentsType.Circle);
        changed |= ImGui.DragFloat2("边框保留宽度", ref config.Overlay3D_EdgeMargin, 0.1f, 0f, 1000f);
        changed |= ImGui.SliderFloat("屏幕内标识大小", ref config.Overlay3D_RingSize, 2f, 50f);
        changed |= ImGui.SliderFloat("边缘标识大小", ref config.Overlay3D_ArrowSize, 5f, 50f);
        changed |= ImGui.SliderFloat("边缘标识粗细", ref config.Overlay3D_ArrowThickness, 0.5f, 50f);
        changed |= ImGui.SliderFloat("标识描边宽度", ref config.Overlay3D_IconStrokeThickness, 0f, 10f);
        return changed;
    }

    private bool RingTypeButton(string label, RingSegmentsType type)
    {
        if (!ImGui.RadioButton(label, config.Overlay3D_RingType == type))
            return false;

        config.Overlay3D_RingType = type;
        return true;
    }
}
