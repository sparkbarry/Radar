using Dalamud.Game.ClientState.Objects.SubKinds;
using Radar.Objects;
using System.Collections.Generic;

namespace Radar.Overlays;

/// <summary>Something drawn straight onto the game, outside of any window. Skipped when there is no player.</summary>
internal interface IOverlay
{
    void Draw(IPlayerCharacter player, IReadOnlyList<TrackedObject> objects);
}
