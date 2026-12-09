using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify the XAVC 4k (Long GOP) Bitrate Class to set the bitrate of your output. Outputs of the same class have similar image quality over the operating points that are valid for that class.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BitrateClass>))]
public sealed class BitrateClass : OpenStringEnum<BitrateClass>
{
    private BitrateClass(string value) : base(value)
    {
    }

    public static readonly BitrateClass BitrateClass100 = new("BITRATE_CLASS_100");

    public static readonly BitrateClass BitrateClass140 = new("BITRATE_CLASS_140");

    public static readonly BitrateClass BitrateClass200 = new("BITRATE_CLASS_200");

    public TResult Match<TResult>(Func<TResult> onBitrateClass100,
        Func<TResult> onBitrateClass140,
        Func<TResult> onBitrateClass200,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == BitrateClass100 => onBitrateClass100(),
            _ when this == BitrateClass140 => onBitrateClass140(),
            _ when this == BitrateClass200 => onBitrateClass200(),
            _ => otherwise(Value)
        };

    public void Match(Action onBitrateClass100,
        Action onBitrateClass140,
        Action onBitrateClass200,
        Action<string> otherwise)
    {
        if (this == BitrateClass100) onBitrateClass100();
        else if (this == BitrateClass140) onBitrateClass140();
        else if (this == BitrateClass200) onBitrateClass200();
        else otherwise(Value);
    }
}
