using Dalamud.Bindings.ImGui;
using Dalamud.Game.ClientState.Objects.SubKinds;
using Dalamud.Interface;
using Dalamud.Interface.Components;
using Dalamud.Interface.Utility.Raii;
using Dalamud.Interface.Windowing;
using Lumina.Excel.Sheets;
using Radar.Drawing;
using Radar.Objects;
using System;
using System.Numerics;

namespace Radar.Windows;

/// <summary>A separate, square map window that can follow and turn with the player.</summary>
internal sealed class ExternalMapWindow : Window
{
    private const ImGuiWindowFlags BaseFlags =
        ImGuiWindowFlags.NoTitleBar | ImGuiWindowFlags.NoScrollbar | ImGuiWindowFlags.NoScrollWithMouse | ImGuiWindowFlags.NoDocking;

    // Map textures are 2048 pixels wide, one pixel per yalm at a size factor of 100.
    private const float TextureSize = 2048f;

    private readonly Configuration config;
    private readonly ObjectScanner scanner;
    private readonly LargeFont largeFont;

    private float zoom = 1f;
    private Vector2 drag;

    public ExternalMapWindow(Configuration config, ObjectScanner scanner, LargeFont largeFont)
        : base("mapTexture", BaseFlags)
    {
        this.config = config;
        this.scanner = scanner;
        this.largeFont = largeFont;
        RespectCloseHotkey = false;
        DisableWindowSounds = true;
        DisableFadeInFadeOut = true;
        AllowBackgroundBlur = false;
        AllowPinning = false;
        AllowClickthrough = false;
    }

    public override void PreOpenCheck() => IsOpen = config.ExternalMap_Enabled;

    public override bool DrawConditions() => scanner.Player != null;

    public override void PreDraw()
    {
        Flags = BaseFlags;
        if (config.ExternalMap_ClickThrough)
            Flags |= ImGuiWindowFlags.NoMouseInputs;
        if (config.ExternalMap_LockSizePos)
            Flags |= ImGuiWindowFlags.NoResize | ImGuiWindowFlags.NoMove;

        BgAlpha = config.ExternalMap_BgAlpha;
        ImGui.PushStyleVar(ImGuiStyleVar.WindowPadding, Vector2.Zero);
        SetSquareConstraint();
    }

    public override void PostDraw() => ImGui.PopStyleVar();

    public override void Draw()
    {
        if (scanner.Player is not { } player
            || Service.DataManager.GetExcelSheet<Map>().GetRowOrDefault(Service.ClientState.MapId) is not { } map)
        {
            return;
        }

        using var font = largeFont.Push(config.Overlay2D_UseLargeFont);
        var width = ImGui.GetWindowContentRegionMax().X - ImGui.GetWindowContentRegionMin().X;
        var pixelsPerYalm = map.SizeFactor / 100f * width / TextureSize;
        var mapOffset = new Vector2(map.OffsetX, map.OffsetY);

        DrawMap(player, map, GetWorldToScreen(player, mapOffset, pixelsPerYalm, width), pixelsPerYalm);
        if (config.ExternalMap_ShowMapInfo)
            DrawInfo(player, width / (pixelsPerYalm * zoom) / 2f);
        if (!config.ExternalMap_ClickThrough)
            DrawButtons();
        HandleMouse(player, mapOffset, pixelsPerYalm);
    }

    private static unsafe void SetSquareConstraint() =>
        ImGui.SetNextWindowSizeConstraints(
            new Vector2(150f),
            new Vector2(float.MaxValue),
            static data => data->DesiredSize = new Vector2(MathF.Max(data->DesiredSize.X, data->DesiredSize.Y)));

    /// <summary>Gets the one transform that the map image and everything on it go through.</summary>
    private Matrix3x2 GetWorldToScreen(IPlayerCharacter player, Vector2 mapOffset, float pixelsPerYalm, float width)
    {
        var windowCenter = ImGui.GetWindowPos() + new Vector2(width / 2f);
        var scale = Matrix3x2.CreateScale(pixelsPerYalm * zoom);
        if (config.ExternalMap_Mode == MapMode.Free)
        {
            return Matrix3x2.CreateTranslation(mapOffset)
                   * scale
                   * Matrix3x2.CreateTranslation(windowCenter - (drag * (zoom - 1f)));
        }

        var rotation = config.ExternalMap_Mode == MapMode.SnapRotate ? player.Rotation + MathF.PI : 0f;
        return Matrix3x2.CreateTranslation(-player.Position.ToVector2())
               * scale
               * Matrix3x2.CreateRotation(rotation)
               * Matrix3x2.CreateTranslation(windowCenter);
    }

