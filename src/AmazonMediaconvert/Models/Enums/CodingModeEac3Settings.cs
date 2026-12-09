using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Dolby Digital Plus coding mode. Determines number of channels.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CodingModeEac3Settings>))]
public sealed class CodingModeEac3Settings : OpenStringEnum<CodingModeEac3Settings>
{
    private CodingModeEac3Settings(string value) : base(value)
    {
    }

    public static readonly CodingModeEac3Settings CodingMode10 = new("CODING_MODE_1_0");

    public static readonly CodingModeEac3Settings CodingMode20 = new("CODING_MODE_2_0");

    public static readonly CodingModeEac3Settings CodingMode32 = new("CODING_MODE_3_2");

    public static readonly CodingModeEac3Settings CodingModeAuto = new("CODING_MODE_AUTO");

    public TResult Match<TResult>(Func<TResult> onCodingMode10,
        Func<TResult> onCodingMode20,
        Func<TResult> onCodingMode32,
        Func<TResult> onCodingModeAuto,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodingMode10 => onCodingMode10(),
            _ when this == CodingMode20 => onCodingMode20(),
            _ when this == CodingMode32 => onCodingMode32(),
            _ when this == CodingModeAuto => onCodingModeAuto(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodingMode10,
        Action onCodingMode20,
        Action onCodingMode32,
        Action onCodingModeAuto,
        Action<string> otherwise)
    {
        if (this == CodingMode10) onCodingMode10();
        else if (this == CodingMode20) onCodingMode20();
        else if (this == CodingMode32) onCodingMode32();
        else if (this == CodingModeAuto) onCodingModeAuto();
        else otherwise(Value);
    }
}
