using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// For SCTE-35 markers from your input-- Choose Passthrough if you want SCTE-35 markers that appear in your input to also appear in this output. Choose None if you don't want SCTE-35 markers in this output. For SCTE-35 markers from an ESAM XML document-- Choose None if you don't want manifest conditioning. Choose Passthrough and choose Ad markers if you do want manifest conditioning. In both cases, also provide the ESAM XML as a string in the setting Signal processing notification XML. For SCTE-35 markers from your input HLS manifest-- Choose Manifest cues to pass through CUE markers in your HLS
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Scte35SourceM3U8Settings>))]
public sealed class Scte35SourceM3U8Settings : OpenStringEnum<Scte35SourceM3U8Settings>
{
    private Scte35SourceM3U8Settings(string value) : base(value)
    {
    }

    public static readonly Scte35SourceM3U8Settings Passthrough = new("PASSTHROUGH");

    public static readonly Scte35SourceM3U8Settings None = new("NONE");

    public static readonly Scte35SourceM3U8Settings ManifestCues = new("MANIFEST_CUES");

    public TResult Match<TResult>(Func<TResult> onPassthrough,
        Func<TResult> onNone,
        Func<TResult> onManifestCues,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Passthrough => onPassthrough(),
            _ when this == None => onNone(),
            _ when this == ManifestCues => onManifestCues(),
            _ => otherwise(Value)
        };

    public void Match(Action onPassthrough, Action onNone, Action onManifestCues, Action<string> otherwise)
    {
        if (this == Passthrough) onPassthrough();
        else if (this == None) onNone();
        else if (this == ManifestCues) onManifestCues();
        else otherwise(Value);
    }
}
