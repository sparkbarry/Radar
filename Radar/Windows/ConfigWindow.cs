using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility.Raii;
using Dalamud.Interface.Windowing;
using Radar.Windows.Tabs;
using System.Numerics;

namespace Radar.Windows;

internal sealed class ConfigWindow : Window
{
    private readonly Configuration config;
    private readonly IConfigTab[] tabs;

    public ConfigWindow(Configuration config)
        : base("Radar##ConfigUi", ImGuiWindowFlags.AlwaysAutoResize | ImGuiWindowFlags.NoCollapse)
    {
        this.config = config;
        tabs =
        [
            new AboutTab(),
            new ObjectKindTab(config),
            new SpecialObjectTab(config),
            new MapOverlayTab(config),
            new WorldOverlayTab(config),
            new DeepDungeonTab(config),
        ];
        SizeConstraints = new WindowSizeConstraints
        {
            MinimumSize = new Vector2(480f, 640f),
            MaximumSize = new Vector2(float.MaxValue, float.MaxValue),
        };
    }

    public override void Draw()
    {
        using var tabBar = ImRaii.TabBar("RadarTabBar", ImGuiTabBarFlags.Reorderable);
        if (!tabBar)
            return;

        foreach (var tab in tabs)
        {
            using var item = ImRaii.TabItem(tab.Title);
            if (item.Success && tab.Draw())
                config.Save();
        }
    }
}
