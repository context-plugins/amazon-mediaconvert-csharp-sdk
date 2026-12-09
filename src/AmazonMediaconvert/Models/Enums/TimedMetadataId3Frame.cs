using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify the type of the ID3 frame to use for ID3 timestamps in your output. To include ID3 timestamps: Specify PRIV or TDRL and set ID3 metadata to Passthrough. To exclude ID3 timestamps: Set ID3 timestamp frame type to None.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TimedMetadataId3Frame>))]
public sealed class TimedMetadataId3Frame : OpenStringEnum<TimedMetadataId3Frame>
{
    private TimedMetadataId3Frame(string value) : base(value)
    {
    }

    public static readonly TimedMetadataId3Frame None = new("NONE");

    public static readonly TimedMetadataId3Frame Priv = new("PRIV");

    public static readonly TimedMetadataId3Frame Tdrl = new("TDRL");

    public TResult Match<TResult>(Func<TResult> onNone,
        Func<TResult> onPriv,
        Func<TResult> onTdrl,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == None => onNone(),
            _ when this == Priv => onPriv(),
            _ when this == Tdrl => onTdrl(),
            _ => otherwise(Value)
        };

    public void Match(Action onNone, Action onPriv, Action onTdrl, Action<string> otherwise)
    {
        if (this == None) onNone();
        else if (this == Priv) onPriv();
        else if (this == Tdrl) onTdrl();
        else otherwise(Value);
    }
}
