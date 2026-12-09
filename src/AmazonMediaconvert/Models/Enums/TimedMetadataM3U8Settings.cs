using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Set ID3 metadata to Passthrough to include ID3 metadata in this output. This includes ID3 metadata from the following features: ID3 timestamp period, and Custom ID3 metadata inserter. To exclude this ID3 metadata in this output: set ID3 metadata to None or leave blank.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TimedMetadataM3U8Settings>))]
public sealed class TimedMetadataM3U8Settings : OpenStringEnum<TimedMetadataM3U8Settings>
{
    private TimedMetadataM3U8Settings(string value) : base(value)
    {
    }

    public static readonly TimedMetadataM3U8Settings Passthrough = new("PASSTHROUGH");

    public static readonly TimedMetadataM3U8Settings None = new("NONE");

    public TResult Match<TResult>(Func<TResult> onPassthrough, Func<TResult> onNone, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Passthrough => onPassthrough(),
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onPassthrough, Action onNone, Action<string> otherwise)
    {
        if (this == Passthrough) onPassthrough();
        else if (this == None) onNone();
        else otherwise(Value);
    }
}
