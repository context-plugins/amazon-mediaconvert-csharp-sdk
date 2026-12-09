using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Dolby AC-4 coding mode. Determines number of channels. Maps to dlb_paec_ac4_bed_channel_config in the encoder implementation. - CODING_MODE_2_0: 2.0 (stereo) - maps to DLB_PAEC_AC4_BED_CHANNEL_CONFIG_20 - CODING_MODE_3_2_LFE: 5.1 surround - maps to DLB_PAEC_AC4_BED_CHANNEL_CONFIG_51 - CODING_MODE_5_1_4: 5.1.4 immersive - maps to DLB_PAEC_AC4_BED_CHANNEL_CONFIG_514
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CodingModeAc4Settings>))]
public sealed class CodingModeAc4Settings : OpenStringEnum<CodingModeAc4Settings>
{
    private CodingModeAc4Settings(string value) : base(value)
    {
    }

    public static readonly CodingModeAc4Settings CodingMode20 = new("CODING_MODE_2_0");

    public static readonly CodingModeAc4Settings CodingMode32Lfe = new("CODING_MODE_3_2_LFE");

    public static readonly CodingModeAc4Settings CodingMode514 = new("CODING_MODE_5_1_4");

    public TResult Match<TResult>(Func<TResult> onCodingMode20,
        Func<TResult> onCodingMode32Lfe,
        Func<TResult> onCodingMode514,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodingMode20 => onCodingMode20(),
            _ when this == CodingMode32Lfe => onCodingMode32Lfe(),
            _ when this == CodingMode514 => onCodingMode514(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodingMode20, Action onCodingMode32Lfe, Action onCodingMode514, Action<string> otherwise)
    {
        if (this == CodingMode20) onCodingMode20();
        else if (this == CodingMode32Lfe) onCodingMode32Lfe();
        else if (this == CodingMode514) onCodingMode514();
        else otherwise(Value);
    }
}
