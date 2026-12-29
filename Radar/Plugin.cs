using Dalamud.Game.Command;
using Dalamud.Interface.Windowing;
using Dalamud.Plugin;
using Radar.DeepDungeon;
using Radar.Drawing;
using Radar.Objects;
using Radar.Overlays;
using Radar.Windows;

namespace Radar;

public sealed class Plugin : IDalamudPlugin
{
    private const string Command = "/radar";

    private readonly Configuration config;
    private readonly LargeFont largeFont = new();
    private readonly DeepDungeonRecorder deepDungeonRecorder;
    private readonly ObjectScanner scanner;
    private readonly IOverlay[] overlays;
    private readonly WindowSystem windowSystem = new("Radar");
    private readonly ConfigWindow configWindow;

    public Plugin(IDalamudPluginInterface pluginInterface)
    {
        pluginInterface.Create<Service>();
        config = pluginInterface.GetPluginConfig() as Configuration ?? new Configuration();

        deepDungeonRecorder = new DeepDungeonRecorder(config);
        scanner = new ObjectScanner(config);
        var markers = new MapMarkers(config);
        overlays =
        [
            new DeepDungeonOverlay(config),
            new WorldOverlay(config, largeFont),
            new MapOverlay(config, markers, largeFont),
            new HintOverlay(config, largeFont),
        ];

        configWindow = new ConfigWindow(config);
        windowSystem.AddWindow(new ExternalMapWindow(config, scanner, markers, largeFont));
        windowSystem.AddWindow(configWindow);
        if (pluginInterface.Reason != PluginLoadReason.Boot)
            configWindow.IsOpen = true;

        Service.CommandManager.AddHandler(Command, new CommandInfo(OnCommand)
        {
            HelpMessage = """
                          Opens the Radar config window.
                          /radar map → Toggle external map
                          /radar hunt → Toggle hunt mobs overlay
                          /radar 2d → Toggle 2D overlay
                          /radar 3d → Toggle 3D overlay
                          /radar custom → Toggle custom object overlay
                          """,
        });

        pluginInterface.UiBuilder.Draw += Draw;
        pluginInterface.UiBuilder.OpenConfigUi += configWindow.Toggle;
        pluginInterface.UiBuilder.OpenMainUi += configWindow.Toggle;
    }

    public void Dispose()
    {
        var uiBuilder = Service.PluginInterface.UiBuilder;
        uiBuilder.Draw -= Draw;
        uiBuilder.OpenConfigUi -= configWindow.Toggle;
        uiBuilder.OpenMainUi -= configWindow.Toggle;
        Service.CommandManager.RemoveHandler(Command);
        windowSystem.RemoveAllWindows();
        deepDungeonRecorder.Dispose();
        largeFont.Dispose();
        config.Save();
    }

    private void Draw()
    {
        // The object table is read once per frame; every overlay and the external map draw from that snapshot.
        scanner.Scan();
        if (scanner.Player is { } player)
        {
            deepDungeonRecorder.Record(scanner.All);
            foreach (var overlay in overlays)
                overlay.Draw(player, scanner.Visible);
        }

        windowSystem.Draw();
    }

    private void OnCommand(string command, string arguments)
    {
        switch (arguments.Split(' ')[0])
        {
            case "":
                configWindow.Toggle();
                break;
            case "map":
                Toggle("External Map", ref config.ExternalMap_Enabled);
                break;
            case "hunt":
                Toggle("Hunt view", ref config.OverlayHint_MobHuntView);
                break;
            case "custom":
                Toggle("Custom object view", ref config.OverlayHint_CustomObjectView);
                break;
            case "2d":
                Toggle("2D overlay", ref config.Overlay2D_Enabled);
                break;
            case "3d":
                Toggle("3D overlay", ref config.Overlay3D_Enabled);
                break;
        }
    }

    private void Toggle(string name, ref bool setting)
    {
        setting = !setting;
        config.Save();
        Service.ChatGui.Print($"[Radar] {name} {(setting ? "Enabled" : "Disabled")}.");
    }
}
