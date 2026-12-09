using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// The coding mode for Dolby Digital Plus JOC (Atmos).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CodingModeEac3AtmosSettings>))]
public sealed class CodingModeEac3AtmosSettings : OpenStringEnum<CodingModeEac3AtmosSettings>
{
    private CodingModeEac3AtmosSettings(string value) : base(value)
    {
    }

    public static readonly CodingModeEac3AtmosSettings CodingModeAuto = new("CODING_MODE_AUTO");

    public static readonly CodingModeEac3AtmosSettings CodingMode514 = new("CODING_MODE_5_1_4");

    public static readonly CodingModeEac3AtmosSettings CodingMode714 = new("CODING_MODE_7_1_4");

    public static readonly CodingModeEac3AtmosSettings CodingMode916 = new("CODING_MODE_9_1_6");

    public TResult Match<TResult>(Func<TResult> onCodingModeAuto,
        Func<TResult> onCodingMode514,
        Func<TResult> onCodingMode714,
        Func<TResult> onCodingMode916,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodingModeAuto => onCodingModeAuto(),
            _ when this == CodingMode514 => onCodingMode514(),
            _ when this == CodingMode714 => onCodingMode714(),
            _ when this == CodingMode916 => onCodingMode916(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodingModeAuto,
        Action onCodingMode514,
        Action onCodingMode714,
        Action onCodingMode916,
        Action<string> otherwise)
    {
        if (this == CodingModeAuto) onCodingModeAuto();
        else if (this == CodingMode514) onCodingMode514();
        else if (this == CodingMode714) onCodingMode714();
        else if (this == CodingMode916) onCodingMode916();
        else otherwise(Value);
    }
}
