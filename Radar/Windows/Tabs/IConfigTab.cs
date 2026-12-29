namespace Radar.Windows.Tabs;

internal interface IConfigTab
{
    string Title { get; }

    /// <summary>Draws the tab.</summary>
    /// <returns>Whether a setting changed. <see cref="ConfigWindow"/> then saves the configuration.</returns>
    bool Draw();
}
