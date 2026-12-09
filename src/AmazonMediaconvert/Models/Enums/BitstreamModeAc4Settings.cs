using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify the bitstream mode for the AC-4 stream that the encoder emits. For more information about the AC-4 bitstream mode, see ETSI TS 103 190. Maps to dlb_paec_ac4_bed_classifier in the encoder implementation. - COMPLETE_MAIN: Complete Main (standard mix) - EMERGENCY: Stereo Emergency content
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BitstreamModeAc4Settings>))]
public sealed class BitstreamModeAc4Settings : OpenStringEnum<BitstreamModeAc4Settings>
{
    private BitstreamModeAc4Settings(string value) : base(value)
    {
    }

    public static readonly BitstreamModeAc4Settings CompleteMain = new("COMPLETE_MAIN");

    public static readonly BitstreamModeAc4Settings Emergency = new("EMERGENCY");

    public TResult Match<TResult>(Func<TResult> onCompleteMain,
        Func<TResult> onEmergency,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CompleteMain => onCompleteMain(),
            _ when this == Emergency => onEmergency(),
            _ => otherwise(Value)
        };

    public void Match(Action onCompleteMain, Action onEmergency, Action<string> otherwise)
    {
        if (this == CompleteMain) onCompleteMain();
        else if (this == Emergency) onEmergency();
        else otherwise(Value);
    }
}
