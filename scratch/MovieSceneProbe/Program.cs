using System.Text.RegularExpressions;
using UAssetAPI;
using UAssetAPI.UnrealTypes;

if (args.Length == 0)
{
    Console.Error.WriteLine("Usage: MovieSceneProbe <path-to-uasset>");
    return 1;
}

try
{
    var asset = new UAsset(args[0], EngineVersion.UNKNOWN);
    Console.WriteLine($"Parsed asset OK: {asset.FilePath}");

    using var originalStream = asset.PathToStream(asset.FilePath);
    using var rewrittenStream = asset.WriteData();
    bool isBinaryEqual = originalStream.Length == rewrittenStream.Length;
    long firstDifferenceOffset = -1;

    originalStream.Position = 0;
    rewrittenStream.Position = 0;
    int maxLength = (int)Math.Max(originalStream.Length, rewrittenStream.Length);
    for (int i = 0; i < maxLength; i++)
    {
        int originalByte = i < originalStream.Length ? originalStream.ReadByte() : -1;
        int rewrittenByte = i < rewrittenStream.Length ? rewrittenStream.ReadByte() : -1;
        if (originalByte != rewrittenByte)
        {
            isBinaryEqual = false;
            firstDifferenceOffset = i;
            break;
        }
    }

    Console.WriteLine($"VerifyBinaryEquality: {isBinaryEqual}");
    if (!isBinaryEqual)
    {
        Console.WriteLine($"FirstDifferenceOffset: {firstDifferenceOffset}");
        Console.WriteLine($"OriginalLength: {originalStream.Length}");
        Console.WriteLine($"RewrittenLength: {rewrittenStream.Length}");
        Console.WriteLine($"OriginalContext: {ReadHexWindow(originalStream, firstDifferenceOffset)}");
        Console.WriteLine($"RewrittenContext: {ReadHexWindow(rewrittenStream, firstDifferenceOffset)}");
    }

    var json = asset.SerializeJson(Newtonsoft.Json.Formatting.None);
    int rawFloatCount = Regex.Matches(json, "\\$type\":\"UAssetAPI\\.PropertyTypes\\.Structs\\.RawStructPropertyData, UAssetAPI\",\"StructType\":\"MovieSceneFloatChannel\"").Count;
    int parsedFloatCount = Regex.Matches(json, "\\$type\":\"UAssetAPI\\.PropertyTypes\\.Structs\\.MovieSceneFloatChannelPropertyData, UAssetAPI\"").Count;
    Console.WriteLine($"Raw MovieSceneFloatChannel count: {rawFloatCount}");
    Console.WriteLine($"Parsed MovieSceneFloatChannel count: {parsedFloatCount}");
    return 0;
}
catch (Exception ex)
{
    Console.WriteLine(ex);
    return 2;
}

static string ReadHexWindow(Stream stream, long centerOffset, int radius = 24)
{
    if (centerOffset < 0)
    {
        return "<none>";
    }

    long windowStart = Math.Max(0, centerOffset - radius);
    int windowLength = (int)Math.Min(stream.Length - windowStart, (radius * 2) + 1);
    byte[] buffer = new byte[windowLength];

    long originalPosition = stream.Position;
    stream.Position = windowStart;
    int bytesRead = stream.Read(buffer, 0, buffer.Length);
    stream.Position = originalPosition;

    return string.Join(" ", buffer.Take(bytesRead).Select((value, index) =>
    {
        long absoluteOffset = windowStart + index;
        string hex = value.ToString("X2");
        return absoluteOffset == centerOffset ? $"[{hex}]" : hex;
    }));
}
