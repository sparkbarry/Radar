using Dalamud.Bindings.ImGui;

namespace Radar.Windows.Tabs;

internal sealed class AboutTab : IConfigTab
{
    public string Title => "关于";

    public bool Draw()
    {
        ImGui.TextWrapped("本插件原作者: akira0245");
        ImGui.TextWrapped("目前重构及维护: KirisameVanilla");
        ImGui.TextWrapped($"目前版本: {Service.PluginInterface.Manifest.AssemblyVersion}");
        ImGui.TextWrapped("如有 Bug 请到 GitHub 上提 issue");
        ImGui.TextWrapped("不兼容部分完全改变地图材质的mod, 特别是能够修改地图缩放限制的");
        ImGui.TextWrapped("小提示: 设置栏顺序能拖动改变");
        return false;
    }
}