    private void DrawMap(IPlayerCharacter player, Map map, Matrix3x2 worldToScreen, float pixelsPerYalm)
    {
        // An id like "s1f1/00" is the texture ui/map/s1f1/00/s1f100_m.tex.
        var id = map.Id.ToString();
        var path = $"ui/map/{id}/{id.Replace("_", string.Empty).Replace("/", string.Empty)}_m.tex";
        if (Service.TextureProvider.GetFromGame(path).GetWrapOrDefault() is not { } texture)
            return;

        var drawList = ImGui.GetWindowDrawList();
        var half = TextureSize / 2f / (map.SizeFactor / 100f);
        var tint = ImGui.ColorConvertFloat4ToU32(new Vector4(1f, 1f, 1f, config.ExternalMap_MapAlpha));
        drawList.AddImageQuad(texture.Handle, Corner(-half, -half), Corner(half, -half), Corner(half, half), Corner(-half, half), tint);

        foreach (var obj in config.Overlay2D_Enabled ? scanner.Visible : [])
        {
            var label = obj.GetLabel(config.Overlay2D_DetailLevel, player.Position, "\u3000");
            drawList.AddMapDot(config, ToScreen(obj.Position), label, obj.Foreground, obj.Background);
        }

        if (!config.Overlay2D_ShowCenter)
            return;

        var me = ToScreen(player.Position);
        drawList.AddMapDot(config, me, config.Overlay2D_DetailLevel == DetailLevel.仅图标 ? null : "ME", Colors.Cyan, Colors.Black);
        if (config.Overlay2D_ShowAssist)
        {
            // The quarter circle in front of the player. ImGui angles start at the right and go clockwise.
            var facing = config.ExternalMap_Mode == MapMode.SnapRotate ? -MathF.PI / 2f : (MathF.PI / 2f) - player.Rotation;
            drawList.PathArcTo(me, pixelsPerYalm * 25f * zoom, facing - (MathF.PI / 4f), facing + (MathF.PI / 4f), 24);
            drawList.PathLineTo(me);
            drawList.PathStroke(Colors.Cyan, ImDrawFlags.Closed, 2f);
        }

        return;

        Vector2 Corner(float x, float y) => Vector2.Transform(new Vector2(x - map.OffsetX, y - map.OffsetY), worldToScreen);
        Vector2 ToScreen(Vector3 world) => Vector2.Transform(world.ToVector2(), worldToScreen);
    }

    private static void DrawInfo(IPlayerCharacter player, float radius)
    {
        var text = $" {radius:F2}m X: {player.Position.X:N3} Y: {player.Position.Y:N3} Z: {player.Position.Z:N3} ";
        var position = ImGui.GetWindowSize() - ImGui.CalcTextSize(text);
        ImGui.GetWindowDrawList().AddRectFilled(
            ImGui.GetWindowPos() + position, ImGui.GetWindowPos() + ImGui.GetWindowSize(), Colors.Backdrop);
        ImGui.SetCursorPos(position);
        using (ImRaii.PushColor(ImGuiCol.Text, Colors.White))
            ImGui.TextUnformatted(text);
    }

    private void DrawButtons()
    {
        var size = new Vector2(25f);
        var modeIcon = config.ExternalMap_Mode switch
        {
            MapMode.Free => FontAwesomeIcon.Expand,
            MapMode.Snap => FontAwesomeIcon.Crosshairs,
            _ => FontAwesomeIcon.LocationArrow,
        };

        ImGui.SetCursorPos(new Vector2(5f));
        if (ImGuiComponents.IconButton("ToggleSnap", modeIcon, size))
            SetMode((MapMode)(((int)config.ExternalMap_Mode + 1) % 3));
        ImGui.SetCursorPosX(5f);
        if (ImGuiComponents.IconButton("zoom++", FontAwesomeIcon.PlusCircle, size))
            SetZoom(zoom * 1.1f);
        ImGui.SetCursorPosX(5f);
        if (ImGuiComponents.IconButton("zoom--", FontAwesomeIcon.MinusCircle, size))
            SetZoom(zoom * 0.9f);
    }

    private void HandleMouse(IPlayerCharacter player, Vector2 mapOffset, float pixelsPerYalm)
    {
        if (!ImGui.IsWindowHovered())
            return;

        if (ImGui.IsMouseDown(ImGuiMouseButton.Right) || ImGui.IsMouseDown(ImGuiMouseButton.Middle))
        {
            drag -= ImGui.GetIO().MouseDelta / zoom;
            if (config.ExternalMap_Mode != MapMode.Free)
            {
                drag = (player.Position.ToVector2() + mapOffset) * pixelsPerYalm;
                SetMode(MapMode.Free);
            }
        }

        SetZoom(zoom * (1f + (ImGui.GetIO().MouseWheel * 0.1f)));
    }

    private void SetMode(MapMode mode)
    {
        config.ExternalMap_Mode = mode;
        config.Save();
    }

    private void SetZoom(float value)
    {
        zoom = MathF.Max(value, 1f);
        if (value < 1f)
            drag = Vector2.Zero;
    }
}
