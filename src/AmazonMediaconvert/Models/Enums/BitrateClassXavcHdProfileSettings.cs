using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify the XAVC HD (Long GOP) Bitrate Class to set the bitrate of your output. Outputs of the same class have similar image quality over the operating points that are valid for that class.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BitrateClassXavcHdProfileSettings>))]
public sealed class BitrateClassXavcHdProfileSettings : OpenStringEnum<BitrateClassXavcHdProfileSettings>
{
    private BitrateClassXavcHdProfileSettings(string value) : base(value)
    {
    }

    public static readonly BitrateClassXavcHdProfileSettings BitrateClass25 = new("BITRATE_CLASS_25");

    public static readonly BitrateClassXavcHdProfileSettings BitrateClass35 = new("BITRATE_CLASS_35");

    public static readonly BitrateClassXavcHdProfileSettings BitrateClass50 = new("BITRATE_CLASS_50");

    public TResult Match<TResult>(Func<TResult> onBitrateClass25,
        Func<TResult> onBitrateClass35,
        Func<TResult> onBitrateClass50,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == BitrateClass25 => onBitrateClass25(),
            _ when this == BitrateClass35 => onBitrateClass35(),
            _ when this == BitrateClass50 => onBitrateClass50(),
            _ => otherwise(Value)
        };

    public void Match(Action onBitrateClass25,
        Action onBitrateClass35,
        Action onBitrateClass50,
        Action<string> otherwise)
    {
        if (this == BitrateClass25) onBitrateClass25();
        else if (this == BitrateClass35) onBitrateClass35();
        else if (this == BitrateClass50) onBitrateClass50();
        else otherwise(Value);
    }
}
