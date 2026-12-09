using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify the bitstream mode for the E-AC-3 stream that the encoder emits. For more information about the EAC3 bitstream mode, see ATSC A/52-2012 (Annex E).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BitstreamModeEac3Settings>))]
public sealed class BitstreamModeEac3Settings : OpenStringEnum<BitstreamModeEac3Settings>
{
    private BitstreamModeEac3Settings(string value) : base(value)
    {
    }

    public static readonly BitstreamModeEac3Settings CompleteMain = new("COMPLETE_MAIN");

    public static readonly BitstreamModeEac3Settings Commentary = new("COMMENTARY");

    public static readonly BitstreamModeEac3Settings Emergency = new("EMERGENCY");

    public static readonly BitstreamModeEac3Settings HearingImpaired = new("HEARING_IMPAIRED");

    public static readonly BitstreamModeEac3Settings VisuallyImpaired = new("VISUALLY_IMPAIRED");

    public TResult Match<TResult>(Func<TResult> onCompleteMain,
        Func<TResult> onCommentary,
        Func<TResult> onEmergency,
        Func<TResult> onHearingImpaired,
        Func<TResult> onVisuallyImpaired,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CompleteMain => onCompleteMain(),
            _ when this == Commentary => onCommentary(),
            _ when this == Emergency => onEmergency(),
            _ when this == HearingImpaired => onHearingImpaired(),
            _ when this == VisuallyImpaired => onVisuallyImpaired(),
            _ => otherwise(Value)
        };

    public void Match(Action onCompleteMain,
        Action onCommentary,
        Action onEmergency,
        Action onHearingImpaired,
        Action onVisuallyImpaired,
        Action<string> otherwise)
    {
        if (this == CompleteMain) onCompleteMain();
        else if (this == Commentary) onCommentary();
        else if (this == Emergency) onEmergency();
        else if (this == HearingImpaired) onHearingImpaired();
        else if (this == VisuallyImpaired) onVisuallyImpaired();
        else otherwise(Value);
    }
}
