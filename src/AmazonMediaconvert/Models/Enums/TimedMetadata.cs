using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// To include ID3 metadata in this output: Set ID3 metadata to Passthrough. Specify this ID3 metadata in Custom ID3 metadata inserter. MediaConvert writes each instance of ID3 metadata in a separate Event Message (eMSG) box. To exclude this ID3 metadata: Set ID3 metadata to None or leave blank.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TimedMetadata>))]
public sealed class TimedMetadata : OpenStringEnum<TimedMetadata>
{
    private TimedMetadata(string value) : base(value)
    {
    }

    public static readonly TimedMetadata Passthrough = new("PASSTHROUGH");

    public static readonly TimedMetadata None = new("NONE");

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
