using Dalamud.Interface;
using Dalamud.Interface.ManagedFontAtlas;
using System;

namespace Radar.Drawing;

/// <summary>Dalamud's default font at 1.5 times its size, built the first time a setting asks for it.</summary>
internal sealed class LargeFont : IDisposable
{
    private readonly Lazy<IFontHandle> handle = new(
        () => Service.PluginInterface.UiBuilder.FontAtlas.NewDelegateFontHandle(
            e => e.OnPreBuild(tk => tk.AddDalamudDefaultFont(UiBuilder.DefaultFontSizePx * 1.5f))));

    public IDisposable? Push(bool enabled) => enabled ? handle.Value.Push() : null;

    public void Dispose()
    {
        if (handle.IsValueCreated)
            handle.Value.Dispose();
    }
}
