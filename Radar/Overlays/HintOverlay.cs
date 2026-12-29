using Dalamud.Bindings.ImGui;
using Dalamud.Game.ClientState.Objects.Enums;
using Dalamud.Game.ClientState.Objects.SubKinds;
using Dalamud.Game.ClientState.Objects.Types;
using Dalamud.Game.Text.SeStringHandling.Payloads;
using Dalamud.Interface.Utility.Raii;
using Radar.Drawing;
using Radar.Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

namespace Radar.Overlays;

/// <summary>A stack of small windows, nearest first, for hunt mobs and custom objects.</summary>
internal sealed class HintOverlay(Configuration config, LargeFont largeFont) : IOverlay
{
    private const ImGuiWindowFlags Flags =
        ImGuiWindowFlags.NoDecoration | ImGuiWindowFlags.NoInputs | ImGuiWindowFlags.AlwaysAutoResize
        | ImGuiWindowFlags.NoSavedSettings | ImGuiWindowFlags.NoFocusOnAppearing | ImGuiWindowFlags.NoBringToFrontOnFocus;

    public void Draw(IPlayerCharacter player, IReadOnlyList<TrackedObject> objects)
    {
        using var font = largeFont.Push(config.OverlayHint_LargeFont);
        using var style = ImRaii.PushStyle(ImGuiStyleVar.WindowRounding, 0f)
                                .Push(ImGuiStyleVar.WindowBorderSize, config.OverlayHint_BorderSize);

        var position = config.OverlayHint_WindowPos;
        foreach (var obj in objects.Where(o => o.IsSpecial).OrderBy(o => Vector3.Distance(o.Position, player.Position)))
        {
            if (obj.Object is not ICharacter character)
                continue;

            using var border = ImRaii.PushColor(ImGuiCol.Border, obj.Foreground);
            ImGui.SetNextWindowBgAlpha(config.OverlayHint_BgAlpha);
            ImGui.SetNextWindowPos(position);
            if (ImGui.Begin($"{character.Name.TextValue} {character.EntityId}", Flags))
            {
                DrawHint(player, obj, character);
                position.Y += ImGui.GetWindowSize().Y + 15f;
            }

            ImGui.End();
        }
    }

    private void DrawHint(IPlayerCharacter player, TrackedObject obj, ICharacter character)
    {
        // Points to the object, relative to where the player faces.
        var lineHeight = ImGui.GetTextLineHeight();
        var center = ImGui.GetWindowPos() + ImGui.GetCursorPos() + new Vector2(lineHeight);
        var direction = (obj.Position - player.Position).ToVector2().Rotate(MathF.PI - player.Rotation);
        ImGui.GetWindowDrawList().AddArrow(center, ImGui.GetTextLineHeightWithSpacing() * 0.618f, direction, 5f, obj.Foreground);

        ImGui.SetCursorPosX(ImGui.GetCursorPosX() + lineHeight + ImGui.GetTextLineHeightWithSpacing());
        using (ImRaii.PushColor(ImGuiCol.Text, obj.Foreground))
            ImGui.TextUnformatted(obj.HintTitle);
        ImGui.Separator();

        if (character.ObjectKind is ObjectKind.BattleNpc or ObjectKind.Pc)
            ImGui.TextUnformatted($"{character.CurrentHp:N0}/{character.MaxHp:N0}\t{(double)character.CurrentHp / character.MaxHp:P}");

        var height = obj.Position.Y - player.Position.Y;
        var arrow = MathF.Abs(height) < 0.1f ? string.Empty : height > 0f ? "↑" : "↓";
        ImGui.TextUnformatted($"{obj.Position.Distance2D(player.Position):F2}m\t{arrow}{MathF.Abs(height):F1}m");

        if (config.OverlayHint_OpenMapLinkOnAlt
            && ImGui.GetIO().KeyAlt
            && ImGui.IsMouseHoveringRect(ImGui.GetWindowPos(), ImGui.GetWindowPos() + ImGui.GetWindowSize()))
        {
            OpenMapLink(obj.Position);
        }
    }

    private static void OpenMapLink(Vector3 position)
    {
        try
        {
            Service.GameGui.OpenMapWithMapLink(new MapLinkPayload(
                Service.ClientState.TerritoryType,
                Service.ClientState.MapId,
                (int)(position.X * 1000f),
                (int)(position.Z * 1000f)));
        }
        catch (Exception ex)
        {
            Service.Log.Debug(ex, "No map is available in this area.");
        }
    }
}
