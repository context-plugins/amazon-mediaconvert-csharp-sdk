using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// The Coding mode that you specify determines the number of audio channels and the audio channel layout metadata in your AAC output. Valid coding modes depend on the Rate control mode and Profile that you select. The following list shows the number of audio channels and channel layout for each coding mode. * 1.0 Audio Description (Receiver Mix): One channel, C. Includes audio description data from your stereo input. For more information see ETSI TS 101 154 Annex E. * 1.0 Mono: One channel, C. * 2.0 Stereo: Two channels, L, R. * 5.1 Surround: Six channels, C, L, R, Ls, Rs, LFE. To follow the numb
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CodingMode>))]
public sealed class CodingMode : OpenStringEnum<CodingMode>
{
    private CodingMode(string value) : base(value)
    {
    }

    public static readonly CodingMode AdReceiverMix = new("AD_RECEIVER_MIX");

    public static readonly CodingMode CodingMode10 = new("CODING_MODE_1_0");

    public static readonly CodingMode CodingMode11 = new("CODING_MODE_1_1");

    public static readonly CodingMode CodingMode20 = new("CODING_MODE_2_0");

    public static readonly CodingMode CodingMode51 = new("CODING_MODE_5_1");

    public static readonly CodingMode CodingModeAuto = new("CODING_MODE_AUTO");

    public TResult Match<TResult>(Func<TResult> onAdReceiverMix,
        Func<TResult> onCodingMode10,
        Func<TResult> onCodingMode11,
        Func<TResult> onCodingMode20,
        Func<TResult> onCodingMode51,
        Func<TResult> onCodingModeAuto,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AdReceiverMix => onAdReceiverMix(),
            _ when this == CodingMode10 => onCodingMode10(),
            _ when this == CodingMode11 => onCodingMode11(),
            _ when this == CodingMode20 => onCodingMode20(),
            _ when this == CodingMode51 => onCodingMode51(),
            _ when this == CodingModeAuto => onCodingModeAuto(),
            _ => otherwise(Value)
        };

    public void Match(Action onAdReceiverMix,
        Action onCodingMode10,
        Action onCodingMode11,
        Action onCodingMode20,
        Action onCodingMode51,
        Action onCodingModeAuto,
        Action<string> otherwise)
    {
        if (this == AdReceiverMix) onAdReceiverMix();
        else if (this == CodingMode10) onCodingMode10();
        else if (this == CodingMode11) onCodingMode11();
        else if (this == CodingMode20) onCodingMode20();
        else if (this == CodingMode51) onCodingMode51();
        else if (this == CodingModeAuto) onCodingModeAuto();
        else otherwise(Value);
    }
}
