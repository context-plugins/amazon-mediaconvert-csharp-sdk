using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify the codec profile for this output. Choose High, 8-bit, 4:2:0 (HIGH) or High, 10-bit, 4:2:2 (HIGH_422). These profiles are specified in ITU-T H.264.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CodecProfileXavc4KProfileSettings>))]
public sealed class CodecProfileXavc4KProfileSettings : OpenStringEnum<CodecProfileXavc4KProfileSettings>
{
    private CodecProfileXavc4KProfileSettings(string value) : base(value)
    {
    }

    public static readonly CodecProfileXavc4KProfileSettings High = new("HIGH");

    public static readonly CodecProfileXavc4KProfileSettings High422 = new("HIGH_422");

    public TResult Match<TResult>(Func<TResult> onHigh, Func<TResult> onHigh422, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == High => onHigh(),
            _ when this == High422 => onHigh422(),
            _ => otherwise(Value)
        };

    public void Match(Action onHigh, Action onHigh422, Action<string> otherwise)
    {
        if (this == High) onHigh();
        else if (this == High422) onHigh422();
        else otherwise(Value);
    }
}
