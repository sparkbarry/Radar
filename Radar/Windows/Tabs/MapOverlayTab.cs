using Dalamud.Bindings.ImGui;
using System;

namespace Radar.Windows.Tabs;

internal sealed class MapOverlayTab(Configuration config) : IConfigTab
{
    public string Title => "2D覆盖";

    public bool Draw()
    {
        ImGui.TextWrapped("在游戏平面地图上显示物体信息叠加层。");
        var changed = ImGui.Checkbox("启用2D覆盖", ref config.Overlay2D_Enabled);
        changed |= ImGui.Checkbox("显示自己##Overlay2D_ShowCenter", ref config.Overlay2D_ShowCenter);
        changed |= ImGui.Checkbox("显示辅助圈(25m|125m)", ref config.Overlay2D_ShowAssist);
        changed |= ConfigWidgets.DetailLevelSlider("信息显示级别##2d", ref config.Overlay2D_DetailLevel);
        ImGui.Separator();
        changed |= ImGui.Checkbox("启用外置地图##externalMap", ref config.ExternalMap_Enabled);
        changed |= ImGui.Checkbox("锁定位置大小##externalMap", ref config.ExternalMap_LockSizePos);
        changed |= ImGui.Checkbox("点击穿透##externalMap", ref config.ExternalMap_ClickThrough);
        changed |= ImGui.Checkbox("显示地图信息##externalMap", ref config.ExternalMap_ShowMapInfo);
        changed |= ImGui.SliderFloat("地图透明度##externalMap", ref config.ExternalMap_MapAlpha, 0f, 1f);
        changed |= ImGui.SliderFloat("背景透明度##externalMap", ref config.ExternalMap_BgAlpha, 0f, 1f);
        changed |= ConfigWidgets.EnumSlider("地图模式##externalMap", ref config.ExternalMap_Mode, Enum.GetNames<MapMode>());
        ImGui.Separator();
        ImGui.TextUnformatted("名牌设置");
        changed |= ImGui.Checkbox("大字体##2D", ref config.Overlay2D_UseLargeFont);
        changed |= ImGui.Checkbox("文字描边##Overlay2D_TextStroke", ref config.Overlay2D_TextStroke);
        ImGui.Separator();
        ImGui.TextUnformatted("标识设置");
        changed |= ImGui.SliderFloat("标识大小##Overlay2D_DotSize", ref config.Overlay2D_DotSize, 3f, 15f);
        changed |= ImGui.SliderFloat("标识描边宽度##Overlay2D_DotStroke", ref config.Overlay2D_DotStroke, 0f, 5f);
        return changed;
    }
}
