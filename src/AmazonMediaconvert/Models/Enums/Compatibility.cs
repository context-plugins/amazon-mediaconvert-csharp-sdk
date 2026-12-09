using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// When you set Compatibility mapping to Duplicate Stream, DolbyVision streams that have a backward compatible base layer (e.g., DolbyVision 8.1) will cause a duplicate stream to be signaled in the manifest as a duplicate stream. When you set Compatibility mapping to Supplemntal Codecs, DolbyVision streams that have a backward compatible base layer (e.g., DolbyVision 8.1) will cause the associate stream in the manifest to include a SUPPLEMENTAL_CODECS property.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Compatibility>))]
public sealed class Compatibility : OpenStringEnum<Compatibility>
{
    private Compatibility(string value) : base(value)
    {
    }

    public static readonly Compatibility DuplicateStream = new("DUPLICATE_STREAM");

    public static readonly Compatibility SupplementalCodecs = new("SUPPLEMENTAL_CODECS");

    public TResult Match<TResult>(Func<TResult> onDuplicateStream,
        Func<TResult> onSupplementalCodecs,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DuplicateStream => onDuplicateStream(),
            _ when this == SupplementalCodecs => onSupplementalCodecs(),
            _ => otherwise(Value)
        };

    public void Match(Action onDuplicateStream, Action onSupplementalCodecs, Action<string> otherwise)
    {
        if (this == DuplicateStream) onDuplicateStream();
        else if (this == SupplementalCodecs) onSupplementalCodecs();
        else otherwise(Value);
    }
}
