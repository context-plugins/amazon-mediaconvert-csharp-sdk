using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// To include key-length-value metadata in this output: Set KLV metadata insertion to Passthrough. MediaConvert reads KLV metadata present in your input and passes it through to the output transport stream. To exclude this KLV metadata: Set KLV metadata insertion to None or leave blank.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<KlvMetadataM2TsSettings>))]
public sealed class KlvMetadataM2TsSettings : OpenStringEnum<KlvMetadataM2TsSettings>
{
    private KlvMetadataM2TsSettings(string value) : base(value)
    {
    }

    public static readonly KlvMetadataM2TsSettings Passthrough = new("PASSTHROUGH");

    public static readonly KlvMetadataM2TsSettings None = new("NONE");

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
