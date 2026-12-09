using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Generate a variant manifest that lists only the I-frames for this rendition. You might use this manifest as part of a workflow that creates preview functions for your video. MediaConvert adds both the I-frame only variant manifest and the regular variant manifest to the multivariant manifest. To have MediaConvert write a variant manifest that references I-frames from your output content using EXT-X-BYTERANGE tags: Choose Include. To have MediaConvert output I-frames as single frame TS files and a corresponding variant manifest that references them: Choose Include as TS. When you don't need the
/// </summary>
[JsonConverter(typeof(StringEnumConverter<IFrameOnlyManifestHlsSettings>))]
public sealed class IFrameOnlyManifestHlsSettings : OpenStringEnum<IFrameOnlyManifestHlsSettings>
{
    private IFrameOnlyManifestHlsSettings(string value) : base(value)
    {
    }

    public static readonly IFrameOnlyManifestHlsSettings Include = new("INCLUDE");

    public static readonly IFrameOnlyManifestHlsSettings IncludeAsTs = new("INCLUDE_AS_TS");

    public static readonly IFrameOnlyManifestHlsSettings Exclude = new("EXCLUDE");

    public TResult Match<TResult>(Func<TResult> onInclude,
        Func<TResult> onIncludeAsTs,
        Func<TResult> onExclude,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Include => onInclude(),
            _ when this == IncludeAsTs => onIncludeAsTs(),
            _ when this == Exclude => onExclude(),
            _ => otherwise(Value)
        };

    public void Match(Action onInclude, Action onIncludeAsTs, Action onExclude, Action<string> otherwise)
    {
        if (this == Include) onInclude();
        else if (this == IncludeAsTs) onIncludeAsTs();
        else if (this == Exclude) onExclude();
        else otherwise(Value);
    }
}
