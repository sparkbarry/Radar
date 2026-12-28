namespace Radar.Windows.Tabs;

internal interface IConfigTab
{
    string Title { get; }

    /// <summary>Draws the tab.</summary>
    /// <returns>Whether a setting changed. <see cref="ConfigWindow"/> saves the configuration if so.</returns>
    bool Draw();
}
