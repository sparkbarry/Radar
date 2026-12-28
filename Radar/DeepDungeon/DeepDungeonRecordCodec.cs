using Newtonsoft.Json;
using Radar.CustomObject;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text;

namespace Radar.DeepDungeon;

/// <summary>
/// The text format that users share their records in: JSON as UTF-16, gzipped, in Base64.
/// Dalamud's Util.CompressString can't replace it: that one writes UTF-8, which older versions of the plugin can't import.
/// </summary>
internal static class DeepDungeonRecordCodec
{
    public static string Encode(IReadOnlyCollection<DeepDungeonObject> records)
    {
        using var output = new MemoryStream();
        using (var gzip = new GZipStream(output, CompressionLevel.Optimal))
            gzip.Write(Encoding.Unicode.GetBytes(JsonConvert.SerializeObject(records)));
        return Convert.ToBase64String(output.ToArray());
    }

    public static HashSet<DeepDungeonObject> Decode(string text)
    {
        using var gzip = new GZipStream(new MemoryStream(Convert.FromBase64String(text)), CompressionMode.Decompress);
        using var reader = new StreamReader(gzip, Encoding.Unicode);
        return JsonConvert.DeserializeObject<HashSet<DeepDungeonObject>>(reader.ReadToEnd()) ?? [];
    }
}
