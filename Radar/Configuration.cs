using Dalamud.Configuration;
using Newtonsoft.Json;
using Radar.CustomObject;
using Radar.Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

namespace Radar;

// Fields are saved by name, and enums by number. To rename a field, keep its saved name in a JsonProperty.
public class Configuration : IPluginConfiguration
{
    private static readonly int KindCount = Enum.GetValues<RadarObjectKind>().Length;

    public bool[] Overlay_ShowKinds = Enumerable.Repeat(element: true, KindCount).ToArray();

    public bool Overlay_OnlyShowTargetable = true;

    public bool OverlayHint_MobHuntView = true;

    [JsonProperty("OverlayHintShowRankS")]
    public bool OverlayHint_ShowRankS = true;

    [JsonProperty("OverlayHintShowRankA")]
    public bool OverlayHint_ShowRankA = true;

    [JsonProperty("OverlayHintShowRankB")]
    public bool OverlayHint_ShowRankB = true;

    public bool OverlayHint_CustomObjectView = true;

    public bool OverlayHint_OpenMapLinkOnAlt = true;

    public bool OverlayHint_ShowSpecialObjectLine = true;

    public bool OverlayHint_LargeFont;

    public float OverlayHint_BorderSize = 2f;

    public float OverlayHint_BgAlpha = 0.667f;

    public bool ExternalMap_Enabled;

    public float ExternalMap_MapAlpha = 1f;

    public float ExternalMap_BgAlpha = 0.75f;

    public bool ExternalMap_LockSizePos;

    public bool ExternalMap_ClickThrough;

    public bool ExternalMap_ShowMapInfo = true;

    public MapMode ExternalMap_Mode = MapMode.Snap;

    public bool Overlay2D_Enabled = true;

    public DetailLevel Overlay2D_DetailLevel = DetailLevel.Name;

    public bool Overlay2D_TextStroke = true;

    public bool Overlay2D_ShowCenter = true;

    public bool Overlay2D_ShowAssist = true;

    public float Overlay2D_DotSize = 5f;

    public float Overlay2D_DotStroke = 1f;

    public bool Overlay2D_UseLargeFont;

    public bool Overlay3D_Enabled = true;

    public DetailLevel Overlay3D_DetailLevel = DetailLevel.Name;

    public bool Overlay3D_DrawObjectLineAll;

    public bool Overlay3D_DrawObjectLineCurrentTarget;

    public bool Overlay3D_DrawObjectLineTargetingYou;

    public bool Overlay3D_ShowOffscreen = true;

    public bool Overlay3D_UseLargeFont;

    public bool Overlay3D_CenterAlign = true;

    public float Overlay3D_NamePlateRound = 2f;

    public float Overlay3D_NamePlateBgAlpha = 0.667f;

    public RingSegmentsType Overlay3D_RingType;

    public Vector4[] KindColors = Enumerable.Repeat(Vector4.One, KindCount).ToArray();

    public Vector4[] KindColorsBg = Enumerable.Repeat(new Vector4(0f, 0f, 0f, 0.75f), KindCount).ToArray();

    [JsonProperty("Overlay3D_ClampVector2")]
    public Vector2 Overlay3D_EdgeMargin = new(40f, 40f);

    public float Overlay3D_RingSize = 6f;

    public float Overlay3D_ArrowSize = 10f;

    [JsonProperty("Overlay3D_ArrorThickness")]
    public float Overlay3D_ArrowThickness = 4f;

    public float Overlay3D_IconStrokeThickness = 3f;

    [JsonProperty("WindowPos")]
    public Vector2 OverlayHint_WindowPos = new(50f, 50f);

    // Without Replace, Json.NET merges the defaults back in on load, and deleted defaults return.
    [JsonProperty("customHighlightObjects", ObjectCreationHandling = ObjectCreationHandling.Replace)]
    public Dictionary<string, CustomObjectValue> CustomObjects = new()
    {
        ["传送灯笼"] = new CustomObjectValue
        {
            Color = new Vector4(0f, 1f, 1f, 1f),
            Enabled = true
        },
        ["传送石冢"] = new CustomObjectValue
        {
            Color = new Vector4(0f, 1f, 1f, 1f),
            Enabled = true
        }
    };

    public HashSet<DeepDungeonObject> DeepDungeonObjects = [];

    public float DeepDungeon_ObjectShowDistance = 100f;

    public bool DeepDungeon_EnableTrapView = true;

    public bool DeepDungeon_ShowObjectCount;

    public int Version { get; set; }

    public void Save() => Service.PluginInterface.SavePluginConfig(this);
}
