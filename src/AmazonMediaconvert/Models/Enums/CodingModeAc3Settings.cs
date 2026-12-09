using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Dolby Digital coding mode. Determines number of channels.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CodingModeAc3Settings>))]
public sealed class CodingModeAc3Settings : OpenStringEnum<CodingModeAc3Settings>
{
    private CodingModeAc3Settings(string value) : base(value)
    {
    }

    public static readonly CodingModeAc3Settings CodingMode10 = new("CODING_MODE_1_0");

    public static readonly CodingModeAc3Settings CodingMode11 = new("CODING_MODE_1_1");

    public static readonly CodingModeAc3Settings CodingMode20 = new("CODING_MODE_2_0");

    public static readonly CodingModeAc3Settings CodingMode32Lfe = new("CODING_MODE_3_2_LFE");

    public static readonly CodingModeAc3Settings CodingModeAuto = new("CODING_MODE_AUTO");

    public TResult Match<TResult>(Func<TResult> onCodingMode10,
        Func<TResult> onCodingMode11,
        Func<TResult> onCodingMode20,
        Func<TResult> onCodingMode32Lfe,
        Func<TResult> onCodingModeAuto,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodingMode10 => onCodingMode10(),
            _ when this == CodingMode11 => onCodingMode11(),
            _ when this == CodingMode20 => onCodingMode20(),
            _ when this == CodingMode32Lfe => onCodingMode32Lfe(),
            _ when this == CodingModeAuto => onCodingModeAuto(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodingMode10,
        Action onCodingMode11,
        Action onCodingMode20,
        Action onCodingMode32Lfe,
        Action onCodingModeAuto,
        Action<string> otherwise)
    {
        if (this == CodingMode10) onCodingMode10();
        else if (this == CodingMode11) onCodingMode11();
        else if (this == CodingMode20) onCodingMode20();
        else if (this == CodingMode32Lfe) onCodingMode32Lfe();
        else if (this == CodingModeAuto) onCodingModeAuto();
        else otherwise(Value);
    }
}
