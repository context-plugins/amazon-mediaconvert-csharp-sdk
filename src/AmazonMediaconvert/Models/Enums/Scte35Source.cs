using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Ignore this setting unless you have SCTE-35 markers in your input video file. Choose Passthrough if you want SCTE-35 markers that appear in your input to also appear in this output. Choose None if you don't want those SCTE-35 markers in this output. When your input is an HLS manifest, choose Manifest cues to pass through CUE markers in your HLS manifest as segment boundaries and SCTE-35 markers in this output at each EXT-X-CUE-OUT splice point in the input manifest.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Scte35Source>))]
public sealed class Scte35Source : OpenStringEnum<Scte35Source>
{
    private Scte35Source(string value) : base(value)
    {
    }

    public static readonly Scte35Source Passthrough = new("PASSTHROUGH");

    public static readonly Scte35Source None = new("NONE");

    public static readonly Scte35Source ManifestCues = new("MANIFEST_CUES");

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
