using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// To include key-length-value metadata in this output: Set KLV metadata insertion to Passthrough. MediaConvert reads KLV metadata present in your input and writes each instance to a separate event message box in the output, according to MISB ST1910.1. To exclude this KLV metadata: Set KLV metadata insertion to None or leave blank.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<KlvMetadata>))]
public sealed class KlvMetadata : OpenStringEnum<KlvMetadata>
{
    private KlvMetadata(string value) : base(value)
    {
    }

    public static readonly KlvMetadata Passthrough = new("PASSTHROUGH");

    public static readonly KlvMetadata None = new("NONE");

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
