using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Indicates whether the .m3u8 manifest file should be generated for this HLS output group.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OutputSelection>))]
public sealed class OutputSelection : OpenStringEnum<OutputSelection>
{
    private OutputSelection(string value) : base(value)
    {
    }

    public static readonly OutputSelection ManifestsAndSegments = new("MANIFESTS_AND_SEGMENTS");

    public static readonly OutputSelection SegmentsOnly = new("SEGMENTS_ONLY");

    public TResult Match<TResult>(Func<TResult> onManifestsAndSegments,
        Func<TResult> onSegmentsOnly,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ManifestsAndSegments => onManifestsAndSegments(),
            _ when this == SegmentsOnly => onSegmentsOnly(),
            _ => otherwise(Value)
        };

    public void Match(Action onManifestsAndSegments, Action onSegmentsOnly, Action<string> otherwise)
    {
        if (this == ManifestsAndSegments) onManifestsAndSegments();
        else if (this == SegmentsOnly) onSegmentsOnly();
        else otherwise(Value);
    }
}
